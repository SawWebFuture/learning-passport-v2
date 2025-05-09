param dataFactoryName string
param linkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource tableDataset 'Microsoft.DataFactory/factories/datasets@2018-06-01' = {
  parent: dataFactory
  name: 'TableDataset'
  properties: {
    linkedServiceName: {
      referenceName: linkedServiceName
      type: 'LinkedServiceReference'
      parameters: {
        vaultBaseUrl: {
          value: '@dataset().vaultBaseUrl'
          type: 'Expression'
        }
        accountKeySecretName: {
          value: '@dataset().accountKeySecretName'
          type: 'Expression'
        }
      }
    }
    parameters: {
      vaultBaseUrl: {
        type: 'string'
      }
      accountKeySecretName: {
        type: 'string'
      }
      tableName: {
        type: 'string'
      }
    }
    type: 'AzureTable'
    schema: []
    typeProperties: {
      tableName: {
        value: '@dataset().tableName'
        type: 'Expression'
      }
    }
  }
}

output datasetName string = tableDataset.name
