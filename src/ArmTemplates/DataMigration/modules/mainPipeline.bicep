param dataFactoryName string
param blobCopyPipelineName string
param tableCopyPipelineName string
param sqlCopyPipelineName string
param urlMigrationPipelineName string
param sqlDatasetName string
param sqlLinkedServiceName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource mainPipeline 'Microsoft.DataFactory/factories/pipelines@2018-06-01' = {
  parent: dataFactory
  name: 'MainPipeline'
  properties: {
    activities: [
      {
        name: 'ExecuteBlobCopy'
        type: 'ExecutePipeline'
        dependsOn: []
        policy: {
          secureInput: false
        }
        userProperties: []
        typeProperties: {
          pipeline: {
            referenceName: blobCopyPipelineName
            type: 'PipelineReference'
          }
          waitOnCompletion: true
          parameters: {
            sourceAccountKeySecretName: {
              value: '@pipeline().parameters.sourceAccountKeySecretName'
              type: 'Expression'
            }
            targetAccountKeySecretName: {
              value: '@pipeline().parameters.targetAccountKeySecretName'
              type: 'Expression'
            }
            vaultBaseUrl: {
              value: '@pipeline().parameters.vaultBaseUrl'
              type: 'Expression'
            }
          }
        }
      }
      {
        name: 'ExecuteBlobCopy - Non-blocking'
        type: 'ExecutePipeline'
        dependsOn: []
        policy: {
          secureInput: false
        }
        userProperties: []
        typeProperties: {
          pipeline: {
            referenceName: 'BlobCopy'
            type: 'PipelineReference'
          }
          waitOnCompletion: false
          parameters: {
            sourceAccountKeySecretName: {
              value: '@pipeline().parameters.sourceAccountKeySecretName'
              type: 'Expression'
            }
            targetAccountKeySecretName: {
              value: '@pipeline().parameters.targetAccountKeySecretName'
              type: 'Expression'
            }
            vaultBaseUrl: {
              value: '@pipeline().parameters.vaultBaseUrl'
              type: 'Expression'
            }
            defaultContainers: false
          }
        }
      }
      {
        name: 'ExecuteTableCopy'
        type: 'ExecutePipeline'
        dependsOn: []
        policy: {
          secureInput: false
        }
        userProperties: []
        typeProperties: {
          pipeline: {
            referenceName: tableCopyPipelineName
            type: 'PipelineReference'
          }
          waitOnCompletion: true
          parameters: {
            sourceAccountName: {
              value: '@pipeline().parameters.sourceAccountName'
              type: 'Expression'
            }
            sourceAccountKeySecretName: {
              value: '@pipeline().parameters.sourceAccountKeySecretName'
              type: 'Expression'
            }
            targetAccountKeySecretName: {
              value: '@pipeline().parameters.targetAccountKeySecretName'
              type: 'Expression'
            }
            tables: {
              value: '@pipeline().parameters.tables'
              type: 'Expression'
            }
            vaultBaseUrl: {
              value: '@pipeline().parameters.vaultBaseUrl'
              type: 'Expression'
            }
          }
        }
      }
      {
        name: 'IterateTablePriorities'
        type: 'ForEach'
        dependsOn: []
        userProperties: []
        typeProperties: {
          items: {
            value: '@variables(\'tablePriorities\')'
            type: 'Expression'
          }
          isSequential: true
          activities: [
            {
              name: 'ExecuteSqlCopy'
              type: 'ExecutePipeline'
              dependsOn: []
              policy: {
                secureInput: false
              }
              userProperties: []
              typeProperties: {
                pipeline: {
                  referenceName: sqlCopyPipelineName
                  type: 'PipelineReference'
                }
                waitOnCompletion: true
                parameters: {
                  sourceServerFQDN: {
                    value: '@pipeline().parameters.sourceServerFQDN'
                    type: 'Expression'
                  }
                  sourceDatabaseName: {
                    value: '@pipeline().parameters.sourceDatabaseName'
                    type: 'Expression'
                  }
                  sourceUsername: {
                    value: '@pipeline().parameters.sourceServerAdminUsername'
                    type: 'Expression'
                  }
                  sourcePasswordSecretName: {
                    value: '@pipeline().parameters.sourceServerAdminPasswordSecretName'
                    type: 'Expression'
                  }
                  targetServerFQDN: {
                    value: '@pipeline().parameters.targetServerFQDN'
                    type: 'Expression'
                  }
                  targetDatabaseName: {
                    value: '@pipeline().parameters.targetDatabaseName'
                    type: 'Expression'
                  }
                  targetUsername: {
                    value: '@pipeline().parameters.targetServerAdminUsername'
                    type: 'Expression'
                  }
                  targetPasswordSecretName: {
                    value: '@pipeline().parameters.targetServerAdminPasswordSecretName'
                    type: 'Expression'
                  }
                  tableMetadata: {
                    value: '@string(json(variables(\'tableMetadata\'))[concat(\'p\', item())])'
                    type: 'Expression'
                  }
                  vaultBaseUrl: {
                    value: '@pipeline().parameters.vaultBaseUrl'
                    type: 'Expression'
                  }
                }
              }
            }
          ]
        }
      }
      {
        name: 'GetCustomProfileFieldSequenceValue'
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
            sqlReaderQuery: 'SELECT NEXT VALUE FOR [MSLCatalog].[CustomProfileFieldMappingID] AS nextValue;'
            queryTimeout: '02:00:00'
            partitionOption: 'None'
          }
          dataset: {
            referenceName: sqlDatasetName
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
                value: '@pipeline().parameters.sourceServerAdminUsername'
                type: 'Expression'
              }
              passwordSecretName: {
                value: '@pipeline().parameters.sourceServerAdminPasswordSecretName'
                type: 'Expression'
              }
              tableName: 'tableName'
              vaultBaseUrl: {
                value: '@pipeline().parameters.vaultBaseUrl'
                type: 'Expression'
              }
            }
          }
        }
      }
      {
        name: 'SetCustomProfileFieldSequenceValue'
        type: 'Script'
        dependsOn: [
          {
            activity: 'GetCustomProfileFieldSequenceValue'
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
        linkedServiceName: {
          referenceName: sqlLinkedServiceName
          type: 'LinkedServiceReference'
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
              value: '@pipeline().parameters.targetServerAdminUsername'
              type: 'Expression'
            }
            passwordSecretName: {
              value: '@pipeline().parameters.targetServerAdminPasswordSecretName'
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
                value: 'ALTER SEQUENCE [MSLCatalog].[CustomProfileFieldMappingID] RESTART WITH @{activity(\'GetCustomProfileFieldSequenceValue\').output.firstRow.nextValue}'
                type: 'Expression'
              }
            }
          ]
          scriptBlockExecutionTimeout: '02:00:00'
        }
      }
      {
        name: 'IfMigrateUrlsEnabled'
        type: 'IfCondition'
        dependsOn: [
          {
            activity: 'IterateTablePriorities'
            dependencyConditions: [
              'Succeeded'
            ]
          }
        ]
        userProperties: []
        typeProperties: {
          expression: {
            value: '@pipeline().parameters.migrateUrls'
            type: 'Expression'
          }
          ifTrueActivities: [
            {
              name: 'ExecuteUrlMigration'
              type: 'ExecutePipeline'
              dependsOn: []
              policy: {
                secureInput: false
              }
              userProperties: []
              typeProperties: {
                pipeline: {
                  referenceName: urlMigrationPipelineName
                  type: 'PipelineReference'
                }
                waitOnCompletion: true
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
                    value: '@pipeline().parameters.targetServerAdminUsername'
                    type: 'Expression'
                  }
                  passwordSecretName: {
                    value: '@pipeline().parameters.targetServerAdminPasswordSecretName'
                    type: 'Expression'
                  }
                  currentPortalName: {
                    value: '@pipeline().parameters.currentPortalName'
                    type: 'Expression'
                  }
                  newPortalName: {
                    value: '@pipeline().parameters.newPortalName'
                    type: 'Expression'
                  }
                  vaultBaseUrl: {
                    value: '@pipeline().parameters.vaultBaseUrl'
                    type: 'Expression'
                  }
                  sourceStorageAccountName: {
                    value: '@pipeline().parameters.sourceAccountName'
                    type: 'Expression'
                  }
                }
              }
            }
          ]
        }
      }
    ]
    parameters: {
      sourceServerFQDN: {
        type: 'string'
      }
      sourceDatabaseName: {
        type: 'string'
      }
      sourceServerAdminUsername: {
        type: 'string'
      }
      sourceServerAdminPasswordSecretName: {
        type: 'string'
      }
      targetServerFQDN: {
        type: 'string'
      }
      targetDatabaseName: {
        type: 'string'
      }
      targetServerAdminUsername: {
        type: 'string'
      }
      targetServerAdminPasswordSecretName: {
        type: 'string'
      }
      sourceAccountName: {
        type: 'string'
      }
      sourceAccountKeySecretName: {
        type: 'string'
      }
      targetAccountName: {
        type: 'string'
      }
      targetAccountKeySecretName: {
        type: 'string'
      }
      currentPortalName: {
        type: 'String'
      }
      newPortalName: {
        type: 'String'
      }
      migrateUrls: {
        type: 'bool'
      }
      tables: {
        type: 'Array'
      }
      vaultBaseUrl: {
        type: 'string'
      }
    }
    variables: {
      tablePriorities: {
        type: 'Array'
        defaultValue: [
          0
          1
          2
          3
          4
          5
          6
          7
        ]
      }
      tableMetadata: {
        type: 'String'
        defaultValue: '{"p0":[{"tableName":"Organization","keyColumns":"OrganizationID","priority":0,"dynamicPartitionKey":"OrganizationID"},{"tableName":"CertificateTemplates","keyColumns":"TemplateId","priority":0,"dynamicPartitionKey":"TemplateId"},{"tableName":"LearnerAssessmentResponses","keyColumns":"UserId,ModuleId,CourseId","priority":0,"dynamicPartitionKey":"CourseId"},{"tableName":"GlobalConfig","keyColumns":"GCId","priority":0,"dynamicPartitionKey":"GCId"},{"tableName":"Product","keyColumns":"ProductID","priority":0,"dynamicPartitionKey":"ProductID"},{"tableName":"EdgeDevice","keyColumns":"DeviceId","priority":0,"dynamicPartitionKey":"DeviceId"},{"tableName":"OfflineContent","keyColumns":"ContentId","priority":0,"dynamicPartitionKey":"ContentId"},{"tableName":"ContactMigrationMapping","keyColumns":"MappingId","priority":0,"dynamicPartitionKey":"MappingId"},{"tableName":"OfferAdmins","keyColumns":"OfferId","priority":0,"dynamicPartitionKey":"OfferId"}],"p1":[{"tableName":"MLXUser","keyColumns":"UserId","priority":1,"dynamicPartitionKey":"UserId"},{"tableName":"Tenant","keyColumns":"TenantId","priority":1,"dynamicPartitionKey":"OrgId"},{"tableName":"Offer","keyColumns":"OfferID","priority":1,"dynamicPartitionKey":"OfferID"},{"tableName":"OrganizationAdmins","keyColumns":"OrganizationAdminId","priority":1,"dynamicPartitionKey":"OrganizationAdminId"},{"tableName":"OrganizationConfig","keyColumns":"OrganizationID","priority":1,"dynamicPartitionKey":"OrganizationID"},{"tableName":"OrganizationConfigNew","keyColumns":"OrganizationID","priority":1,"dynamicPartitionKey":"OrganizationID"},{"tableName":"EdgeDeviceContentSyncState","keyColumns":"Id","priority":1,"dynamicPartitionKey":"Id"}],"p2":[{"tableName":"Group","keyColumns":"GroupID","priority":2,"dynamicPartitionKey":"GroupID"},{"tableName":"Notification","keyColumns":"NotificationId","priority":2,"dynamicPartitionKey":"NotificationId"},{"tableName":"UserStatus","keyColumns":"UserId","priority":2,"dynamicPartitionKey":"UserId"}],"p3":[{"tableName":"Course","keyColumns":"CourseID","priority":3,"dynamicPartitionKey":"CourseID"},{"tableName":"LearningPath","keyColumns":"LearningPathID","priority":3,"dynamicPartitionKey":"LearningPathID"}],"p4":[{"tableName":"NotificationRecipient","keyColumns":"NotificationRecipientId","priority":4,"dynamicPartitionKey":"NotificationRecipientId"},{"tableName":"OfferProduct","keyColumns":"OfferID,CourseID","priority":4,"dynamicPartitionKey":"OfferID"},{"tableName":"CourseItems","keyColumns":"CourseItemId","priority":4,"dynamicPartitionKey":"CourseItemId"},{"tableName":"LearningPathCourseMap","keyColumns":"LearningPathCourseMapID","priority":4,"dynamicPartitionKey":"LearningPathCourseMapID"},{"tableName":"CourseEnrollmentsCompletionsOverTime","keyColumns":"CourseEnrollmentsCompletionsOverTimeID","priority":4,"dynamicPartitionKey":"CourseEnrollmentsCompletionsOverTimeID"},{"tableName":"CourseInstructors","keyColumns":"CourseId,InstructorEmailId","priority":4,"dynamicPartitionKey":"CourseId"},{"tableName":"CourseUsers","keyColumns":"CourseId,UserId","priority":4,"dynamicPartitionKey":"CourseId"},{"tableName":"CourseGroup","keyColumns":"CourseGroupID","priority":4,"dynamicPartitionKey":"CourseGroupID"},{"tableName":"GroupAdmin","keyColumns":"GroupAdminID","priority":4,"dynamicPartitionKey":"GroupAdminID"},{"tableName":"GroupUser","keyColumns":"GroupUserID","priority":4,"dynamicPartitionKey":"GroupId"},{"tableName":"LearnerCourseActivity","keyColumns":"LearnerCourseActivityID","priority":4,"dynamicPartitionKey":"CourseId"},{"tableName":"LearnerModuleProgress","keyColumns":"LMPId","priority":4,"dynamicPartitionKey":"CourseId"},{"tableName":"LearningPathAdmin","keyColumns":"LearningPathAdminID","priority":4,"dynamicPartitionKey":"LearningPathAdminID"},{"tableName":"LearningPathGroupAssignment","keyColumns":"LearningPathGroupMapID","priority":4,"dynamicPartitionKey":"LearningPathGroupMapID"},{"tableName":"LearningPathUserActivity","keyColumns":"LearningPathUserActivityID","priority":4,"dynamicPartitionKey":"LearningPathId"},{"tableName":"GroupMapping","keyColumns":"GroupId","priority":4,"dynamicPartitionKey":"GroupId"},{"tableName":"UserCourseEnrollments","keyColumns":"UserCourseEnrollmentId","priority":4,"dynamicPartitionKey":"CourseId"},{"tableName":"RestrictedCourseGroup","keyColumns":"RestrictedCourseGroupID","priority":4,"dynamicPartitionKey":"RestrictedCourseGroupID"}],"p5":[{"tableName":"Lesson","keyColumns":"LessonId","priority":5,"dynamicPartitionKey":"LessonId"},{"tableName":"KC","keyColumns":"KCId","priority":5,"dynamicPartitionKey":"KCId"},{"tableName":"NotificationRecipient","keyColumns":"NotificationRecipientId","priority":5,"dynamicPartitionKey":"NotificationRecipientId"}],"p6":[{"tableName":"Question","keyColumns":"QuestionId","priority":6,"dynamicPartitionKey":"QuestionId"}],"p7":[{"tableName":"KCQuestion","keyColumns":"KCQuestionId","priority":7,"dynamicPartitionKey":"KCQuestionId"}]}'
      }
    }
  }
}
