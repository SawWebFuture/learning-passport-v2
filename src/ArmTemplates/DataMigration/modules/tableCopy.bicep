param dataFactoryName string
param datasetName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource tableCopy 'Microsoft.DataFactory/factories/pipelines@2018-06-01' = {
  parent: dataFactory
  name: 'TableCopy'
  properties: {
    activities: [
      {
        name: 'IterateTables'
        type: 'ForEach'
        dependsOn: []
        userProperties: []
        typeProperties: {
          items: {
            value: '@pipeline().parameters.tables'
            type: 'Expression'
          }
          activities: [
            {
              name: 'CopyTables'
              type: 'Copy'
              dependsOn: []
              policy: {
                timeout: '0.12:00:00'
                retry: 0
                retryIntervalInSeconds: 30
                secureOutput: false
                secureInput: false
              }
              userProperties: []
              typeProperties: {
                source: {
                  type: 'AzureTableSource'
                  azureTableSourceIgnoreTableNotFound: false
                }
                sink: {
                  type: 'AzureTableSink'
                  azureTableInsertType: 'merge'
                  azureTablePartitionKeyName: {
                    value: 'PartitionKey'
                    type: 'Expression'
                  }
                  azureTableRowKeyName: {
                    value: 'RowKey'
                    type: 'Expression'
                  }
                  writeBatchSize: 10000
                }
                enableStaging: false
                translator: {
                  type: 'TabularTranslator'
                  typeConversion: true
                  typeConversionSettings: {
                    allowDataTruncation: true
                    treatBooleanAsNumber: false
                  }
                }
              }
              inputs: [
                {
                  referenceName: datasetName
                  type: 'DatasetReference'
                  parameters: {
                    vaultBaseUrl: {
                      value: '@pipeline().parameters.vaultBaseUrl'
                      type: 'Expression'
                    }
                    accountKeySecretName: {
                      value: '@pipeline().parameters.sourceAccountKeySecretName'
                      type: 'Expression'
                    }
                    tableName: {
                      value: '@item()'
                      type: 'Expression'
                    }
                  }
                }
              ]
              outputs: [
                {
                  referenceName: datasetName
                  type: 'DatasetReference'
                  parameters: {
                    vaultBaseUrl: {
                      value: '@pipeline().parameters.vaultBaseUrl'
                      type: 'Expression'
                    }
                    accountKeySecretName: {
                      value: '@pipeline().parameters.targetAccountKeySecretName'
                      type: 'Expression'
                    }
                    tableName: {
                      value: '@item()'
                      type: 'Expression'
                    }
                  }
                }
              ]
            }
          ]
        }
      }
    ]
    parameters: {
      sourceAccountName: {
        type: 'string'
      }
      sourceAccountKeySecretName: {
        type: 'string'
      }
      targetAccountKeySecretName: {
        type: 'string'
      }
      tables: {
        type: 'array'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
  }
}

output pipelineName string = tableCopy.name
