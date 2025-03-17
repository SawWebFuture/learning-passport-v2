CREATE TABLE [MSLCatalog].[LearnerKCAnswers] (
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
    [QuestionId] INT NOT NULL, 
    [IsCorrect] BIT NOT NULL, 
	[Answer] nvarchar(1000) NULL,
	[CorrectAnswer] nvarchar(255) NOT NULL,
	[AddedTime] DateTime NOT NULL DEFAULT getutcdate(),
    [AnswerExplanation] NVARCHAR(4000) NULL, 
    [MigrationStatus] int NOT NULL DEFAULT(0),
    CONSTRAINT [PK_LearnerKCAnswers] PRIMARY KEY CLUSTERED ([CourseId], [UserId], [ModuleId], [QuestionId])
);
GO

CREATE NONCLUSTERED INDEX [nci_wi_LearnerKCAnswers_876A42E964BB48C6EF3271E97F0325CD] ON [MSLCatalog].[LearnerKCAnswers] ([ModuleId], [UserId], [QuestionId]) INCLUDE ([Answer], [AnswerExplanation], [IsCorrect]) WITH (ONLINE = ON)

go

CREATE NONCLUSTERED INDEX IX_MigrationIndex 
    ON MSLCatalog.LearnerKCAnswers (MigrationStatus);
