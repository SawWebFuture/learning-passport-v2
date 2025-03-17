
CREATE PROCEDURE MSLCatalog.spDeleteLearningPlanDetailByLPID
	@LearningPlanID int -- required
AS
BEGIN
   	DECLARE @ResultSet TABLE 
	(
		ManagedUserID int,
		EmailAddress nvarchar(200) 
		 
	);
	DECLARE @AccessCodeSet TABLE 
	(
		AccessCodeID int 
	);	 
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    
	   -- check for required parameter
	IF @LearningPlanID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearningPlanID) is missing at Module(MLX-Core) SP(spDeleteLearningPlanDetailByLPID)', 16, 1)
	END

	BEGIN TRANSACTION
	--get user list which will be notified after LP is deleted.
	INSERT INTO 
		@ResultSet
		(
			ManagedUserID,
			EmailAddress
		)
    SELECT 
		ManagedUserID,
		EmailAddress 
	FROM MSLCatalog.ManagedUser 
	WHERE ManagedUserID IN
						(
							SELECT AssignedManagedUserID 
							FROM  MSLCatalog.ManagedLearningPlanAccessCodeUser  
							WHERE LearningPlanID = @LearningPlanID
						);
	
	INSERT INTO 
		@AccessCodeSet
		(
			AccessCodeID
		)
	SELECT AccessCodeID 
	FROM  MSLCatalog.ManagedLearningPlanAccessCodeUser  
	WHERE LearningPlanID = @LearningPlanID;
	 
	--MUST DELETE ManagedLearningPlanAccessCodeUser BEFORE DELETE ACCESSCODE
	DELETE FROM
		MSLCatalog.ManagedLearningPlanAccessCodeUser  
	WHERE LearningPlanID = @LearningPlanID;

	--DELETE ACCESSCODE
	DELETE FROM 
		MSLCatalog.AccessCode 
	WHERE AccessCodeID IN 
						(
							SELECT AccessCodeID 
							FROM  @AccessCodeSet);

	
	--DELETE LearningPlanContent
	DELETE FROM  
		MSLCatalog.LearningPlanContent  
	WHERE LearningPlanID = @LearningPlanID;
	
	--DELETE LearningPlan
	DELETE FROM 
		MSLCatalog.LearningPlan 
	WHERE LearningPlanID = @LearningPlanID;
	-- Commit transaction
	IF @@TRANCOUNT > 0
	BEGIN
		COMMIT TRANSACTION;
	END		
	
	SELECT * FROM @ResultSet;	
   --
   -- result set: LearningPlanName, LearningPlanID, filer by OrgID
   
		
	RETURN 0
  END TRY

  BEGIN CATCH

  		IF @@TRANCOUNT <> 0 ROLLBACK TRANSACTION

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
    ON OBJECT::[MSLCatalog].[spDeleteLearningPlanDetailByLPID] TO [MLXAdmin]
    AS [MLXOwner];

