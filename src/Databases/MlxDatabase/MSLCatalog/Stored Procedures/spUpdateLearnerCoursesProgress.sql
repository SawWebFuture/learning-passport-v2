CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerCoursesProgress]
	@userId INT,
	@courseIds VARCHAR(MAX)
AS 
BEGIN
	BEGIN TRY
		DECLARE @courseIdRow VARCHAR(MAX)

		DECLARE @CourseOuterCursor CURSOR
		SET @CourseOuterCursor = CURSOR FOR
		SELECT Value from MSLCatalog.FnSplit(@courseIds, ',')

		Open @CourseOuterCursor
		Fetch NEXT FROM @CourseOuterCursor INTO @courseIdRow
		WHILE @@FETCH_STATUS = 0
		BEGIN
			exec MSLCatalog.spUpdateLearnerCourseProgress @userId, @courseIdrow
			Fetch NEXT FROM @CourseOuterCursor INTO @courseIdRow
		END
		ClOSE @CourseOuterCursor
		DEALLOCATE @CourseOuterCursor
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
    ON OBJECT::[MSLCatalog].[spUpdateLearnerCoursesProgress] TO [MLXSQLService]
    AS [MLXOwner];