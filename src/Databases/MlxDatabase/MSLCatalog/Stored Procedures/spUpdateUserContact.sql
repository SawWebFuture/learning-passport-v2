/* This SP is used to update user contact in relevant tables */
CREATE PROCEDURE [MSLCatalog].[spUpdateUserContact]
	@currentContact NVARCHAR(256), 
	@newContact NVARCHAR(256),
	@errorCode INT = 0 OUTPUT
AS
BEGIN         
BEGIN TRY

DECLARE @currentEmail NVARCHAR(256), @newEmail NVARCHAR(256);
SELECT @currentEmail = EmailAddress FROM MSLCatalog.MLXUser WHERE EmailAddress = @currentContact;
SELECT @newEmail = EmailAddress FROM MSLCatalog.MLXUser WHERE EmailAddress = @newContact;
IF (@currentEmail IS NULL)
	BEGIN
		SET @errorCode = 1430		-- ErrorResourceCode.ErrorUserContactNotFound
		RETURN @errorCode
	END
		
ELSE IF (@newEmail IS NOT NULL)
	BEGIN
		SET @errorCode = 1431		-- ErrorResourceCode.ErrorUserContactPreexists
		RETURN @errorCode
	END
ELSE
	BEGIN
		BEGIN TRANSACTION;
			UPDATE MSLCatalog.MLXUser SET [EmailAddress] = @newContact, [ObjectID] = NULL WHERE [EmailAddress] = @currentContact;	
			UPDATE MSLCatalog.CourseInstructors SET [InstructorEmailId] = @newContact WHERE [InstructorEmailId] = @currentContact;	
			UPDATE MSLCatalog.OfferAdmins SET [AdminEmailId] = @newContact WHERE [AdminEmailId] = @currentContact;
			UPDATE MSLCatalog.OrganizationAdmins SET [AdminEmailId] = @newContact WHERE [AdminEmailId] = @currentContact;

		SET @errorCode = 0;
		COMMIT TRANSACTION;
	END
RETURN 0;
END TRY
BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		ROLLBACK TRANSACTION;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT; 

		RETURN -1		
END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spUpdateUserContact TO [MLXSQLService]
    AS [MLXOwner];