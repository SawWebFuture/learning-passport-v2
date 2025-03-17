
CREATE PROCEDURE MSLCatalog.spUpdateInsertCourseBookmarkForUser
	@UserID int, -- required
	@CourseID int, -- required
	@BookmarkLink nvarchar(300) -- optional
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
		UserID int, 
		CourseID int, 
		BookmarkLink nvarchar(300) 
	)

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @UserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (UserID) is missing at Module(MLX-Core) SP(spUpdateInsertCourseBookmarkForUser)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertCourseBookmarkForUser', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @CourseID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseID) is missing at Module(MLX-Core) SP(spUpdateInsertCourseBookmarkForUser)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertCourseBookmarkForUser', 1,  N'LearnerToken') -- WITH LOG
	END
    
    -- load values into @LoadValue
    INSERT INTO @LoadValues 
    (   UserID, 
		CourseID , 
		BookmarkLink 
	)
	VALUES 
	(
		@UserID ,
		@CourseID  ,
		@BookmarkLink 
	)
	
	-- now Update/Insert Course table
	MERGE MSLCatalog.Bookmark l 
	USING @LoadValues lv
	ON (l.UserID = lv.UserID
	AND l.CourseID = lv.CourseID)
	WHEN MATCHED THEN
			UPDATE SET 
				  l.BookmarkLink = lv.BookmarkLink
			     ,[UpdatedBy] = @CurrentUser
           	    ,[ChangeDatetime] = @CurrentDatetime
	WHEN NOT MATCHED BY TARGET THEN
			INSERT 
			(    UserID
				,CourseID
				,BookmarkLink
			    ,[CreatedBy]
			    ,[UpdatedBy]
			    ,[CreateDatetime]
           	    ,[ChangeDatetime]
			)
			VALUES
			(
				 @UserID
				,@CourseID
				,@BookmarkLink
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
    ON OBJECT::[MSLCatalog].[spUpdateInsertCourseBookmarkForUser] TO [MLXLearner]
    AS [MLXOwner];

