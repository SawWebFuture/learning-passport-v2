CREATE TABLE [MSLCatalog].[GlobalConfig]
(
	[GCId] INT NOT NULL PRIMARY KEY, 
    [Settings] VARCHAR(MAX) NOT NULL, 
	[Idp] VARCHAR(MAX) NOT NULL, 
	[Version]	NVARCHAR(MAX) NULL,
	CONSTRAINT [GlobalConfig Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 )
)
