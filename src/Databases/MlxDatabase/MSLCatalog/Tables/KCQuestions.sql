CREATE TABLE [MSLCatalog].[KCQuestion] (
    [KCQuestionId]       INT IDENTITY(1,1)	   NOT NULL,
    [KCId]               INT				   NOT NULL,
    [QuestionId]         INT				   NOT NULL,
    [DisplayOrder]       INT				   NOT NULL,
	
    CONSTRAINT [XPKKCQuestion] PRIMARY KEY NONCLUSTERED ([KCQuestionId] ASC),
    CONSTRAINT [FK1_KCQuestion_QuestionID] FOREIGN KEY ([QuestionId]) REFERENCES [MSLCatalog].[Question] ([QuestionId]) ON DELETE CASCADE,
    CONSTRAINT [FK1_KCQuestion_KCId] FOREIGN KEY ([KCId]) REFERENCES [MSLCatalog].[KC] ([KCId]) ON DELETE CASCADE,
	CONSTRAINT [Unique_KCQuestion_KCId_QuestionId] UNIQUE CLUSTERED ([KCId], [QuestionId])
);
GO

