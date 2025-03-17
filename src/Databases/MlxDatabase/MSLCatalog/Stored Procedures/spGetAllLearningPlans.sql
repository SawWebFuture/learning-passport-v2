
CREATE PROCEDURE MSLCatalog.spGetAllLearningPlans
	@OrganizationID int -- required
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
		IF @OrganizationID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spGetAllLearningPlans)', 16, 1)
		END
		
        -- result set: LearningPlanName, LearningPlanID, filer by OrgID
        SELECT  LearningPlanID,
				LearningPlanName
		FROM MSLCatalog.LearningPlan
		WHERE OrganizationID = @OrganizationID
   	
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
    ON OBJECT::[MSLCatalog].[spGetAllLearningPlans] TO [MLXAdmin]
    AS [MLXOwner];

