CREATE TABLE [MSLCatalog].[GroupAdmin](
	[GroupAdminID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupId] INT NOT NULL,
	[AdminId] INT NOT NULL,
	[CreateDateTime] [datetime] NOT NULL CONSTRAINT [DF_GroupAdmin_AddedDate]  DEFAULT (getutcdate()),
	CONSTRAINT [FK1_GroupAdmin_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_GroupAdmin_AdminId] FOREIGN KEY ([AdminId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
	CONSTRAINT UC_GroupAdmin UNIQUE ([GroupId],[AdminId])
);
GO
CREATE CLUSTERED INDEX [CIdxGroupAdmin_GroupIDAdminId] ON  
 [MSLCatalog].[GroupAdmin]([GroupID],[AdminId])
GO
CREATE NONCLUSTERED INDEX [NCIdxGroupAdmin_AdminId] ON  
 [MSLCatalog].[GroupAdmin]([AdminId]);
GO