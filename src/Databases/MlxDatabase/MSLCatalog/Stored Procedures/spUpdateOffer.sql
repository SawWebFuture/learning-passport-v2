CREATE PROCEDURE [MSLCatalog].[spUpdateOffer]
	@offerId INT,
	@byUserId int,
	@newName nvarchar(max),
	@newLocalizedNames nvarchar(max),
	@defaultLanguageCode nvarchar(32),
	@iconUrl nvarchar(max)
AS 
BEGIN
BEGIN TRY
	declare @oldName nvarchar(max)
	select @oldName = OfferName from MSLCatalog.Offer where OfferID = @offerId

  	-- Audit the attempt
	declare @auditLogId int
	declare @nameAndUrl nvarchar(max)
	set @nameAndUrl = @newName+' : '+@iconUrl
	exec MSLCatalog.spAddAuditLog @byUserId, 'Update [College] name', 'Old Name', @oldName, 'New Name and Url', @nameAndUrl, null, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end


	update MSLCatalog.Offer set OfferName=@newName, LocalizedOfferNames = @newLocalizedNames, DefaultLanguageCode = @defaultLanguageCode, Logo=@iconUrl where OfferID=@offerId;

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
    ON OBJECT::[MSLCatalog].[spUpdateOffer] TO [MLXSQLService]
    AS [MLXOwner];





