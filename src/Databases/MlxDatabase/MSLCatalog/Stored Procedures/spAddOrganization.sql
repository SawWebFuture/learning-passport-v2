CREATE PROCEDURE MSLCatalog.spAddOrganization
	@organizationName nvarchar(255),
	@logoUrl nvarchar(1024),
	@byUserId int,
	@organizationId int OUT
AS
BEGIN

  SET NOCOUNT ON
  
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [University]', '[University] Name', @organizationName, '[University] logo', @logoUrl, null, null, null, @auditLogId out
	
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId


	if (@roleTypeBitMaskList & 64) = 0 -- is super admin?
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	insert into MSLCatalog.Organization (OrganizationName, Logo)
	values (@organizationName, @logoUrl)

	-- Set the organization id 
	set @organizationId = @@identity
	
	update MSLCatalog.AuditLog
	set OrganizationId = @organizationId
	where id = @auditLogId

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
    ON OBJECT::[MSLCatalog].[spAddOrganization] TO [MLXSQLService]
    AS [MLXOwner];

