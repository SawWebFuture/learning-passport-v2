CREATE PROCEDURE [MSLCatalog].[spGetModuleAnalytics]
	@offerId INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT C.CourseID AS ModuleId, C.CourseName AS ModuleName, C.NumPublishedLessons AS Lessons, C.NumPublishedKCs AS Quizzes,
    C.NumCourseEnrollments AS LearnersEnrolled, C.NumCourseCompletions AS LearnersCompleted,
    ROUND(CASE WHEN C.NumCourseEnrollments = 0 THEN 0.0 ELSE (CAST(C.NumCourseCompletions AS FLOAT)/C.NumCourseEnrollments)*100 END, 2) AS ModuleCompletion, C.ImportContentType
    FROM MSLCatalog.Course C
        INNER JOIN MSLCatalog.OfferProduct OP ON C.CourseID = OP.CourseID
    WHERE OP.OfferID = @offerId AND C.IsPublished = 1 AND C.ParentCourseId = C.CourseID
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetModuleAnalytics TO [MLXSQLService]
    AS [MLXOwner];
GO
