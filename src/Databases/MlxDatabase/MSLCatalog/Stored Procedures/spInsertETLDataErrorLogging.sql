
	
CREATE PROCEDURE [MSLCatalog].[spInsertETLDataErrorLogging]
	@ETLName nvarchar(40),        -- required
	@DestTableName nvarchar(50),  -- required
	@SourceName nvarchar(50),     -- required
	@SourceType nvarchar(20),     -- required
	@ErrorDetail nvarchar(2000) = NULL,
	@CreateDatetime datetime = NULL, 
	@CreatedBy nvarchar(40) = NULL,
	@JobDetailID int = NULL,
	@DataErrorLoggingIDOut int OUTPUT
AS
BEGIN
    DECLARE
        -- Generic 
         @CurrentDatetime datetime,
         @CreatedByUser nvarchar(40)
         
    SET NOCOUNT ON
    
  BEGIN TRY
    -- check for required parameters
	IF @ETLName IS NULL OR @DestTableName IS NULL OR @SourceName IS NULL OR @SourceType IS NULL
	BEGIN
		RAISERROR (N'ERROR: Required input parameter is missing at Module(MLX-Core) SP(spInsertETLDataErrorLogging)', 16, 1)
		--RAISERROR (50002, 16, 1, N'MLX', N'spInsertETLDataErrorLogging', 1) -- WITH LOG
	END
    
    SET @CurrentDatetime = getutcdate()
    
    IF @CreateDatetime IS NULL -- default value
		SET @CreateDatetime = @CurrentDatetime
		
	IF @CreatedBy IS NULL -- default value
		SET @CreatedByUser = CURRENT_USER
	ELSE
		SET @CreatedByUser = @CreatedBy
		     
    -- logging job details	
	INSERT MSLCatalog.ETLDataErrorLogging
		(ETLName,
		 DestTableName, 
		 SourceName, 
		 SourceType, 
		 ErrorDetail, 
		 CreateDatetime, 
		 CreatedBy, 
		 JobDetailID
		)
	VALUES
	(@ETLName,
	 @DestTableName, 
	 @SourceName, 
	 @SourceType,
	 @ErrorDetail,
	 @CreateDatetime,
	 @CreatedByUser, 
	 @JobDetailID
	)

	SELECT @DataErrorLoggingIDOut = @@IDENTITY

    RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spInsertETLDataErrorLogging] TO [MLXLearner]
    AS [MLXOwner];

