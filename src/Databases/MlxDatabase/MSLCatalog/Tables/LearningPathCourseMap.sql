CREATE TABLE [MSLCatalog].[LearningPathCourseMap] (
    [LearningPathCourseMapID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [CourseID]         			INT NOT NULL,
	[DisplayOrder]				INT NOT NULL,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathCourseMap] PRIMARY KEY CLUSTERED ([LearningPathCourseMapID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT, 
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathCourseMap_LearningPathId_CourseId] ON  
[MSLCatalog].[LearningPathCourseMap] ([LearningPathID], [CourseId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathCourseMap_CourseId] ON  
[MSLCatalog].[LearningPathCourseMap] ([CourseId])
GO
