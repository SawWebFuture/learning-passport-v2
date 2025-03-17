CREATE PROCEDURE MSLCatalog.spAddOrganizationAdmin
	@adminEmail varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [University] Admin', 'Admin Email', @adminEmail, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT
	
	if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail and OrganizationId = @organizationId)
	begin
		insert into MSLCatalog.OrganizationAdmins (AddedBy, AdminEmailId, OrganizationId)
		values (@byUserId, @adminEmail, @organizationId)
	end

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 32 where EmailAddress = @adminEmail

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
    ON OBJECT::[MSLCatalog].[spAddOrganizationAdmin] TO [MLXSQLService]
    AS [MLXOwner];

