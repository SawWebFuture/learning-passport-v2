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
                value: 'UPDATE [MSLCatalog].[LearningPath]\nSET\n    IconFileURL = CASE\n        WHEN IconFileURL LIKE \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/%\'\n        THEN REPLACE(IconFileURL, \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/\', \'@{pipeline().parameters.newPortalName}/\')\n\n        WHEN IconFileURL LIKE \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/%\'\n        THEN REPLACE(IconFileURL, \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/\', \'@{pipeline().parameters.newPortalName}/storage/\')\n        \n        ELSE IconFileURL\n    END\nWHERE IconFileURL LIKE \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/%\'\n   OR IconFileURL LIKE \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/%\';'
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
                value: 'UPDATE [MSLCatalog].[MLXUser]\nSET\n    ProfilePicUrl = CASE\n        WHEN ProfilePicUrl LIKE \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/%\'\n        THEN REPLACE(ProfilePicUrl, \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/\', \'@{pipeline().parameters.newPortalName}/\')\n\n        WHEN ProfilePicUrl LIKE \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/%\'\n        THEN REPLACE(ProfilePicUrl, \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/\', \'@{pipeline().parameters.newPortalName}/storage/\')\n        \n        ELSE ProfilePicUrl\n    END\nWHERE ProfilePicUrl LIKE \'https://@{pipeline().parameters.currentPortalName}.azurefd.net/%\'\n   OR ProfilePicUrl LIKE \'https://@{pipeline().parameters.sourceStorageAccountName}.blob.core.windows.net/%\';'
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
      sourceStorageAccountName: {
        type: 'String'
      }
    }
  }
}

output pipelineName string = urlMigration.name
