CREATE TABLE [MSLCatalog].[CourseStatus] (
    [CourseStatusID]   SMALLINT       IDENTITY (1, 1) NOT NULL,
    [CourseStatusName] NVARCHAR (50)  NOT NULL,
    [CourseStatusDesc] NVARCHAR (100) NULL,
    [CreateDatetime]   DATETIME       NOT NULL,
    [ChangeDatetime]   DATETIME       NOT NULL,
    [CreatedBy]        NVARCHAR (40)  NOT NULL,
    [UpdatedBy]        NVARCHAR (40)  NOT NULL,
    CONSTRAINT [XPKCourseStatus] PRIMARY KEY CLUSTERED ([CourseStatusID] ASC),
    CONSTRAINT [XAK1CourseStatus] UNIQUE NONCLUSTERED ([CourseStatusName] ASC)
);

