CREATE TABLE [MSLCatalog].[CourseModule] (
    [CourseModuleID]     INT            IDENTITY (1, 1) NOT NULL,
    [ModuleSequenceID]   SMALLINT       NOT NULL,
    [ModuleName]         NVARCHAR (500) NOT NULL,
    [ModuleDescription]  NVARCHAR (MAX) NULL,
    [OnModuleCompletion] NVARCHAR (MAX) NULL,
    [CreatedBy]          NVARCHAR (40)  NOT NULL,
    [UpdatedBy]          NVARCHAR (40)  NOT NULL,
    [CreateDatetime]     DATETIME       NOT NULL,
    [ChangeDatetime]     DATETIME       NOT NULL,
    [IsSoftDeleted]      BIT            NULL,
    [ModuleDuration]     DECIMAL (5, 2) NULL,
    [ModuleDurationUnit] NVARCHAR (10)  NULL,
    [CourseID]           INT            NULL,
    CONSTRAINT [XPKCourseModuleID] PRIMARY KEY CLUSTERED ([CourseModuleID] ASC),
    CONSTRAINT [FK1_Course_CourseModule] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]),
    CONSTRAINT [XAK1CourseModuleID] UNIQUE NONCLUSTERED ([ModuleSequenceID] ASC)
);



