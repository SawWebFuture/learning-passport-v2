CREATE TABLE [MSLCatalog].[OrganizationConfigNew]
(
	[OrganizationID] INT NOT NULL PRIMARY KEY, 
	[CustomProfileFields] NVARCHAR(MAX),
	[CustomProfileFieldsV3] NVARCHAR(MAX),
	
    CONSTRAINT [CustomProfileFields for OrganizationConfigNew must be JSON]
	CHECK (ISJSON(CustomProfileFields) = NULL OR ISJSON(CustomProfileFields) > 0),
	
	CONSTRAINT [CustomProfileFieldsV3 for OrganizationConfigNew must be JSON]
	CHECK (ISJSON(CustomProfileFieldsV3) = NULL OR ISJSON(CustomProfileFieldsV3) > 0),

    CONSTRAINT [FK_OrganizationConfigNew_ToOrganization] FOREIGN KEY ([OrganizationID]) REFERENCES [MSLCatalog].[Organization]([OrganizationID]) ON DELETE CASCADE 
)