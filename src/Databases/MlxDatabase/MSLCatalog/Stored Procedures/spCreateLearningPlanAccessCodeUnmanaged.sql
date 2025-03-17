
CREATE PROCEDURE MSLCatalog.spCreateLearningPlanAccessCodeUnmanaged
	@LearningPlanID int, -- required
	@CreatedByAdminMLXUserID int, -- required, need for AccessCode table insertion
	@TotalUsages int, -- required
	@AccessCodeIdentifier nvarchar(10), -- optional
	@AccessCode nvarchar(50) OUTPUT,
	@EmailAddressForAdmin nvarchar(200) OUTPUT
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		 @TransactionIsOurs int,
		-- specific
		 @AccessCodePartial nvarchar(13),
		 @AccessCodeID int,
		 @AccessCodeStatusID smallint
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
     -- check for required parameter
	IF @LearningPlanID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spCreateLearningPlanAccessCodeUnmanaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @CreatedByAdminMLXUserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spCreateLearningPlanAccessCodeUnmanaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @TotalUsages IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spCreateLearningPlanAccessCodeUnmanaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
    -- init 
    SET @TransactionIsOurs = 0
    IF @@TRANCOUNT = 0
    BEGIN -- only if @@TRANCOUNT is 0, we do BEGIN TRAN
        BEGIN TRANSACTION
        SET @TransactionIsOurs = 1
    END
     
GenerateAccessCode:		
	-- RAND can't be used inside a SQL user definied function, so has to use SP here
	EXEC MSLCatalog.spGenerateAccessCodeManaged
		@AccessCode = @AccessCodePartial OUTPUT

	-- set output parameter
	IF @AccessCodeIdentifier IS NOT NULL
		SET @AccessCode = @AccessCodePartial + N'-'+ @AccessCodeIdentifier
	ELSE
		SET @AccessCode = @AccessCodePartial 
	
	-- check the newly generated access code is unique in the table
	IF EXISTS (SELECT * FROM MSLCatalog.AccessCode
				WHERE AccessCode = @AccessCode)
	BEGIN
		-- access code has existed in the table
		-- generate another one	
		GOTO GenerateAccessCode
	END
	
	-- insert a record into AccessCode table
	INSERT MSLCatalog.AccessCode
	(
		AccessCode,
		CreatedByMLXUserID,
		CreateDatetime,
		ChangeDatetime,
		CreatedBy,
		UpdatedBy	
	)
	VALUES
	(	
		@AccessCode,
		@CreatedByAdminMLXUserID,
		@CurrentDatetime,
		@CurrentDatetime,
		@CurrentUser,
		@CurrentUser
	)
	
	SET @AccessCodeID = @@IDENTITY
	
	SELECT @AccessCodeStatusID = AccessCodeStatusID
	FROM MSLCatalog.AccessCodeStatus
	WHERE AccessCodeStatusName = N'Active'
	
	-- insert a record into this table, we can change to call a SP later
	INSERT MSLCatalog.UnmanagedLearningPlanAccessCode
	(	
		LearningPlanID,
		AccessCodeIdentifier,
		AccessCodeID,
		AccessCodeStatusID,
		TotalUsages,
		UsagesRedeemed,
		CreateDatetime,
		ChangeDatetime,
		CreatedBy,
		UpdatedBy	
	)
	VALUES
	(
		@LearningPlanID,
		@AccessCodeIdentifier,
		@AccessCodeID,
		@AccessCodeStatusID,
		@TotalUsages,
		0, -- this will be updated during redeem process
		@CurrentDatetime,
		@CurrentDatetime,
		@CurrentUser,
		@CurrentUser
	)
	
	-- get EmailAddress for Admin by UserID
	SELECT @EmailAddressForAdmin = EmailAddress
	FROM MSLCatalog.MLXUser
	WHERE UserID = @CreatedByAdminMLXUserID
    
    IF @TransactionIsOurs = 1
    BEGIN
        COMMIT TRANSACTION
        -- SET @TransactionIsOurs = 0
    END
    
	RETURN 0
  END TRY

  BEGIN CATCH
  
		IF @TransactionIsOurs = 1 AND @@TRANCOUNT > 0
            ROLLBACK TRANSACTION
            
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
    ON OBJECT::[MSLCatalog].[spCreateLearningPlanAccessCodeUnmanaged] TO [MLXAdmin]
    AS [MLXOwner];

