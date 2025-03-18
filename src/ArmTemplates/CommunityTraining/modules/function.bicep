param location string = resourceGroup().location
param taskFunctionAppName string
param appServicePlanId string
param appServiceSubnetId string

resource taskFunctionApp 'Microsoft.Web/sites@2022-09-01' = {
  name: taskFunctionAppName
  kind: 'functionapp'
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlanId
    httpsOnly: true
    siteConfig: {
      alwaysOn: true
      http20Enabled: true
      use32BitWorkerProcess: false
      netFrameworkVersion: 'v8.0'
    }
    vnetRouteAllEnabled: true
    virtualNetworkSubnetId: appServiceSubnetId
  }
}

output taskFunctionAppProperties object = {
  name: taskFunctionApp.name
  domainName: taskFunctionApp.properties.defaultHostName
  principalId: taskFunctionApp.identity.principalId
  tenantId: taskFunctionApp.identity.tenantId
}
