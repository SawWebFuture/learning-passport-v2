CREATE TABLE [MSLCatalog].[PendingMigrations]
(
	[PendingMigrationId] INT IDENTITY(1, 1) NOT NULL,
	[TaskType] INT NOT NULL,
	[JobStatus] TINYINT DEFAULT 0 NOT NULL,
	[Offset] INT DEFAULT 0 NOT NULL,
	[LastProcessedBatch] INT DEFAULT 0 NOT NULL,
	[CreateDateTime] DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[ChangeDateTime] DATETIME DEFAULT GETUTCDATE() NOT NULL,

	CONSTRAINT [NCIdx_PK_PendingMigrations] PRIMARY KEY NONCLUSTERED ([PendingMigrationId] ASC),
	CONSTRAINT [Unique_TaskType_PendingMigrations] UNIQUE ([TaskType])
);
GO

CREATE CLUSTERED INDEX [CIdx_PendingMigrations_TaskType]
	ON [MSLCatalog].[PendingMigrations] ([TaskType] ASC, [JobStatus])
GO
