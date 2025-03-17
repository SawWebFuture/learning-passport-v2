/* This SP is used to assign courses to a group's users */
CREATE PROCEDURE [MSLCatalog].[spAssignCoursesToGroupUsers]
	@LoggedInId INT, 
	@CourseIdsToBeAssigned NVARCHAR(max),
	@GroupId INT
AS
BEGIN         
BEGIN TRY

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Assign Course to Group Users', 'CourseIdsToBeAssigned', @CourseIdsToBeAssigned, 'GroupId', @GroupId, null, null, null, @LogId OUT       

	DECLARE @CourseIds_Table TABLE  (Course_ID INT) 
	INSERT INTO @CourseIds_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAssigned, ',')

	DECLARE @BatchSize int = 10000
	DECLARE @UserIds TABLE (UserId INT)
	CREATE TABLE #batchIds (UserId INT UNIQUE CLUSTERED)
	INSERT INTO @UserIds
	SELECT UserId FROM [MSLCatalog].[GroupUser] WHERE GroupID = @GroupId
	
	WHILE EXISTS (SELECT 1 FROM @UserIds)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @UserIds
		OUTPUT deleted.UserId INTO #batchIds

		--Inserting Course User mapping
		INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
		SELECT CIT.Course_ID, U.UserId, GETUTCDATE()
		FROM @CourseIds_Table CIT
		JOIN [MSLCatalog].[Course] C
		ON CIT.Course_ID = C.CourseID AND C.CourseRegistrationFlow <> 1
		CROSS JOIN #batchIds U 
		LEFT JOIN [MSLCatalog].[CourseUsers] CU
		ON CIT.Course_ID = CU.CourseId AND CU.UserId = U.UserId
		WHERE CU.UserId IS NULL AND CU.CourseId IS NULL

		TRUNCATE TABLE #batchIds;
		WAITFOR DELAY '00:00:04.000'
	END
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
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
    ON OBJECT::[MSLCatalog].[spAssignCoursesToGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];