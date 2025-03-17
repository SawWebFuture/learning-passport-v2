# Manage deployments

## What ?
This project is used to track and support the entire lifecycle of a Microsoft Community Training deployment. The project does the following tasks:
1) Collect the information that was entered while creating a new deployment via Azure Marketplace and store it in an Azure storage table, *Deployments* table.
2) Periodically sync the deployment information, every 8 hours, and update the Deployments table.
3) Copy a filtered set of data from the Deployments table, to a secondary storage account (after removing PII data). This storage account is used to create a PowerBI dashboard, which is shared across.
4) Detecting deletion of the deployments and updating the Deployments table.
5) Bulk update of deployments
6) Periodically monitor the health of the deployments and update the Azure storage tables.

## Azure Functions

This project contains multiple [Azure functions](https://azure.microsoft.com/en-us/services/functions/):

### 1. BulkUpdateDeployments
This queue triggered Azure function is triggered when a message is added to the *bulkupdate* storage queue in the linked storage account. The messages are of the following format:

```
{
    "SelectorType": 0-4, (0->Priority, 1->Identity, 2->Region, 3->All, 4->List of deployments)
    "Priority": 0-2, (0->P0, 1->P1, 2->P2)
    "Identity": 0-2, (0->Phone, 1->Azure AD, 2->Azure AD B2C)
    "StartTimeType": 0-1, (0->Immediate, 1->Custom)
    "Region": "<Specified if only required to update deployments in this region, e.g. centralindia, eastus>",
    "DeploymentNames": ["Deployment1", "Deployment2", ...], (List of deployments to update)
    "PackageUrl": "<Zip file url with the new Azure function code which contains new update script>",
    "StartTime": "<Time to start the deployment in case Custom StartTimeType selected>"
}
```

Based on the [bulk-update message](./Models/Deployment/BulkUpdateDeploymentsMessage.cs), the function filters out the deployments to be updated. In addition to the above filter, there are addition filters which apply irrespective of the above filter: 

```
ManagedResourceGroupStatus=OK 
AND DeploymentState!=Deleted 
AND (ProvisioningStatus=Succeeded OR DeploymentType=Custom)  
```

Afer filtering out the deployments to be updated, the function creates [deployment messages](./Models/Deployment/DeploymentUpdateMessage.cs) for each of these deployments. These messages are then added to the *deploymentstoupdate* queue, which is processed by the *DeploymentUpdate* Azure function. If an error occurs while processing the bulk update message, the message is added to *invalidbulkupdate* storage queue.

### 2. DeploymentKeysCreation
This HTTP triggered Azure function is used to create storage SAS tokens in a central storage account which are returned to the customer's Azure function. The customer's deployment can use these SAS tokens to send periodic exceptions and telemetry to the publisher.

### 3. DeploymentLogsProcessing
This queue triggered Azure function pulls in the deployment specific logs from the queue and stores the status of the deployment entity. The function can then track the active deployments and can take an appropriate action on the deployment status, such as sending a mail to the customer on successful deployment completion.

### 4. DeploymentUpdate
This queue triggered Azure function runs whenever new [messages](./Models/Deployment/DeploymentUpdateMessage.cs) are added in the *deploymentstoupdate* queue. Each message contains information about the deployment to be updated. 

```
{ 
    "DeploymentName": "<Name of the the website to update>", 
    "PackageUrl": "<Zip file url with the new Azure function code which contains new update script>"
}
```

Based on the above message, the function calls the *RefreshFunction* function existing in the customer's Azure function, along with *PackageUrl* provided above. The customer's Azure function then changes the value of WEBSITE_RUN_FROM_PACKAGE with the above passed *PackageUrl*. If an error occurs while processing the deployment update message, the message goes to to *invaliddeploymentstoupdate* queue.

### 5. FunctionsRequestValidation
This function validates the request coming in from the Azure function using [IFunctionsRequestValidator](./RequestValidation/FunctionsRequestValidation/IFunctionsRequestValidator.cs) and stores the message in the queue to be processed by a queue triggered Azure function. This request data would contain Deployment specific logs such as database deployment status, CDN status etc. It can be extended to receive critical exceptions occuring in the customer's App Service.

### 6. HealthReporter
This periodic health reporter Job collects health data of every valid deployment and stores that snapshot in *Deployments* table in Azure storage.. It also maintains the history & detailed response in another table named *HealthInfo*. Currently, health information of a website includes status of the following attributes:

- database
- blob
- local storage
- cache
- video certificate expiry date
- Landing page loading.

The health reporter job gets these information from the health api (e.g. https://devsangam.azurewebsites.net/api/v1/health)

### 7. NotificationsRequestValidation
This function is used to validate the notifications received by the Managed applications' notifications framework. The request is validated using [INotificationsRequestValidator](./RequestValidation/NotificationsRequestValidation/INotificationsRequestValidator.cs), and added to the queue to be processed by a Queue triggered function [NotificationsProcessing](./Functions/NotificationsProcessing.cs). 

### 8. NotificationsProcessing
This queue triggered Azure function picks up messages from the queue and based on the ARM template deployment status received in the notification, does further actions:
1) Succeeded: On a successful deployment status, this function pulls in the deployment parameters from the customer's resource group (Since this is a managed applications, this Azure function will have access to the customer's resource group) like website name, contact address etc. provided at the time of deployment, and details of the Azure function present in the customer's deployment, to whitelist it's TenantId and ObjectId.
2) Failed: same as *Succeeded*, but marks the Provisioning State as Failed. 
3) Deleted: Soft delete the corresponding data in the storage tables.

### 9. PhoneClientCreation
This HTTP triggered Azure function is used to create a new Phone client and the details are returned to the customer's Azure function.

### 10. SyncDeploymentData
This periodic Azure function runs every 8 hours and fetches the data for the deployments which are currently accessible to the function. As part of syncing, it fetches the [application parameters](https://docs.microsoft.com/en-us/rest/api/resources/applications/get
) and updates the values in the storage table.  
It also fetches the resources in the resource groups, and compares them with the above parameters to detect if any of the resources are missing. For App Service and Function app in the customer's resource group, it also checks if they are not in the *Running* state.  
There is a secondary storage table which has a subset of data from the primary storage, and does not contain PII data. This data is being used to create dashboards. As part of syncing, the data is also updated in the secondary table. The syncing of deployment priority is in the reverse direction and happens from secondary to primary storage table.   
These are the columns in the storage table:

| Column | Description |
|--------|-------------|
|WebsiteName|App service name in the deployment|
|OrganizationName|Organization name entered during onboarding via Marketplace|
|Identity|Login type selected during onboarding via Marketplace|
|ProvisioningStatus|Status of the deployment creation's ARM template|
|SubscriptionId|Subscription Id of the deployment|
|ResourceGroupName|Resource group name of the application|
|ManagedResourceGroupName|Managed resource group name|
|ManagedApplicationName|Managed application name|
|ResourceGroupLocation|Resource group location selected during onboarding via Marketplace|
|Id|Managed application Id|
|CreatedDateTime|DateTime of deployment creation/row insertion in storage table|
|DeploymentType|Possible values: Standard/Custom. Custom deployments are those having values in the storage table different than the actual Managed application parameters. These are generally the deployments which were migrated from Non-managed to Managed applications.|
|Priority|Deployment priority - 0/1/2|
|DeploymentState|Defines whether the deployment is deleted|
|PackageVersion|Package version of the deployment|
|ServiceUpdateDate|Last App Service update date|
|DatabaseUpdateDate|Last Database update date|
|ManagedResourceGroupStatus|Possible values: OK/Error. OK if all the resources in the resource group are OK.|
|ManagedResourcesStatus|Contains resource level status for each resource of the dpeloyment|
|Contact|Contact email address entered during onboarding via Marketplace|
|FunctionAppName|Function App name|
|TenantId|Function App Tenant Id|
|ObjectId|Function App Object Id|
|SQLServerName|SQL Server Name|
|ProductionDatabaseName|Production Database name|
|StagingDatabaseName|Staging Database name|
|KeyVaultName|Key Vault name|
|ApplicationInsightsName|Application Insights name|
|CDNProfileName|CDN Profile name|
|MediaServicesName|Media Services Account name|
|StorageAccountName|Storage account name|
