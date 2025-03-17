
/* Course Table Pre Migration Work */
IF OBJECT_ID('MSLCatalog.Course') IS NOT NULL
BEGIN
    IF NOT EXISTS(SELECT 1 FROM sys.columns 
                        WHERE Name = N'IsPublished' AND Object_ID = Object_ID(N'MSLCatalog.Course'))
    BEGIN
		ALTER TABLE [MSLCatalog].[Course]
		ADD IsPublished BIT NOT NULL DEFAULT 0
    END
END
GO

/*Lesson Table Pre Migration Work*/
IF OBJECT_ID('MSLCatalog.Lesson') IS NOT NULL
BEGIN
    IF NOT EXISTS(SELECT 1 FROM sys.columns 
                        WHERE Name = N'CourseItemId' AND Object_ID = Object_ID(N'MSLCatalog.Lesson'))
    BEGIN
        ALTER TABLE [MSLCatalog].[Lesson]
        ADD CourseItemId INT NULL
    END
END
GO

/*Quiz Table Pre Migration Work*/
IF OBJECT_ID('MSLCatalog.KC') IS NOT NULL
BEGIN
    IF NOT EXISTS(SELECT 1 FROM sys.columns 
						WHERE Name = N'CourseItemId' AND Object_ID = Object_ID(N'MSLCatalog.KC'))
    BEGIN
        ALTER TABLE [MSLCatalog].[KC]
        ADD CourseItemId INT NULL
    END
END
GO

/*LearnerModuleProgress Table Pre Migration Work*/
IF OBJECT_ID('MSLCatalog.LearnerModuleProgress') IS NOT NULL
BEGIN
	IF NOT EXISTS(SELECT 1 FROM sys.columns 
					WHERE Name = N'CourseItemId' AND Object_ID = Object_ID(N'MSLCatalog.LearnerModuleProgress'))
	BEGIN
		ALTER TABLE [MSLCatalog].[LearnerModuleProgress]
		ADD CourseItemId INT NULL 
	END
END
GO
