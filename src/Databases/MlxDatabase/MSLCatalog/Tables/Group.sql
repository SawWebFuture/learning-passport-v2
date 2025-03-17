CREATE TABLE [MSLCatalog].[Group]
(
	[GroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY,
	[GroupName] NVARCHAR (255),
	[Description] NVARCHAR (255),
	[OrgId] INT CONSTRAINT [DEFAULT_GROUP_ORG_ID] DEFAULT ((1)) NOT NULL,
	[Rules] NVARCHAR(4000) NULL,
	[GroupType]	TINYINT	NOT NULL DEFAULT 0,
	[CreatedBy] INT NOT NULL,
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_Groups_CreateDate]  DEFAULT (getutcdate()),
	CONSTRAINT [FK2_Group_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_Group_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);
GO
CREATE NONCLUSTERED INDEX [NCIdx_Group_OrgId] ON  
 [MSLCatalog].[Group]([OrgId] ASC);
GO