/* This SP is used to add course user mapping for newly aded courses to learning path*/
CREATE PROCEDURE [MSLCatalog].[spAddCourseUserForLearningPath]
	@LoggedInId INT, 
	@CourseIdsToBeAdded NVARCHAR(max),
	@LearningPathId INT,
	@OrgId INT
AS
BEGIN         
BEGIN TRY

-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add Course Users for Learning Path', 'CourseIdsToBeAdded', @CourseIdsToBeAdded, 'LearningPathId', @LearningPathId, @OrgId, null, null, @LogId OUT       

	DECLARE @CourseId_Table TABLE (Course_ID INT)
	INSERT INTO @CourseId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAdded, ',')

	DECLARE @BatchSize int = 10000
	DECLARE @UserIds TABLE (UserId INT)
	CREATE TABLE #batchIds (UserId INT UNIQUE CLUSTERED)
	INSERT INTO @UserIds
	SELECT distinct UserId FROM [MSLCatalog].[LearningPathUserActivity] WHERE LearningPathId = @LearningPathId

	WHILE EXISTS (SELECT 1 FROM @UserIds)
	BEGIN
		-- Starting batch transaction
		BEGIN TRANSACTION

		DELETE TOP(@BatchSize)
		FROM @UserIds
		OUTPUT deleted.UserId INTO #batchIds

		--Inserting Course User mapping
		-- [todo: scaling] remove after march'23 release
		INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
		SELECT CIT.Course_ID, U.UserId, GETUTCDATE()
		FROM @CourseId_Table CIT
		JOIN [MSLCatalog].[Course] C
		ON CIT.Course_ID = C.CourseID AND C.CourseRegistrationFlow <> 1
		CROSS JOIN #batchIds U
		LEFT JOIN [MSLCatalog].[CourseUsers] CU
		ON CU.UserId = U.UserId AND CIT.Course_ID = CU.CourseId
		WHERE CU.UserId IS NULL AND CU.CourseId IS NULL

		-- inserting into UserCourseEnrollments for
		-- learning path enrollments which are admin enrolled
		INSERT INTO [MSLCatalog].[UserCourseEnrollments] (CourseId, UserId, EnrollmentDate)
		SELECT CIT.[Course_ID], U.UserId, GETUTCDATE()
		FROM @CourseId_Table AS CIT
		INNER JOIN [MSLCatalog].[Course] AS C
			ON CIT.[Course_ID] = C.[CourseId] AND C.[CourseRegistrationFlow] <> 1
		CROSS JOIN #batchIds AS U
		LEFT OUTER JOIN [MSLCatalog].[UserCourseEnrollments] AS UCE
			ON UCE.[CourseId] = U.[UserId] AND UCE.[CourseId] = CIT.[Course_ID]
		WHERE NOT EXISTS (
			SELECT 1
			FROM [MSLCatalog].[GroupUser] AS GU
			INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
				ON GU.[GroupId] = LPGA.[GroupId] AND GU.[UserId] = U.UserId AND LPGA.[LearningPathId] = @learningPathId
		) AND UCE.[CourseId] IS NULL AND UCE.[UserId] IS NULL;
		
		TRUNCATE TABLE #batchIds;
		WAITFOR DELAY '00:00:04.000'

		-- Commiting batch transaction
		COMMIT TRANSACTION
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
    ON OBJECT::[MSLCatalog].[spAddCourseUserForLearningPath] TO [MLXSQLService]
    AS [MLXOwner];