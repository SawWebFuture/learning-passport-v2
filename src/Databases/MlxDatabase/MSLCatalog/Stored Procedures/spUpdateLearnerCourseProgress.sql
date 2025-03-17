CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerCourseProgress]
	@userId INT,
	@courseId INT
AS 
BEGIN
	BEGIN TRY
		DECLARE  @courseScore FLOAT, @baseCourseId INT, @errorCode INT, @examScore FLOAT
		SELECT @courseScore =ISNULL(ROUND(SUM(case when Q.QuizType = 0 then LMP.score end), 1), 0),
		@examScore =ISNULL(ROUND(SUM(case when Q.QuizType = 1 then LMP.score end), 1), 0)
		FROM MSLCatalog.LearnerModuleProgress LMP
		join MSLCatalog.KC Q on LMP.CourseItemId = Q.CourseItemId  WHERE LMP.userId = @userId and LMP.CourseId = @courseId

		EXEC MSLCatalog.spUpdateLearnerCourseActivityProgress @userId, @courseId, @courseScore,@examScore, @errorCode OUT
		EXEC MSLCatalog.spUpdateCourseCompletionStatus @userId, @courseId

		RETURN 0
	END TRY
	BEGIN CATCH
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerCourseProgress] TO [MLXSQLService]
    AS [MLXOwner];