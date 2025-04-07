param location string = resourceGroup().location
param zipDeployPackageUrl string
param functionAppPackageUrl string
param dacpacUrl string
param sqlPackageUrl string
param portalName string
param portalAdminEmailAddress string

// get all resource names
module resourceNames 'variables.bicep' = {
  name: 'AzVariables'
  params: {
    portalName: portalName
  }
}

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: resourceNames.outputs.keyVaultName
}

resource vnet 'Microsoft.Network/virtualNetworks@2023-05-01' existing = {
  name: resourceNames.outputs.vnetName

  resource containerInstanceSubnet 'subnets' existing = {
    name: 'ContainerInstanceSubnet'
  }
}

module dacpacPublish 'modules/publishsqlscript.bicep' = {
  name: 'AzUpdateDacpacScript'
  params: {
    location: location
    dacpacUrl: dacpacUrl
    deploymentScriptIdentityName: resourceNames.outputs.userAssignedIdentityName
    portalAdminEmailAddress: portalAdminEmailAddress
    sqlDatabaseName: resourceNames.outputs.sqlDbName
    sqlDatabasePassword: keyVault.getSecret('sqlAdministratorLoginPassword')
    sqlAdministratorLogin: keyVault.getSecret('sqlAdministratorLogin')
    sqlPackageUrl: sqlPackageUrl
    sqlServerName: resourceNames.outputs.sqlServerName
    storageAccountName: resourceNames.outputs.storageAccountName
    subnetId: vnet::containerInstanceSubnet.id
  }
}

module stagingSlotZipDeploy 'modules/zipdeploy.bicep' = {
  name: 'AzStagingSlotZipDeploy'
  params: {
    packageUrl: zipDeployPackageUrl
    siteName: portalName
    stagingSlotDeployment: true
  }
  dependsOn: [
    dacpacPublish
  ]
}

module functionAppZipDeploy 'modules/zipdeploy.bicep' = {
  name: 'AzFunctionAppZipDeploy'
  params: {
    packageUrl: functionAppPackageUrl
    siteName: resourceNames.outputs.taskFunctionAppName
    stagingSlotDeployment: false
  }
  dependsOn: [
    dacpacPublish
  ]
}
