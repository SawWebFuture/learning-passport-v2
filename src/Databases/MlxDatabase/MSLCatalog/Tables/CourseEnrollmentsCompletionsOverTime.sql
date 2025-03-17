 CREATE TABLE [MSLCatalog].[CourseEnrollmentsCompletionsOverTime](
	[CourseEnrollmentsCompletionsOverTimeID] [int] IDENTITY(1,1) NOT NULL,
	[CourseId] [int] NOT NULL,
	[NumOfCourseEnrollments] [bigint] NOT NULL default 0,
	[NumOfCourseCompletions] [bigint] NOT NULL default 0,
	[DateValue] [datetime] NOT NULL default GETUTCDate(),
 CONSTRAINT [XPKCourseEnrollmentsCompletionsOverTime] PRIMARY KEY NONCLUSTERED ([CourseEnrollmentsCompletionsOverTimeID] ASC),
 CONSTRAINT [CIdx_CourseEnrollmentsCompletions_CourseId_DateValue] UNIQUE CLUSTERED ([CourseId],[DateValue])
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseEnrollmentsCompletions_DateValue] ON  
[MSLCatalog].[CourseEnrollmentsCompletionsOverTime] ([DateValue])
GO