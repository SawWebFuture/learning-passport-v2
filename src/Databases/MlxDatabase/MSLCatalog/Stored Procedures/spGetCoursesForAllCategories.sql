
CREATE PROCEDURE MSLCatalog.spGetCoursesForAllCategories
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
        
    -- query data 
    SELECT 
			c.CourseID,
			c.CourseNumber,
			c.CourseTitle,
			c.CourseIconFileURL,
			t.TechnologyName,
			cat.CategoryName
    FROM MSLCatalog.Course c
    INNER JOIN MSLCatalog.CourseTechnology ct
    ON c.CourseID = ct.CourseID
    INNER JOIN MSLCatalog.Technology t
	ON ct.TechnologyID = t.TechnologyID
	INNER JOIN MSLCatalog.Category cat
	ON t.CategoryID = cat.CategoryID
   
    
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
    ON OBJECT::[MSLCatalog].[spGetCoursesForAllCategories] TO [MLXLearner]
    AS [MLXOwner];

