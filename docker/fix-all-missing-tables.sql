-- Comprehensive fix for all commonly missing tables
-- Run this to fix multiple missing tables at once

USE [MlxDevelopment];
GO

PRINT 'Starting comprehensive table fix...';
GO

-- Fix CourseUsers
IF OBJECT_ID('MSLCatalog.CourseUsers', 'U') IS NULL
BEGIN
    IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL AND OBJECT_ID('MSLCatalog.MLXUser', 'U') IS NOT NULL
    BEGIN
        CREATE TABLE [MSLCatalog].[CourseUsers]
        (
            [CourseId] INT NOT NULL, 
            [UserId] INT NOT NULL, 
            [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
            PRIMARY KEY ([CourseId], [UserId]),
            CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
            CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
        );
        CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON [MSLCatalog].[CourseUsers] ([UserId]);
        PRINT 'Created CourseUsers';
    END
    ELSE
    BEGIN
        CREATE TABLE [MSLCatalog].[CourseUsers]
        (
            [CourseId] INT NOT NULL, 
            [UserId] INT NOT NULL, 
            [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
            PRIMARY KEY ([CourseId], [UserId])
        );
        CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON [MSLCatalog].[CourseUsers] ([UserId]);
        PRINT 'Created CourseUsers (without FKs - dependencies missing)';
    END
END
ELSE
    PRINT 'CourseUsers already exists';
GO

-- Fix Course (if still missing)
IF OBJECT_ID('MSLCatalog.Course', 'U') IS NULL
BEGIN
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
    CREATE NONCLUSTERED INDEX [NCIdx_CourseRegistrationFlow_CourseId] ON [MSLCatalog].[Course] ([CourseRegistrationFlow],[CourseID]);
    CREATE UNIQUE NONCLUSTERED INDEX [Course_Uuid] ON [MSLCatalog].[Course]([Uuid]) WHERE [Uuid] IS NOT NULL;
    CREATE NONCLUSTERED INDEX [NCIdx_Course_IsPublished] ON [MSLCatalog].[Course] ([IsPublished]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_ParentCourseId] ON [MSLCatalog].[Course] ([ParentCourseId]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_ContentLanguage] ON [MSLCatalog].[Course] ([ContentLanguage]);
    CREATE NONCLUSTERED INDEX [NCIdx_Course_OrgId] ON [MSLCatalog].[Course] ([OrgId]);
    PRINT 'Created Course';
END
ELSE
    PRINT 'Course already exists';
GO

-- Fix Offer (if still missing)
IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NULL
BEGIN
    CREATE TABLE [MSLCatalog].[Offer] (
        [OfferID] INT IDENTITY (1, 1) NOT NULL,
        [OfferName] NVARCHAR (255) NOT NULL,
        [LocalizedOfferNames] NVARCHAR (MAX) NULL,
        [OfferDesc] NVARCHAR (max) NULL,
        [DefaultLanguageCode] NVARCHAR (32) NULL,
        [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
        [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
        [CreatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
        [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
        [Logo] NVARCHAR(1024) NULL,
        [Url] NVARCHAR(1024) NULL,
        [ParentOfferId] INT NULL,
        [OrgId] INT NOT NULL DEFAULT 1,
        [RowVersion] ROWVERSION NOT NULL,
        [Uuid] UNIQUEIDENTIFIER NULL,
        CONSTRAINT [XPKOffer] PRIMARY KEY CLUSTERED ([OfferID] ASC)
    );
    CREATE UNIQUE NONCLUSTERED INDEX [Offer_Uuid] ON [MSLCatalog].[Offer]([Uuid]) WHERE [Uuid] IS NOT NULL;
    PRINT 'Created Offer';
END
ELSE
    PRINT 'Offer already exists';
GO

-- Fix OfferProduct (if still missing)
IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NULL
BEGIN
    IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL AND OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
    BEGIN
        CREATE TABLE [MSLCatalog].[OfferProduct] (
            [OfferID] INT NOT NULL,
            [CourseID] INT NOT NULL,
            [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [CreatedBy] INT NOT NULL DEFAULT (-1),
            [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
            [IsRoot] BIT NULL,
            CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC),
            CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]),
            CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID])
        );
        CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
        PRINT 'Created OfferProduct';
    END
    ELSE
        PRINT 'Cannot create OfferProduct - dependencies missing';
END
ELSE
    PRINT 'OfferProduct already exists';
GO

-- Fix CourseItems (if still missing)
IF OBJECT_ID('MSLCatalog.CourseItems', 'U') IS NULL
BEGIN
    IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
    BEGIN
        CREATE TABLE [MSLCatalog].[CourseItems] (
            [CourseItemId] INT IDENTITY(1,1) NOT NULL,
            [CourseId] INT NOT NULL,
            [DisplayOrder] INT NOT NULL,
            [IsPublished] BIT NOT NULL DEFAULT 0,
            [IsChild] BIT NOT NULL DEFAULT 0,
            [Uuid] UNIQUEIDENTIFIER NULL,
            CONSTRAINT [XPKCourseItems] PRIMARY KEY CLUSTERED ([CourseItemId]),
            CONSTRAINT [FK1_CourseItems_Course] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
            CONSTRAINT [Unique_CourseItems_CourseId_CourseItemId] UNIQUE NONCLUSTERED ([CourseId], [CourseItemId])
        );
        CREATE NONCLUSTERED INDEX [NCIdx_CourseItems_IsPublished] ON [MSLCatalog].[CourseItems] ([IsPublished]);
        PRINT 'Created CourseItems';
    END
    ELSE
    BEGIN
        -- Create without FK if Course doesn't exist
        CREATE TABLE [MSLCatalog].[CourseItems] (
            [CourseItemId] INT IDENTITY(1,1) NOT NULL,
            [CourseId] INT NOT NULL,
            [DisplayOrder] INT NOT NULL,
            [IsPublished] BIT NOT NULL DEFAULT 0,
            [IsChild] BIT NOT NULL DEFAULT 0,
            [Uuid] UNIQUEIDENTIFIER NULL,
            CONSTRAINT [XPKCourseItems] PRIMARY KEY CLUSTERED ([CourseItemId]),
            CONSTRAINT [Unique_CourseItems_CourseId_CourseItemId] UNIQUE NONCLUSTERED ([CourseId], [CourseItemId])
        );
        CREATE NONCLUSTERED INDEX [NCIdx_CourseItems_IsPublished] ON [MSLCatalog].[CourseItems] ([IsPublished]);
        PRINT 'Created CourseItems (without FK - Course missing)';
    END
END
ELSE
    PRINT 'CourseItems already exists';
GO

PRINT 'Comprehensive table fix completed';
GO
