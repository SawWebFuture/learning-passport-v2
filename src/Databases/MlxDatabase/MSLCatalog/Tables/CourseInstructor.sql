CREATE TABLE [MSLCatalog].[CourseInstructors] (
	[CourseId]			INT 				NOT NULL,
	[InstructorEmailId]			VARCHAR(255) 				NOT NULL,
	[CreatedDate] DATETIME NOT NULL DEFAULT getdate(), 
    [CreatedBy] VARCHAR(50) NOT NULL DEFAULT '-1', 
    CONSTRAINT [XPK2CourseInstructors] PRIMARY KEY CLUSTERED ([CourseId] ASC, [InstructorEmailId] ASC),
	CONSTRAINT [FK2_CourseInstructors_CourseId] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID])
);
GO