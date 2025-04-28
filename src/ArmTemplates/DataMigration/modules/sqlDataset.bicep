param dataFactoryName string
param linkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource binaryDataset 'Microsoft.DataFactory/factories/datasets@2018-06-01' = {
  parent: dataFactory
  name: 'SqlDataset'
  properties: {
    linkedServiceName: {
      referenceName: linkedServiceName
      type: 'LinkedServiceReference'
      parameters: {
        serverFQDN: {
          value: '@dataset().serverFQDN'
          type: 'Expression'
        }
        databaseName: {
          value: '@dataset().databaseName'
          type: 'Expression'
        }
        username: {
          value: '@dataset().username'
          type: 'Expression'
        }
        passwordSecretName: {
          value: '@dataset().passwordSecretName'
          type: 'Expression'
        }
        vaultBaseUrl: {
          value: '@dataset().vaultBaseUrl'
          type: 'Expression'
        }
      }
    }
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
      tableName: {
        type: 'string'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
    type: 'AzureSqlTable'
    schema: []
    typeProperties: {
      schema: 'MSLCatalog'
      table: {
        value: '@dataset().tableName'
        type: 'Expression'
      }
    }
  }
}

output datasetName string = binaryDataset.name
