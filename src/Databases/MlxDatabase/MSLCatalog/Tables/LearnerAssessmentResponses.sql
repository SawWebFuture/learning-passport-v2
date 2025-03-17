CREATE TABLE [MSLCatalog].[LearnerAssessmentResponses]
(
	[UserId] INT NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
	[Answer] NVARCHAR(MAX) NULL,
	[MigratedTime] DateTime NOT NULL DEFAULT '2000-01-01 12:00:00',
	[AddedTime] DateTime NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_LearnerAssessmentResponses] PRIMARY KEY CLUSTERED ([UserId], [CourseId], [ModuleId])
);
GO