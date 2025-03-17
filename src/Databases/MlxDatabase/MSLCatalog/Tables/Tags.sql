CREATE TABLE [MSLCatalog].[Tags]
(
	[TagId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY , 
    [Name] varchar(50) NOT NULL
	CONSTRAINT [FK1_Tags_Unique] UNIQUE ([Name])
)
