CREATE TABLE [MSLCatalog].[AsyncJobProgress]
(
	[JobId] 				UNIQUEIDENTIFIER 	NOT NULL,
	[JobType] 				INT 				NOT NULL,
	[Progress] 				FLOAT				NOT NULL	 DEFAULT 0.0,
	[JobStatus]		  		TINYINT 			CONSTRAINT [DEFAULT_VALUE_SUBMITTED] DEFAULT ((0)) NOT NULL,
	[CreateDateTime] 		DATETIME 			NOT NULL DEFAULT (getutcdate()),
	[LastUpdateDateTime] 	DATETIME			NOT NULL DEFAULT (getutcdate()),
	[CompletionDateTime] 	DATETIME			NULL,
    [Metadata] 		 		NVARCHAR(MAX) 		NULL,	
	[TrackingId] 			UNIQUEIDENTIFIER 	NULL,

    CONSTRAINT [XPKAsyncJobProgress] PRIMARY KEY NONCLUSTERED ([JobID]),
);
GO
CREATE CLUSTERED INDEX [CIDX_AsyncJobProgress_CreateDateTime] 
ON [MSLCatalog].[AsyncJobProgress] ([CreateDateTime]);
GO
CREATE NONCLUSTERED INDEX [NCIdx_AsyncJobProgress_JobType] ON  
 [MSLCatalog].[AsyncJobProgress]([JobType]);
GO
CREATE NONCLUSTERED INDEX [NCIdx_AsyncJobProgress_TrackingId]
ON [MSLCatalog].AsyncJobProgress([TrackingId])
GO