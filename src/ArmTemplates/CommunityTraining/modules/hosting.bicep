param location string = resourceGroup().location
param appServicePlanId string
param appServiceName string
param appServiceSubnetId string = ''

resource appServiceProd 'Microsoft.Web/sites@2022-09-01' = {
  name: appServiceName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    enabled: true
    clientAffinityEnabled: false
    httpsOnly: true
    serverFarmId: appServicePlanId
    siteConfig: {
      alwaysOn: true
      http20Enabled: true
      minTlsVersion: '1.3'
      use32BitWorkerProcess: false
      metadata: [
        {
          name: 'CURRENT_STACK'
          value: 'dotnet'
        }
      ]
      netFrameworkVersion: 'v6.0'
      vnetRouteAllEnabled: true
    }
    virtualNetworkSubnetId: appServiceSubnetId
  }
}

resource appServiceStagingSlot 'Microsoft.Web/sites/slots@2022-09-01' = {
  parent: appServiceProd
  name: 'staging'
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    vnetRouteAllEnabled: true
    clientAffinityEnabled: false
    httpsOnly: true
    serverFarmId: appServicePlanId
    siteConfig: {
      use32BitWorkerProcess: false
      http20Enabled: true
      minTlsVersion: '1.3'
      metadata: [
        {
          name: 'CURRENT_STACK'
          value: 'dotnet'
        }
      ]
      netFrameworkVersion: 'v6.0'
      remoteDebuggingEnabled: false
    }
    virtualNetworkSubnetId: appServiceSubnetId
  }
}

output appServiceSites array = [
  {
    domainName: appServiceProd.properties.defaultHostName
    principalId: appServiceProd.identity.principalId
    tenantId: appServiceProd.identity.tenantId
  }
  {
    domainName: appServiceStagingSlot.properties.defaultHostName
    principalId: appServiceStagingSlot.identity.principalId
    tenantId: appServiceStagingSlot.identity.tenantId
  }
]
output appServiceName string = appServiceProd.name
