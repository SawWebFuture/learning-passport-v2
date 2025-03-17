CREATE TABLE [MSLCatalog].[LearningPath] (
    [LearningPathID]            INT        IDENTITY (1, 1) NOT NULL,
    [Name]            			NVARCHAR(255) NULL,
    [Description]     			NVARCHAR(1024) NULL,
	[LocalizedNames]            NVARCHAR(MAX) NULL,
	[LocalizedDescriptions]     NVARCHAR(MAX) NULL,
	[DefaultLanguageCode]       NVARCHAR(32) NULL,
    [IconFileURL]         		NVARCHAR(1024) NULL,
    [OrderRestrictionEnabled]	BIT NOT NULL DEFAULT 0,
	[CertificateStatus] 		TINYINT NOT NULL DEFAULT 0,
	[CertificateTemplateId]		INT	CONSTRAINT [DEFAULT_VALUE_LEARNINGPATH_CERTIFICATE_TEMPLATE_ID] DEFAULT ((0)) NOT NULL,
	[LocalizedCertificateTemplateIds] NVARCHAR(MAX) NULL,
	[OrgId]						INT CONSTRAINT [DEFAULT_VALUE_LEARNINGPATH_ORG_ID] DEFAULT ((1)) NOT NULL,
	[EnrollmentType]			BIT	NOT NULL DEFAULT 0,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPath] PRIMARY KEY CLUSTERED ([LearningPathID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPath_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT, 
	CONSTRAINT [FK_MLXUser_LearningPath_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_LearningPath_CertificateTemplate] FOREIGN KEY ([CertificateTemplateId]) REFERENCES [MSLCatalog].[CertificateTemplates] ([TemplateId]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_LearningPath_Organization] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);

GO