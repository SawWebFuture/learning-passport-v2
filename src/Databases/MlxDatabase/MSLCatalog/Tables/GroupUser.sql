CREATE TABLE [MSLCatalog].[GroupUser]
(
	[GroupUserID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupID] INT NOT NULL , 
    [UserId] INT NOT NULL, 
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_GroupUser_CreateDate]  DEFAULT (getutcdate()),
	[CreatedBy] INT NOT NULL,
	CONSTRAINT [FK1_GroupUser_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupId])  ON DELETE CASCADE,
	CONSTRAINT [FK2_GroupUser_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
	CONSTRAINT [FK3_GroupUser_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT UC_GroupUser UNIQUE ([GroupID],[UserId])
)
GO
CREATE CLUSTERED INDEX [CIdxGroupUser_GroupIDUserId] ON  
 [MSLCatalog].[GroupUser]([GroupID],[UserId])
GO
CREATE NONCLUSTERED INDEX [NCIdxGroupUser_UserId] ON  
 [MSLCatalog].[GroupUser]([UserId]);
GO
CREATE INDEX [GroupUser_CreatedBy_Index] ON
 [MSLCatalog].[GroupUser](CreatedBy);
GO
