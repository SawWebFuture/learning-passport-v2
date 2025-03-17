CREATE TABLE [MSLCatalog].[GroupMapping]
(
	[GroupId]	INT				NOT NULL PRIMARY KEY, 
    [ObjectId]	NVARCHAR (256)	NOT NULL, 
	[TenantId]  NVARCHAR (256)  NULL,
    [Status]	TINYINT			NOT NULL,
	CONSTRAINT [FK1_GroupMapping_Group] FOREIGN KEY ([GroupId]) REFERENCES [MSLCatalog].[Group] ([GroupId]) ON DELETE CASCADE,  
	CONSTRAINT [UNIQUE_GroupMapping_ObjectId] UNIQUE ([ObjectId])
)
