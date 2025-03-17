
CREATE PROCEDURE [MSLCatalog].[spAddCollegeToOrganization]
	@organizationId int, -- required, should exit
	@parentOfferId int,
	@CollegeName nvarchar(255),
	@LocalizedCollegeNames nvarchar(max),
	@DefaultLanguageCode nvarchar(32),
	@byUserId int,
	@logoUrl varchar(MAX),
	@OfferId int OUTPUT,
	@adminEmailId varchar(255),
	@Uuid varchar(255)
AS 
BEGIN
	-- Audit the attempt
	declare @auditLogId int, @offerIdForAudit int
	set @offerIdForAudit = iif(@parentOfferId != -1, @parentOfferId, null)
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College]', '[College] Name', @CollegeName, 'logo', @logoUrl, @organizationId, @offerIdForAudit, null, @auditLogId out

	BEGIN TRY
	IF @parentOfferId = -1 SET @parentOfferId = null
	DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())

	BEGIN TRANSACTION
		INSERT INTO [MSLCatalog].[Offer]
				([OfferName],
				[LocalizedOfferNames],
				[DefaultLanguageCode],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[Logo],
				[OrgId],
				[ParentOfferId],
				[Uuid])
		VALUES 
				(@CollegeName, @LocalizedCollegeNames, @DefaultLanguageCode, getdate(),  getdate(),  @byUserId, @byUserId, @logoUrl, @organizationId, @parentOfferId, @UniqueId)
	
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
				(@CollegeName, getdate(), getdate(), @byUserId, @byUserId, @organizationId, @OfferId, 1, NULL)

		UPDATE MSLCatalog.AuditLog set OfferId = @offerId where Id = @auditLogId
		
		-- add org admins from same organization as the category to offer admins table to provide manage access
		INSERT INTO MSLCatalog.OfferAdmins (AdminEmailId, OfferId, AddedBy, AddedDate) 
		SELECT OA.AdminEmailId, @OfferId, @byUserId, GETUTCDATE() 
		FROM MSLCatalog.OrganizationAdmins OA
		WHERE OrganizationId = @organizationId

		-- Add current user to category Admin, if he's already not an admin
		IF NOT EXISTS (SELECT * FROM MSLCatalog.OfferAdmins WHERE OfferId = @OfferId AND AdminEmailId = @adminEmailId)
		BEGIN
			INSERT INTO MSLCatalog.OfferAdmins (OfferId, AdminEmailId, AddedBy)
			VALUES (@OfferId, @adminEmailId, @byUserId)
		END

	COMMIT TRANSACTION

	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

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
    ON OBJECT::[MSLCatalog].[spAddCollegeToOrganization] TO [MLXSQLService]
    AS [MLXOwner];
GO
