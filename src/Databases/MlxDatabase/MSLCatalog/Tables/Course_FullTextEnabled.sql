CREATE TABLE [MSLCatalog].[Course] (
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
	[UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	[CourseStatusID]            SMALLINT        NULL,
	[CourseIconFileURL]         NVARCHAR (2048) NULL,
	[CourseID]                  INT             NOT NULL,
	[MasterCourseID]            INT             NULL,
	[Description]				NVARCHAR(1024) NULL,
	[CourseStartDate]			DATETIME   	NULL,
	[CourseEndDate]				DATETIME	NULL,
	[CourseName]				NVARCHAR(256)  NULL,
	[RegCode]					nvarchar(256)  NULL, 
	[CourseRegistrationFlow] [tinyint] CONSTRAINT [DEFAULT_VALUE_COURSE_REGISTRATION_FLOW] DEFAULT ((2)) NOT NULL,
	[CertificateStatus] [tinyint] CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_STATUS] DEFAULT ((0)) NOT NULL,
	[LearningFlowType] [tinyint] CONSTRAINT [DEFAULT_VALUE_LEARNING_FLOW_STATUS] DEFAULT ((0)) NOT NULL,
	[CertificateTemplateId]			INT				CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_TEMPLATE_ID] DEFAULT ((0)) NOT NULL,
	[ContentLanguage]	INT CONSTRAINT [DEFAULT_VALUE_CONTENT_LANGUAGE] DEFAULT ((1033)) NOT NULL,
	[ParentCourseId]			INT				CONSTRAINT [DEFAULT_VALUE_PARENT_COURSE_ID] DEFAULT ((0)) NOT NULL,
	[OrgId]							INT				CONSTRAINT [DEFAULT_VALUE_COURSE_ORG_ID] DEFAULT ((1)) NOT NULL,
	[IsPublished]		BIT					NOT NULL DEFAULT 0,
	[NumPublishedLessons]			SMALLINT		DEFAULT (0) NOT NULL,
	[NumPublishedKCs]				SMALLINT		DEFAULT (0) NOT NULL,
	[NumCourseEnrollments]			INT		DEFAULT (0) NOT NULL,
	[NumCourseCompletions]			INT		DEFAULT (0) NOT NULL,
	[RowVersion]					ROWVERSION			NOT NULL,
	[FeedbackFormURL]				NVARCHAR(2048)		NULL, 
	[ImportContentType] INT DEFAULT (3) NOT NULL, 
	[ImportContentURL] NVARCHAR(2048) NULL, 
	[Uuid] UNIQUEIDENTIFIER NULL,
	[OfflineSync] BIT DEFAULT(0) NOT NULL,
	[SummaryGenerationStatus] INT NOT NULL DEFAULT 0,
	CONSTRAINT [XPKCourse] PRIMARY KEY CLUSTERED ([CourseID] ASC),
	CONSTRAINT [FK1_CourseStatus_Course] FOREIGN KEY ([CourseStatusID]) REFERENCES [MSLCatalog].[CourseStatus] ([CourseStatusID]),
	CONSTRAINT [FK_MLXUser_Course_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT , 
	CONSTRAINT [FK_MLXUser_Course_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_Course_CertificateTemplate] FOREIGN KEY ([CertificateTemplateId]) REFERENCES [MSLCatalog].[CertificateTemplates] ([TemplateId]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_Course_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT, 
    CONSTRAINT [CK_Course_SummaryGenerationStatus] CHECK (SummaryGenerationStatus in (0, 1, 2, 3))
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseRegistrationFlow_CourseId] ON  
 [MSLCatalog].[Course] ([CourseRegistrationFlow],[CourseId])
GO

CREATE UNIQUE NONCLUSTERED INDEX [Course_Uuid] ON
 [MSLCatalog].[Course]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_IsPublished] ON  
 [MSLCatalog].[Course] ([IsPublished])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_ParentCourseId] ON  
 [MSLCatalog].[Course] ([ParentCourseId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_ContentLanguage] ON  
 [MSLCatalog].[Course] ([ContentLanguage])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_OrgId] ON  
 [MSLCatalog].[Course] ([OrgId])
GO

CREATE FULLTEXT INDEX ON 
 [MSLCatalog].[Course]([CourseName], [Description])
 KEY INDEX [XPKCourse]
 WITH CHANGE_TRACKING AUTO
GO
