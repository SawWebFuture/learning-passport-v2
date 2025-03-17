CREATE TABLE [MSLCatalog].[CourseLesson] (
    [CourseModuleID]     INT            NOT NULL,
    [LessonSequenceID]   SMALLINT       NOT NULL,
    [LessonName]         NVARCHAR (MAX) NOT NULL,
    [CreatedBy]          NVARCHAR (40)  NOT NULL,
    [UpdatedBy]          NVARCHAR (40)  NOT NULL,
    [CreateDatetime]     DATETIME       NOT NULL,
    [ChangeDatetime]     DATETIME       NOT NULL,
    [IsSoftDeleted]      BIT            NULL,
    [CourseLessonID]     INT            IDENTITY (1, 1) NOT NULL,
    [LessonDuration]     DECIMAL (5, 2) NULL,
    [LessonDurationUnit] NVARCHAR (10)  NULL,
    CONSTRAINT [XPKCourseModuleLesson] PRIMARY KEY CLUSTERED ([CourseLessonID] ASC),
    CONSTRAINT [FK1_CourseModule_CourseModLesson] FOREIGN KEY ([CourseModuleID]) REFERENCES [MSLCatalog].[CourseModule] ([CourseModuleID])
);

