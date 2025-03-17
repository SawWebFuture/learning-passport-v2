
CREATE PROCEDURE MSLCatalog.spGetAllELearningLibraries
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @RoleID int
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY		
		SELECT e.eLearningLibraryID, 
			   e.eLearningLibraryName, 
			   e.eLearningLibraryDesc,
			   e.SubscriptionExpirationDate
		FROM MSLCatalog.eLearningLibrary e
		    			    
		RETURN 0
	END TRY

  BEGIN CATCH
  
		-- Error occured so rollback
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
  
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetAllELearningLibraries] TO [MLXAdmin]
    AS [MLXOwner];

