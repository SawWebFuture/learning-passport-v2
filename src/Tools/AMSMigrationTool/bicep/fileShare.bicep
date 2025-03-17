
param resourceNamePrefix string
param location string

var storageSku = 'Premium_LRS'

var storageAccountName = take('${take(replace(resourceNamePrefix, '-', ''), 10)}${uniqueString(resourceNamePrefix)}', 24)
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: storageAccountName
  location: location
  sku: {
    name: storageSku
  }
  kind: 'FileStorage'
}

resource fileServices 'Microsoft.Storage/storageAccounts/fileServices@2021-08-01' = {
  parent: storageAccount
  name: 'default'
}

resource fileShare 'Microsoft.Storage/storageAccounts/fileServices/shares@2021-08-01' = {
  parent: fileServices
  name: 'volume-share'
  properties: {
    shareQuota: 1024
    enabledProtocols: 'SMB'
  }
}

output storageAccountName string = storageAccount.name
output fileShareName string = fileShare.name
