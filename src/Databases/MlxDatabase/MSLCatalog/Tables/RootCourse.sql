CREATE TABLE [MSLCatalog].[RootCourse]
(
	[RootCourseID] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR(256) NULL, 
    [Description] TEXT NULL, 
    [IconFileUrl] NVARCHAR(2000) NULL, 
	[Curriculum] TEXT NULL, 
    [Authors] TEXT NULL, 
    [Duration] NVARCHAR(128) NOT NULL, 
    [CreateDatetime] DATETIME NOT NULL,
	CONSTRAINT [XPKRootCourse] PRIMARY KEY CLUSTERED ([RootCourseID] ASC),
    CONSTRAINT [XAK1RootCourse] UNIQUE NONCLUSTERED ([Name] ASC)
)
