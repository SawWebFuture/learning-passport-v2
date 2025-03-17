
CREATE PROCEDURE MSLCatalog.spUpdateInsertLearner
	@LearnerToken nvarchar(100), -- required
	@LearnerSignInName nvarchar(50),
	@LearnerEmailAddress nvarchar(200)
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129)
		-- specific
		
		  
	DECLARE @LoadValues TABLE 
	(
		LearnerToken nvarchar(100),
		LearnerSignInName nvarchar(50),
		LearnerEmailAddress nvarchar(200)
	)

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @LearnerToken IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearnerToken) is missing at Module(MLX-Core) SP(spUpdateInsertLearner)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
    
    -- load values into @LoadValue
    INSERT INTO @LoadValues 
    (   LearnerToken,
		LearnerSignInName,
		LearnerEmailAddress
	)
	VALUES 
	(
		@LearnerToken,
		@LearnerSignInName,
		@LearnerEmailAddress
	)
	
	-- now Update/Insert Course table
	MERGE MSLCatalog.MLXUser l 
	USING @LoadValues lv
	ON (l.UserToken = lv.LearnerToken)
	WHEN MATCHED THEN
			UPDATE SET 
				  l.SignInName = lv.LearnerSignInName
				 ,l.EmailAddress = lv.LearnerEmailAddress
			     ,[UpdatedBy] = @CurrentUser
           	    ,[ChangeDatetime] = @CurrentDatetime
	WHEN NOT MATCHED BY TARGET THEN
			INSERT 
			(    UserToken
				,SignInName
				,EmailAddress
			    ,[CreatedBy]
			    ,[UpdatedBy]
			    ,[CreateDatetime]
           	    ,[ChangeDatetime]
			)
			VALUES
			(
				 @LearnerToken
				,@LearnerSignInName
				,@LearnerEmailAddress
				,@CurrentUser
				,@CurrentUser
				,@CurrentDatetime
				,@CurrentDatetime
			);
	
		SELECT @RowCount = @@ROWCOUNT
	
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
    ON OBJECT::[MSLCatalog].[spUpdateInsertLearner] TO [MLXAdmin]
    AS [MLXOwner];

