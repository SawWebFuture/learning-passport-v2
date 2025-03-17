CREATE PROCEDURE [MSLCatalog].[spMigrateCourseUserEntries]
	@offset INT,
	@batchSize INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @adminAndSelfEnrollmentMigrationEntries TABLE (courseId INT, userId INT, enrollmentDate DATETIME);
	
	BEGIN TRY

		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[MLXUser]'))
		BEGIN
			--- Get all migration entries
			INSERT INTO
				@adminAndSelfEnrollmentMigrationEntries
			SELECT
				CU.[courseId],
				CU.[userId],
				CU.[createdDate]
			FROM [MSLCatalog].[CourseUsers] AS CU
			WHERE CU.[UserId] BETWEEN (@offset + 1) AND (@offset + @batchSize) AND NOT EXISTS (
				SELECT 1
				FROM [MSLCatalog].[GroupUser] AS GU
				INNER JOIN [MSLCatalog].[CourseGroup] AS CG
					ON CG.[groupId] = GU.[groupId] AND CG.[courseId] = CU.[courseId] AND GU.[userId] = CU.[userId]
			);

			--- insert into UserCourseEnrollments table
			--- left outer join to UserCourseEnrollments table to ensure we are performing
			--- INSERT IF NOT EXISTS and duplicate entry insertion doesn't fail the query
			INSERT INTO [MSLCatalog].[UserCourseEnrollments] (courseId, userId, enrollmentDate)
			SELECT
				ME.[courseId],
				ME.[userId],
				ME.[enrollmentDate]
			FROM @adminAndSelfEnrollmentMigrationEntries AS ME
			LEFT OUTER JOIN [MSLCatalog].[UserCourseEnrollments] AS UCE
				ON UCE.[courseId] = ME.[courseId] AND UCE.[userId] = ME.[userId]
			WHERE UCE.[courseId] IS NULL AND UCE.[userId] IS NULL;
	
			RETURN 1;
		END

		RETURN 0;
	END TRY
	BEGIN CATCH

		--- return -1 to signal stored procedure error
		RETURN -1;
		
	END CATCH
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spMigrateCourseUserEntries] TO [MLXSQLService]
    AS [MLXOwner];
GO