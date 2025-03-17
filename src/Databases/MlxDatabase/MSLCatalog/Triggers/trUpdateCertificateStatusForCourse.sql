CREATE TRIGGER [MSLCatalog].[TR_Course_AfterUpdate] ON [MSLCatalog].[Course] AFTER UPDATE
AS 
BEGIN
	DECLARE @CourseIDs TABLE(
		CourseID int
	)
	INSERT INTO @CourseIDs (CourseID)
	SELECT i.CourseID
		FROM INSERTED i JOIN DELETED d
			ON i.CourseID = d.CourseID
			AND (i.CourseName <> d.CourseName OR i.CertificateStatus <> d.CertificateStatus)
	IF EXISTS (SELECT 1 FROM @CourseIDs)
		BEGIN
			UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET CertificateStatus = 1 
				FROM [MSLCatalog].[LearnerCourseActivity] lca JOIN @CourseIDS courseids
					ON lca.CourseID = courseids.CourseID
		END
END