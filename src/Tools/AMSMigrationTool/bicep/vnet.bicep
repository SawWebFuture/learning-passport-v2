param location string = resourceGroup().location
param resourceNamePrefix string

var containerAppEnvironmentSubnet = 'cae-subnet'

resource securityGroup 'Microsoft.Network/networkSecurityGroups@2023-04-01' = {
  name: '${resourceNamePrefix}-nsg'
  location: location
}

resource virtualNetwork 'Microsoft.Network/virtualNetworks@2023-04-01' = {
  name: '${resourceNamePrefix}-vnet'
  location: location
  properties: {
    addressSpace: {
      addressPrefixes: [
        '10.0.0.0/16'
      ]
    }
    subnets: [
      {
        name: containerAppEnvironmentSubnet
        properties: {
          addressPrefix: '10.0.16.0/24'
          serviceEndpoints: [
            {
              service: 'Microsoft.AzureCosmosDB'
              locations: [
                location
              ]
            }
          ]
          networkSecurityGroup: {
            id: securityGroup.id
            location: location
          }
          delegations: [
            {
              name: 'Microsoft.App.environments'
              properties:{
                serviceName: 'Microsoft.App/environments'
              }
            } 
          ]
        }
      }
    ]
  }
}

output vnetProperties object = {
  virtualNetworkId: virtualNetwork.id
  containerAppEnvironmentSubnetId: virtualNetwork.properties.subnets[0].id
  securityGroupId: securityGroup.id
}
