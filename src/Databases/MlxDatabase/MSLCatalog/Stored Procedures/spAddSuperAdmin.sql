CREATE PROCEDURE MSLCatalog.spAddSuperAdmin
	@adminEmail varchar(255),
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add Site Admin', 'Admin Email', @adminEmail, null, null, null, null, null, @auditLogId out

	-- Check access
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

	if (@roleTypeBitMaskList & 64) = 0
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end
	
	-- Retrieve Admin UserId
	DECLARE @adminUserId INT
	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 127 where EmailAddress = @adminEmail

  END TRY

  BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddSuperAdmin] TO [MLXSQLService]
    AS [MLXOwner];

