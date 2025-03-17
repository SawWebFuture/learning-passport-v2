/* This SP is used to remove entry from CourseUsers, LearnerCourseActivity, LearnerModuleProgress, LearnerAssessmentResponses table where there is a mismatch between user & course's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationCourseUserActivity]
	@BatchSize INT,
	@IsGlobalContentEnabled BIT
AS
BEGIN         
BEGIN TRY

	DECLARE @CourseMembership TABLE (CourseID INT, UserID INT)
	CREATE TABLE #batchEntries (CourseID INT, UserID INT)
	
	INSERT INTO @CourseMembership
	SELECT cu.CourseId, cu.UserId from [MSLCatalog].[Course] c
	JOIN [MSLCatalog].[CourseUsers] cu ON (@IsGlobalContentEnabled = 0 OR (@IsGlobalContentEnabled = 1 AND c.OrgId!= 1)) AND c.CourseID = cu.CourseId
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = cu.UserId
	WHERE c.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @CourseMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @CourseMembership
		OUTPUT deleted.CourseID, deleted.UserID INTO #batchEntries
		
		DELETE cu FROM [MSLCatalog].[CourseUsers] cu
		JOIN #batchEntries be ON be.UserID = cu.UserId AND be.CourseID = cu.CourseId
		
		TRUNCATE TABLE #batchEntries;
	END
	RETURN 0

END TRY
 BEGIN CATCH		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spOrgSanitizationCourseUserActivity] TO [MLXSQLService]
    AS [MLXOwner];