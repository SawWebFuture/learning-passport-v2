param dataFactoryName string
param datasetName string
param columnMappings object

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource sqlCopy 'Microsoft.DataFactory/factories/pipelines@2018-06-01' = {
  parent: dataFactory
  name: 'SqlCopy'
  properties: {
    activities: [
      {
        name: 'IterateSqlTables'
        type: 'ForEach'
        dependsOn: []
        userProperties: []
        typeProperties: {
          items: {
            value: '@json(pipeline().parameters.tableMetadata)'
            type: 'Expression'
          }
          isSequential: false
          batchCount: 4
          activities: [
            {
              name: 'CopySqlTable'
              type: 'Copy'
              dependsOn: [
                {
                  activity: 'dynamic-partitionkey-bounds'
                  dependencyConditions: [
                    'Succeeded'
                  ]
                }
              ]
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
                  type: 'AzureSqlSource'
                  queryTimeout: '02:00:00'
                  partitionOption: 'DynamicRange'
                  partitionSettings: {
                    partitionColumnName: {
                      value: '@{item().dynamicPartitionKey}'
                      type: 'Expression'
                    }
                    partitionUpperBound: {
                      value: '@{string(add(activity(\'dynamic-partitionkey-bounds\').output.firstRow.upperBound, 1))}'
                      type: 'Expression'
                    }
                    partitionLowerBound: {
                      value: '@activity(\'dynamic-partitionkey-bounds\').output.firstRow.lowerBound'
                      type: 'Expression'
                    }
                  }
                }
                sink: {
                  type: 'AzureSqlSink'
                  writeBehavior: 'upsert'
                  upsertSettings: {
                    useTempDB: false
                    keys: {
                      value: '@split(item().keyColumns, \',\')'
                      type: 'Expression'
                    }
                    interimSchemaName: 'MSLCatalog'
                  }
                  sqlWriterUseTableLock: false
                  tableOption: 'autoCreate'
                  disableMetricsCollection: false
                }
                enableStaging: false
                validateDataConsistency: true
                dataIntegrationUnits: 4
                parallelCopies: 16
                translator: {
                  value: '@if(contains(pipeline().parameters.ColumnMappings, item().tableName), pipeline().parameters.ColumnMappings[item().tableName], pipeline().parameters.DefaultColumnMapping)'
                  type: 'Expression'
                }
              }
              inputs: [
                {
                  referenceName: datasetName
                  type: 'DatasetReference'
                  parameters: {
                    serverFQDN: {
                      value: '@pipeline().parameters.sourceServerFQDN'
                      type: 'Expression'
                    }
                    databaseName: {
                      value: '@pipeline().parameters.sourceDatabaseName'
                      type: 'Expression'
                    }
                    username: {
                      value: '@pipeline().parameters.sourceUsername'
                      type: 'Expression'
                    }
                    passwordSecretName: {
                      value: '@pipeline().parameters.sourcePasswordSecretName'
                      type: 'Expression'
                    }
                    tableName: {
                      value: '@item().tableName'
                      type: 'Expression'
                    }
                    vaultBaseUrl: {
                      value: '@pipeline().parameters.vaultBaseUrl'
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
                    serverFQDN: {
                      value: '@pipeline().parameters.targetServerFQDN'
                      type: 'Expression'
                    }
                    databaseName: {
                      value: '@pipeline().parameters.targetDatabaseName'
                      type: 'Expression'
                    }
                    username: {
                      value: '@pipeline().parameters.targetUsername'
                      type: 'Expression'
                    }
                    passwordSecretName: {
                      value: '@pipeline().parameters.targetPasswordSecretName'
                      type: 'Expression'
                    }
                    tableName: {
                      value: '@item().tableName'
                      type: 'Expression'
                    }
                    vaultBaseUrl: {
                      value: '@pipeline().parameters.vaultBaseUrl'
                      type: 'Expression'
                    }
                  }
                }
              ]
            }
            {
              name: 'dynamic-partitionkey-bounds'
              type: 'Lookup'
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
                  type: 'AzureSqlSource'
                  sqlReaderQuery: {
                    value: 'SELECT ISNULL(MAX(@{item().dynamicPartitionKey}), 0) AS upperBound, ISNULL(MIN(@{item().dynamicPartitionKey}), 0) AS lowerBound FROM MSLCatalog.[@{item().tableName}]'
                    type: 'Expression'
                  }
                  queryTimeout: '02:00:00'
                  partitionOption: 'None'
                }
                dataset: {
                  referenceName: datasetName
                  type: 'DatasetReference'
                  parameters: {
                    serverFQDN: {
                      value: '@pipeline().parameters.sourceServerFQDN'
                      type: 'Expression'
                    }
                    databaseName: {
                      value: '@pipeline().parameters.sourceDatabaseName'
                      type: 'Expression'
                    }
                    username: {
                      value: '@pipeline().parameters.sourceUsername'
                      type: 'Expression'
                    }
                    passwordSecretName: {
                      value: '@pipeline().parameters.sourcePasswordSecretName'
                      type: 'Expression'
                    }
                    tableName: {
                      value: '@item().tableName'
                      type: 'Expression'
                    }
                    vaultBaseUrl: {
                      value: '@pipeline().parameters.vaultBaseUrl'
                      type: 'Expression'
                    }
                  }
                }
              }
            }
          ]
        }
      }
    ]
    parameters: {
      ColumnMappings: {
        type: 'object'
        defaultValue: columnMappings
      }
      DefaultColumnMapping: {
        defaultValue: {}
        type: 'object'
      }
      sourceServerFQDN: {
        type: 'String'
      }
      sourceDatabaseName: {
        type: 'string'
      }
      sourceUsername: {
        type: 'string'
      }
      sourcePasswordSecretName: {
        type: 'string'
      }
      targetServerFQDN: {
        type: 'string'
      }
      targetDatabaseName: {
        type: 'string'
      }
      targetUsername: {
        type: 'string'
      }
      targetPasswordSecretName: {
        type: 'string'
      }
      tableMetadata: {
        type: 'string'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
  }
}

output pipelineName string = sqlCopy.name
