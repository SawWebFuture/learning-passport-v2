CREATE PROCEDURE MSLCatalog.spAssignCourseToUsers   
    @courseId int,  
    @userIds varchar(max)  
AS  
BEGIN  
  BEGIN TRY  
    DECLARE @UserId int  
  
    -- Create a temp table with user ids.  
    DECLARE @UserIds_Table TABLE (  
      UserId int  
    )  
  
    -- Add user ids to temp table.  
    INSERT INTO @UserIds_Table  
      SELECT  
        value  
      FROM MSLCatalog.FnSplit(@userIds, ',')  
  
    DECLARE @UserIds_Table_Cursor CURSOR  
    SET @UserIds_Table_Cursor = CURSOR FOR  
    SELECT  
      UserId  
    FROM @UserIds_Table  
  
    OPEN @UserIds_Table_Cursor  
    FETCH NEXT FROM @UserIds_Table_Cursor INTO @userId  
    WHILE @@FETCH_STATUS = 0  
    BEGIN
      IF (NOT EXISTS (SELECT  
          1  
        FROM MSLCatalog.CourseUsers  
        WHERE CourseId = @courseId  
        AND UserId = @userId)  
        )  
      BEGIN  
        INSERT INTO MSLCatalog.CourseUsers 
          VALUES (@courseId, @userId, GETUTCDATE())
      END 
      
      -- this will be only table to insert to when admin assigns
      -- course user inserts will be removed in later release
      IF (NOT EXISTS (SELECT  
          1  
        FROM MSLCatalog.UserCourseEnrollments  
        WHERE CourseId = @courseId  
        AND UserId = @userId)  
        )  
      BEGIN  
        INSERT INTO MSLCatalog.UserCourseEnrollments  
          VALUES (@courseId, @userId, GETUTCDATE())  
      END 
	  
	  IF (EXISTS (SELECT
	  1 FROM MSLCatalog.LearnerCourseActivity
	  WHERE CourseID = @courseId
	  AND UserID = @UserId)
	  )
		BEGIN
			UPDATE MSLCatalog.LearnerCourseActivity
            SET CourseEndDatetime =
                CASE WHEN CompletionStatus = 1 THEN GETUTCDATE()
                ELSE NULL END,
            CourseStartDatetime = GETUTCDATE()
            WHERE CourseID = @courseId
			AND UserID = @UserId
		END
      FETCH NEXT FROM @UserIds_Table_Cursor INTO @userId  
    END  
  
    -- Cleaning up.  
    DELETE @UserIds_Table  
    CLOSE @UserIds_Table_Cursor  
    DEALLOCATE @UserIds_Table_Cursor  
  END TRY  
  BEGIN CATCH  
    DECLARE @error nvarchar(max)  
    SELECT  
      @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())  
  
    -- log the error into ErrorLog table  
    DECLARE @ErrorLogIDOut int  
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;  
  
    -- Call the procedure to raise the original error.  
    EXEC MSLCatalog.spRethrowError;  
  
    RETURN -1  
  END CATCH  
END
GO
GRANT EXECUTE
ON OBJECT :: MSLCatalog.spAssignCourseToUsers TO MLXSQLService AS MLXOwner;
