CREATE TABLE [MSLCatalog].[LearnerToExamMap]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [UserId] INT NOT NULL, 
    [CourseId] INT NOT NULL, 
    [KCId] INT NOT NULL, 
    [ExamId] INT NOT NULL
)
