CREATE PROCEDURE MSLCatalog.spUpdateLearnerModuleActivityProgress
	@UserId int, -- required
	@CourseId int, -- required
	@CourseItemId int, -- required
	@Score real,
	@IsComplete bit,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		 @userAttempts INT,
		 @allowedAttempts INT
		 
    -- Improve performance
    SET NOCOUNT ON
    
  BEGIN TRY
     
    -- check for required parameters
	IF @CourseId IS NULL 
	BEGIN
		--RAISERROR (N'ERROR: Required input parameter (CourseId) is missing at Module(MLX-Core) SP(spGetLearnerCourseActivityState)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spGetLearnerCourseActivityState', 1,  N'CourseNumber') -- WITH LOG,
		SET @ErrorCode=1
		RETURN @ErrorCode
	END

	IF @UserId IS NULL 
	BEGIN
		SET @ErrorCode=2
		RETURN @ErrorCode
	END

	IF @CourseItemId IS NULL 
	BEGIN
		SET @ErrorCode=3
		RETURN @ErrorCode
	END

	BEGIN TRANSACTION
    IF EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId)
	BEGIN
	SELECT @allowedAttempts = NumOfAttempts FROM MSLCatalog.KC KC JOIN MSLCatalog.CourseItems CI ON KC.CourseItemId = CI.CourseItemId AND CI.CourseItemId = @CourseItemId AND CI.IsPublished = 1

	SELECT @userAttempts = UserAttempts FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId

		IF @userAttempts< @allowedAttempts
		BEGIN
		UPDATE [MSLCatalog].[LearnerModuleProgress] 
			SET [Score] = ISNULL(@Score, 0.0)
			WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId
		END
		ELSE
		BEGIN
		SET @ErrorCode=4
		RETURN @ErrorCode
		END


		IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @CourseItemId AND IsComplete = @IsComplete)
		BEGIN
			UPDATE [MSLCatalog].[LearnerModuleProgress] 
				SET [IsComplete] = @IsComplete,
				[CompletedDate] = CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END
				WHERE UserID = @UserId AND CourseID = @CourseID and CourseItemId = @CourseItemId 
		END

	END
	ELSE
	BEGIN
		INSERT MSLCatalog.LearnerModuleProgress (
			UserId,
			CourseId,
			CourseItemId, 
			IsComplete, 
			Score,
			CompletedDate,
			UserAttempts)
		VALUES
			(@UserId
			,@CourseId
			,@CourseItemId
			,@IsComplete
			,ISNULL(@Score, 0.0)
			,CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END,
			0)
	END
	COMMIT
	RETURN 0
  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerModuleActivityProgress] TO [MLXSQLService]
    AS [MLXOwner];