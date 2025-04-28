param dataFactoryName string
param linkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource binaryDataset 'Microsoft.DataFactory/factories/datasets@2018-06-01' = {
  parent: dataFactory
  name: 'BinaryDataset'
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
      container: {
        type: 'string'
      }
      directory: {
        type: 'string'
      }
    }
    type: 'Binary'
    typeProperties: {
      location: {
        type: 'AzureBlobStorageLocation'
        folderPath: {
          value: '@dataset().directory'
          type: 'Expression'
        }
        container: {
          value: '@dataset().container'
          type: 'Expression'
        }
      }
    }
  }
}

output datasetName string = binaryDataset.name
