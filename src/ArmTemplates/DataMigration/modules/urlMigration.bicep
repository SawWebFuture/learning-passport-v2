param dataFactoryName string
param sqlLinkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource urlMigration 'Microsoft.DataFactory/factories/pipelines@2018-06-01' = {
  parent: dataFactory
  name: 'URLMigration'
  properties: {
    activities: [
      {
        name: 'LearningPathIconUrlUpdate'
        type: 'Script'
        dependsOn: []
        policy: {
          timeout: '0.12:00:00'
          retry: 0
          retryIntervalInSeconds: 30
          secureOutput: false
          secureInput: false
        }
        userProperties: []
        linkedServiceName: {
          referenceName: sqlLinkedServiceName
          type: 'LinkedServiceReference'
          parameters: {
            serverFQDN: {
              value: '@pipeline().parameters.serverFQDN'
              type: 'Expression'
            }
            databaseName: {
              value: '@pipeline().parameters.databaseName'
              type: 'Expression'
            }
            username: {
              value: '@pipeline().parameters.username'
              type: 'Expression'
            }
            passwordSecretName: {
              value: '@pipeline().parameters.passwordSecretName'
              type: 'Expression'
            }
            vaultBaseUrl: {
              value: '@pipeline().parameters.vaultBaseUrl'
              type: 'Expression'
            }
          }
        }
        typeProperties: {
          scripts: [
            {
              type: 'NonQuery'
              text: {
                value: 'UPDATE [MSLCatalog].[LearningPath] SET IconFileUrl = REPLACE(IconFileUrl, \'@{pipeline().parameters.currentPortalName}\', \'@{pipeline().parameters.newPortalName}\');'
                type: 'Expression'
              }
            }
          ]
          scriptBlockExecutionTimeout: '02:00:00'
        }
      }
      {
        name: 'UpdateUserProfilePictureUrl'
        type: 'Script'
        dependsOn: []
        policy: {
          timeout: '0.12:00:00'
          retry: 0
          retryIntervalInSeconds: 30
          secureOutput: false
          secureInput: false
        }
        userProperties: []
        linkedServiceName: {
          referenceName: sqlLinkedServiceName
          type: 'LinkedServiceReference'
          parameters: {
            serverFQDN: {
              value: '@pipeline().parameters.serverFQDN'
              type: 'Expression'
            }
            databaseName: {
              value: '@pipeline().parameters.databaseName'
              type: 'Expression'
            }
            username: {
              value: '@pipeline().parameters.username'
              type: 'Expression'
            }
            passwordSecretName: {
              value: '@pipeline().parameters.passwordSecretName'
              type: 'Expression'
            }
            vaultBaseUrl: {
              value: '@pipeline().parameters.vaultBaseUrl'
              type: 'Expression'
            }
          }
        }
        typeProperties: {
          scripts: [
            {
              type: 'NonQuery'
              text: {
                value: 'UPDATE [MSLCatalog].[MLXUser] SET ProfilePicUrl = REPLACE(ProfilePicUrl, \'@{pipeline().parameters.currentPortalName}\', \'@{pipeline().parameters.newPortalName}\');'
                type: 'Expression'
              }
            }
          ]
          scriptBlockExecutionTimeout: '02:00:00'
        }
      }
    ]
    parameters: {
      serverFQDN: {
        type: 'String'
      }
      databaseName: {
        type: 'String'
      }
      username: {
        type: 'String'
      }
      passwordSecretName: {
        type: 'String'
      }
      currentPortalName: {
        type: 'String'
      }
      newPortalName: {
        type: 'String'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
  }
}

output pipelineName string = urlMigration.name
