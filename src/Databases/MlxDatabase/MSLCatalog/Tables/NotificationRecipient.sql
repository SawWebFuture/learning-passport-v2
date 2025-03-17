CREATE TABLE [MSLCatalog].[NotificationRecipient]
(
	[NotificationRecipientId] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[NotificationId] INT NOT NULL,
	[UserId] INT NOT NULL,
	[Status] TINYINT NOT NULL,
	[CreateDateTime] datetime NOT NULL DEFAULT (getutcdate()),
	CONSTRAINT [FK1_NotificationRecipient_NotificationId] FOREIGN KEY ([NotificationId]) REFERENCES [MSLCatalog].[Notification] ([NotificationId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_NotificationRecipient_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,  
	CONSTRAINT [UNIQUE_NotificationId_UserId]
	UNIQUE ([NotificationId], [UserId]),
);
GO

CREATE CLUSTERED INDEX [CIdx_NotificationId_UserId] ON
 [MSLCatalog].[NotificationRecipient]([UserId], [NotificationId] ASC);
GO

/* Non clustered index on User, Status, Notification for faster querying based on userid, status and notificationid */
CREATE NONCLUSTERED INDEX [NonClusteredIdx_User_Status_NotificationRecipient] ON  
 [MSLCatalog].[NotificationRecipient]([UserId], [Status], [NotificationId] ASC)
GO