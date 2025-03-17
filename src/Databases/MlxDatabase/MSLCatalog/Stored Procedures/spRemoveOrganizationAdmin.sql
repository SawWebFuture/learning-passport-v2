CREATE PROCEDURE MSLCatalog.spRemoveOrganizationAdmin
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
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [University] Admin', 'Admin Email', @adminEmail, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteOrganizationAdmin @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	delete from MSLCatalog.OrganizationAdmins where OrganizationId = @organizationId and AdminEmailId = @adminEmail

	-- remove the organization admin as an admin from the corresponding offers
	DECLARE @offerId int

	DECLARE offerIds CURSOR LOCAL FAST_FORWARD FOR
	SELECT OfferId FROM [MSLCatalog].[Subscription] WHERE OrganizationID = @organizationId

	OPEN offerIds

	FETCH NEXT FROM offerIds INTO @offerId

	WHILE @@FETCH_STATUS = 0 BEGIN
		EXEC MSLCatalog.spRemoveOfferAdmin @adminEmail, @offerId, @byUserId
		FETCH NEXT FROM offerIds INTO @offerId
	END
	CLOSE offerIds
	DEALLOCATE offerIds

	-- reset role bit if not admin for any organization
	if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail) and not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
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
    ON OBJECT::[MSLCatalog].[spRemoveOrganizationAdmin] TO [MLXSQLService]
    AS [MLXOwner];

