param location string = resourceGroup().location
param storageAccountName string
param storageAccountType string
param fileShareName string

resource storageAccount 'Microsoft.Storage/storageAccounts@2022-09-01' = {
  name: storageAccountName
  location: location
  sku: {
    name: storageAccountType
  }
  kind: 'StorageV2'
  properties: {
    allowBlobPublicAccess: false
    supportsHttpsTrafficOnly: true
    allowSharedKeyAccess: true
    minimumTlsVersion: 'TLS1_2'
    encryption: {
      services: {
        blob: {
          enabled: true
        }
      }
      keySource: 'Microsoft.Storage'
    }
    keyPolicy: {
      keyExpirationPeriodInDays: 90
    }
  }
  tags: {
   'skip-CloudGov-StoragAcc-SS': 'true'
  }
}

resource storageAccountFileService 'Microsoft.Storage/storageAccounts/fileServices@2021-04-01' = {
  parent: storageAccount
  name: 'default'
}

resource storageAccountFileShare 'Microsoft.Storage/storageAccounts/fileServices/shares@2023-05-01' = {
  parent: storageAccountFileService
  name: fileShareName
  properties: {
    shareQuota: 1024
  }
}

output storageAccountProperties object = {
  id: storageAccount.id
  name: storageAccount.name
  blobEndpointName: storageAccount.properties.primaryEndpoints.blob
  fileShareName: storageAccountFileShare.name
}
