CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerModuleProgress]
	@UserId INT,
	@CourseId INT,
	@CourseItemId INT,
	@IsComplete BIT,
	@VideoProgressDuration INT,
	@Score FLOAT,
	@Metadata nvarchar(MAX),
	@updateLCA BIT OUTPUT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
		IF EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseId AND CourseItemId = @CourseItemId)
		BEGIN
			IF @IsComplete = 1
			BEGIN
				IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @CourseItemId AND IsComplete = 1 AND Score >= @Score)
				BEGIN
					UPDATE [MSLCatalog].[LearnerModuleProgress] 
						SET [IsComplete] = @IsComplete,
							[CompletedDate] = GETUTCDATE(),
							[VideoProgressDuration] = @VideoProgressDuration,
							[Score] = @Score,
							[Metadata] = @Metadata
						WHERE UserID = @UserId AND CourseID = @CourseId and CourseItemId = @CourseItemId
				
					SET @updateLCA = 1 
				END
			END
			ELSE --if @IsComplete = 0
			BEGIN
				UPDATE [MSLCatalog].[LearnerModuleProgress] 
					SET [VideoProgressDuration] = @VideoProgressDuration,
					[Metadata] = @Metadata
					WHERE UserID = @UserId AND CourseID = @CourseId AND CourseItemId = @CourseItemId
			END
		END
		ELSE
		BEGIN
			INSERT mslcatalog.LearnerModuleProgress (
				UserId,
				CourseId,
				CourseItemId,
				IsComplete,
				VideoProgressDuration,
				Score,
				Metadata,
				CompletedDate)
			VALUES
				(@UserId
				,@CourseId
				,@CourseItemId
				,@IsComplete
				,@VideoProgressDuration
				,@Score
				,@Metadata
				,CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END)
			
			SET @updateLCA = 1 
		END
		COMMIT
		RETURN 0
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		RETURN -1
	END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerModuleProgress] TO [MLXSQLService]
    AS [MLXOwner];
