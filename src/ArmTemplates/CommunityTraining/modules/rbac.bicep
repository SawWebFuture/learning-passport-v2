param appServicePrincipalId string
param appServiceStagingPrincipalId string
param taskFunctionAppPrincipalId string

var appServiceProdContributorAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-hosted')
var appServiceStagingContributorAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-hosted')
var taskFunctionAppContributorAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-hosted')

var appServiceProdBlobContributorAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-blob-hosted')
var appServiceStagingBlobContributorAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-blob-hosted')
var functionAppBlobContributorAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-blob-hosted')

var appServiceProdQueueContributorAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-queue-hosted')
var appServiceStagingQueueContributorAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-queue-hosted')
var functionAppQueueContributorAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-queue-hosted')

var appServiceProdTableContributorAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-table-hosted')
var appServiceStagingTableContributorAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-table-hosted')
var functionAppTableContributorAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-table-hosted')

// Roles required for MSIs to access storage accounts
var appServiceStorageBlobDataReaderAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-blob-reader-hosted')
var appServiceStagingStorageBlobDataReaderAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-blob-reader-hosted')
var functionAppStorageBlobDataReaderAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-blob-reader-hosted')

var appServiceStorageQueueDataMessageProcessorAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-storage-queue-data-message-processor-hosted')
var appServiceStagingStorageQueueDataMessageProcessorAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-storage-queue-data-message-processor-hosted')
var functionAppStorageQueueDataMessageProcessorAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-storage-queue-data-message-processor-hosted')

var appServiceStorageQueueDataReaderAssignmentName = guid('${resourceGroup().id}${appServicePrincipalId}-storage-queue-data-reader-hosted')
var appServiceStagingStorageQueueDataReaderAssignmentName = guid('${resourceGroup().id}${appServiceStagingPrincipalId}-storage-queue-data-reader-hosted')
var functionAppStorageQueueDataReaderAssignmentName = guid('${resourceGroup().id}${taskFunctionAppPrincipalId}-storage-queue-data-reader-hosted')

// Az RBAC resource group contributor role definition
var rgContributorRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'b24988ac-6180-42a0-ab88-20f7382dd24c')

// Az RBAC storage blob data contributor
var blobContributorRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'ba92f5b4-2d11-453d-a403-e96b0029c9fe')

// Az RBAC storage blob data reader role definition
var storageBlobDataReaderRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '17d1049b-9a84-46fb-8f53-869881c3d3ab')

// Az RBAC storage queue data contributor
var queueContributorRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '974c5e8b-45b9-4653-ba55-5f855dd0fb88')

// Az RBAC Storage Queue Data Message Processor
var storageQueueDataMessageProcessorRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '8a0f0c08-91a1-4084-bc3d-661d67233fed')

// Az RBAC Storage Queue Data Reader
var storageQueueDataReaderRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '19e7f393-937e-4f77-808e-94535e297925')

// Az RBAC storage table data contributor
var tableContributorRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3')

// Az RBAC service bus data sender
var serviceBusDataSenderRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39')

// region resource group contributor role
resource appServiceProdContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceProdContributorAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: rgContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingContributorAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: rgContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource taskFunctionAppContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: taskFunctionAppContributorAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: rgContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

// endregion resource group contributor role

// region blob contributor role
resource appServiceProdBlobContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceProdBlobContributorAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: blobContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingBlobContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingBlobContributorAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: blobContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppBlobContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppBlobContributorAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: blobContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

// endregion blob contributor role

// region queue contributor role
resource appServiceProdQueueContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceProdQueueContributorAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: queueContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingQueueContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingQueueContributorAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: queueContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppQueueContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppQueueContributorAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: queueContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion queue contributor role

// region table contributor role
resource appServiceProdTableContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceProdTableContributorAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: tableContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingTableContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingTableContributorAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: tableContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppTableContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppTableContributorAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: tableContributorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion table contributor role

// region storage account blob reader role
resource appServiceStorageBlobDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStorageBlobDataReaderAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: storageBlobDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingStorageBlobDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingStorageBlobDataReaderAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: storageBlobDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppStorageBlobDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppStorageBlobDataReaderAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: storageBlobDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion storage blob reader role

// region storage queue data message processor role
resource appServiceStorageQueueDataMessageProcessor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStorageQueueDataMessageProcessorAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: storageQueueDataMessageProcessorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingStorageQueueDataMessageProcessor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingStorageQueueDataMessageProcessorAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: storageQueueDataMessageProcessorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppStorageQueueDataMessageProcessor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppStorageQueueDataMessageProcessorAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: storageQueueDataMessageProcessorRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion storage queue data message processor role

// region storage queue data reader role
resource appServiceStorageQueueDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStorageQueueDataReaderAssignmentName
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: storageQueueDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingStorageQueueDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: appServiceStagingStorageQueueDataReaderAssignmentName
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: storageQueueDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource functionAppStorageQueueDataReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: functionAppStorageQueueDataReaderAssignmentName
  properties: {
    principalId: taskFunctionAppPrincipalId
    roleDefinitionId: storageQueueDataReaderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion storage queue data reader role

// region service bus data sender role
resource appServiceProdServiceBusDataSender 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(appServiceProdContributorRole.id, serviceBusDataSenderRoleDefinitionId)
  properties: {
    principalId: appServicePrincipalId
    roleDefinitionId: serviceBusDataSenderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceStagingServiceBusDataSender 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(appServiceStagingContributorRole.id, serviceBusDataSenderRoleDefinitionId)
  properties: {
    principalId: appServiceStagingPrincipalId
    roleDefinitionId: serviceBusDataSenderRoleDefinitionId
    principalType: 'ServicePrincipal'
  }
}
// endregion service bus data sender role
