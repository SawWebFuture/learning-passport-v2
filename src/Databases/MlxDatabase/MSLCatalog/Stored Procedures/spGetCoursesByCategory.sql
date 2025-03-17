
CREATE PROCEDURE MSLCatalog.spGetCoursesByCategory
	@CategoryName nvarchar(100) -- optional, if it is not set, default to "Technology"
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
		 @LearnerID int

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- set default value if it is NULL
	IF @CategoryName IS NULL 
	BEGIN
		SET @CategoryName = N'Technology'
	END
        
    -- query data 
    SELECT 
			c.CourseID,
			c.CourseNumber,
			c.CourseTitle,
			c.CourseIconFileURL
    FROM MSLCatalog.Course c
    INNER JOIN MSLCatalog.CourseTechnology ct
    ON c.CourseID = ct.CourseID
    INNER JOIN MSLCatalog.Technology t
	ON ct.TechnologyID = t.TechnologyID
	INNER JOIN MSLCatalog.Category cat
	ON t.CategoryID = cat.CategoryID
    WHERE cat.CategoryName = @CategoryName
    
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
    ON OBJECT::[MSLCatalog].[spGetCoursesByCategory] TO [MLXLearner]
    AS [MLXOwner];

