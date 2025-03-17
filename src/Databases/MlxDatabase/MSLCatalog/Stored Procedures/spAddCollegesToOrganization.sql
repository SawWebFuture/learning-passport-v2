
CREATE PROCEDURE [MSLCatalog].[spAddCollegesToOrganization]
	@organizationId int, -- required, should exit
	@parentOfferId int,
	@OfferCSV nvarchar(MAX),
	@byUserId int
AS 
BEGIN
	-- Audit the attempt
	-- Audit the attempt
	declare @auditLogId int, @offerIdForAudit int
	set @offerIdForAudit = iif(@parentOfferId != -1, @parentOfferId, null)
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Colleges]', '[College] Names', @OfferCSV, null, null, @organizationId, @offerIdForAudit, null, @auditLogId out

	BEGIN TRY
	IF @parentOfferId = -1 SET @parentOfferId = null

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		exec MSLCatalog.spCanAdminOffer @byUserId, @parentOfferId, '', @canAdmin out
		if @canAdmin != 1
		begin
			-- Audit Failure
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			return
		end
	end

	DECLARE @OfferName NVARCHAR(255)
	DECLARE @OfferCursor CURSOR
	DECLARE @OfferId int

	SET @OfferCursor = CURSOR FOR
	SELECT Value from [MSLCatalog].FnSplit(@OfferCSV, ',')

	Open @OfferCursor
		Fetch NEXT FROM @OfferCursor INTO @OfferName
		WHILE @@FETCH_STATUS = 0
			BEGIN
				INSERT INTO [MSLCatalog].[Offer] 
						([OfferName],
						[CreateDatetime],
						[ChangeDatetime],
						[CreatedBy],
						[UpdatedBy], [ParentOfferId], [Uuid])
				VALUES 
						(@OfferName, getdate(),  getdate(),  @byUserId, @byUserId, @parentOfferId, NEWID())
		   
				SELECT @OfferId = @@IDENTITY

				INSERT INTO [MSLCatalog].[Subscription] 
						([SubscriptionName],
						[CreateDatetime],
						[ChangeDatetime],
						[CreatedBy],
						[UpdatedBy],
						[OrganizationID],
						[OfferID],
						[SubscriptionStatusID],
						[RemainingLicenseNumbers])
				VALUES 
						(@OfferName, getdate(), getdate(),  @byUserId, @byUserId, @organizationId, @OfferId, 1, NULL)

				DECLARE @SubAuditId int
				exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College]', '[College] Name', @OfferName, 'Part of bulk add activity id', @auditLogId, @organizationId, @OfferId, null, @SubAuditId out

			Fetch NEXT FROM @OfferCursor INTO @OfferName
		END
	ClOSE @OfferCursor
	DEALLOCATE @OfferCursor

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
    ON OBJECT::[MSLCatalog].[spAddCollegesToOrganization] TO [MLXSQLService]
    AS [MLXOwner];
GO