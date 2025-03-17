CREATE PROCEDURE [MSLCatalog].[spDeleteUsersSoft]
@UserIds VARCHAR(MAX)
AS
BEGIN
    BEGIN TRY
        -- Starting transaction
        BEGIN TRANSACTION

        DECLARE @UserIdTable TABLE (id INT);
		DECLARE @BatchTable TABLE (id INT);
        DECLARE @SoftDeletedUserContactIdentifier varchar(20) 
        SET @SoftDeletedUserContactIdentifier = '__deleted'

        -- Converting UserIds string provided to table
        INSERT INTO @UserIdTable
        SELECT Value FROM MSLCatalog.FnSplit(@UserIds, ',');

        -- Setting batch size. 
        -- Note: Keep in mind SQL server performs lock escalation to table level if page locks exceeds 5000
        DECLARE @batchSize INT;
        SET @batchSize = 1000;

        -- looping until UserIdTable is not empty
        WHILE EXISTS (SELECT 1 FROM @UserIdTable)
		BEGIN
            -- Creating batch of UserIDs, sorted by Id to optimize disk reads
            INSERT INTO @BatchTable
			SELECT TOP (@BatchSize) Id FROM @UserIdTable ORDER BY Id

            -- Performing soft Delete
            Update MLXUser
            SET isActive = 0,
                EmailAddress = CONCAT(EmailAddress, @SoftDeletedUserContactIdentifier),
                ObjectID = CASE WHEN ObjectID IS NOT NULL THEN CONCAT(ObjectID, @SoftDeletedUserContactIdentifier) END
            FROM MLXUser MU
            JOIN @BatchTable BU ON MU.UserID = BU.id

            -- Removing batch of ids from UserIdTable 
            DELETE @UserIdTable 
			FROM @UserIdTable U
            JOIN @BatchTable BU ON U.id = BU.id;

            -- Emptying processed UserIds in BatchTable
            DELETE @BatchTable;
        END

        -- Commiting transaction
        COMMIT TRANSACTION 
    END TRY
	BEGIN CATCH
        -- Rolling back transaction
        ROLLBACK TRANSACTION
	
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1	
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spDeleteUsersSoft TO [MLXSQLService]
    AS [MLXOwner];
GO