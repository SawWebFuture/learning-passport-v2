/* This SP is used to convert the EmailAddress column value to lower case in the MLXUser table */
CREATE PROCEDURE [MSLCatalog].[spConvertContactToLowerCase]
	@offset INT,
	@batchSize INT
AS
BEGIN         
	SET NOCOUNT ON;

	BEGIN TRY
	
		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[MLXUser]'))
		BEGIN
		
			UPDATE
				[MSLCatalog].[MLXUser]
			SET
				EmailAddress = LOWER(EmailAddress)
			WHERE 
				UserID BETWEEN (@offset + 1) AND (@offset + @batchSize) AND ObjectType = 0;			
		
			RETURN 1;
		END
		
		RETURN 0;
	END TRY
	BEGIN CATCH

		--- return -1 to signal stored procedure error
		RETURN -1;
		
	END CATCH
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spConvertContactToLowerCase] TO [MLXSQLService]
    AS [MLXOwner];
GO