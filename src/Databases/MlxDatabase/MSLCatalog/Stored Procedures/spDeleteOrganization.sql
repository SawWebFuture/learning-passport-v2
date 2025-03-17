CREATE PROCEDURE [MSLCatalog].[spDeleteOrganization]
	@organizationId INT,
	@byUserId int
AS 
BEGIN

  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Delete [University]', null, null, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @offersAndCoursesToBeDeleted TABLE
	(
		courseid int,
		offerid int	
	)
	
	insert into @offersAndCoursesToBeDeleted (CourseID, OfferId)
		select CourseID, OfferId from MSLCatalog.OfferProduct where offerID in (select OfferID from MSLCatalog.Offer where OrgId  = @organizationId)

	delete from MSLCatalog.CourseInstructors where CourseId in (select courseid from @offersAndCoursesToBeDeleted)
	delete from MSLCatalog.OfferProduct where CourseId in (select courseid from @offersAndCoursesToBeDeleted)
       
	delete from MSLCatalog.OfferAdmins where OfferId in (select OfferID from MSLCatalog.Offer where OrgId  = @organizationId)
	delete from MSLCatalog.Offer where OfferId in (select OfferID from @offersAndCoursesToBeDeleted)


	delete from MSLCatalog.OrganizationDomains where OrganizationID  = @organizationId
	delete from MSLCatalog.OrganizationAdmins where OrganizationID  = @organizationId
    delete from MSLCatalog.Organization where OrganizationID  = @organizationId

	-- TODO: Remove RootCourseProduct.
	delete from MSLCatalog.RootCourseProduct where ProductID in (select courseid from @offersAndCoursesToBeDeleted)
	-- TODO: Delete this once product table is removed.
	delete from MSLCatalog.Product where ProductID in (select courseid from @offersAndCoursesToBeDeleted)
	delete from MSLCatalog.subscription where OrganizationID  = @organizationId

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
    ON OBJECT::[MSLCatalog].[spDeleteOrganization] TO [MLXSQLService]
    AS [MLXOwner];
