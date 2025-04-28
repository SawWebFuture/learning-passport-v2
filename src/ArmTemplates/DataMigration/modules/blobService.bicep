param dataFactoryName string
param keyVaultLinkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource blobLinkedService 'Microsoft.DataFactory/factories/linkedservices@2018-06-01' = {
  parent: dataFactory
  name: 'BlobService'
  properties: {
    parameters: {
      accountKeySecretName: {
        type: 'string'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
    type: 'AzureBlobStorage'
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

output linkedServiceName string = blobLinkedService.name
