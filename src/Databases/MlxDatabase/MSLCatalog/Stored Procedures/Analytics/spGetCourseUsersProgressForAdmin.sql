CREATE PROCEDURE MSLCatalog.spGetCourseUsersProgressForAdmin
    @courseId INT,
	@adminUserId int,
    @skipRows INT,
    @takeRows INT
AS
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @adminUserId, 'Get Course Learners Progress', 'Course Id', @courseId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse  @adminUserId, @courseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	IF OBJECT_ID('tempdb.MSLCatalog.#LearnersResult') IS NOT NULL DROP TABLE #LearnersResult
	CREATE TABLE #LearnersResult
	(
	  ModuleId int, ModuleName nvarchar(max), ParentCourseId int, ContentLanguage int, UserID int,  UserEmail nvarchar(max), UserImage nvarchar(max),CourseCompletionPercentage nvarchar(max), LessonsCompleted int, QuizzesCompleted int,  AverageScore nvarchar(max), CourseCompleted bit, LearnerName nvarchar(max)
	)

	INSERT INTO #LearnersResult exec [MSLCatalog].[spGetLearnersInCourseAnalytics] @courseId, @skipRows, @takeRows, NULL

	-- TODO: This select has SBM specific fields. FUTURE$ Refactor to accomodate selects specific to each deployment.
    SELECT C.CourseID, U.UserID, U.FirstName, U.LastName, U.EmailAddress, C.CourseName, U.CollegeId,
	    ISNULL(LR.LessonsCompleted, 0) AS LessonsCompleted,
		ISNULL(LR.QuizzesCompleted, 0) AS AssessmentsCompleted,
		LR.CourseCompletionPercentage AS ModuleCompletion,
		LR.AverageScore AS AverageScore,
		LCA.CourseEndDatetime As 'CourseEndDateTime',
		U.Phone,
		U.CreateDatetime as 'SiteRegistrationDate',
		LCA.CertificateDate as 'CertificateDate',
		LR.ContentLanguage AS ContentLanguage,
		LR.ParentCourseId AS ParentCourseId
    FROM MSLCatalog.MLXUser U
	INNER JOIN #LearnersResult LR ON U.UserID = LR.UserID
	INNER JOIN MSLCatalog.Course C ON C.CourseID = @courseId
    LEFT OUTER JOIN MSLCatalog.LearnerCourseActivity LCA ON (LCA.UserId = U.UserId and LCA.CourseId = C.CourseID)

	DROP TABLE #LearnersResult

	return 0
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCourseUsersProgressForAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO
