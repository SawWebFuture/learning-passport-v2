output columnMappings object = {
  Offer: {
    type: 'TabularTranslator'
    mappings: [
      {
        source: {
          name: 'OfferID'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'OfferID'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'OfferName'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'OfferName'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'LocalizedOfferNames'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'LocalizedOfferNames'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'OfferDesc'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'OfferDesc'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'DefaultLanguageCode'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'DefaultLanguageCode'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'CreateDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'CreateDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'ChangeDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'ChangeDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'CreatedBy'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'CreatedBy'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'UpdatedBy'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'UpdatedBy'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Logo'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Logo'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Url'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Url'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'ParentOfferId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'ParentOfferId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'OrgId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'OrgId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
        sink: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
      }
    ]
    typeConversion: true
    typeConversionSettings: {
      allowDataTruncation: true
      treatBooleanAsNumber: true
    }
  }
  GlobalConfig: {
    type: 'TabularTranslator'
    mappings: [
      {
        source: {
          name: 'GCId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'GCId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Settings'
          type: 'String'
          physicalType: 'varchar'
        }
        sink: {
          name: 'Settings'
          type: 'String'
          physicalType: 'varchar'
        }
      }
      {
        source: {
          name: 'Idp'
          type: 'String'
          physicalType: 'varchar'
        }
        sink: {
          name: 'Idp'
          type: 'String'
          physicalType: 'varchar'
        }
      }
    ]
    typeConversion: true
    typeConversionSettings: {
      allowDataTruncation: true
      treatBooleanAsNumber: true
    }
  }
  Course: {
    type: 'TabularTranslator'
    mappings: [
      {
        source: {
          name: 'CreateDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'CreateDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'ChangeDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'ChangeDatetime'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'CreatedBy'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'CreatedBy'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'UpdatedBy'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'UpdatedBy'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'CourseStatusID'
          type: 'Int16'
          physicalType: 'smallint'
        }
        sink: {
          name: 'CourseStatusID'
          type: 'Int16'
          physicalType: 'smallint'
        }
      }
      {
        source: {
          name: 'CourseIconFileURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'CourseIconFileURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'CourseID'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'CourseID'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'MasterCourseID'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'MasterCourseID'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Description'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Description'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'CourseStartDate'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'CourseStartDate'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'CourseEndDate'
          type: 'DateTime'
          physicalType: 'datetime'
        }
        sink: {
          name: 'CourseEndDate'
          type: 'DateTime'
          physicalType: 'datetime'
        }
      }
      {
        source: {
          name: 'CourseName'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'CourseName'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'RegCode'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'RegCode'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'CourseRegistrationFlow'
          type: 'Byte'
          physicalType: 'tinyint'
        }
        sink: {
          name: 'CourseRegistrationFlow'
          type: 'Byte'
          physicalType: 'tinyint'
        }
      }
      {
        source: {
          name: 'CertificateStatus'
          type: 'Byte'
          physicalType: 'tinyint'
        }
        sink: {
          name: 'CertificateStatus'
          type: 'Byte'
          physicalType: 'tinyint'
        }
      }
      {
        source: {
          name: 'LearningFlowType'
          type: 'Byte'
          physicalType: 'tinyint'
        }
        sink: {
          name: 'LearningFlowType'
          type: 'Byte'
          physicalType: 'tinyint'
        }
      }
      {
        source: {
          name: 'CertificateTemplateId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'CertificateTemplateId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'ContentLanguage'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'ContentLanguage'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'ParentCourseId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'ParentCourseId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'OrgId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'OrgId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'IsPublished'
          type: 'Boolean'
          physicalType: 'bit'
        }
        sink: {
          name: 'IsPublished'
          type: 'Boolean'
          physicalType: 'bit'
        }
      }
      {
        source: {
          name: 'NumPublishedLessons'
          type: 'Int16'
          physicalType: 'smallint'
        }
        sink: {
          name: 'NumPublishedLessons'
          type: 'Int16'
          physicalType: 'smallint'
        }
      }
      {
        source: {
          name: 'NumPublishedKCs'
          type: 'Int16'
          physicalType: 'smallint'
        }
        sink: {
          name: 'NumPublishedKCs'
          type: 'Int16'
          physicalType: 'smallint'
        }
      }
      {
        source: {
          name: 'NumCourseEnrollments'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'NumCourseEnrollments'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'NumCourseCompletions'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'NumCourseCompletions'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'FeedbackFormURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'FeedbackFormURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'ImportContentType'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'ImportContentType'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'ImportContentURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'ImportContentURL'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
        sink: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
      }
      {
        source: {
          name: 'OfflineSync'
          type: 'Boolean'
          physicalType: 'bit'
        }
        sink: {
          name: 'OfflineSync'
          type: 'Boolean'
          physicalType: 'bit'
        }
      }
      {
        source: {
          name: 'SummaryGenerationStatus'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'SummaryGenerationStatus'
          type: 'Int32'
          physicalType: 'int'
        }
      }
    ]
    typeConversion: true
    typeConversionSettings: {
      allowDataTruncation: true
      treatBooleanAsNumber: true
    }
  }
  Lesson: {
    type: 'TabularTranslator'
    mappings: [
      {
        source: {
          name: 'LessonId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'LessonId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'AuthorId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'AuthorId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Title'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Title'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Description'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Description'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Url'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Url'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'PlaybackUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'PlaybackUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'DownloadUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'DownloadUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'ThumbnailUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'ThumbnailUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'TotalDuration'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'TotalDuration'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Tags'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Tags'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'VideoAsset'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'VideoAsset'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'AlternativeMediaId'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
        sink: {
          name: 'AlternativeMediaId'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
      }
      {
        source: {
          name: 'IsProtected'
          type: 'Boolean'
          physicalType: 'bit'
        }
        sink: {
          name: 'IsProtected'
          type: 'Boolean'
          physicalType: 'bit'
        }
      }
      {
        source: {
          name: 'FileType'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'FileType'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'CourseItemId'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'CourseItemId'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
        sink: {
          name: 'Uuid'
          type: 'Guid'
          physicalType: 'uniqueidentifier'
        }
      }
      {
        source: {
          name: 'VideoTextTracks'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'VideoTextTracks'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'LessonType'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'LessonType'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'FileExtension'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'FileExtension'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'Metadata'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'Metadata'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'SummaryGenerationStatus'
          type: 'Int32'
          physicalType: 'int'
        }
        sink: {
          name: 'SummaryGenerationStatus'
          type: 'Int32'
          physicalType: 'int'
        }
      }
      {
        source: {
          name: 'SummaryUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'SummaryUrl'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
      {
        source: {
          name: 'VideoIndexerVideoId'
          type: 'String'
          physicalType: 'nvarchar'
        }
        sink: {
          name: 'VideoIndexerVideoId'
          type: 'String'
          physicalType: 'nvarchar'
        }
      }
    ]
    typeConversion: true
    typeConversionSettings: {
      allowDataTruncation: true
      treatBooleanAsNumber: true
    }
  }
}
