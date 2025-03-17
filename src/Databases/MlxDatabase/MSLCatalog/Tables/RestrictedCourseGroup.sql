CREATE TABLE [MSLCatalog].[RestrictedCourseGroup]
(
	[RestrictedCourseGroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
    [GroupID] INT NOT NULL, 
    [CourseID] INT NOT NULL, 
    [CreatedDateTime] DATETIME NOT NULL DEFAULT (getutcdate())
	CONSTRAINT [FK1_RestrictedCourseGroup_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
    CONSTRAINT [FK2_RestrictedCourseGroup_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID])  ON DELETE CASCADE,
	CONSTRAINT UC_RestrictedCourseGroup UNIQUE ([GroupID],[CourseID])
)
GO
CREATE CLUSTERED INDEX [CIdxRestrictedCourseGroup_GroupIDCourseID] ON  
 [MSLCatalog].[RestrictedCourseGroup]([GroupID],[CourseID])
GO
CREATE NONCLUSTERED INDEX [NCIdxRestrictedCourseGroup_GroupID] ON  
 [MSLCatalog].[RestrictedCourseGroup]([GroupID]);
GO
