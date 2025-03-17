CREATE TABLE [MSLCatalog].[Notification]
(
	[NotificationId] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY,
	[Message] NVARCHAR (4000),
	[CreatedBy] INT NULL DEFAULT -1,
	[OrganizationId] INT NOT NULL,
	[DetailsJSON] NVARCHAR (max),
	[ActionLink] NVARCHAR(2048),
	[Action] TINYINT NOT NULL,
	[Entity] TINYINT NOT NULL,
	[Type] TINYINT NOT NULL,
	[CreateDateTime] datetime NOT NULL DEFAULT (getutcdate()),
	CONSTRAINT [FK1_Notification_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_Notification_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT,  
	CONSTRAINT [JSONFormatting_DetailsJSON]
	CHECK ( ISJSON(DetailsJSON) = NULL OR ISJSON(DetailsJSON)>0 ),
);
GO

/* Non clustered index on Organization for faster querying based on organization */
CREATE NONCLUSTERED INDEX [NCIdx_Notification_OrgId] ON  
 [MSLCatalog].[Notification]([OrganizationId], [NotificationId] ASC);
GO