
CREATE PROCEDURE MSLCatalog.spUpdateInsertCourseTechnology
	@CourseNumber nvarchar(50), -- required
	@TechnologyName nvarchar(512), -- required
	@CategoryName nvarchar(100) -- optional,default to 'Technology'
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @CourseID int,
		 @TechnologyID smallint,
		 @CategoryID smallint
		
		  
	DECLARE @LoadValues TABLE 
	(
		CourseID int, 
		TechnologyID smallint
	)

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @CourseNumber IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseNumber) is missing at Module(MLX-Core) SP(spUpdateInsertCourseTechnology)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertCourseTechnology', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @TechnologyName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (TechnologyName) is missing at Module(MLX-Core) SP(spUpdateInsertCourseTechnology)', 16, 2)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertCourseTechnology', 1,  N'LearnerToken') -- WITH LOG
	END
    
    -- if it is null, default to technology
    IF @CategoryName IS NULL
    BEGIN
		SET @CategoryName = N'Technology'
    END
    
     -- get CourseID from Course table based on @CourseNumber
    SELECT @CourseID = CourseID
    FROM MSLCatalog.Course
    WHERE CourseNumber = @CourseNumber
    
    IF @CourseID IS NULL -- can't find the matched Course entry
    BEGIN
    	RAISERROR (N'ERROR: CourseNumber provided is invalid at Module(MLX-Core) SP(spUpdateInsertCourseTechnology)', 16, 5)
		--RAISERROR (50301, 16, 5, N'MLX', N'spUpdateInsertCoursePackage', 5, @LanguageCode) -- WITH LOG
    END
    
    -- we can put this as input parameter to the SP in the future
    SELECT @CategoryID = CategoryID
    FROM MSLCatalog.Category
    WHERE CategoryName = @CategoryName
    
    IF @CategoryID IS NULL -- can't find the matched Technology entry
    BEGIN
    	RAISERROR (N'ERROR: CategoryName provided is invalid at Module(MLX-Core) SP(spUpdateInsertCourseTechnology)', 16, 6)
		--RAISERROR (50301, 16, 5, N'MLX', N'spUpdateInsertCoursePackage', 5, @LanguageCode) -- WITH LOG
    END
    
     -- get TechnologyID from Technology table based on @TechnologyName
    SELECT @TechnologyID = TechnologyID
    FROM MSLCatalog.Technology t
    WHERE t.TechnologyName = @TechnologyName
    AND t.CategoryID = @CategoryID
    
    IF @TechnologyID IS NULL -- can't find the matched Technology entry
    BEGIN
    	RAISERROR (N'ERROR: TechnologyName provided is invalid at Module(MLX-Core) SP(spUpdateInsertCourseTechnology)', 16, 7)
		--RAISERROR (50301, 16, 5, N'MLX', N'spUpdateInsertCoursePackage', 5, @LanguageCode) -- WITH LOG
    END
    
    
    -- load values into @LoadValue
    INSERT INTO @LoadValues 
    (   CourseID, 
		TechnologyID 
	)
	VALUES 
	(
		@CourseID , 
		@TechnologyID 
	)
	
	-- now Update/Insert CourseTechnology table
	MERGE MSLCatalog.ProductTechnology ct
	USING @LoadValues lv
	ON (ct.CourseID = lv.CourseID)
	AND (ct.TechnologyID = lv.TechnologyID)
	WHEN MATCHED THEN
			UPDATE SET 
			     [UpdatedBy] = @CurrentUser
           	    ,[ChangeDatetime] = @CurrentDatetime
	WHEN NOT MATCHED BY TARGET THEN
			INSERT 
			(    productId
				,TechnologyID
			    ,[CreatedBy]
			    ,[UpdatedBy]
			    ,[CreateDatetime]
           	    ,[ChangeDatetime]
			)
			VALUES
			(
				 @CourseID
				,@TechnologyID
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
    ON OBJECT::[MSLCatalog].[spUpdateInsertCourseTechnology] TO [MLXAdmin]
    AS [MLXOwner];

