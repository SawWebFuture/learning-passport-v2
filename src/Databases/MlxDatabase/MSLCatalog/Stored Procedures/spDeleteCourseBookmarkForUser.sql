
CREATE PROCEDURE MSLCatalog.spDeleteCourseBookmarkForUser
	@UserID int, -- required
	@CourseID int -- required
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
	IF @UserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (UserID) is missing at Module(MLX-Core) SP(spDeleteCourseBookmarkForUser)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spDeleteCourseBookmarkForUser', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @CourseID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseID) is missing at Module(MLX-Core) SP(spDeleteCourseBookmarkForUser)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spDeleteCourseBookmarkForUser', 1,  N'LearnerToken') -- WITH LOG
	END
    
    DELETE FROM MSLCatalog.Bookmark
	WHERE UserID = @UserID 
	AND CourseID = @CourseID
	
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
    ON OBJECT::[MSLCatalog].[spDeleteCourseBookmarkForUser] TO [MLXLearner]
    AS [MLXOwner];

