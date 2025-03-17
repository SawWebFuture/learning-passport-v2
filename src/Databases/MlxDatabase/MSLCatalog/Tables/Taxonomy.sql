CREATE TABLE [MSLCatalog].[Taxonomy]
(
	[TaxonomyId] INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
	[EnumType] NVARCHAR(128) NOT NULL,
	[EnumValue] NVARCHAR(128) NOT NULL,
	[Description] NVARCHAR(1024)
	CONSTRAINT [UNIQUE_EnumType_EnumValue]
	UNIQUE ([EnumType], [EnumValue])
);
GO

/* Non clustered index on EnumType, EnumValue for faster querying based on EnumType and EnumValue */
CREATE NONCLUSTERED INDEX [NonClusteredIdx_EnumType_EnumValue] ON  
 [MSLCatalog].[Taxonomy]([EnumType], [EnumValue] ASC)
GO