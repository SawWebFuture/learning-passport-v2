param dataFactoryName string
param keyVaultLinkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource sqlLinkedService 'Microsoft.DataFactory/factories/linkedservices@2018-06-01' = {
  parent: dataFactory
  name: 'SqlService'
  properties: {
    type: 'AzureSqlDatabase'
    parameters: {
      serverFQDN: {
        type: 'string'
      }
      databaseName: {
        type: 'string'
      }
      username: {
        type: 'string'
      }
      passwordSecretName: {
        type: 'string'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
    typeProperties: {
      server: '@{linkedService().serverFQDN}'
      database: '@{linkedService().databaseName}'
      encrypt: 'mandatory'
      trustServerCertificate: false
      authenticationType: 'SQL'
      userName: '@{linkedService().username}'
      password: {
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
          value: '@linkedService().passwordSecretName'
          type: 'Expression'
        }
      }
    }
  }
}

output linkedServiceName string = sqlLinkedService.name
