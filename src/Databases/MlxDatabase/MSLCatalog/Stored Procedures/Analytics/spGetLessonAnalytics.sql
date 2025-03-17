CREATE PROCEDURE MSLCatalog.spGetLessonAnalytics
    @CourseId INT
AS
BEGIN
    DECLARE @courseRegistrationFlow TINYINT = (SELECT CourseRegistrationFlow FROM MSLCatalog.Course WHERE CourseID = @CourseId)

    -- Creating TEMP table with required columns for Lesson analytics
    CREATE TABLE #LessonAnalytics
    (
    	LessonId INT,
    	NumberOfLearnersWhoCompletedLesson INT
    )

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        INSERT INTO #LessonAnalytics (LessonId, NumberOfLearnersWhoCompletedLesson)
            SELECT L.LessonId, COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[Lesson] L ON CI.CourseItemId = L.CourseItemId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.CourseId = C.CourseId AND LMP.CourseItemId = L.CourseItemId AND LMP.IsComplete = 1
            WHERE C.ParentCourseId = @CourseId
            GROUP BY L.LessonId
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        INSERT INTO #LessonAnalytics (LessonId, NumberOfLearnersWhoCompletedLesson)
            SELECT L.LessonId, COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C 
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[Lesson] L ON CI.CourseItemId = L.CourseItemId
                INNER JOIN [MSLCatalog].[CourseUsers] CU ON C.ParentCourseId = CU.CourseId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = CU.UserId AND LMP.CourseId = C.CourseId AND LMP.CourseItemId = L.CourseItemId AND LMP.IsComplete = 1
            WHERE C.ParentCourseId = @CourseId
            GROUP BY L.LessonId

    SELECT L.LessonId, L.Title AS LessonName, ISNULL(LA.NumberOfLearnersWhoCompletedLesson, 0) AS NumberOfLearnersWhoCompletedLesson
    FROM [MSLCatalog].[Course] C
        INNER JOIN [MSLCatalog].[CourseItems] CI ON CI.CourseId = C.CourseID AND CI.IsPublished = 1
        INNER JOIN [MSLCatalog].[Lesson] L ON L.CourseItemId = CI.CourseItemId
        LEFT JOIN #LessonAnalytics LA ON LA.LessonId = L.LessonId
    WHERE C.ParentCourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLessonAnalytics TO [MLXSQLService]
    AS [MLXOwner];