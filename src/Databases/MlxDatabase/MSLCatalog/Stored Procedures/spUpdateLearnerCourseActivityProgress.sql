CREATE PROCEDURE MSLCatalog.spUpdateLearnerCourseActivityProgress
	@UserId int, -- required
	@CourseId int, -- required
	@Score FLOAT,
	@ExamScore FLOAT,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
		-- Generic 
		 @RowCount int,
		 @ReturnCode int,
		 @CurrentDatetime datetime,
		 @CurrentUser int
		 
	-- Improve performance
	SET NOCOUNT ON
	
  BEGIN TRY
  
	SET @CurrentDatetime = GETUTCDATE()
	SET @CurrentUser = -1
	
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
		
	IF @Score IS NULL 
	BEGIN
		--RAISERROR (N'ERROR: Required input parameter (Score) is missing at Module(MLX-Core) SP(spGetLearnerCourseActivityState)', 16, 2)
		--RAISERROR (50003, 16, 2, N'MLX', N'spGetLearnerCourseActivityState', 2,  N'LearnerToken') -- WITH LOG
		SET @ErrorCode=9
		RETURN @ErrorCode
	END
	
	BEGIN TRANSACTION
	IF EXISTS(SELECT * FROM MSLCatalog.LearnerCourseActivity WHERE UserID = @UserId AND CourseID = @CourseID)
	BEGIN
		UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET Score = @Score, ExamScore = @ExamScore, [ChangeDatetime] = @CurrentDatetime
		WHERE UserID = @UserId AND CourseID = @CourseID
	END
	ELSE
	BEGIN
		INSERT MSLCatalog.LearnerCourseActivity (
			UserId,
			CourseId,
			Score,
			ExamScore,
			ChangeDatetime,
			CreateDatetime)
		VALUES
			(@UserId
			,@CourseId
			,@Score
			,@ExamScore
			,@CurrentDatetime
			,@CurrentDatetime)
	END
	COMMIT
	RETURN 0
  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION;
		-- log the error into LOGErrors table 
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spUpdateLearnerCourseActivityProgress] TO [MLXSQLService]
	AS [MLXOwner];

