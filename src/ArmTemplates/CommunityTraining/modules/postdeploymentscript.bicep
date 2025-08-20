param location string = resourceGroup().location
param utcValue string = utcNow()
param deploymentScriptIdentityName string
param trainingPortalName string
param storageAccountName string
param subnetId string
param functionAppName string

@secure()
param functionAppPackageUrl string

resource dsUserAssignedIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' existing = {
  name: deploymentScriptIdentityName
}

resource postDeploymentScript 'Microsoft.Resources/deploymentScripts@2023-08-01' = {
  name: 'post-provisioning-script'
  location: location
  kind: 'AzurePowerShell'
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${dsUserAssignedIdentity.id}': {}
    }
  }  
  properties: {
    forceUpdateTag: utcValue
    storageAccountSettings: {
      storageAccountName: storageAccountName
    }
    containerSettings: {
      subnetIds: [
        {
          id: subnetId
        }
      ]
    }
    azPowerShellVersion: '10.3.0'
    timeout: 'PT1H'
    retentionInterval: 'P1D'
    scriptContent: loadTextContent('postdeploymentscript.ps1') // [WARNING]: loadTextContent() has maximum character limit of 131072
    arguments: '-trainingPortalName ${trainingPortalName} -resourceGroupName ${resourceGroup().name} -functionAppName ${functionAppName} -subscriptionId ${subscription().subscriptionId}'
    environmentVariables: [
      {
        name: 'functionAppPackageUrl'
        value: functionAppPackageUrl
      }
    ]
  }
}
