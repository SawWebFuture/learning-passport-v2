CREATE PROCEDURE MSLCatalog.spRemoveSuperAdmin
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
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove Site Admin', 'Admin Email', @adminEmail, null, null, null, null, null, @auditLogId out

	-- Check access
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

	if (@roleTypeBitMaskList & 64) = 0
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end

	if not exists (select * from MSLCatalog.MLXUser where EmailAddress != @adminEmail and RoleTypeBitMaskList & 64 = 64)
	begin
		RAISERROR (60004, 16, 1) -- at least one super admin required in system.
		return
	end

	-- set role bit

		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~64 where EmailAddress = @adminEmail

		declare @dbAdminID int
		select @dbAdminID = UserID from MSLCatalog.MLXUser where EmailAddress = @adminEmail

		if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail)
		begin
			if not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
			begin
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~32 where EmailAddress = @adminEmail
			end

			if not exists (select * from MSLCatalog.GroupAdmin where AdminId = @dbAdminID)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~16 where EmailAddress = @adminEmail
			end

			if not exists (select * from MSLCatalog.LearningPathAdmin where AdminUserID = @dbAdminID)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~8 where EmailAddress = @adminEmail
			end 

			if not exists (select * from MSLCatalog.CourseInstructors where InstructorEmailId = @adminEmail)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~4 where EmailAddress = @adminEmail
			end
		end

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
    ON OBJECT::[MSLCatalog].[spRemoveSuperAdmin] TO [MLXSQLService]
    AS [MLXOwner];

