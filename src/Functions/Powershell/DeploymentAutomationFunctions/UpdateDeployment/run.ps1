# Input bindings are passed in via param block.
param($Timer)
# Get the current universal time in the default string format
$currentUTCtime = (Get-Date).ToUniversalTime()
# The 'IsPastDue' porperty is 'true' when the current function invocation is later than scheduled.
if ($Timer.IsPastDue) {
  Write-Host "PowerShell timer is running late!"
}
# Write an information log with the current time.
Write-Host "PowerShell timer trigger function ran! TIME: $currentUTCtime"

#region Functions
Function Set-Secret {
  Param(
    [Parameter(Mandatory = $true)][string]$keyVaultName,
    [Parameter(Mandatory = $true)][string]$secretKey,
    [Parameter(Mandatory = $true)][string]$secretValuePainText
  )
  $Secret = ConvertTo-SecureString -String $secretValuePainText -AsPlainText -Force
  Set-AzKeyVaultSecret -VaultName $keyVaultName -Name $secretKey -SecretValue $Secret
}

Function Publish-Database {
  Param(
    [Parameter(Mandatory = $true)][string]$databaseName,
    [Parameter(Mandatory = $true)][string]$sqlServerExpandedName,
    [Parameter(Mandatory = $true)][string]$webSiteAdmin,
    [Parameter(Mandatory = $true)][object]$storageQueue,
    [Parameter(Mandatory = $true)][string]$deploymentId,
    [Parameter(Mandatory = $true)][string]$entity
  )
  
  Start-ThreadJob -Name $databaseName -ScriptBlock {
    $ErrorActionPreference = 'Stop'
    . ([ScriptBlock]::Create($Using:SetmessageDef))
    . ([ScriptBlock]::Create($Using:AddStorageQueueMessageDef))
    Set-Message -Message "Publish-Database: Working on deploymentId: $Using:deploymentId"
    Set-Message -Message  "Publish-Database: Publishing database: $Using:databaseName"
    & $Using:SQLPackagePath /Action:Publish /SourceFile:$Using:dacpacPackagePath /TargetServerName:$Using:sqlServerExpandedName /TargetUser:$Using:TargetUser /TargetPassword:$Using:TargetPassword /TargetDatabaseName:$Using:databaseName /Variables:MlxSqlServicePassword=$Using:MlxSqlServicePassword /Variables:AdminEmailAddress=$Using:webSiteAdmin /p:BlockOnPossibleDataLoss=false
    Add-StorageQueueMessage -Status 'Success' -storageQueue $Using:storageQueue -deploymentId $Using:deploymentId -entity $Using:entity
    Set-Message -Message  "Publish-Database: Published database: $Using:databaseName"
  }
}

Function Set-Message {
  Param( [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Message)
  Process { 
    Write-Output $Message
    Write-Debug $Message
  }
}

Function Get-ValidateParameter {
  Param(
    [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Variable
  )

  Process { $Variable }
}

# Function to add message to a storage queue
Function Add-StorageQueueMessage {
  Param(
    [Parameter(Mandatory = $true)][string]$Status,
    [Parameter(Mandatory = $true)][object]$storageQueue,
    [Parameter(Mandatory = $true)][object]$entity,
    [Parameter(Mandatory = $true)][object]$deploymentId
  )
  
  $CustomMessage = @{   Id = "UpdateDeployment_" + $deploymentId
    Status                 = $Status
    Entity                 = $entity
  } | ConvertTo-Json

  # Create a new message using a constructor of the CloudQueueMessage class
  $queueMessage = New-Object -TypeName "Microsoft.Azure.Storage.Queue.CloudQueueMessage,$($storageQueue.CloudQueue.GetType().Assembly.FullName)" `
    -ArgumentList $CustomMessage
    

  # Add a new message to the queue
  $storageQueue.CloudQueue.AddMessageAsync($queueMessage)
}

Function Add-DeploymentId {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
    [Parameter(Mandatory = $true)][string]$deploymentId
  )

  Write-Output 'Add-DeploymentId: Adding deployment-Id to the Application settings ...'

  $functionAppSettingsHashTable['deploymentId'] = $deploymentId
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
}

Function Disable-UpdateDeployment {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
    [Parameter(Mandatory = $true)][string]$status,
    [Parameter(Mandatory = $true)][string]$deploymentId,
    [Parameter(Mandatory = $true)][object]$storageQueue
  )

  Add-StorageQueueMessage -Status $status -storageQueue $storageQueue -deploymentId $deploymentId -entity 'UpdateDeployment'
  Write-Output 'Disable-UpdateDeployment: Disabling UpdateDeployment function ...'

  # Setting the AzureWebJobs.UpdateDeployment.Disabled app setting to false.
  $functionAppSettingsHashTable['AzureWebJobs.UpdateDeployment.Disabled'] = 'true'
  $functionAppSettingsHashTable['updateFlag'] = 'false'
  $functionAppSettingsHashTable['lastUpdateStatus'] = $status
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
}

Function Reset-KV-Access {
  Param(
    [Parameter(Mandatory = $true)][string]$TenantId,
    [Parameter(Mandatory = $true)][string]$ObjectId,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$keyVaultName,
    [Parameter(Mandatory = $true)][string]$ServerFarmId
  )
  
  $uri = "https://management.azure.com/subscriptions/" + $env:SubscriptionId + "/resourceGroups/" + $ResourceGroupName + "/providers/Microsoft.KeyVault/vaults/" + $keyVaultName + "/accessPolicies/replace?api-version=2019-09-01"

  $accessPolicy = @{}
  $accessPolicy["tenantId"] = $TenantId
  $accessPolicy["objectId"] = $ObjectId
  $accessPolicy["permissions"] = @{keys = @("get", "sign"); secrets = @("get", "list"); certificates = @("get", "list") }
  $requestBody = @{}
  $requestBody["properties"] = @{}
  $requestBody["properties"]["accessPolicies"] = @($accessPolicy)
  $jsonBody = $requestBody | ConvertTo-Json -depth 100
  
  $MSITokenEndpoint = $env:MSI_ENDPOINT + "?resource=https%3A%2F%2Fmanagement.azure.com&api-version=2017-09-01"
  $MSITokenResponse = Invoke-RestMethod -Method GET -Uri $MSITokenEndpoint -Headers @{"Secret" = "$env:MSI_SECRET" }
  $accessToken = $MSITokenResponse.access_token

  $headers = @{ }
  $headers["Accept"] = "application/json;odata=minimalmetadata"
  $headers["Content-Type"] = "application/json"
  $headers["DataServiceVersion"] = "3.0;NetFx"
  $headers["MaxDataServiceVersion"] = "3.0;NetFx"
  $headers["x-ms-version"] = "2.15"
  $headers["Authorization"] = "Bearer $accessToken"
	
  Invoke-WebRequest -Uri $uri -Method PUT -Headers $headers -Body $jsonBody
}

Function Get-MSITokenForResource {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceName
  )

  $MSITokenEndpoint = $env:MSI_ENDPOINT + "?resource=" + $resourceName + "&api-version=2017-09-01"
  $MSITokenResponse = Invoke-RestMethod -Method GET -Uri $MSITokenEndpoint -Headers @{"Secret" = "$env:MSI_SECRET" }
  $AccessToken = $MSITokenResponse.access_token
  return $AccessToken;
}

Function TriggerMCTStartupFunction {
  Param(
    [Parameter(Mandatory = $true)][string]$TaskFunctionAppName,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$SubscriptionId
  )
  
  $keysEndpoint = "https://management.azure.com/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Web/sites/$TaskFunctionAppName/host/default/listKeys?api-version=2018-11-01"
  $keysEndpointResponse = Invoke-AzRestMethod -Uri $keysEndpoint -Method POST
  $keys = $keysEndpointResponse.Content | ConvertFrom-Json

  $startupEndpoint = "https://$TaskFunctionAppName.azurewebsites.net/admin/functions/MCTStartup"
  Invoke-WebRequest -Uri $startupEndpoint -Method POST -Headers @{"x-functions-key" = "$($keys.masterKey)" } -ContentType "application/json" -Body '{ "input": "MCTStartup" }'
}

Function Add-AppSettings-TFA {
  Param(
    [Parameter(Mandatory = $true)][string]$TaskFunctionAppName,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][hashtable]$TaskFunctionAppSettingsHashTable,
    [Parameter(Mandatory = $true)][string]$OfflineCloud,
    [Parameter(Mandatory = $true)][string]$IotHubConnectionString,
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$MediaServicesAccountName,
    [Parameter(Mandatory = $true)][string]$MlxStorageConnectionString,
    [Parameter(Mandatory = $true)][string]$TFAWebsiteRunFromPackageUrl
  )

  # Setting the OfflineCloud and IOTHubConnectionString app settings.
  
  if ($OfflineCloud -ne "NA") {
    $TaskFunctionAppSettingsHashTable["OfflineCloud"] = $OfflineCloud 
  }
  
  if ($IotHubConnectionString -ne "NA") {
    $TaskFunctionAppSettingsHashTable["IOTHubConnectionString"] = $IotHubConnectionString
  }
  
  $TaskFunctionAppSettingsHashTable["ResourceGroupName"] = $ResourceGroupName  
  $TaskFunctionAppSettingsHashTable["SubscriptionId"] = $SubscriptionId 
  $TaskFunctionAppSettingsHashTable["MediaServicesAccountName"] = $MediaServicesAccountName 
  $TaskFunctionAppSettingsHashTable["MlxStorageConnectionString"] = $MlxStorageConnectionString  
  $TaskFunctionAppSettingsHashTable["KeyVaultIntegrated"] = "True"
  $TaskFunctionAppSettingsHashTable["WEBSITE_RUN_FROM_PACKAGE"] = $TFAWebsiteRunFromPackageUrl 
  $TaskFunctionAppSettingsHashTable["AppVersion"] = $currentUTCtime.ToString("u")
  
  if ($TaskFunctionAppSettingsHashTable['FUNCTIONS_EXTENSION_VERSION'] -ne '~4')
  {
    # Update task functions app to use latest v4 extension version
    Write-Output 'Updating task functions app to use the latest v4 extension version ...'
    $TaskFunctionAppSettingsHashTable["FUNCTIONS_EXTENSION_VERSION"] = "~4"
  }
  
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $TaskFunctionAppName -AppSettings $TaskFunctionAppSettingsHashTable
}

#region Create custom media service streaming policy

Function Add-CustomMediaServiceStreamingPolicy {
  Param(
    [Parameter(Mandatory = $true)][string]$MediaServicesAccountName,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$WebsiteName
  )
  
  $createStreamingPolicyEndpoint = "https://management.azure.com/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Media/mediaServices/$MediaServicesAccountName/streamingPolicies/MCTClearKeyStreamingPolicy?api-version=2021-11-01";
  $customStreamingPolicyProperties = @"
  {
    "properties": {
      "envelopeEncryption": {
          "enabledProtocols": {
              "download": false,
              "dash": true,
              "hls": true,
              "smoothStreaming": false
          },
          "contentKeys": {
              "defaultKey": {
                  "label": "aesDefaultKey"
              }
          },
          "customKeyAcquisitionUrlTemplate": "https://$WebsiteName.azurefd.net/api/v1/ContentKey?alternativeMediaId={AlternativeMediaId}&kid={ContentKeyId}"
      }
    }
  }
"@

  $getCustomStreamingPolicyResponse = Invoke-AzRestMethod -Uri $createStreamingPolicyEndpoint -Method GET;
  
  if ($getCustomStreamingPolicyResponse.StatusCode -eq 404) {
    
    Set-Message -Message "Creating custom clear key streaming policy";
    Invoke-AzRestMethod -Uri $createStreamingPolicyEndpoint -Method PUT -Payload $customStreamingPolicyProperties;

  }
  elseif ($getCustomStreamingPolicyResponse -eq 200) {
    
    Set-Message -Message "Custom clear key streaming policy already exists.";
  
  }
}

#endregion

#region Create if not exists PendingMigrations storage table along with table rows

Function Add-PendingMigrationsStorageTable {
  Param(
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$StorageAccountName
  )

  $pendingMigrationsStorageTableName = "PendingMigrations";
  $pendingMigrationsPartitionKey = "DataMigration";
  
  # when appending to this list, please check exact matching
  # with enum DataMigrationTaskType in service layer
  $pendingMigrationRowKeys = @(
    "UserCourseEnrollmentMigration",
    "UserCourseCompletionDateMigration"
  );  

  # check if PendingMigrations storage table exists
  # create new storage table for pending migrations
  $storageAccountContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $StorageAccountName).Context;
  $pendingMigrationsStorageTable = (Get-AzStorageTable -Context $storageAccountContext -Name $pendingMigrationsStorageTableName -ErrorAction SilentlyContinue).CloudTable;

  if (!$pendingMigrationsStorageTable) {    
    try {
      $pendingMigrationsStorageTable = (New-AzStorageTable -Context $storageAccountContext -Name $pendingMigrationsStorageTableName).CloudTable;

      # create table rows for each migration row key if not exists
      foreach ($rowKey in $pendingMigrationRowKeys) {
        $pendingMigrationsTableRow = Get-AzTableRow `
                                      -Table $pendingMigrationsStorageTable `
                                      -PartitionKey $pendingMigrationsPartitionKey `
                                      -RowKey $rowKey;

        if (!$pendingMigrationsTableRow) {
          Add-AzTableRow `
            -Table $pendingMigrationsStorageTable `
            -PartitionKey $pendingMigrationsPartitionKey `
            -RowKey $rowKey `
            -Property @{ "JobStatus" = 0; "Offset" = 0; "LastProcessedBatch" = 0 }
        }
      }      
    }
    catch {
      Write-Output "Add-PendingMigrationsStorageTable: unable to create storage table. Attempting retry."
    }   
  }
}

#endregion

$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'
$MaxRunsForUpdateDeploymentScript = 7
enum Status {
  Success
  Failed
}

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job
$StartTime = Get-Date
Set-Message -Message 'Updating Microsoft Community Training portal...'

$subscriptionId = $env:SubscriptionId
$ResourceGroupName = $env:ResourceGroupName
$trueText = 'true'
$storageAccountContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $env:storageAccountName).Context
$storageQueueName = 'statusqueue'
$storageQueue = Get-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$storageQueue) { $storageQueue = New-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext }  
$function = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
$functionAppName = $function.Name
$functionAppSettings = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
$updateFlag = 'updateFlag'
$functionAppSettingsHashTable = @{ }
$functionAppSettings | ForEach-Object { $functionAppSettingsHashTable.Add($_.Name, $_.Value) }
$functionAppSettings
$createUpdateValue = ($functionAppSettings | Where-Object Name -eq $updateFlag).Value

#region Create/Load deployment id.
#If deploymentId is missing in App settings,  create it else use the deploymentId
$deploymentId = ''
If ($functionAppSettings | Where-Object Name -eq 'deploymentId') { 
  $deploymentId = ($functionAppSettings | Where-Object Name -eq 'deploymentId').Value 
}
else { 
  $deploymentId = [guid]::NewGuid() 
  Add-DeploymentId -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -deploymentId $deploymentId.ToString()
}
#endregion

#region Validate number of runs of update deployment.
#Validate number of runs; placing the entire code in try-catch to avoid any unknown errors in this code which could terminate the entire script
try {
  $scriptStatsTableName = 'DeploymentScriptsRuns'
  $scriptStatsTable = (Get-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
  if (!$scriptStatsTable) {
    $scriptStatsTable = (New-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName).CloudTable
  }

  $statsPartitionKey = "UpdateDeployment"
  $statsRowKey = $deploymentId.ToString()

  $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
  if (!$statsRow) {
    Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
    Write-Output "Number of runs : 1"
  }
  else {
    Write-Output "Number of runs completed : $($statsRow.Runs)"
    if ($statsRow.Runs -ge $MaxRunsForUpdateDeploymentScript) {
      Write-Output 'Already done maximum allowed script runs.'
      Disable-UpdateDeployment -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -status ([Status]::Failed).ToString() -storageQueue $storageQueue -deploymentId $deploymentId
    }
    else {
      $statsRow.Runs = $statsRow.Runs + 1
      $statsRow | Update-AzTableRow -Table $scriptStatsTable
    }
  }
}
catch {
  Write-Output "Not able to determine number of script runs. Continuing with the script ..."
}

Set-Message -Message 'Validating UpdateFlag app setting ...'
If ($createUpdateValue -ne $trueText ) { Throw 'Exception! UpdateFlag value error to run update script!' }
#endregion

#region Validation required settings
Set-Message -Message 'Validating variables...'
$webSiteName = Get-ValidateParameter -Variable $env:websiteName
$webSiteAdmin = Get-ValidateParameter -Variable $env:webSiteAdmin
$storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
$keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName
$databaseName = Get-ValidateParameter -Variable $env:databaseName
$stagingDatabaseName = Get-ValidateParameter -Variable $env:stagingDatabaseName
$sqlserverName = Get-ValidateParameter -Variable $env:sqlserverName
$mediaServiceAccountName = Get-ValidateParameter -Variable $env:mediaServicesAccountName
$updateFlag = Get-ValidateParameter -Variable $env:updateFlag
$contactEmailAddresses = Get-ValidateParameter -Variable $env:contactEmailAddresses
#endregion

#region Updating function app version. We can remove this by upgrading version of our checked in functions.
$targetFunctionAppVersion = '~4'
$currentFunctionAppVersion = $functionAppSettingsHashTable['FUNCTIONS_EXTENSION_VERSION']
Write-Output ('Current Function App Version: {0}' -f $currentFunctionAppVersion)
if ($currentFunctionAppVersion -ne $targetFunctionAppVersion) {
  # Update functions app to use latest extension version
  Write-Output ('Updating functions app to use the latest {0} extension version ...' -f $targetFunctionAppVersion)
  $functionAppSettingsHashTable['FUNCTIONS_EXTENSION_VERSION'] = $targetFunctionAppVersion
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
  Exit
}
$updateFlag = Get-ValidateParameter -Variable $env:updateFlag
#endregion

#region Updating powershell version for this function app.
$functionsAppConfigResourceId = "/subscriptions/$env:SubscriptionId/resourceGroups/$env:ResourceGroupName/providers/Microsoft.Web/sites/$functionAppName/config/web"
$functionsAppConfig = Get-AzResource -ResourceId $functionsAppConfigResourceId

$targetPowershellVersion = '7.2'
$targetNetFrameworkVersion = 'v6.0'
$currentPowershellVersion = $functionsAppConfig.Properties.powerShellVersion
Write-Output ('Current Powershell Core version: {0}' -f $currentPowershellVersion)
if ($currentPowershellVersion -ne $targetPowershellVersion) {
  # Updating functions app to use the target Powershell Core version
  Write-Output ('Updating functions app to use target Powershell Core {0} version ...' -f $targetPowershellVersion)
  $functionsAppProps = @{ use32BitWorkerProcess = $false; powerShellVersion = $targetPowershellVersion; NetFrameworkVersion  = $targetNetFrameworkVersion }
  Set-AzResource -ResourceId $functionsAppConfigResourceId -UsePatchSemantics -Properties $functionsAppProps -Force
  Exit
}
#endregion

# Validating and ensuring access policies for the managed functions app is correctly configured
Set-AzKeyVaultAccessPolicy -VaultName $keyVaultName -ObjectId $function.Identity.PrincipalId -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get

$KeyvaultResource = Get-AzResource -ResourceId (Get-AzKeyVault -VaultName $keyVaultName).ResourceId 

Set-Message -Message "Checking if soft-delete is enabled for keyvault ..."

if (!$KeyvaultResource.Properties.enableSoftDelete) {
  Set-Message -Message "Soft-delete not enabled for keyvault. Enabling soft-delete for keyvault ..."
  $KeyvaultResource.Properties | Add-Member -MemberType "NoteProperty" -Name "enableSoftDelete" -Value "true"
  Set-AzResource -resourceid $KeyvaultResource.ResourceId -Properties $KeyvaultResource.Properties -Force
}


Set-Message -Message "Checking if purge protection is enabled for keyvault ..."

if (!$KeyvaultResource.Properties.enablePurgeProtection) {
  Set-Message -Message "Purge protection not enabled for keyvault. Enabling purge protection for keyvault ..."
  Update-AzKeyVault -VaultName $keyVaultName -ResourceGroupName  $ResourceGroupName -EnablePurgeProtection
}

# run method to create pending migrations table along with table rows for migration tasks
Add-PendingMigrationsStorageTable -ResourceGroupName $ResourceGroupName -StorageAccountName $env:storageAccountName;

# Stopping staging web app slot
Set-Message -Message 'Stopping staging web app slot ...'
Stop-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot 'staging'

# Restarting Task Functions App
$TaskFunctionApp = Get-AzFunctionApp -ResourceGroupName $ResourceGroupName | Where-Object Name -Match '-tfa-'
if ($TaskFunctionApp) {
  Set-Message -Message 'Restarting task functions app ...'
  Restart-AzFunctionApp -Name $TaskFunctionApp.Name -ResourceGroupName $ResourceGroupName -Force
  $taskFunctionAppSettings = (Get-AzWebApp -Name $TaskFunctionApp.Name).SiteConfig.AppSettings

  # Retrieving TFA app settings
  $taskFunctionAppSettingsHashTable = @{ }
  $taskFunctionAppSettings | ForEach-Object { $taskFunctionAppSettingsHashTable.Add($_.Name, $_.Value) }
  $taskFunctionAppSettings
}

$StagingApp = (Get-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot "staging")
Set-Message -Message 'Adding Get key access for staging app in keyvault...'
Reset-KV-Access -TenantId $StagingApp.Identity.TenantId -ObjectId $StagingApp.Identity.PrincipalId -resourceGroupName $ResourceGroupName -keyVaultName $keyVaultName -ServerFarmId $StagingApp.ServerFarmId

$ProductionApp = (Get-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName)	 
Set-Message -Message 'Adding Get key access for production app in keyvault...'
Reset-KV-Access -TenantId $ProductionApp.Identity.TenantId -ObjectId $ProductionApp.Identity.PrincipalId -resourceGroupName $ResourceGroupName -keyVaultName $keyVaultName -ServerFarmId $ProductionApp.ServerFarmId

[String]$DeploymentDateTime = Get-Date -Format u
Set-Message -Message "Working on deployment ID : $deploymentId"

# Creating local directory and storage container to store logs
New-Item -Path "$env:HOME" -Name "updatedeployment" -ItemType "Directory" -Force
$createDeploymentLogsContainerName = 'updatedeployment-' + $deploymentId
$container = Get-AzStorageContainer -Name $createDeploymentLogsContainerName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$container) {
  New-AzStorageContainer -Name $createDeploymentLogsContainerName -Context $storageAccountContext
}

# Invoke method to create new custom streaming policy
Add-CustomMediaServiceStreamingPolicy -MediaServicesAccountName $mediaServiceAccountName -ResourceGroupName $ResourceGroupName -SubscriptionId $subscriptionId -WebsiteName $websiteName;

$zipDeployPackagePath = "$env:TEMP\package.zip"
$zipDeployPackageUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/ZipDeployPackage.zip"

# Download zip deploy package
Set-Message -Message 'Downloading zip deploy package ...'
Invoke-WebRequest -Uri $zipDeployPackageUrl -OutFile $zipDeployPackagePath -Verbose

#### Clear files in webapp staging slot before publishing using Kudu command API
Set-Message -Message 'Getting Webapp staging slot publish profile ...'
[xml]$publishingProfile = Get-AzWebAppSlotPublishingProfile -WebApp $StagingApp  

# Create Base64 authorization header
$username = $publishingProfile.publishData.publishProfile[0].userName
$password = $publishingProfile.publishData.publishProfile[0].userPWD
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes(("{0}:{1}" -f $username, $password)))

# Delete all files in "/home/site/wwwroot" directory of staging slot webapp before publishing zip deploy package
$bodyToPOST = @{  
  command = "find . ! -name 'assetlinks.json' -delete"  
  dir     = "/home/site/wwwroot"  
}  

# Getting Access Token
$azureAccessToken = (Get-AzAccessToken).Token

# Splat all parameters together in $param  
$param = @{  
  # command REST API url  
  Uri         = "https://$webSiteName-staging.scm.azurewebsites.net/api/command"  
  Headers     = @{Authorization = ("Bearer {0}" -f $azureAccessToken) }  
  Method      = "POST"  
  Body        = (ConvertTo-Json $bodyToPOST)  
  ContentType = "application/json"  
}  

# Invoke REST call to delete files on App Service staging slot  
Set-Message -Message 'Clearing files on Webapp staging slot ...'
Invoke-RestMethod @param  
#### Completed clearing of previous deployment files on webapp staging slot


# Zip Deploy staging slot
Set-Message -Message 'Publishing zip deploy package ...'
# Timeout value is in milliseconds.
Publish-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName -ArchivePath $zipDeployPackagePath -slot Staging -Timeout 600000 -verbose -Force

# Getting production web app settings
$appSettingsList = $ProductionApp.SiteConfig.AppSettings
$appSettingsHashTable = @{}
$appSettingsList | ForEach-Object { $appSettingsHashTable.Add($_.Name, $_.Value) }

# Getting production web app connection strings
$connectionStringsList = $ProductionApp.SiteConfig.ConnectionStrings
$connectionStringsHashTable = @{}
$connectionStringsList | ForEach-Object { $connectionStringsHashTable.Add($_.Name, @{ Value = $_.ConnectionString; Type = $_.Type }) }

# Getting staging web app settings
$appSettingsListStaging = $StagingApp.SiteConfig.AppSettings
$appSettingsHashTableStaging = @{}
$appSettingsListStaging | ForEach-Object { $appSettingsHashTableStaging.Add($_.Name, $_.Value) }

# Getting staging web app connection strings
$connectionStringsListStaging = $StagingApp.SiteConfig.ConnectionStrings
$connectionStringsHashTableStaging = @{}
$connectionStringsListStaging | ForEach-Object { $connectionStringsHashTableStaging.Add($_.Name, @{ Value = $_.ConnectionString; Type = $_.Type }) }

# Overwriting staging slot's value for slot settings
$slotSettings = Get-AzWebAppSlotConfigName -ResourceGroupName $ResourceGroupName -Name $webSiteName
$slotSettingsList = $slotSettings.AppSettingNames
$slotSettingsModified = $false

# Remove old slot settings
if ($slotSettingsList.Contains("ida:AudienceUri")) {
  $slotSettingsList.Remove("ida:AudienceUri")
  $slotSettingsModified = $true
}
if ($slotSettingsList.Contains("Audience")) {
  $slotSettingsList.Remove("Audience")
  $slotSettingsModified = $true
}
if ($slotSettingsList.Contains("ida:Realm")) {
  $slotSettingsList.Remove("ida:Realm")
  $slotSettingsModified = $true
}
if ($slotSettingsList.Contains("siteRoot")) {
  $slotSettingsList.Remove("siteRoot")
  $slotSettingsModified = $true
}
if (!$slotSettingsList.Contains("WEBJOB_STOPPED")) {
  $slotSettingsList.Add("WEBJOB_STOPPED")
  $slotSettingsModified = $true
}
if ($slotSettingsModified) {
  Set-AzWebAppSlotConfigName -ResourceGroupName $ResourceGroupName -Name $webSiteName -AppSettingNames $slotSettingsList
}

$slotSettingsList | Where-Object { $appSettingsHashTableStaging.ContainsKey($_) } | ForEach-Object { $appSettingsHashTable[$_] = $appSettingsHashTableStaging[$_] }

$slotSettingsList = $slotSettings.ConnectionStringNames
$connectionStringsHashTableStaging["MlxContainer"] = $connectionStringsHashTable["MlxContainer"]
$slotSettingsList | Where-Object { $connectionStringsHashTableStaging.ContainsKey($_) } | ForEach-Object { $connectionStringsHashTable[$_] = $connectionStringsHashTableStaging[$_] }

$appSettingsHashTable['AppVersion'] = $DeploymentDateTime
$PublisherAuthToken = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PublisherAuthorizationToken
$AssessmentsMigrationToken = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AssessmentsMigrationToken
$AssessmentsMigrationEncryptionKey = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AssessmentsMigrationEncryptionKey
If (!$PublisherAuthToken) {
  $newGuid = New-Guid
  Set-Secret -keyvaultName $keyvaultName -secretKey PublisherAuthorizationToken -secretValuePainText $newGuid
}
If (!$AssessmentsMigrationToken) {
  Set-Secret -keyvaultName $keyvaultName -secretKey AssessmentsMigrationToken -secretValuePainText "assmnt"
}
If (!$AssessmentsMigrationEncryptionKey) {
  Set-Secret -keyvaultName $keyvaultName -secretKey AssessmentsMigrationEncryptionKey -secretValuePainText "MCT-AsmtMig-2021"
}
$PublisherAuthToken = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PublisherAuthorizationToken
$AssessmentsMigrationToken = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AssessmentsMigrationToken
$AssessmentsMigrationEncryptionKey = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AssessmentsMigrationEncryptionKey
$appSettingsHashTable["PublisherAuthorizationToken"] = "@Microsoft.KeyVault(SecretUri=$($PublisherAuthToken.Id))"
$appSettingsHashTable["AssessmentsMigrationToken"] = $AssessmentsMigrationToken.Id
$appSettingsHashTable["AssessmentsMigrationEncryptionKey"] = $AssessmentsMigrationEncryptionKey.Id
$appSettingsHashTable["LiveDebugging"] = $trueText
$appSettingsHashTable["WEBJOB_STOPPED"] = "1"
# Removing old redundant and unused app settings
$appSettingsHashTable.Remove("ida:AuthTenant")
$appSettingsHashTable.Remove("ida:AuthSignInPolicyId")
$appSettingsHashTable.Remove("ida:AuthAadInstance")
$appSettingsHashTable.Remove("ida:AudienceUri")
$appSettingsHashTable.Remove("ida:AuthorizationUri")
$appSettingsHashTable.Remove("ida:Realm")
$appSettingsHashTable.Remove("ida:FederationMetadataLocation")
$appSettingsHashTable.Remove("ida:AadhaarLogoutEndpoint")
$appSettingsHashTable.Remove("FederationMetadataLocation")
$appSettingsHashTable.Remove("VideoUpdationAuthorizationToken")
$appSettingsHashTable.Remove("SearchServiceName")
$appSettingsHashTable.Remove("Audience")
$appSettingsHashTable.Remove("CertificateTemplate")
$appSettingsHashTable.Remove("mediaContentStore")
$appSettingsHashTable.Remove("contentSelection")
$appSettingsHashTable.Remove("TermsOfUseUrl")
$appSettingsHashTable.Remove("blobSubString")
$appSettingsHashTable.Remove("Issuer")
$appSettingsHashTable.Remove("Features:O365Dashboard")
$appSettingsHashTable.Remove("Features:GooglePlayIcon")
$appSettingsHashTable.Remove("Features:Non365Logins")
$appSettingsHashTable.Remove("Features:BaseCourseEnabled")
$appSettingsHashTable.Remove("Features:HideCourseInfoTab")
$appSettingsHashTable.Remove("Features:AnalyticsTrackingId")
$appSettingsHashTable.Remove("Features:EmailOnRegistration")
$appSettingsHashTable.Remove("Features:DisableAutoCertificateFeature")
$appSettingsHashTable.Remove("Features:ForceProfileOnSignIn")
$appSettingsHashTable.Remove("Features:ShowCookiesBanner")
$appSettingsHashTable.Remove("Features:CustomHomeTitle")
$appSettingsHashTable.Remove("MultiTenantEnabled")
$appSettingsHashTable.Remove("PrivacyStatementUrl")
$appSettingsHashTable.Remove("Features:PullAppInsightsData")
$appSettingsHashTable.Remove("Features:InstitutionTypeNames")
$appSettingsHashTable.Remove("Features:DeploymentName")
$appSettingsHashTable.Remove("AppTitle")
$appSettingsHashTable.Remove("BannerTitle")
$appSettingsHashTable.Remove("BannerBgImage")
$appSettingsHashTable.Remove("LanguagesSupported")
$appSettingsHashTable.Remove("MediaServicesRestEndpoint")
$appSettingsHashTable.Remove("siteRoot")
$appSettingsHashTable.Remove("LiveDebugging")
$appSettingsHashTable.Remove("AMSVideoAccessibleDays")

If ($appSettingsHashTable.ContainsKey("ida:PhoneLogoutEndpoint")) {
  # Filtering out zero rated deployments
  If (!($appSettingsHashTable.ContainsKey("ZeroRating"))) {
    $appSettingsHashTable.Remove("ida:PhoneLogoutEndpoint")
    $appSettingsHashTable.Remove("idp:PhoneTokenEndpoint")
    $appSettingsHashTable.Remove("idp:PhoneUserInfoEndpoint")
    $appSettingsHashTable.Remove("idp:PhoneAuthorizationEndpoint")
    $appSettingsHashTable.Remove("idp:PhoneBaseEndpoint")
  }
}
If (!$appSettingsHashTable.containsKey("AndroidDataScheme")) {
  $appSettingsHashTable["AndroidDataScheme"] = $webSiteName 
}

If (!$appSettingsHashTable.containsKey("MediaServicesAccountName")) {
  $appSettingsHashTable["MediaServicesAccountName"] = $mediaServiceAccountName
}

# Set app settings for TFA based on Webapp appsettings
Set-Message -Message 'Setting appsettings for TFA ...'
if ($TaskFunctionApp) {
	
  $appSettingsOfflineCloud = "NA"
  $appSettingsIOTHubConnectionString = "NA"
  if ($appSettingsHashTable.containsKey("OfflineCloud")) {
    $appSettingsOfflineCloud = $appSettingsHashTable["OfflineCloud"]
  }

  if ($appSettingsHashTable.containsKey("IOTHubConnectionString")) {
    $appSettingsIOTHubConnectionString = $appSettingsHashTable["IOTHubConnectionString"]
  }

  $TFAWebsiteRunFromPackageUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/TaskAutomationFunction.zip"
	
  Add-AppSettings-TFA -TaskFunctionAppName $TaskFunctionApp.Name -ResourceGroupName $ResourceGroupName -TaskFunctionAppSettingsHashTable $taskFunctionAppSettingsHashTable -OfflineCloud $appSettingsOfflineCloud -IotHubConnectionString $appSettingsIOTHubConnectionString -SubscriptionId $subscriptionId -MediaServicesAccountName $mediaServiceAccountName -MlxStorageConnectionString $appSettingsHashTable["MlxStorageConnectionString"] -TFAWebsiteRunFromPackageUrl $TFAWebsiteRunFromPackageUrl
}

# Configuring staging web app slot
Set-Message -Message 'Configuring staging web app slot ...'
New-AzResource -PropertyObject @{"CURRENT_STACK" = "dotnetcore" } -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/slots/config -ResourceName "$webSiteName/staging/metadata" -ApiVersion 2018-02-01 -Force
Set-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot "staging" -AppSettings $appSettingsHashTable -ConnectionStrings $connectionStringsHashTable -Use32BitWorkerProcess $false

#region Starting staging web app slot
Set-Message -Message 'Starting staging web app slot ...'
Start-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot 'staging'

$stagingHealthEndpoint = "https://$webSiteName-staging.azurewebsites.net/api/v1/health"
$stagingHealthResponse = Invoke-WebRequest -Uri $stagingHealthEndpoint -Method GET -SkipHttpErrorCheck
While ($stagingHealthResponse.StatusCode -ne 200) {
  Set-Message -Message "Staging web app slot is not up yet. Retrying in 5 seconds ..."
  Start-Sleep -Seconds 5
  $stagingHealthResponse = Invoke-WebRequest -Uri $stagingHealthEndpoint -Method GET -SkipHttpErrorCheck
}

Set-Message -Message 'Staging web app slot is up and healthy. Proceeding with database deployment ...'
Add-StorageQueueMessage -Status 'Success' -storageQueue $storageQueue -deploymentId $deploymentId -entity 'Website'
#endregion

Set-Message -Message 'Getting resources deployed through template ...'
# $PublicIPs here is the comma-separated list of possible IP addresses for the Azure Function
$PublicIPs = $function.Properties.possibleOutboundIpAddresses
$prodDatabaseEntity = 'ProductionDatabase'

#region Setup database deployments
$DacpacFilePath = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/MlxDatabase.dacpac"
$DownloadSQLPackageUrl = $env:sqlPackageUrl
$dacpacPackagePath = "$env:TEMP\MlxDatabase.dacpac"
$sqlPackageZipPath = "$env:TEMP\DatabaseDeployment.zip"
$sqlPackageFolder = "$env:TEMP\SQLPackage"
$SQLPackagePath = "$env:TEMP\SQLPackage\sqlpackage.exe"
# Download SQL package file
Set-Message -Message 'Downloading SQLPackage ...'
Invoke-WebRequest -Uri $DownloadSQLPackageUrl -OutFile $sqlPackageZipPath -Verbose
Expand-Archive -Path $sqlPackageZipPath -DestinationPath $sqlPackageFolder -Force
# Downloading database DACPAC file
Set-Message -Message 'Downloading DacpacFile ...'
Invoke-WebRequest -Uri $DacpacFilePath -OutFile $dacpacPackagePath -Verbose
Set-Message -Message 'Initiating database deployments ...'
$sql = Get-AzSqlServer -ResourceGroupName $ResourceGroupName -ServerName $sqlserverName
$sqlServerExpandedName = $sql.FullyQualifiedDomainName
$TargetUser = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name administratorLogin -AsPlainText
$TargetPassword = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name administratorLoginPassword -AsPlainText
$MlxSqlServicePassword = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name databasePassword -AsPlainText
# Filtering out ip addresses that are not already added
$existingFirewallRules = (Get-AzSqlServerFirewallRule -ResourceGroupName $ResourceGroupName -ServerName $sqlserverName) | ForEach-Object { $_.StartIpAddress }
$whitelistIPs = $publicIPs.Split(',') | Where-Object { $existingFirewallRules -notcontains $_ }

foreach ($ipAddress in $whitelistIPs) {
  $rule_name = 'AFA_' + $ipAddress
  Set-Message -Message 'Adding SQL Server Firewall exception for Client IP: $ipAddress ...'
  New-AzSqlServerFirewallRule -Server $sqlserverName -resourcegroup $ResourceGroupName -FirewallRuleName $rule_name -StartIpAddress $ipAddress -EndIpAddress $ipAddress        
}
Set-Message -Message 'SQL Server Firewall rules added successfully!'

$AddStorageQueueMessageDef = "Function Add-StorageQueueMessage { ${Function:Add-StorageQueueMessage} }"
$SetmessageDef = "Function Set-Message { ${Function:Set-Message} }"

# Publishing prod database
Publish-Database -databaseName $databaseName -sqlServerExpandedName $sqlServerExpandedName -webSiteAdmin $webSiteAdmin -storageQueue $storageQueue -deploymentId $deploymentId -entity $prodDatabaseEntity
Set-Message -Message 'Waiting for the background database deployment job to finish ...'
$databaseJob = Get-Job -Name $databaseName
While ($databaseJob.State -eq 'NotStarted') {
  Set-Message -Message "Production database job has not started yet. Waiting to retrieve status ..."
  Start-Sleep 5
}

Set-Message -Message "Production database job has now started ..."

$databaseJobFileName = "$databaseName.log"
$databaseJobLogsPath = "$env:HOME\UpdateDeployment\$databaseJobFileName"
$databaseJob | Receive-Job -Keep -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $databaseJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $databaseJobLogsPath -Blob $databaseJobFileName -Context $storageAccountContext -Force
$databaseJob | Wait-Job | Receive-Job -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $databaseJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $databaseJobLogsPath -Blob $databaseJobFileName -Context $storageAccountContext -Force

While ($databaseJob.State -ne 'Completed' ) {
  Set-Message -Message "Production database job did not finish successfully. Retrying ..."
  Start-Sleep 30
}
#endregion

# Triggering startup operations as soon as databases get deployed
if ($TaskFunctionApp) {
  Set-Message -Message 'Triggering MCT Startup function ...'
  TriggerMCTStartupFunction -TaskFunctionAppName $TaskFunctionApp.Name -ResourceGroupName $ResourceGroupName -SubscriptionId $subscriptionId
}

#region Swapping staging and production app services.
Set-Message -Message 'Swapping the deployment slots from staging to production to complete the deployment ...'
# Swapping the staging slot app settings to Production app settings
Switch-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -SourceSlotName "Staging" -DestinationSlotName "Production" -Verbose
Set-Message -Message 'Swapping operation completed successfully !!!'

# Stopping staging web app slot
Set-Message -Message 'Stopping staging web app slot ...'
Stop-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot 'staging'

# Purge CDN cache for all existing content files
If ($appSettingsHashTable.ContainsKey("ContentEndpoint")) {
  # Ensure AFD is deployed for this instance
  Remove-AzFrontDoorContent -ResourceGroupName $ResourceGroupName -Name $webSiteName -ContentPath "/*"
}
#endregion

#region Executing ARM template to add alert rules
# Alert main ARM  template uri
$alertsMainTemplateUri = "https://sangamapps2.blob.core.windows.net/templates/alertsMainTemplate.json"

# Fetching app service plan name from app service plan id
$hostingPlanName = $ProductionApp.ServerFarmId.Split("/")[8]

$parameters = @"
{
	"`$schema`": "https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#",
	"contentVersion": "1.0.0.0",
	"parameters": {
		"location": {
			"value": "global"
		},
		"sqlServerName": {
			"value": "$sqlserverName"
		},
		"databaseName": {
			"value": "$databaseName"
		},
		"hostingPlanName": {
			"value": "$hostingPlanName"
		},
		"webSiteName": {
			"value": "$webSiteName"
		},
        "contactEmailAddresses": {
          "value": "$contactEmailAddresses"
        },
        "threshold" {
          "value": 80
        },
		"_artifactsLocation": {
			"value": "https://sangamapps2.blob.core.windows.net"
		}
	}
}
"@

$parameterFile = "$env:TEMP\alertsMainTemplate.parameters.json"
$parameters | Out-File $parameterFile

try {
  $armTemplateDeployment = New-AzResourceGroupDeployment -Name $deploymentId -ResourceGroupName $ResourceGroupName -TemplateUri $alertsMainTemplateUri -TemplateParameterFile $parameterFile
  $message = "Alert ARM template deployed. ProvisioningState: " + $armTemplateDeployment.ProvisioningState
  Set-Message -Message $message
}
catch {
  Write-Error -Message $_.Exception.Message -Exception $_.Exception
}
#endregion

Set-Message -Message 'Script execution completed successfully!!!'
$EndTime = Get-Date
$TimeSpan = New-TimeSpan -End $EndTime -Start $StartTime
Set-Message -Message "Time Taken for script execution : $TimeSpan"
Set-Message -Message 'Disabling UpdateDeployment function ...'

Disable-UpdateDeployment -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -status ([Status]::Success).ToString() -storageQueue $storageQueue -deploymentId $deploymentId
