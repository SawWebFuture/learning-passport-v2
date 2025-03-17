CREATE TABLE [MSLCatalog].EdgeDeviceContentSyncState(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DeviceName] [nvarchar](256) NOT NULL,
	[ContentId] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[UpdatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[IsContentSynced] [bit] NOT NULL DEFAULT 0,
	[RetryCount] [tinyint] NOT NULL DEFAULT 0
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY], 
    CONSTRAINT [FK_EdgeDeviceContentSyncState_ToOfflineContent_ContentId] FOREIGN KEY ([ContentId]) REFERENCES [MSLCatalog].[OfflineContent] ([ContentId]) 
)

GO

CREATE INDEX [IX_EdgeDeviceContentSyncState_DeviceName] ON [MSLCatalog].[EdgeDeviceContentSyncState] ([DeviceName])
