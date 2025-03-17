CREATE TABLE [MSLCatalog].[QuestionTags]
(
	[Id]	INT IDENTITY (1,1) NOT NULL,
    [QuestionId] INT NOT NULL, 
    [TagId] INT NOT NULL, 
	CONSTRAINT [FK1_QuestionTags_Question] FOREIGN KEY ([QuestionId]) REFERENCES [MSLCatalog].[Question] ([QuestionId]),
	CONSTRAINT [FK1_QuestionTags_Tag] FOREIGN KEY ([TagId]) REFERENCES [MSLCatalog].[Tags] ([TagId]), 
    CONSTRAINT [PK_QuestionTags] PRIMARY KEY ([Id]),
	CONSTRAINT [FK1_QuestionTags_Unique] UNIQUE ([QuestionId],[TagId])
)
