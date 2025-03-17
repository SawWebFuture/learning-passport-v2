CREATE TABLE [MSLCatalog].[LearnerModuleProgress] (
    [LMPId]			 BIGINT IDENTITY(1,1)	NOT NULL,
	[UserId]		 INT					NOT NULL,
	[CourseId]		 INT					NOT NULL,
	[CourseItemId]   INT					NOT NULL,
    [IsComplete]     BIT					NULL, 
    [Score]		     FLOAT					NOT NULL DEFAULT 0.0, 
    [AddedDate]		 DATETIME				NOT NULL DEFAULT GETUTCDATE(), 
    [VideoProgressDuration]	INT				NULL, 
    [CompletedDate]	 DATETIME				NULL,
	[UserAttempts]   INT				    NOT NULL DEFAULT 1,
    [Metadata] 		 NVARCHAR(MAX) 			NULL
    CONSTRAINT [PK_LearnerModuleProgress] PRIMARY KEY NONCLUSTERED ([LMPId]),
    CONSTRAINT [FK1_LMP_User] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE CASCADE,
	CONSTRAINT [FK1_LMP_CourseItem_Course] FOREIGN KEY ([CourseId], [CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseId], [CourseItemId]) ON DELETE CASCADE,
	CONSTRAINT [Unique_LearnerModuleProgress_CourseItemId_UserId] UNIQUE ([CourseId], [CourseItemId],[UserId]),
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LMP_User] ON
 [MSLCatalog].[LearnerModuleProgress] ([UserId]) WITH (ONLINE = ON)
GO

CREATE CLUSTERED INDEX [CIdx_LMP_UserId_Course_CourseItem_IsComplete] ON
 [MSLCatalog].[LearnerModuleProgress] ([UserId], [CourseId], [CourseItemId], [IsComplete])
GO