CREATE PROCEDURE [MSLCatalog].[spDeleteUsersFromDB]
@AdminUserId INT, 
@UserIdToBeDeletedString VARCHAR(MAX)
AS
BEGIN
	-- Audit the attempt
	DECLARE @auditLogId INT
	EXEC MSLCatalog.spAddAuditLog @AdminUserId, 'Delete Users', 'UserId [Admin]', @adminUserId, 'UserId [User to be Deleted]', @UserIdToBeDeletedString, null, null, null, @auditLogId OUT

	DECLARE @roleTypeBitMaskList INT = 0
	
	IF (@AdminUserId = -51) -- -51 denotes the call is for Phone Auth Migration and Admin check needs to be skipped.  
	BEGIN  
		SET @roleTypeBitMaskList = 64  
	END  
	ELSE
	BEGIN
		SELECT @roleTypeBitMaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE userid = @AdminUserId
	END
	
	BEGIN TRY
		IF (@roleTypeBitMaskList & 64) = 64 -- is super admin?
		BEGIN
			DECLARE @Target_Table TABLE  (First_ID INT) ;
			INSERT INTO @Target_Table
			SELECT Value FROM MSLCatalog.FnSplit(@UserIdToBeDeletedString, ',');

			DECLARE @idColumn INT;
			SELECT @idColumn = MIN( First_ID ) FROM  @Target_Table

			WHILE @idColumn IS NOT NULL
			BEGIN
				DECLARE @userEmail NVARCHAR(255) = (SELECT EmailAddress FROM MSLCatalog.MLXUser WHERE UserID = @idColumn)
				DECLARE @DefaultUserId INT = -1

				-- Updating author/creator in these tables to the default user id
				UPDATE [MSLCatalog].[KC] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Lesson] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Question] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Group] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[GroupUser] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[Course] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[LearningPath] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[LearningPathCourseMap] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[Product] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[MLXUser] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[MLXUser] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;

				DELETE FROM [MSLCatalog].[LearnerKCAnswers] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[LearnerAssessmentResponses] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[KCRetake] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[KCRetakeAnswer] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[LearnerToExamMap] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[Referral] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[ReferralPoints] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[UserStatus] WHERE UserId = @idColumn

				DELETE FROM [MSLCatalog].[EventLog] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[SearchLog] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[NotificationRecipient] WHERE UserId = @idColumn

				DELETE FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @userEmail
				DELETE FROM MSLCatalog.OfferAdmins WHERE AdminEmailId = @userEmail
				DELETE FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @userEmail
				DELETE FROM MSLCatalog.GroupAdmin WHERE AdminId = @idColumn
				DELETE FROM [MSLCatalog].[LearningPathAdmin] WHERE @AdminUserId = @idColumn

				DELETE FROM [MSLCatalog].[LearnerModuleProgress] WHERE UserId = @idColumn
 
				DELETE FROM [MSLCatalog].[LearnerCourseActivity] WHERE UserID = @idColumn

				DELETE FROM [MSLCatalog].[LearningPathUserActivity] WHERE UserID = @idColumn
 
				DELETE FROM [MSLCatalog].[GroupUser] WHERE UserId = @idColumn
 
				DELETE FROM [MSLCatalog].[CourseUsers] WHERE UserId = @idColumn

				DELETE FROM [MSLCatalog].[UserCourseEnrollments] WHERE UserId = @idColumn;
 
				DELETE FROM [MSLCatalog].[MLXUser] WHERE [UserId] = @idColumn;

				SELECT @idColumn = MIN( First_ID ) FROM @Target_Table WHERE First_ID > @idColumn
			END
		END
		ELSE
		BEGIN
			RAISERROR (N'ERROR: SuperAdmin access required', 18, 1)
		END

		RETURN 0
	END TRY

	BEGIN CATCH
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
	
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1	
	END CATCH 
END
;
GO
GRANT EXECUTE
ON OBJECT::[MSLCatalog].[spDeleteUsersFromDB] TO [MLXSQLService]
AS [MLXOwner];