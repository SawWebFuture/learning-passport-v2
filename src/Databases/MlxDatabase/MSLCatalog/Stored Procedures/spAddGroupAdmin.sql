/* This SP is used to add a group admin */
CREATE PROCEDURE [MSLCatalog].[spAddGroupAdmin]
@adminEmail varchar(255),
	@groupId int,
	@byUserId int
AS
BEGIN

-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  BEGIN TRANSACTION; 
  	-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Group] Admin', 'Admin Email', @adminEmail, 'groupId', @groupId, null, null, null, @LogId out

	-- create user record if the groupadmin does not already exist in the user table
	declare @adminUserId int
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT

	--insert Group Admin mapping
	if not exists(select * from MSLCatalog.GroupAdmin where AdminId = @adminUserId and GroupId = @groupId )
	begin
		insert into MSLCatalog.GroupAdmin (GroupId, AdminId)
		values ( @groupId, @adminUserId)

		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 16 where EmailAddress = @adminEmail;
	end

	COMMIT TRANSACTION;
	Return 0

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
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddGroupAdmin] TO [MLXSQLService]
    AS [MLXOwner];
