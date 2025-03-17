CREATE PROCEDURE MSLCatalog.spGetQuizAnalytics
    @CourseId INT
AS
BEGIN
    DECLARE @courseRegistrationFlow TINYINT = (SELECT CourseRegistrationFlow FROM MSLCatalog.Course WHERE CourseID = @CourseId)

    -- Creating TEMP table with required columns for Quiz analytics
    CREATE TABLE #QuizAnalytics
    (
    	KCId INT,
    	AverageQuizScore NVARCHAR(16),
    	Attempts INT
    )

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        INSERT INTO #QuizAnalytics (KCId, AverageQuizScore, Attempts)
            SELECT KC.KCId, CAST(ROUND(AVG(COALESCE(Score, 0)), 2) AS NVARCHAR(16)), COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[KC] KC ON CI.CourseItemId = KC.CourseItemId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.CourseId = C.CourseId AND LMP.CourseItemId = [KC].CourseItemId
            WHERE C.ParentCourseId = @CourseId
            GROUP BY KC.KCId
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        INSERT INTO #QuizAnalytics (KCId, AverageQuizScore, Attempts)
            SELECT KC.KCId, CAST(ROUND(AVG(COALESCE(Score, 0)), 2) AS NVARCHAR(16)), COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[KC] KC ON CI.CourseItemId = KC.CourseItemId
                INNER JOIN [MSLCatalog].[CourseUsers] CU ON C.ParentCourseId = CU.CourseId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = CU.UserId AND LMP.CourseId = C.CourseId AND LMP.CourseItemId = [KC].CourseItemId
            WHERE C.ParentCourseId = @CourseId
            GROUP BY KC.KCId

    SELECT KC.KCId, KC.Title AS QuizName, KC.TotalQuestions, KC.TotalScore, ISNULL(QA.Attempts, 0) AS Attempts,
    CASE
        WHEN QA.Attempts IS NULL THEN 'NOT ATTEMPTED'
        WHEN ((CAST(AverageQuizScore AS FLOAT)/TotalScore)*100> 66.67) THEN 'Easy'
        WHEN ((CAST(AverageQuizScore AS FLOAT)/TotalScore)*100> 33.33) THEN 'Medium'
        ELSE 'Hard'
    END AS QuizDifficulty,
    CASE
        WHEN QA.Attempts IS NULL THEN 'NOT ATTEMPTED'
        ELSE QA.AverageQuizScore
    END AS AverageScore
    FROM [MSLCatalog].[Course] C 
        INNER JOIN [MSLCatalog].[CourseItems] CI ON CI.CourseId = C.CourseID AND CI.IsPublished = 1
        INNER JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = CI.CourseItemId
        LEFT JOIN #QuizAnalytics QA ON QA.KCId = KC.KCId
    WHERE C.ParentCourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetQuizAnalytics TO [MLXSQLService]
    AS [MLXOwner];