CREATE TABLE [MSLCatalog].[LearnerCourseActivity] (
    [UserID]                  INT           NOT NULL,
    [LearnerCourseActivityID] BIGINT        IDENTITY (1, 1) NOT NULL,
    [CompletionStatus]        TINYINT       NOT NULL DEFAULT 0,
    [CourseStartDatetime]     DATETIME      NULL,
    [CourseEndDatetime]       DATETIME      NULL,
    [CreateDatetime]          DATETIME      NOT NULL DEFAULT GETUTCDATE(),
    [ChangeDatetime]          DATETIME      NOT NULL DEFAULT GETUTCDATE(),
	[Score]					  FLOAT			NULL	 DEFAULT 0.0,
    [CourseID]                INT           NOT NULL,
    [CertificateUrl]		  NVARCHAR(2048) NULL, 
    [CertificateDate]		  DATETIME	    NULL, 
	[ExamScore]				  FLOAT				DEFAULT 0.0,
	[IsEligibleForCertificate] TINYINT CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_ELIGIBILITY] DEFAULT ((0)) NOT NULL,
	[CertificateStatus]		  TINYINT CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_DIRTY] DEFAULT ((0)) NOT NULL,
	[NumCompletedLessons]		  SMALLINT DEFAULT (0) NOT NULL,
	[NumCompletedKCs]			  SMALLINT DefAULT (0) NOT NULL,
	[LastLessonID]			  INT			NULL,
    CONSTRAINT [XPKLearnerCourseActivity] PRIMARY KEY NONCLUSTERED ([LearnerCourseActivityID] ASC),
    CONSTRAINT [FK1_Course_LearnerCourseActivity] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
    CONSTRAINT [FK1_Learner_LearnerCourseActivity] FOREIGN KEY ([UserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
    CONSTRAINT [Unique_LearnerCourseActivity_CourseId_UserId] UNIQUE ([CourseID],[UserID])
);
GO

CREATE NONCLUSTERED INDEX [IDXLearnerCourseActivity_UserID]
    ON [MSLCatalog].[LearnerCourseActivity]([UserID] ASC);
GO
CREATE CLUSTERED INDEX [CIDX_LearnerCourseActivity_UserID_CourseID] 
ON [MSLCatalog].[LearnerCourseActivity] ([UserID],[CourseID]);
GO
CREATE NONCLUSTERED INDEX [CIDX_LearnerCourseActivity_CourseID_CompletionStatus_UserID] 
ON [MSLCatalog].[LearnerCourseActivity] ([CourseID],[CompletionStatus],[UserID]);
GO
