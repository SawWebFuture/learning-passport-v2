/* This SP is used to migrate user contact to new contact */
CREATE PROCEDURE [MSLCatalog].[spMigrateUserContact]  
    @currentContact NVARCHAR(256),   
    @newContact NVARCHAR(256),  
    @errorCode INT = 0 OUTPUT  
AS  
BEGIN      
BEGIN TRY  
    BEGIN TRANSACTION  
        DECLARE @AdminUserId INT = -51 -- -51 denotes the call is for Phone Auth Migration and Admin check needs to be skipped  
        DECLARE @UserIdToBeDeletedString VARCHAR(MAX) = (SELECT UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @newContact)  
        EXEC @errorCode =  MSLCatalog.spDeleteUsersFromDB @AdminUserId, @UserIdToBeDeletedString -- Delete user with new contact if exists  
  
        IF (@errorCode = 0)  
        BEGIN  
            EXEC MSLCatalog.spUpdateUserContact @currentContact, @newContact, @errorCode out  
  
            IF (@errorCode = 1431)  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'A user with same contact already exists' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
            ELSE IF (@errorCode = 1430)  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'No existing user found with given contact' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
            ELSE  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 1 where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
        END  
        ELSE  
        BEGIN  
            UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'Failed to delete user' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
        END  
    COMMIT TRANSACTION  
END TRY  
  
BEGIN CATCH  
    IF @@TRANCOUNT > 0  
        ROLLBACK TRANSACTION  
    -- Call the procedure to raise the original error.  
    EXEC MSLCatalog.spRethrowError;  
      
    -- log the error into ErrorLog table  
    DECLARE @ErrorLogIDOut int  
    EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;   
  
    RETURN -1        
END CATCH  
  
RETURN @errorCode  
END  
;  
GO  
GRANT EXECUTE  
    ON OBJECT::MSLCatalog.spMigrateUserContact TO [MLXSQLService]  
    AS [MLXOwner];  
