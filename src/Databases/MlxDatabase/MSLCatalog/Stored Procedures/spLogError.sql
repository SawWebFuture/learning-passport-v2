
CREATE PROCEDURE [MSLCatalog].[spLogError]
	 @ErrorLogID [int] OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	
	-- Output parameter value of 0 indicates that error 
    -- information was not logged.
	SET @ErrorLogID = 0;
	
	BEGIN TRY
		-- Return if there is no error information to log.
		IF ERROR_NUMBER() IS NULL
			RETURN;
			
		-- Return if inside an uncommittable transaction.
        -- Data insertion/modification is not allowed when 
        -- a transaction is in an uncommittable state.
		IF XACT_STATE() = -1
		BEGIN
			PRINT 'Cannot log error since the current transaction is in an uncommittable state. ' 
			+ 'Rollback the transaction before executing spLogError in order to successfully log error information.';
			RETURN;
		END
		
		INSERT [MSLCatalog].[ErrorLog] 
		(
			[ErrorNumber],
			[ErrorSeverity],
			[ErrorState],  
			[ErrorSource],
			[ErrorLine],
			[ErrorMessage],
			[CreateDatetime],
			[CreateBy]
		  ) 
		VALUES 
		(
			ERROR_NUMBER(),
			ERROR_SEVERITY(),
			ERROR_STATE(),
			ERROR_PROCEDURE(),
			ERROR_LINE(),
			ERROR_MESSAGE(),
			GETUTCDATE(),
			'-1'
		);
		
		-- Pass back the ErrorLogID of the row inserted
		SET @ErrorLogID = @@IDENTITY;
		
		RETURN 0
	END TRY
	
	BEGIN CATCH
		PRINT 'An error occurred in stored procedure LogError: ';
		PRINT 'Error ' + CONVERT(varchar(50), ERROR_NUMBER()) +
		', Severity ' + CONVERT(varchar(5), ERROR_SEVERITY()) +
		', State ' + CONVERT(varchar(5), ERROR_STATE()) + 
		', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
		', Line ' + CONVERT(varchar(5), ERROR_LINE());
		PRINT ERROR_MESSAGE();
		RETURN -1;
	END CATCH
END;
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spLogError] TO [MLXSQLService]
    AS [MLXOwner];

