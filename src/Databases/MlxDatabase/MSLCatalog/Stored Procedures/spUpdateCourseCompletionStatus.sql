CREATE PROCEDURE [MSLCatalog].[spUpdateCourseCompletionStatus]
	@userId int,
	@courseId int
AS
BEGIN

	DECLARE 
		@totalScoreNeeded INT,
		@usersScore REAL,
		@totalModules INT ,
		@totalCompletions INT,
		@isCourseComplete TINYINT,
		@maxCourseItemCompletionDate DATETIME;

	DECLARE @certificationKCs TABLE(KCId INT, TotalScore INT)

	BEGIN
		SELECT @totalModules = COUNT(*) FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1;

		SELECT @totalCompletions = COUNT(*), @maxCourseItemCompletionDate = MAX(completedDate) 
			FROM MSLCatalog.LearnerModuleProgress WHERE userId = @userId AND CourseId = @courseId AND IsComplete = 1;
		
		SELECT @isCourseComplete = IIF((@totalModules > 0 AND @totalModules = @totalCompletions), 1, 0);
	END

	IF EXISTS (SELECT 1 FROM MSLCatalog.LearnerCourseActivity WHERE UserID = @userId AND CourseID = @courseId)
	BEGIN
		UPDATE MSLCatalog.LearnerCourseActivity
		SET CompletionStatus = @isCourseComplete,
			CourseEndDatetime = CASE WHEN @isCourseComplete = 1 THEN @maxCourseItemCompletionDate END
		WHERE UserID = @userId AND CourseID = @courseId
	END

END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateCourseCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];
