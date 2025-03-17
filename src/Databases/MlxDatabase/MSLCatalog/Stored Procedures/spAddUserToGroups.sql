/* This SP is used to add user to multiple groups, it maps user to groups and also maps user to courses associated with groups*/
CREATE PROCEDURE [MSLCatalog].[spAddUserToGroups]
	@LoggedInId int, 
	@GroupIdsList VARCHAR(max),
	@UserId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add User To Groups', 'GroupIdsToBeAdded', @GroupIdsList, 'UserId', @UserId, null, null, null, @LogId OUT

	DECLARE @GroupId_Table TABLE  (GROUP_ID INT) 
	INSERT INTO @GroupId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@GroupIdsList, ',')

	--Inserting User Group mapping
	insert into [MSLCatalog].[GroupUser](GroupID, UserId, CreatedBy)
	select GIT.GROUP_ID, @userId, @LoggedInId
	from
	@GroupId_Table GIT left join [MSLCatalog].[GroupUser] GU
	on GIT.GROUP_ID = GU.GroupId and GU.UserId = @UserId
	where GU.GroupID is null and GU.UserId is null

	--Inserting Course User mapping
	insert into [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
	select distinct(CG.CourseId), @UserId, GETUTCDATE()
	from
	@GroupId_Table GIT 
	join [MSLCatalog].[CourseGroup] CG 
	on GIT.GROUP_ID = CG.GroupID
	join [MSLCatalog].[Course] C
	on CG.CourseId = C.CourseID and C.CourseRegistrationFlow <> 1
	left join [MSLCatalog].[CourseUsers] CU
	on CG.CourseId = CU.CourseId and CU.UserId = @UserId
	where CU.UserId is null and CU.CourseId is null

	--Inserting Learning Path User mapping
	INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
	SELECT LPGA.LearningPathId, @UserId, 0
	FROM
	@GroupId_Table GIT 
	JOIN [MSLCatalog].[LearningPathGroupAssignment] LPGA
	ON GIT.GROUP_ID = LPGA.GroupID
	LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
	ON LPGA.LearningPathId = LPUA.LearningPathId AND LPUA.UserId = @UserId
	WHERE LPUA.UserId IS NULL AND LPUA.LearningPathId IS NULL

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		
		-- Call the procedure to raise the original error.
	    ROLLBACK TRANSACTION; 
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUserToGroups] TO [MLXSQLService]
    AS [MLXOwner];