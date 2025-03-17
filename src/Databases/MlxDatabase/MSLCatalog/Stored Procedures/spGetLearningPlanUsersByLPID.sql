
CREATE PROCEDURE MSLCatalog.spGetLearningPlanUsersByLPID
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
    
    -- Learning plan users
		SELECT
			MU.ManagedUserID,
			MU.FirstName,
			MU.LastName,
			MU.EmailAddress,
			MU.IsActive
		FROM
			MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
		INNER JOIN
			MSLCatalog.ManagedUser MU
		ON
			MLPAC.AssignedManagedUserID = MU.ManagedUserID
		WHERE
			MLPAC.LearningPlanID = @LearningPlanID
			AND MLPAC.NotInLearningPlan = 0
    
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
    ON OBJECT::[MSLCatalog].[spGetLearningPlanUsersByLPID] TO [MLXAdmin]
    AS [MLXOwner];

