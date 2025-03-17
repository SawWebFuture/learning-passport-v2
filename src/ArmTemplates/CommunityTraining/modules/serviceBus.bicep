param serviceBusName string
param queueName string

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2024-01-01' = {
  name: serviceBusName
  location: resourceGroup().location
  properties: {
    disableLocalAuth: true
  }

  resource serviceBusQueue 'queues' = {
    name: queueName
    properties: {
      lockDuration: 'PT5M'
      maxDeliveryCount: 1
    }
  }
}

output namespace string = serviceBusNamespace.name

