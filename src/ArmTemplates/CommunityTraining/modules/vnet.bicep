param location string = resourceGroup().location
param virtualNetworkName string
param networkSecurityGroupName string

var default = 'default'
var appServiceSubnetName = 'AppServiceSubnet'
var containerInstanceSubnetName = 'ContainerInstanceSubnet'
var containerAppEnvSubnetName = 'ContainerAppEnvSubnet'

resource securityGroup 'Microsoft.Network/networkSecurityGroups@2024-05-01' = {
  name: networkSecurityGroupName
  location: location
}

resource virtualNetwork 'Microsoft.Network/virtualNetworks@2024-05-01' = {
  name: virtualNetworkName
  location: location
  properties: {
    addressSpace: {
      addressPrefixes: [
        '10.0.0.0/16'
      ]
    }
    subnets: [
      {
        name: default
        properties: {
          addressPrefix: '10.0.0.0/20'
          privateEndpointNetworkPolicies: 'Disabled'
          privateLinkServiceNetworkPolicies: 'Enabled'
          defaultOutboundAccess: false
          networkSecurityGroup: {
            id: securityGroup.id
            location: location
          }
          serviceEndpoints: [
            {
              service: 'Microsoft.Web'
              locations: [
                location
              ]
            }
          ]
        }
      }
      {
        name: appServiceSubnetName
        properties: {
          addressPrefix: '10.0.16.0/24'
          privateEndpointNetworkPolicies: 'Disabled'
          privateLinkServiceNetworkPolicies: 'Enabled'
          defaultOutboundAccess: false
          serviceEndpoints: [
            {
              service: 'Microsoft.Sql'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.KeyVault'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.Storage'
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
              name: 'serverFarmDelegation'
              properties: {
                serviceName: 'Microsoft.Web/serverFarms'
              }
            }
          ]
        }
      }
      {
        name: containerInstanceSubnetName
        properties: {
          addressPrefix: '10.0.17.0/28'
          privateEndpointNetworkPolicies: 'Disabled'
          privateLinkServiceNetworkPolicies: 'Enabled'
          defaultOutboundAccess: false
          networkSecurityGroup: {
            id: securityGroup.id
            location: location
          }
          serviceEndpoints: [
            {
              service: 'Microsoft.Sql'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.KeyVault'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.Storage'
              locations: [
                location
              ]
            }
          ]
          delegations: [
            {
              name: 'Microsoft.ContainerInstance.containerGroups'
              properties: {
                serviceName: 'Microsoft.ContainerInstance/containerGroups'
              }
            }
          ]
        }
      }
      {
        name: containerAppEnvSubnetName
        properties: {
          addressPrefix: '10.0.18.0/23'
          privateEndpointNetworkPolicies: 'Disabled'
          privateLinkServiceNetworkPolicies: 'Enabled'
          defaultOutboundAccess: false
          networkSecurityGroup: {
            id: securityGroup.id
            location: location
          }
          serviceEndpoints: [
            {
              service: 'Microsoft.Sql'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.KeyVault'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.Storage'
              locations: [
                location
              ]
            }
            {
              service: 'Microsoft.ServiceBus'
              locations: [
                location
              ]
            }
          ]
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
  defaultSubnetId: virtualNetwork.properties.subnets[0].id
  appServiceSubnetId: virtualNetwork.properties.subnets[1].id
  containerInstanceSubnetId: virtualNetwork.properties.subnets[2].id
  containerAppEnvSubnetId: virtualNetwork.properties.subnets[3].id
  securityGroupId: securityGroup.id
}
