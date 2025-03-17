
CREATE PROCEDURE MSLCatalog.spDeleteLearnerForAdmin
	@LearnerID int -- required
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
    
    -- check for required parameter for Admin case
    IF @LearnerID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearnerID) is missing at Module(MLX-Core) SP(spDeleteLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spDeleteLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	DELETE FROM MSLCatalog.ManagedUser
	WHERE ManagedUserID = @LearnerID
	
	DELETE FROM MSLCatalog.GroupManagedUser
	WHERE ManagedUserID = @LearnerID
	
	DELETE FROM MSLCatalog.ManagedLearningPlanAccessCodeUser
	WHERE AssignedManagedUserID = @LearnerID
	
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
    ON OBJECT::[MSLCatalog].[spDeleteLearnerForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

