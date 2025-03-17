CREATE PROCEDURE MSLCatalog.spGetCourseProgressDetailReportForUser
    @CourseIdID INT,
	@UserId INT
AS
BEGIN
    --Getting child course with maximum completion percentage for this user
    DECLARE @courseId INT, @courseRegistrationFlow TINYINT
    SELECT TOP 1 @courseId = CCP.CourseId, @courseRegistrationFlow = CCP.CourseRegistrationFlow FROM
       (SELECT C.CourseId, C.CourseRegistrationFlow,
        CASE WHEN (C.NumPublishedLessons + C.NumPublishedKCs) > 0
        THEN
    	    CAST(COUNT(DISTINCT [LMP].LMPId) AS FLOAT) / (C.NumPublishedLessons + C.NumPublishedKCs) * 100
        ELSE
    	    CAST (0 AS FLOAT) END AS [CompletionPercentage]
        FROM MSLCatalog.Course C
            LEFT JOIN MSLCatalog.LearnerModuleProgress LMP
            ON LMP.UserId = @UserId AND C.CourseID = LMP.CourseId
        WHERE C.ParentCourseId = @CourseIdID
        GROUP BY C.CourseID, C.CourseRegistrationFlow, C.NumPublishedLessons, C.NumPublishedKCs) CCP
    ORDER BY CCP.CompletionPercentage DESC

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        SELECT CI.CourseItemId, COALESCE(KC.KCId, L.LessonId) AS ItemId, CI.DisplayOrder,
	    CAST(CASE WHEN KC.KCId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsKC, LMP.IsComplete, LMP.Score, COALESCE(KC.Title, L.Title) AS Title
        FROM [MSLCatalog].[Course] C
            INNER JOIN [MSLCatalog].[CourseItems] CI
            ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
            LEFT OUTER JOIN MSLCatalog.KC KC
            ON KC.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[Lesson] L
            ON L.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] LMP
            ON LMP.UserId = @UserId AND C.CourseId = LMP.CourseId AND CI.CourseItemId = LMP.CourseItemId
        WHERE C.CourseId = @courseId
        ORDER BY IsKC DESC, CI.DisplayOrder
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        SELECT CI.CourseItemId, COALESCE(KC.KCId, L.LessonId) AS ItemId, CI.DisplayOrder,
	    CAST(CASE WHEN KC.KCId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsKC, LMP.IsComplete, LMP.Score, COALESCE(KC.Title, L.Title) AS Title
        FROM [MSLCatalog].[Course] C
            INNER JOIN [MSLCatalog].[CourseItems] CI
            ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
            INNER JOIN [MSLCatalog].[CourseUsers] CU
            ON C.ParentCourseId = CU.CourseId AND CU.UserId = @UserId
            LEFT OUTER JOIN MSLCatalog.KC KC
            ON KC.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[Lesson] L
            ON L.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] LMP
            ON LMP.UserId = @UserId AND C.CourseId = LMP.CourseId AND CI.CourseItemId = LMP.CourseItemId
        WHERE C.CourseId = @courseId
        ORDER BY IsKC DESC, CI.DisplayOrder
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCourseProgressDetailReportForUser TO [MLXSQLService]
    AS [MLXOwner];
GO