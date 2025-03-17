CREATE TABLE [MSLCatalog].[LearningPathUserActivity] (
    [LearningPathUserActivityID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [UserID]         			INT NOT NULL,
    [CompletionStatus]			TINYINT NOT NULL DEFAULT(0),
	[CompletionDate]			DATETIME DEFAULT NULL,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CertificateUrl]            NVARCHAR(2048) NULL, 
    [CertificateStatus] TINYINT NOT NULL DEFAULT (0),
	CONSTRAINT [XPKLearningPathUserActivity] PRIMARY KEY NONCLUSTERED ([LearningPathUserActivityID] ASC),
	CONSTRAINT [FK_LearningPath_LearningPathUserActivity_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_LearningPathUserActivity_CourseID] FOREIGN KEY ([UserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO

CREATE CLUSTERED INDEX [CIdx_LearningPathUserActivity_LearningPathId_UserId] ON  
[MSLCatalog].[LearningPathUserActivity] ([UserId], [LearningPathID])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_UserId] ON  
[MSLCatalog].[LearningPathUserActivity] ([UserId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_CompletionStatus] ON  
[MSLCatalog].[LearningPathUserActivity] ([CompletionStatus])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_CertificateStatus] ON  
[MSLCatalog].[LearningPathUserActivity] ([CertificateStatus])
GO