param resourceNamePrefix string
param location string
param managedIdentityPrincipalId string
param sbMessagesTTLHours string
param workspaceId string

var isoServicebusMessagesTTL = 'PT${sbMessagesTTLHours}H'

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2022-10-01-preview' = {
  name: '${resourceNamePrefix}-sbns'
  location: location
  properties: {
    disableLocalAuth: true
  }
}

resource serviceBusQueueBatches 'Microsoft.ServiceBus/namespaces/queues@2022-10-01-preview' = {
  name: '${resourceNamePrefix}-batches-sbq'
  parent: serviceBusNamespace
  properties: {
    lockDuration: 'PT5M'
    defaultMessageTimeToLive: isoServicebusMessagesTTL
    maxDeliveryCount: 1
  }
}

resource diagnosticSettings 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: '${resourceNamePrefix}-sbn-diag'
  scope: serviceBusNamespace
  properties: {
    logAnalyticsDestinationType: 'AzureDiagnostics'
    logs: [
      {
        category: 'VNetAndIPFilteringLogs'
        enabled: true
        retentionPolicy: {
          days: 0
          enabled: false
        }
      }
      {
        category: 'OperationalLogs'
        enabled: true
        retentionPolicy: {
          days: 0
          enabled: false
        }
      }
      {
        category: 'RuntimeAuditLogs'
        enabled: true
        retentionPolicy: {
          days: 0
          enabled: false
        }
      }
      {
        category: 'DiagnosticErrorLogs'
        enabled: true
        retentionPolicy: {
          days: 0
          enabled: false
        }
      }
    ]
    metrics: [
      {
        category: 'AllMetrics'
        enabled: true
        retentionPolicy: {
          days: 0
          enabled: false
        }
      }
    ]
    workspaceId: workspaceId
  }
}

resource roleDefinition_AzureServiceBusDataSender 'Microsoft.Authorization/roleDefinitions@2022-05-01-preview' existing = {
  name: '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39'
}

resource roleAssignmentServicebusQueueBatchesRead 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(managedIdentityPrincipalId, serviceBusQueueBatches.id, roleDefinition_AzureServiceBusDataSender.id)
  scope: serviceBusQueueBatches
  properties: {
    principalId: managedIdentityPrincipalId
    roleDefinitionId: roleDefinition_AzureServiceBusDataSender.id
    principalType: 'ServicePrincipal'
  }
}

resource roleDefinition_AzureServiceBusDataReceiver 'Microsoft.Authorization/roleDefinitions@2022-05-01-preview' existing = {
  name: '4f6d3b9b-027b-4f4c-9142-0e5a2a2247e0'
}

resource roleAssignmentServicebusQueueBatchesSend 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(managedIdentityPrincipalId, serviceBusQueueBatches.id, roleDefinition_AzureServiceBusDataReceiver.id)
  scope: serviceBusQueueBatches
  properties: {
    principalId: managedIdentityPrincipalId
    roleDefinitionId: roleDefinition_AzureServiceBusDataReceiver.id
    principalType: 'ServicePrincipal'
  }
}

output namespaceName string = serviceBusNamespace.name
output queueBatchesName string = serviceBusQueueBatches.name
