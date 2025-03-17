/* This SP is used to add a group admin */
CREATE PROCEDURE [MSLCatalog].[spImportUsersIntoGroup]
	@groupId INT,
	@input XML,
	@byUserId INT,
    @organizationId INT = 1
AS 
BEGIN
BEGIN TRY
  BEGIN TRANSACTION;
-- Audit the attempt
	DECLARE @auditLogId INT
	DECLARE @xmlString NVARCHAR(max) = CAST(@input AS NVARCHAR(max));
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Import Users from CSV', 'CSV Content', @xmlString, 'groupId', @groupId, null, null, null, @auditLogId OUT

	-- temp table to store user ids generated/ imported
	CREATE TABLE #UserIdTbl  (
		UserToAdd INT
	)

	EXEC MSLCatalog.spAddOrUpdateUsers @input, @byUserId, @organizationId

	 -- Insert into GroupUser table
    INSERT INTO MSLCatalog.GroupUser(GroupID, UserId, CreatedBy)
    SELECT DISTINCT @groupId, UU.UserToAdd, @byUserId
    FROM #UserIdTbl UU
    LEFT JOIN 
    [MSLCatalog].[GroupUser] GU
    ON UU.UserToAdd = GU.UserId AND GU.GroupID = @groupId
    WHERE GU.UserId IS NULL

    --Insert into CourseUser table

    DECLARE @CourseUserGroup TABLE (
	CourseId INT,
    UserId INT
    );

    INSERT INTO @CourseUserGroup(CourseId, UserId)
    SELECT DISTINCT CG.CourseId, UU.UserToAdd
    FROM [MSLCatalog].[CourseGroup] CG
    INNER JOIN [MSLCatalog].[Course] C
    ON CG.CourseId = C.CourseID AND C.CourseRegistrationFlow <> 1
    CROSS JOIN #UserIdTbl UU
    WHERE CG.GroupID = @groupId

    INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId)
    SELECT DISTINCT CUG.CourseId, CUG.UserId
    FROM @CourseUserGroup CUG
    LEFT JOIN
    [MSLCatalog].[CourseUsers] CU
    ON CUG.CourseId = CU.CourseId AND CUG.UserId = CU.UserId
    WHERE CU.UserId IS NULL AND CU.CourseId IS NULL


	DECLARE @CourseIdsToBeUpdated VARCHAR(MAX)
	SELECT @CourseIdsToBeUpdated = COALESCE(@CourseIdsToBeUpdated+',' ,'') + cast([CourseId] AS NVARCHAR(max))
	FROM [MSLCatalog].[CourseGroup] WHERE [GroupID] = @groupId

    --Insert into LearningPathUserActivity table

    DECLARE @LearningPathUserGroup TABLE (
	LearningPathID INT,
    UserID INT
    );

    INSERT INTO @LearningPathUserGroup(LearningPathID, UserID)
    SELECT DISTINCT LPGA.LearningPathID, UU.UserToAdd
    FROM [MSLCatalog].[LearningPathGroupAssignment] LPGA
    CROSS JOIN
    #UserIdTbl UU
    WHERE LPGA.GroupID = @groupId

    INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
    SELECT DISTINCT LPUG.LearningPathID, LPUG.UserID, 0
    FROM @LearningPathUserGroup LPUG
    LEFT JOIN
    [MSLCatalog].[LearningPathUserActivity] LPUA
    ON LPUG.LearningPathID = LPUA.LearningPathID AND LPUG.UserID = LPUA.UserID
    WHERE LPUA.UserID IS NULL AND LPUA.LearningPathID IS NULL	
	
	DROP TABLE IF EXISTS #UserIdTbl
	COMMIT TRANSACTION;
    RETURN 0

END TRY
	BEGIN CATCH
		DROP TABLE IF EXISTS #UserIdTbl
		ROLLBACK TRANSACTION; 
		EXEC MSLCatalog.spRethrowError;
		RETURN -1
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spImportUsersIntoGroup] TO [MLXSQLService]
    AS [MLXOwner];
