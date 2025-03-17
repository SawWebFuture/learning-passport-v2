
CREATE PROCEDURE MSLCatalog.spGetAllAccessCodesForOneLearningPlanUnmanaged
	@LearningPlanID int -- required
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
		IF @LearningPlanID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (LearningPlanID) is missing at Module(MLX-Core) SP(spGetAllAccessCodesForOneLearningPlanUnmanaged)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
    
		SELECT
			u.CreateDatetime,
			s.AccessCodeStatusName,
			a.AccessCode,
			u.TotalUsages,
			u.TotalUsages - u.UsagesRedeemed AS 'UsageRemaining',
			u.UsagesRedeemed
		FROM MSLCatalog.UnmanagedLearningPlanAccessCode u
		INNER JOIN MSLCatalog.AccessCodeStatus s
		ON u.AccessCodeStatusID = s.AccessCodeStatusID
		INNER JOIN MSLCatalog.AccessCode a
		ON a.AccessCodeID = u.AccessCodeID
		WHERE u.LearningPlanID = @LearningPlanID
    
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
    ON OBJECT::[MSLCatalog].[spGetAllAccessCodesForOneLearningPlanUnmanaged] TO [MLXAdmin]
    AS [MLXOwner];

