CREATE PROCEDURE MSLCatalog.spRemoveUserCourseAssignment
	@courseId INT,
	@userId INT,
	@byUserId INT,
	@retainUserProgress BIT = 0,
	@errorCode INT = 0 OUTPUT
AS
BEGIN
  SET NOCOUNT ON;
    
  BEGIN TRY
	DELETE MSLCatalog.CourseUsers WHERE CourseId = @courseId AND UserId = @userId;
	DELETE MSLCatalog.UserCourseEnrollments WHERE courseId = @courseId AND userId = @userId;

	-- deletes progress of user from the course that was deassigned
	IF (@retainUserProgress = 0)
	BEGIN
		DELETE MSLCatalog.LearnerModuleProgress WHERE CourseId = @courseId AND UserId = @userId
		DELETE MSLCatalog.LearnerCourseActivity WHERE CourseId = @courseId AND UserId = @userId
		DELETE MSLCatalog.LearnerAssessmentResponses WHERE CourseId = @courseId AND UserId = @userId
	END

	DECLARE @parentCourseId INT = (SELECT parentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId)

	-- Do deassignment of user from child courses if the user is deassigned from parent course
	IF @parentCourseId = @courseId
	BEGIN
		-- deletes progress from child courses if user is de-assigned from parent course
		IF (@retainUserProgress = 0)
		Begin
			DELETE LMP 
			FROM MSLCatalog.LearnerModuleProgress LMP
			INNER JOIN MSLCatalog.Course C
				ON LMP.CourseId = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LMP.UserId = @userId

			DELETE LCA 
			FROM MSLCatalog.LearnerCourseActivity LCA
			INNER JOIN MSLCatalog.Course C
				ON LCA.CourseID = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LCA.UserID = @userId

			DELETE LAR
			FROM MSLCatalog.LearnerAssessmentResponses LAR
			INNER JOIN MSLCatalog.Course C
				ON LAR.CourseID = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LAR.UserID = @userId
		END

	END
	SET @errorCode = 0;

  END TRY

  BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END;
GO

GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRemoveUserCourseAssignment TO [MLXSQLService]
    AS [MLXOwner];

