CREATE TABLE [MSLCatalog].[OfflineSyncTrack](

	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RequestId] [int] NOT NULL,
	[UniqueId] [uniqueidentifier] NOT NULL,
	[ContentTypeId] [int] NOT NULL,
	[SyncedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF))