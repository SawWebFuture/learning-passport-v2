/* This SP is used to add Learning paths to a group's users*/
CREATE PROCEDURE [MSLCatalog].[spAssignLearningPathsToGroupUsers]
	@LoggedInId INT, 
	@LearningPathIds NVARCHAR(max),
	@GroupId INT,
	@OrgId INT
AS
BEGIN         
BEGIN TRY

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add Learning Paths To Group Users', 'LearningPathIds', @LearningPathIds, 'GroupId', @GroupId, @OrgId, null, null, @LogId OUT       

	DECLARE @LearningPathIdsTable TABLE  (LearningPathID INT) 
	INSERT INTO @LearningPathIdsTable
	SELECT Value FROM MSLCatalog.FnSplit(@LearningPathIds, ',')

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

		--Inserting Learning Path User mapping
		INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
		SELECT LPIT.LearningPathID, U.UserId, 0
		FROM
		@LearningPathIdsTable LPIT CROSS JOIN #batchIds U
		LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
		ON LPUA.UserID = U.UserId AND LPIT.LearningPathID = LPUA.LearningPathID
		WHERE LPUA.UserID IS NULL AND LPUA.LearningPathID IS NULL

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
    ON OBJECT::[MSLCatalog].[spAssignLearningPathsToGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];