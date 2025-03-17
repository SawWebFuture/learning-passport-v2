
CREATE PROCEDURE MSLCatalog.spGetCourseURLByCourseID
	@CourseNumber nvarchar(50), -- required
	@CourseContentURLOut nvarchar(2000) OUTPUT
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
        
    -- check for required parameter
	IF @CourseNumber IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseNumber) is missing at Module(MLX-Core) SP(spGetCourseURLByCourseID)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
     -- query data 
    SELECT @CourseContentURLOut = 
			CourseContentURL
    FROM MSLCatalog.Course c
    WHERE CourseNumber = @CourseNumber
   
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
    ON OBJECT::[MSLCatalog].[spGetCourseURLByCourseID] TO [MLXLearner]
    AS [MLXOwner];

