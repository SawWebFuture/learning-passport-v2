
CREATE PROCEDURE [MSLCatalog].[spDeleteOffer]
	@offerId INT,
	@byUserId int,
	@errorCode INT = 0 OUTPUT
AS 
BEGIN
	BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId INT, @dbOfferId INT
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Delete [College]', NULL, NULL, NULL, NULL, NULL, @offerId, NULL, @auditLogId OUT
    
	-- Check if offer exists
	SELECT @dbOfferId = OfferID FROM MSLCatalog.Offer WHERE OfferID = @offerId
	IF @dbOfferId IS NULL
	BEGIN
		SET @errorCode = 1386 -- Category not found
		RETURN
	END

	-- Check access
	DECLARE @canAdmin BIT
	EXEC MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin OUT
	IF @canAdmin != 1
	BEGIN
		UPDATE MSLCatalog.AuditLog SET IsAccessDenied = 1 WHERE Id = @auditLogId
		SET @errorCode = 1376 -- User Permission denied for category
		return
	end
	
	DECLARE @coursesToBeDeleted TABLE
	(
		CourseID INT	
	)
	
	INSERT INTO @coursesToBeDeleted (CourseID)
		SELECT CourseID FROM MSLCatalog.OfferProduct WHERE OfferID=@offerId;

	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.OfferAdmins WHERE OfferId = @offerId
	DELETE FROM MSLCatalog.Offer WHERE OfferId = @offerId

	-- TODO: Remove RootCourseProduct.
	DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID in (SELECT CourseID FROM @coursesToBeDeleted)
	-- TODO: Delete this once product and subscription tables are removed.
	DELETE FROM MSLCatalog.Product WHERE ProductID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.subscription WHERE OfferID  = @offerId

	SET @errorCode = 0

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
    ON OBJECT::[MSLCatalog].[spDeleteOffer] TO [MLXSQLService]
    AS [MLXOwner];
