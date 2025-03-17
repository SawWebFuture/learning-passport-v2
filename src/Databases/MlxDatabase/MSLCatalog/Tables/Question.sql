CREATE TABLE [MSLCatalog].[Question] (
    [QuestionId]         INT IDENTITY(1,1)			   NOT NULL,
    [AuthorId]           INT		   NOT NULL,
    [QuestionTypeId]     INT		   NOT NULL,
    [IsActive]           BIT		   NOT NULL,
    [IsPrivate]          BIT		   NOT NULL,
    [CategoryId]         INT           NULL,
    [CreateDatetime]     DATETIME      NOT NULL,
    [QuestionContent]    NVARCHAR(MAX)		   NOT NULL,
    [Answer]			 NVARCHAR(MAX)		   NOT NULL,
	[AnswerOptions]      NVARCHAR(MAX)		   NOT NULL,
	[AnswerComments]     NVARCHAR(MAX)         NOT NULL,
	[ErrorReported]		 BIT DEFAULT 0,
	[ErrorReportExplanation] NVARCHAR(MAX),
	[UsageCount]		 INT		   NOT NULL DEFAULT 0,    

    [IsShuffleAnswers] BIT NOT NULL DEFAULT 0, 
    [Weightage] FLOAT NOT NULL DEFAULT 1, 
    [Uuid] UNIQUEIDENTIFIER NULL, 
    [AdditionalInfo] NVARCHAR(MAX) NULL,
    CONSTRAINT [XPKQuestion] PRIMARY KEY CLUSTERED ([QuestionID] ASC),
    CONSTRAINT [FK1_Question_AuthorID] FOREIGN KEY ([AuthorID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [QUESTION_Uuid] ON
 [MSLCatalog].[Question]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO