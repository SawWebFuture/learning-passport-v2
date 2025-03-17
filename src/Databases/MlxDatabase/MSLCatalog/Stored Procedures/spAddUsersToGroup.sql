/* This SP is used to add users to a group, it maps users to group and also maps users to courses*/
CREATE PROCEDURE [MSLCatalog].[spAddUsersToGroup]
	@LoggedInId int, 
	@UserIdsToBeAdded varchar(max),
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Users To Group', 'UserIdsToBeAdded', @UserIdsToBeAdded, 'GroupId', @GroupId, null, null, null, @LogId out
	
	DECLARE @UserId_Table TABLE  (USER_ID INT) 
	INSERT INTO @UserId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@UserIdsToBeAdded, ',')

	--Inserting User Group mapping
	insert into [MSLCatalog].[GroupUser](GroupID, UserId, CreatedBy)
	select @GroupID, UIT.USER_ID, @LoggedInId
	from
	@UserId_Table UIT left join [MSLCatalog].[GroupUser] GU
	on UIT.USER_ID = GU.UserId and GU.GroupID = @GroupId
	where GU.GroupID is null and GU.UserId is null

	--Inserting Course User mapping
	insert into [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
	select CG.CourseId, GU.UserId, GETUTCDATE()
	from
	@UserId_Table UIT join [MSLCatalog].[GroupUser] GU 
	on UIT.USER_ID = GU.UserId
	join [MSLCatalog].[CourseGroup] CG 
	on CG.GroupID = GU.GroupID and GU.GroupID = @GroupId
	join [MSLCatalog].[Course] C
	on CG.CourseId = C.CourseID and C.CourseRegistrationFlow <> 1
	left join [MSLCatalog].[CourseUsers] CU
	on CU.UserId = GU.UserId and CG.CourseId = CU.CourseId
	where CU.UserId is null and CU.CourseId is null
	
	--Inserting Learning Path User mapping
	INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
	SELECT LPGA.LearningPathId, GU.UserId, 0
	FROM
	@UserId_Table UIT join [MSLCatalog].[GroupUser] GU 
	on UIT.USER_ID = GU.UserId
	JOIN [MSLCatalog].[LearningPathGroupAssignment] LPGA
	ON LPGA.GroupID = GU.GroupID and GU.GroupID = @GroupId
	LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
	ON LPGA.LearningPathId = LPUA.LearningPathId AND LPUA.UserId = GU.UserId
	WHERE LPUA.UserId IS NULL AND LPUA.LearningPathId IS NULL

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUsersToGroup] TO [MLXSQLService]
    AS [MLXOwner];