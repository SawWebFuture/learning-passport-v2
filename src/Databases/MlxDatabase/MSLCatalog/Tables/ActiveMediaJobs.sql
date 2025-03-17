CREATE TABLE [MSLCatalog].[ActiveMediaJobs]
(
	[Id] INT IDENTITY(1,1) NOT NULL, 
    [AssetID] NVARCHAR(100) NOT NULL, 
    [JobId] NVARCHAR(100) NOT NULL, 
	[LessonId] INT NULL,
    [ThumbnailTaskProgress] FLOAT NOT NULL,
	[ThumbnailStatus] NVARCHAR(50) NULL,	
    [EncodingTaskProgress] FLOAT NOT NULL,
	[EncodingStatus] NVARCHAR(50) NULL,
	[ThumbnailTaskId] NVARCHAR(100) NOT NULL, 
    [EncodingTaskId] NVARCHAR(100) NOT NULL,
	[JobType] TINYINT NOT NULL DEFAULT 0,
	[LastUpdateDateTime] [datetime] NULL,
	[CreateDateTime] [datetime] NULL
    CONSTRAINT [XPKActiveMediaJobs] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_Lesson_Id] FOREIGN KEY ([LessonId]) REFERENCES [MSLCatalog].[Lesson] ([LessonId]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LessonId] ON  
[MSLCatalog].[ActiveMediaJobs] ([LessonId])
GO
