CREATE TABLE [MSLCatalog].[CourseItems] (
	[CourseItemId]		INT IDENTITY(1,1)	NOT NULL,
    [CourseId]			INT 				NOT NULL,
	[DisplayOrder]		INT					NOT NULL,
	[IsPublished]		BIT					NOT NULL DEFAULT 0,
    [IsChild] BIT NOT NULL DEFAULT 0,
	[Uuid] UNIQUEIDENTIFIER NULL,
	CONSTRAINT [XPKCourseItems] PRIMARY KEY CLUSTERED ([CourseItemId]),
	CONSTRAINT [FK1_CourseItems_Course] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [Unique_CourseItems_CourseId_CourseItemId] UNIQUE NONCLUSTERED ([CourseId], [CourseItemId])
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseItems_IsPublished] ON  
 [MSLCatalog].[CourseItems] ([IsPublished])
GO