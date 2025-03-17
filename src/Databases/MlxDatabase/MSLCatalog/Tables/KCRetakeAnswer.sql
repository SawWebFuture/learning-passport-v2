CREATE TABLE [MSLCatalog].[KCRetakeAnswer] (
	[RetakeId] INT NOT NULL,
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
    [QuestionId] INT NOT NULL, 
    [IsCorrect] BIT NOT NULL, 
	[Answer] nvarchar(1000) NULL,
	[CorrectAnswer] nvarchar(255) NOT NULL,
	[AddedTime] DateTime NOT NULL DEFAULT getutcdate(),
    [AnswerExplanation] NVARCHAR(4000) NULL, 
    CONSTRAINT [PK_KCRetakeAnswer] PRIMARY KEY CLUSTERED ([RetakeId], [CourseId], [UserId], [ModuleId], [QuestionId])
);
GO