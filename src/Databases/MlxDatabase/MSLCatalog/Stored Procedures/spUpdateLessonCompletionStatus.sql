CREATE PROCEDURE [MSLCatalog].[spUpdateLessonCompletionStatus]
	@UserId INT,
	@CourseId INT,
	@CourseItemId INT,
	@IsComplete BIT,
	@VideoProgressDuration INT,
	@Score FLOAT,
	@Metadata nvarchar(MAX),
	@IsLCAUpdated BIT OUTPUT
AS 
BEGIN
	BEGIN TRY
		DECLARE @updateLCA BIT = 0
		DECLARE @lessonID INT

		EXEC MSLCatalog.spUpdateLearnerModuleProgress @UserId, @CourseId, @CourseItemId, @IsComplete, @VideoProgressDuration, @Score, @Metadata, @updateLCA OUTPUT

		IF @updateLCA = 1
		BEGIN
			EXEC MSLCatalog.spUpdateLearnerCourseProgress @UserId, @CourseId
		END

		SET @IsLCAUpdated = @updateLCA

		SELECT @lessonID = [LessonId] FROM [MSLCatalog].[Lesson] WHERE [CourseItemId] = @CourseItemId
		UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET [LastLessonID] = @lessonID
			WHERE UserID = @UserId AND CourseID = @CourseId

		RETURN 0
	END TRY
	BEGIN CATCH
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLessonCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];