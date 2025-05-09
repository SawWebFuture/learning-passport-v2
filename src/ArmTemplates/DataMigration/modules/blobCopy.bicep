param dataFactoryName string
param datasetName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource blobCopy 'Microsoft.DataFactory/factories/pipelines@2018-06-01' = {
  parent: dataFactory
  name: 'BlobCopy'
  properties: {
    activities: [
      {
        name: 'IterateContainers'
        type: 'ForEach'
        dependsOn: [
          {
            activity: 'FilterContainers'
            dependencyConditions: [
              'Succeeded'
            ]
          }
        ]
        userProperties: []
        typeProperties: {
          items: {
            value: '@activity(\'FilterContainers\').output.Value'
            type: 'Expression'
          }
          activities: [
            {
              name: 'CopyContainer'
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
                  type: 'BinarySource'
                  storeSettings: {
                    type: 'AzureBlobStorageReadSettings'
                    recursive: true
                  }
                  formatSettings: {
                    type: 'BinaryReadSettings'
                  }
                }
                sink: {
                  type: 'BinarySink'
                  storeSettings: {
                    type: 'AzureBlobStorageWriteSettings'
                    copyBehavior: 'PreserveHierarchy'
                  }
                }
                enableStaging: false
                skipErrorFile: {
                  dataInconsistency: true
                }
                validateDataConsistency: true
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
                    container: {
                      value: '@item().name'
                      type: 'Expression'
                    }
                    directory: '/'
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
                    container: {
                      value: '@item().name'
                      type: 'Expression'
                    }
                    directory: '/'
                  }
                }
              ]
            }
          ]
        }
      }
      {
        name: 'ListContainers'
        type: 'GetMetadata'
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
          dataset: {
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
              container: '/'
              directory: '/'
            }
          }
          fieldList: [
            'childItems'
          ]
          storeSettings: {
            type: 'AzureBlobStorageReadSettings'
            recursive: true
            enablePartitionDiscovery: false
          }
          formatSettings: {
            type: 'BinaryReadSettings'
          }
        }
      }
      {
        name: 'FilterContainers'
        type: 'Filter'
        dependsOn: [
          {
            activity: 'ListContainers'
            dependencyConditions: [
              'Succeeded'
            ]
          }
        ]
        userProperties: []
        typeProperties: {
          items: {
            value: '@activity(\'ListContainers\').output.childItems'
            type: 'Expression'
          }
          condition: {
            value: '@or(contains(variables(\'containers\'), item().name), startswith(item().name, \'output\'))'
            type: 'Expression'
          }
        }
      }
    ]
    parameters: {
      sourceAccountKeySecretName: {
        type: 'String'
      }
      targetAccountKeySecretName: {
        type: 'String'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
    variables: {
      containers: {
        type: 'Array'
        defaultValue: [
          'certificates'
          'certificatetemplates'
          'clientcontentuploadcontainer'
          'customprofilefields'
          'datasyncupload'
          'htmllessoncontent'
          'images'
          'userimages'
          'usersbulkupload'
          'videos'
        ]
      }
    }
  }
}

output pipelineName string = blobCopy.name
