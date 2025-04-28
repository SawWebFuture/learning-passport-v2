param location string = resourceGroup().location
param keyVaultName string
param dataFactoryIdentityObjectId string
param dataFactoryIdentityTenantId string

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
    }
    accessPolicies: [
      {
        tenantId: dataFactoryIdentityTenantId
        objectId: dataFactoryIdentityObjectId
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
