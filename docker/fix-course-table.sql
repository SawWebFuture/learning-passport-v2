-- Fix missing Course table
-- This script creates Course table and handles missing dependencies

USE [MlxDevelopment];
GO

-- Create Course table if missing
IF OBJECT_ID('MSLCatalog.Course', 'U') IS NULL
BEGIN
    -- Create Course table with minimal foreign keys (will add others if dependencies exist)
    CREATE TABLE [MSLCatalog].[Course] (
        [CreateDatetime] DATETIME DEFAULT GETUTCDATE() NOT NULL,
        [ChangeDatetime] DATETIME DEFAULT GETUTCDATE() NOT NULL,
        [CreatedBy] INT DEFAULT (-1) NOT NULL,
        [UpdatedBy] INT DEFAULT (-1) NOT NULL,
        [CourseStatusID] SMALLINT NULL,
        [CourseIconFileURL] NVARCHAR (2048) NULL,
        [CourseID] INT NOT NULL,
        [MasterCourseID] INT NULL,
        [Description] NVARCHAR(1024) NULL,
        [CourseStartDate] DATETIME NULL,
        [CourseEndDate] DATETIME NULL,
        [CourseName] NVARCHAR(256) NULL,
        [RegCode] nvarchar(256) NULL, 
        [CourseRegistrationFlow] tinyint CONSTRAINT [DEFAULT_VALUE_COURSE_REGISTRATION_FLOW] DEFAULT ((2)) NOT NULL,
        [CertificateStatus] tinyint CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_STATUS] DEFAULT ((0)) NOT NULL,
        [LearningFlowType] tinyint CONSTRAINT [DEFAULT_VALUE_LEARNING_FLOW_STATUS] DEFAULT ((0)) NOT NULL,
        [CertificateTemplateId] INT CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_TEMPLATE_ID] DEFAULT ((0)) NOT NULL,
        [ContentLanguage] INT CONSTRAINT [DEFAULT_VALUE_CONTENT_LANGUAGE] DEFAULT ((1033)) NOT NULL,
        [ParentCourseId] INT CONSTRAINT [DEFAULT_VALUE_PARENT_COURSE_ID] DEFAULT ((0)) NOT NULL,
        [OrgId] INT CONSTRAINT [DEFAULT_VALUE_COURSE_ORG_ID] DEFAULT ((1)) NOT NULL,
        [IsPublished] BIT NOT NULL DEFAULT 0,
        [NumPublishedLessons] SMALLINT DEFAULT (0) NOT NULL,
        [NumPublishedKCs] SMALLINT DEFAULT (0) NOT NULL,
        [NumCourseEnrollments] INT DEFAULT (0) NOT NULL,
        [NumCourseCompletions] INT DEFAULT (0) NOT NULL,
        [RowVersion] ROWVERSION NOT NULL,
        [FeedbackFormURL] NVARCHAR(2048) NULL, 
        [ImportContentType] INT DEFAULT (3) NOT NULL, 
        [ImportContentURL] NVARCHAR(2048) NULL, 
        [Uuid] UNIQUEIDENTIFIER NULL,
        [OfflineSync] BIT DEFAULT(0) NOT NULL,
        [SummaryGenerationStatus] INT NOT NULL DEFAULT 0,
        CONSTRAINT [XPKCourse] PRIMARY KEY CLUSTERED ([CourseID] ASC),
        CONSTRAINT [CK_Course_SummaryGenerationStatus] CHECK (SummaryGenerationStatus in (0, 1, 2, 3))
    );
    
    PRINT 'Created MSLCatalog.Course table';
    
    -- Add foreign keys if dependencies exist
    IF OBJECT_ID('MSLCatalog.Organization', 'U') IS NOT NULL
    BEGIN
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK_Course_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT;
        PRINT 'Added FK_Course_Organization_OrgId';
    END
    
    IF OBJECT_ID('MSLCatalog.CourseStatus', 'U') IS NOT NULL
    BEGIN
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK1_CourseStatus_Course] FOREIGN KEY ([CourseStatusID]) REFERENCES [MSLCatalog].[CourseStatus] ([CourseStatusID]);
        PRINT 'Added FK1_CourseStatus_Course';
    END
    
    IF OBJECT_ID('MSLCatalog.MLXUser', 'U') IS NOT NULL
    BEGIN
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK_MLXUser_Course_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT;
        PRINT 'Added FK_MLXUser_Course_Created_By';
        
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK_MLXUser_Course_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]);
        PRINT 'Added FK_MLXUser_Course_Updated_By';
    END
    
    IF OBJECT_ID('MSLCatalog.CertificateTemplates', 'U') IS NOT NULL
    BEGIN
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK_Course_CertificateTemplate] FOREIGN KEY ([CertificateTemplateId]) REFERENCES [MSLCatalog].[CertificateTemplates] ([TemplateId]) ON DELETE SET DEFAULT;
        PRINT 'Added FK_Course_CertificateTemplate';
    END
    
    -- Create indexes
    CREATE NONCLUSTERED INDEX [NCIdx_CourseRegistrationFlow_CourseId] ON [MSLCatalog].[Course] ([CourseRegistrationFlow],[CourseID]);
    CREATE UNIQUE NONCLUSTERED INDEX [Course_Uuid] ON [MSLCatalog].[Course]([Uuid]) WHERE [Uuid] IS NOT NULL;
    CREATE NONCLUSTERED INDEX [NCIdx_Course_IsPublished] ON [MSLCatalog].[Course] ([IsPublished]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_ParentCourseId] ON [MSLCatalog].[Course] ([ParentCourseId]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_ContentLanguage] ON [MSLCatalog].[Course] ([ContentLanguage]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_OrgId] ON [MSLCatalog].[Course] ([OrgId]);
    
    PRINT 'Created Course table indexes';
    
    -- Note: Full-text index creation is skipped as it requires special setup
    PRINT 'Note: Full-text index not created (requires special configuration)';
END
ELSE
BEGIN
    PRINT 'MSLCatalog.Course table already exists';
    
    -- Try to add missing foreign keys
    IF OBJECT_ID('MSLCatalog.Organization', 'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Course_Organization_OrgId')
    BEGIN
        ALTER TABLE [MSLCatalog].[Course]
        ADD CONSTRAINT [FK_Course_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT;
        PRINT 'Added missing FK_Course_Organization_OrgId';
    END
END
GO

-- Now try to add the Course foreign key to OfferProduct if it doesn't exist
IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NOT NULL
AND OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Course_OfferProduct')
BEGIN
    ALTER TABLE [MSLCatalog].[OfferProduct]
    ADD CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]);
    PRINT 'Added FK_Course_OfferProduct to OfferProduct table';
END
GO

PRINT 'Course table fix completed';
GO
