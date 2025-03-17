/*
***[IMPORTANT]***
This table is the V2 of MSLCatalog.CourseUsers which will store only non-group assigned enrollments
Eventually, the MSLCatalog.CourseUsers table will be dropped and this will be the primary enrollment
mapping table. Until then, both this table and the MSLCatalog.CourseUsers table should be modified in
all modify paths (insert, delete) to maintain rollback compatibility.
*/

CREATE TABLE [MSLCatalog].[UserCourseEnrollments]
(
    [UserCourseEnrollmentId] INT IDENTITY(1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[CourseId] INT NOT NULL, 
    [UserId] INT NOT NULL, 
    [EnrollmentDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
	CONSTRAINT [FK_Course_UserCourseEnrollments_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_UserCourseEnrollments_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
    CONSTRAINT [Unique_UserCourseEnrollments_CourseIdUserId] UNIQUE ([CourseId], [UserId])
);
GO

CREATE CLUSTERED INDEX [CIdx_UserCourseEnrollments_CourseIdUserId] ON
    [MSLCatalog].[UserCourseEnrollments] ([CourseId], [UserId])
GO;

CREATE NONCLUSTERED INDEX [NCIdx_UserCourseEnrollments_UserId] ON  
    [MSLCatalog].[UserCourseEnrollments] ([UserId])
GO;