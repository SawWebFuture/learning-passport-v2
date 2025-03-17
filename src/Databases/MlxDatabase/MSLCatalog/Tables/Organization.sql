CREATE TABLE [MSLCatalog].[Organization] (
    [OrganizationID]           INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationName]         NVARCHAR (255) NOT NULL,
    [OrganizationDesc]         NVARCHAR (MAX) NULL,
    [CreateDatetime]           DATETIME       NOT NULL Default getdate(),
    [ChangeDatetime]           DATETIME       NOT NULL DEFAULT getdate(),
    [CreatedBy]                NVARCHAR (40)  NOT NULL DEFAULT '-1',
    [UpdatedBy]                NVARCHAR (40)  NOT NULL DEFAULT '-1',
    [Settings] VARCHAR(MAX), 
    [Url] NVARCHAR(1024) NULL, 
    [Logo] NVARCHAR(1024) NULL, 
    CONSTRAINT [XPKOrganization] PRIMARY KEY CLUSTERED ([OrganizationID] ASC),
    CONSTRAINT [UNIQUE_OrgName] UNIQUE ([OrganizationName]),
	CONSTRAINT [Organization Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 )
);

GO;




