CREATE TABLE [MSLCatalog].[OrganizationConfig]
(
	[OrganizationID] INT NOT NULL PRIMARY KEY, 
    [OrganizationCode] VARCHAR(MAX) NOT NULL, 
    [Settings] VARCHAR(MAX) NOT NULL, 
	[Idp] VARCHAR(MAX) NOT NULL, 
	[CustomProfileFields] NVARCHAR(MAX),
	[CustomProfileFieldsMigrated] BIT NOT NULL DEFAULT 0,
	[Version]	NVARCHAR(MAX) NULL,
	CONSTRAINT [Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 ),
	CONSTRAINT [CustomProfileFields for OrganizationConfig must be JSON]
	CHECK ( ISJSON(CustomProfileFields) = NULL OR ISJSON(CustomProfileFields)>0 ),  
    CONSTRAINT [FK_OrganizationConfig_ToOrganization] FOREIGN KEY ([OrganizationID]) REFERENCES [MSLCatalog].[Organization]([OrganizationID]) ON DELETE CASCADE 
)
