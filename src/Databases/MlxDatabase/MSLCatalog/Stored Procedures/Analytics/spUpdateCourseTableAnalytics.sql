CREATE PROCEDURE [MSLCatalog].[spUpdateCourseTableAnalytics]
AS
BEGIN
	SET NOCOUNT ON
	-- Get total user count for auto-enrolled courses
	DECLARE @totalUserCount INT
	SELECT @totalUserCount = COUNT(*) FROM MSLCatalog.MLXUser where UserID > 0 AND ObjectType = 0

	-- Creating temp table with clustered index to hold new course table analytics data
	CREATE TABLE #CourseAnalytics
	(
		CourseId INT,
		NumCourseEnrollments INT,
		NumCourseCompletions INT
	)

	CREATE CLUSTERED INDEX [CIdx_CA_CourseId] ON #CourseAnalytics (CourseId)

	-- Populating zeros for child courses
	INSERT INTO #CourseAnalytics (CourseId, NumCourseEnrollments, NumCourseCompletions)
		SELECT CourseID, 0, 0
		FROM MSLCatalog.Course
		WHERE CourseID <> ParentCourseId

	INSERT INTO #CourseAnalytics (CourseId, NumCourseEnrollments, NumCourseCompletions)
	-- Populating enrollments and completions for auto-enrolled parent courses
		SELECT C.ParentCourseId, @totalUserCount, COUNT(LCA.UserID)
		FROM MSLCatalog.Course C
			LEFT JOIN MSLCatalog.LearnerCourseActivity LCA ON C.CourseID = LCA.CourseID AND LCA.CompletionStatus = 1
		WHERE C.CourseRegistrationFlow = 1
		GROUP BY C.ParentCourseId
		UNION ALL
	-- Populating enrollments and completions for remaining parent courses
		SELECT C.ParentCourseId, COUNT(DISTINCT CU.UserId), COUNT(DISTINCT LCA.UserId)
		FROM MSLCatalog.Course C
			INNER JOIN MSLCatalog.CourseUsers CU ON C.ParentCourseId = CU.CourseID
			LEFT JOIN MSLCatalog.LearnerCourseActivity LCA ON C.CourseID = LCA.CourseID AND CU.UserId = LCA.UserID AND LCA.CompletionStatus = 1
		WHERE C.CourseRegistrationFlow <> 1
		GROUP BY C.ParentCourseId

	-- Updating computed data in main Course table
	UPDATE MSLCatalog.Course
	SET Course.NumCourseEnrollments = ISNULL(CourseCompletions.NumCourseEnrollments, 0),
		Course.NumCourseCompletions = ISNULL(CourseCompletions.NumCourseCompletions, 0)
	FROM (SELECT C.CourseID, CA.NumCourseEnrollments, CA.NumCourseCompletions
			FROM MSLCatalog.Course C
			LEFT JOIN #CourseAnalytics CA ON C.CourseID = CA.CourseId) AS CourseCompletions
	WHERE Course.CourseID = CourseCompletions.CourseID

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateCourseTableAnalytics] TO [MLXSQLService]
    AS [MLXOwner];
GO