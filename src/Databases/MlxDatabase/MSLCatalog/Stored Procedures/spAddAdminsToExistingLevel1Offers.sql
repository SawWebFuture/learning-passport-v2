CREATE PROCEDURE [MSLCatalog].[spAddAdminsToExistingLevel1Offers]
	@adminEmail varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 
	-- 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied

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


		-- SET NOCOUNT ON added to prevent extra result sets from
		-- interfering with SELECT statements.
		SET NOCOUNT ON;

		declare @localOfferId int

		if @organizationId is not null
		begin
			declare offerIdCursor cursor local
			for
			select OfferID from MSLCatalog.Offer
				where offerid in (select offerId from MSLCatalog.Subscription where OrganizationID = @organizationId) 					

				-- open cursor
			open offerIdCursor 

			fetch next from offerIdCursor into
			@localOfferId
			
			-- LOOP UNTIL RECORDS ARE AVAILABLE.
			WHILE @@FETCH_STATUS = 0
			begin              
				-- Update Level1 admins as Level2 admin				
				exec MSLCatalog.spAddOfferAdmin @adminEmail,@localOfferId,@byUserId
				
				-- Update Level2 admins as course instructors for existing courses
				-- exec MSLCatalog.spAddAdminsToExistingLevel2Course @adminEmail,@localOfferId,@byUserId				

				fetch next from offerIdCursor into @localOfferId

			end

			-- clean up cursor
			close offerIdCursor
			deallocate offerIdCursor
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
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAdminsToExistingLevel1Offers] TO [MLXSQLService]
    AS [MLXOwner];