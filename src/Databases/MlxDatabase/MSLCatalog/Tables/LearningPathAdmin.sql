CREATE TABLE [MSLCatalog].[LearningPathAdmin] (
    [LearningPathAdminID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]        INT NOT NULL,
    [AdminUserID]         	INT NOT NULL,
    [AddedDateTime]         DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [AddedBy]               INT DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathAdmin] PRIMARY KEY CLUSTERED ([LearningPathAdminID] ASC),
	CONSTRAINT [FK_LearningPath_LearningPathAdmin_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_LearningPath_LearningPathAdmin_AdminUserID] FOREIGN KEY ([AdminUserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO