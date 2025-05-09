param dataFactoryName string
param keyVaultLinkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource tableLinkedService 'Microsoft.DataFactory/factories/linkedservices@2018-06-01' = {
  parent: dataFactory
  name: 'TableService'
  properties: {
    parameters: {
      vaultBaseUrl: {
        type: 'string'
      }
      accountKeySecretName: {
        type: 'string'
      }
    }
    type: 'AzureTableStorage'
    typeProperties: {
      connectionString: {
        type: 'AzureKeyVaultSecret'
        store: {
          referenceName: keyVaultLinkedServiceName
          type: 'LinkedServiceReference'
          parameters: {
            vaultBaseUrl: {
              value: '@linkedService().vaultBaseUrl'
              type: 'Expression'
            }
          }
        }
        secretName: {
          value: '@linkedService().accountKeySecretName'
          type: 'Expression'
        }
      }
    }
  }
}

output linkedServiceName string = tableLinkedService.name
