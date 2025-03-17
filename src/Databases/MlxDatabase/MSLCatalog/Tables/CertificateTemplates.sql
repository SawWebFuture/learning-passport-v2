CREATE TABLE [MSLCatalog].[CertificateTemplates]
(
	[TemplateId]            INT                 NOT NULL IDENTITY(1, 1),
    [Name]                  NVARCHAR(256)       NOT NULL, 
    [TemplateUrl]           NVARCHAR(2048)      NOT NULL, 
    [Language]              NVARCHAR(256)        NOT NULL,
    [CreateDatetime]        DATETIME            NOT NULL DEFAULT GETUTCDATE(), 
    [ChangeDatetime]        DATETIME            NOT NULL DEFAULT GETUTCDATE(),

    [TemplateString]        NVARCHAR(4000)      NULL, 
    [UseTemplateString]     BIT                 NOT NULL  DEFAULT 0,
    CONSTRAINT [PK_CertificateTemplate] PRIMARY KEY ([TemplateId] ASC),
    CONSTRAINT [UNIQUE_TemplateName] UNIQUE ([Name])
);
GO
