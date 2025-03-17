CREATE TABLE [MSLCatalog].[LearningPathGroupAssignment] (
    [LearningPathGroupMapID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [GroupID]         			INT NOT NULL,	
	[AddedDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [AddedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathGroupAssignment] PRIMARY KEY CLUSTERED ([LearningPathGroupMapID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPathGroupMap_Addeded_By] FOREIGN KEY ([AddedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_MLXUser_LearningPathGroupMap_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_Group_LearningPathGroupMap_CourseID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathGroupMap_GroupId_LearningPathId] ON  
[MSLCatalog].[LearningPathGroupAssignment] ([GroupId], [LearningPathID])
GO
