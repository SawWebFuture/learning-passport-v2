
CREATE PROCEDURE MSLCatalog.spCheckLearnerExistence
	@LearnerToken nvarchar(100), -- required
	@IsLearnerExist bit OUTPUT -- output parameter, if learner exists, it is true, otherwise it is false
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129)
		-- specific
		 
    -- Improve performance
    SET NOCOUNT ON
    
  BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
        
    -- check for required parameter
	IF @LearnerToken IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearnerToken) is missing at Module(MLX-Core) SP(spCheckLearnerExistence)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF EXISTS (SELECT * FROM MSLCatalog.MLXUser WHERE UserToken = @LearnerToken)
		SET @IsLearnerExist = 1
	ELSE
		SET @IsLearnerExist = 0
	
	RETURN 0
  END TRY

  BEGIN CATCH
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
    ON OBJECT::[MSLCatalog].[spCheckLearnerExistence] TO [MLXLearner]
    AS [MLXOwner];

