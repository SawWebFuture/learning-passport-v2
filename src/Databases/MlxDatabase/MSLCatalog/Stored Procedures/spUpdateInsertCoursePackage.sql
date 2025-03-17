
CREATE PROCEDURE MSLCatalog.spUpdateInsertCoursePackage
	@CourseNumber nvarchar(50), -- required
	@CourseTitle nvarchar(200),
	@CourseDesc nvarchar(1000),
	@LanguageCode nvarchar(20),
	@CourseContentURL nvarchar(2000),
	@CourseIconFileURL nvarchar(2000)
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @LanguageID smallint
		 
		 
	DECLARE @LoadValues TABLE 
	(
		CourseNumber nvarchar(20), 
		CourseTitle nvarchar(200),
		CourseDesc nvarchar(1000),
		LanguageID smallint,
		CourseContentURL nvarchar(2000),
		CourseIconFileURL nvarchar(2000)
	)

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @CourseNumber IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseNumber) is missing at Module(MLX-Core) SP(spUpdateInsertCoursePackage)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertCoursePackage', 1,  N'CourseNumber') -- WITH LOG
	END
        
    -- get LanguageID from Language table based on @LanguageCode
    SELECT @LanguageID = LanguageID
    FROM MSLCatalog.MLXLanguage
    WHERE LanguageCode = @LanguageCode
    
    IF @LanguageID IS NULL -- can't find the matched language entry
    BEGIN
    	RAISERROR (N'ERROR: LanguageCode provided is invalid at Module(MLX-Core) SP(spUpdateInsertCoursePackage)', 16, 5)
		--RAISERROR (50301, 16, 5, N'MLX', N'spUpdateInsertCoursePackage', 5, @LanguageCode) -- WITH LOG
    END
    
    -- load values into @LoadValue
    INSERT INTO @LoadValues 
    (   CourseNumber , 
		CourseTitle ,
		CourseDesc ,
		LanguageID ,
		CourseContentURL ,
		CourseIconFileURL 
	)
	VALUES 
	(
		@CourseNumber , 
		@CourseTitle ,
		@CourseDesc ,
		@LanguageID ,
		@CourseContentURL ,
		@CourseIconFileURL 
	)
	
	-- now Update/Insert Course table
	MERGE MSLCatalog.Course c 
	USING @LoadValues lv
	ON (c.CourseNumber = lv.CourseNumber)
	WHEN MATCHED THEN
			UPDATE SET 
				 c.CourseNumber = lv.CourseNumber
				,c.CourseTitle = lv.CourseTitle
				,c.CourseDesc = lv.CourseDesc
				,c.LanguageID = lv.LanguageID
				,CourseContentURL = lv.CourseContentURL
				,CourseIconFileURL = lv.CourseIconFileURL
			    ,[UpdatedBy] = @CurrentUser
           	   ,[ChangeDatetime] = @CurrentDatetime
           	   -- IsSoftDeleted field is not set here purposely. We will have a different SP to change that column value for SoftDelete/Un-Delete case
	WHEN NOT MATCHED BY TARGET THEN
			INSERT 
			(    CourseNumber
				,CourseTitle 
				,CourseDesc 
				,LanguageID 
				,CourseContentURL 
				,CourseIconFileURL 
			   ,[IsSoftDeleted]
			   ,[CreatedBy]
			   ,[UpdatedBy]
			   ,[CreateDatetime]
           	   ,[ChangeDatetime]
			)
			VALUES
			(
				 @CourseNumber
				,@CourseTitle 
				,@CourseDesc 
				,@LanguageID 
				,@CourseContentURL 
				,@CourseIconFileURL 
				,0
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
    ON OBJECT::[MSLCatalog].[spUpdateInsertCoursePackage] TO [MLXAdmin]
    AS [MLXOwner];

