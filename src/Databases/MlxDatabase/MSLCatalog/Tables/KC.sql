CREATE TABLE [MSLCatalog].[KC] (
    [KCId]					INT IDENTITY(1,1)	NOT NULL,
	[AuthorId]				INT					NOT NULL DEFAULT -1,
    [TotalScore]			INT					NOT NULL DEFAULT 0,
	[TotalQuestions]		INT					NOT NULL DEFAULT 0,
    [CreateDatetime]		DATETIME			NOT NULL DEFAULT GETUTCDATE(),
	[StartDatetime]			DATETIME			NOT NULL,
	[EndDatetime]			DATETIME			NOT NULL,
    [Title]					NVARCHAR(256)		NOT NULL,
	[Description]			NVARCHAR(1024)		NULL,
    [IsExamMode]			BIT					NULL DEFAULT 0, 
    [IsShuffleQuestions]	BIT					NOT NULL DEFAULT 0, 
	[MaxQuestionsOnShuffle] INT					NULL,
    [IsCertificationKc]		BIT					NOT NULL DEFAULT 0, 
    [IsAnswerCorrectnessHidden] BIT				NOT NULL DEFAULT 0, 
	[MessageOnQuizEnd]		NVARCHAR(1024)		NULL,
    [ReminderBeforeDays]	INT					NULL DEFAULT 0, 
    [IsSurvey]				BIT					NOT NULL DEFAULT 0,
	[CourseItemId]			INT					NOT NULL,
	[QuizType]				TINYINT				NOT NULL DEFAULT 0,
	[PassingPercent]		TINYINT				NOT NULL DEFAULT 0,
	[NumOfAttempts]			INT					NOT NULL DEFAULT 2147483647,
    [Uuid]                  UNIQUEIDENTIFIER    NULL,
    CONSTRAINT [XPKKC] PRIMARY KEY ([KCId] ASC),
    CONSTRAINT [FK1_KC_AuthorID] FOREIGN KEY ([AuthorId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE SET DEFAULT,
	CONSTRAINT [UNIQUE_KC_CourseItemId] UNIQUE ([CourseItemId]),
	CONSTRAINT [FK1_KC_CourseItems] FOREIGN KEY ([CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseItemId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [KC_Uuid] ON
 [MSLCatalog].[KC]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO