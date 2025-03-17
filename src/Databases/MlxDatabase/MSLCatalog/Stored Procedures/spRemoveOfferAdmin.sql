CREATE PROCEDURE MSLCatalog.spRemoveOfferAdmin
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [College] Admin', 'Admin Email', @adminEmail, null, null, null, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteOfferAdmin @byUserId, @offerId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	delete from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail and OfferId = @offerId

	-- remove the course admins for the corresponding course ids given the offer id
	DECLARE @courseId int

	DECLARE courseIds CURSOR LOCAL FAST_FORWARD FOR
	SELECT CourseID FROM [MSLCatalog].[OfferProduct] WHERE OfferId = @offerId

	OPEN courseIds

	FETCH NEXT FROM courseIds INTO @courseId
	
	WHILE @@FETCH_STATUS = 0 BEGIN
		EXEC MSLCatalog.spRemoveCourseInstructor @adminEmail, @courseId, @byUserId
		FETCH NEXT FROM courseIds INTO @courseId
	END
	CLOSE courseIds
	DEALLOCATE courseIds

	-- reset role bit if not admin for any offer or organization
	if not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
		and not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~32 where EmailAddress = @adminEmail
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
    ON OBJECT::[MSLCatalog].[spRemoveOfferAdmin] TO [MLXSQLService]
    AS [MLXOwner];
