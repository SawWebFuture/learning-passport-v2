param location string = resourceGroup().location
param keyVaultName string
param appServiceObjectId string
param appServiceTenantId string
param appServiceStagingSlotObjectId string
param appServiceStagingSlotTenantId string
param taskFunctionAppObjectId string
param taskFunctionAppTenantId string
param appServiceSubnetId string
param containerInstanceSubnetId string
param containerAppEnvSubnetId string
param umiTenantId string 
param umiObjectId string 

resource keyVault 'Microsoft.KeyVault/vaults@2023-02-01' = {
  name: keyVaultName
  location: location
  properties: {
    createMode: 'default'
    enabledForDeployment: true
    enabledForTemplateDeployment: true
    enableSoftDelete: true
    enablePurgeProtection: true
    sku: {
      family: 'A'
      name: 'premium'
    }
    tenantId: subscription().tenantId
    networkAcls: {
      bypass: 'AzureServices'
      defaultAction: 'Deny'
      virtualNetworkRules: [
        {
          id: appServiceSubnetId
        }
        {
          id: containerInstanceSubnetId
        }
        {
          id: containerAppEnvSubnetId
        }
      ]
    }
    accessPolicies: [
      {
        tenantId: appServiceTenantId
        objectId: appServiceObjectId
        permissions: {
          keys: [
            'get'
            'sign'
          ]
          secrets: [
            'get'
            'list'
          ]
          certificates: [
            'get'
            'list'
          ]
        }
      }
      {
        tenantId: appServiceStagingSlotTenantId
        objectId: appServiceStagingSlotObjectId
        permissions: {
          keys: [
            'get'
            'sign'
          ]
          secrets: [
            'get'
          ]
          certificates: [
            'get'
            'list'
          ]
        }
      }
      {
        tenantId: taskFunctionAppTenantId
        objectId: taskFunctionAppObjectId
        permissions: {
          secrets: [
            'get'
            'list'
          ]
          certificates: [
            'get'
            'list'
          ]
        }
      }
      {
        tenantId: umiTenantId
        objectId: umiObjectId
        permissions: {
          secrets: [
            'get'
            'list'
          ]
        }
      }
    ]
  }
}

output keyVaultBaseUrl string = keyVault.properties.vaultUri
output keyVaultId string = keyVault.id
output keyVaultName string = keyVault.name
