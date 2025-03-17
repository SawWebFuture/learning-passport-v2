CREATE PROCEDURE [MSLCatalog].[spDeleteProgress]
    @contentId INT,
	@userIdentity NVARCHAR(256),
	@isLearningPath BIT,
	@byUserId INT,
	@errorCode INT = 0 OUT
AS
BEGIN
BEGIN TRY

	DECLARE @Courses_Table TABLE  (CourseID INT) 
	DECLARE @CoursesInLP_Table TABLE  (CourseID INT)  
	DECLARE @LearningPathsForUser_Table TABLE  (LearningPathID INT) 
	DECLARE @LearningPathsRecomputeProgress_Table TABLE  (LearningPathID INT) 
	DECLARE @auditLogId INT	
	DECLARE @userId INT;

	SET @userId = (
		SELECT UserID FROM [MSLCatalog].[MLXUser] WHERE EmailAddress = @userIdentity
	);

	IF @userId IS NULL 
	BEGIN
		SET @errorCode = 1430
		RETURN @errorCode
	END

	IF (@isLearningPath <> 0)
	BEGIN
		-- Audit the attempt

		EXEC [MSLCatalog].[spAddAuditLog] @byUserId, 'Delete Progress', 'LearningPathId', @contentId, 'UserIdentity [Progress to be Deleted]', @userId, null, null, null, @auditLogId OUT
		
		INSERT INTO @Courses_Table
		SELECT DISTINCT CourseID FROM [MSLCatalog].[LearningPathCourseMap] WHERE LearningPathID = @contentId;

		INSERT INTO @CoursesInLP_Table
		SELECT CourseID FROM @Courses_Table
	END
	ELSE
	BEGIN
		-- Audit the attempt

		EXEC [MSLCatalog].[spAddAuditLog] @byUserId, 'Delete Progress', 'CourseId', @contentId, 'UserIdentity [Progress to be Deleted]', @userId, null, null, null, @auditLogId OUT
		
		INSERT INTO @Courses_Table VALUES(@contentId);
	END

	INSERT INTO @LearningPathsForUser_Table
		SELECT DISTINCT LearningPathID FROM [MSLCatalog].[LearningPathUserActivity] WHERE UserID = @userId;

	IF (NOT EXISTS (SELECT 1 FROM @Courses_Table))  
	BEGIN
		SET @errorCode = 1460
		RETURN @errorCode
	END

	DECLARE @BatchSize int = 50

	CREATE TABLE #batchIds (CourseId int);
	CREATE CLUSTERED INDEX ix_batchIdIndex ON #batchIds (CourseId);

	WHILE EXISTS (SELECT 1 FROM @Courses_Table)
	BEGIN
		-- Starting batch transaction
		BEGIN TRANSACTION

		DELETE TOP(@BatchSize)
		FROM @Courses_Table
		OUTPUT deleted.CourseID INTO #batchIds

		DELETE LMP 
		FROM [MSLCatalog].[LearnerModuleProgress] AS LMP
		INNER JOIN #batchIds AS C
		ON C.CourseID = LMP.CourseId 
		WHERE UserId=@userId;

		DELETE LCA 
		FROM [MSLCatalog].[LearnerCourseActivity] AS LCA 
		INNER JOIN #batchIds AS C
		ON C.CourseID = LCA.CourseId 
		WHERE UserId=@userId;
	
		DELETE LAR 
		FROM [MSLCatalog].[LearnerAssessmentResponses] AS LAR
		INNER JOIN #batchIds AS C
		ON C.CourseID = LAR.CourseId 
		WHERE UserId=@userId;

		DELETE LKCA 
		FROM [MSLCatalog].[LearnerKCAnswers] AS LKCA 
		INNER JOIN #batchIds AS C
		ON C.CourseID = LKCA.CourseId 
		WHERE UserId=@userId;

		TRUNCATE TABLE #batchIds;

		-- Commiting batch transaction
		COMMIT TRANSACTION
	END

	-- Starting transaction for remaining tasks
	BEGIN TRANSACTION

	IF (@isLearningPath <> 0)
	BEGIN
		UPDATE [MSLCatalog].[LearningPathUserActivity] 
		SET CompletionStatus=0, CompletionDate=NULL, CertificateStatus=1, ChangeDatetime = GETUTCDATE()
		WHERE LearningPathID=@contentId and UserID=@userId;	

		-- Compute the list of learning paths whose progress needs to be recomputed
		INSERT INTO @LearningPathsRecomputeProgress_Table
		SELECT LPU_T.LearningPathID
		FROM @CoursesInLP_Table C_T 
		INNER JOIN MSLCatalog.LearningPathCourseMap LPCM
		ON C_T.CourseID = LPCM.CourseID
		INNER JOIN @LearningPathsForUser_Table LPU_T
		ON LPCM.LearningPathID = LPU_T.LearningPathID
	END
	ELSE
	BEGIN
		-- Compute the list of learning paths whose progress needs to be recomputed
		INSERT INTO @LearningPathsRecomputeProgress_Table
		SELECT LPU_T.LearningPathID
		FROM MSLCatalog.LearningPathCourseMap LPCM
		INNER JOIN @LearningPathsForUser_Table LPU_T
		ON LPCM.LearningPathID = LPU_T.LearningPathID
		WHERE LPCM.CourseID = @contentId
	END

	-- Recompute progress for learning paths
		update LPUA
		SET LPUA.CompletionStatus=0, LPUA.CompletionDate=NULL, LPUA.CertificateStatus=1, LPUA.ChangeDatetime = GETUTCDATE()
		FROM MSLCatalog.LearningPathUserActivity AS LPUA
		INNER JOIN @LearningPathsRecomputeProgress_Table LPRP_T
		ON LPUA.LearningPathID = LPRP_T.LearningPathID
		WHERE LPUA.UserID = @userId

	SET @errorCode = 0

	-- Commiting transaction for remaining tasks
	COMMIT TRANSACTION
	
END TRY
BEGIN CATCH
   		-- Audit failure
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE [MSLCatalog].[AuditLog] SET ErrorText = @error WHERE id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];

		RETURN -1	
END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteProgress] TO [MLXSQLService]
    AS [MLXOwner];


