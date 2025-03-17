CREATE TABLE [MSLCatalog].[CourseGroup]
(
	[CourseGroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupID] INT NOT NULL , 
    [CourseId] INT NOT NULL, 
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_CourseGroup_AddedDate]  DEFAULT (getutcdate()),
    [Priority] INT NOT NULL DEFAULT 0, 
    CONSTRAINT [FK1_CourseGroup_UserGroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID])  ON DELETE CASCADE,
	CONSTRAINT [FK2_CourseGroup_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT UC_CourseGroup UNIQUE ([GroupID],[CourseId])
);
GO

CREATE CLUSTERED INDEX [CIdxCourseGroup_GroupIDCourseId] ON  
 [MSLCatalog].[CourseGroup]([GroupID],[CourseId])
GO

CREATE NONCLUSTERED INDEX [IdxCourseGroup_CourseId] ON  
 [MSLCatalog].[CourseGroup]([CourseId])
GO

CREATE NONCLUSTERED INDEX [IdxCourseGroup_Priority] ON
 [MSLCatalog].[CourseGroup]([Priority])
GO