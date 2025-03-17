/* This SP is used to update CourseEndDatetime column in LearnerCourseActivity table as maximum of CompletedDate column in LearnerModuleProgress table 
*/
CREATE PROCEDURE [MSLCatalog].[spRectifyCourseCompletionDate]
	@offset INT,
	@batchSize INT
AS
BEGIN         
	SET NOCOUNT ON;

	DECLARE @lcaBatch TABLE (learnerCourseActivityId INT, courseCompletionDate DATETIME);

	BEGIN TRY
	
		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[LearnerCourseActivity]'))
		BEGIN
			-- get the completion date for the course
			-- basis the maximum of completed date of its underlying lessons/assessments
			INSERT INTO @lcaBatch
			SELECT
				LCA.[learnerCourseActivityId],
				MAX(LMP.[completedDate])
			FROM
				[MSLCatalog].[LearnerCourseActivity] AS LCA 
			INNER JOIN [MSLCatalog].[LearnerModuleProgress] AS LMP 
				ON LCA.[userId] = LMP.[userId] AND LCA.[courseId] = LMP.[courseId] 
			WHERE LCA.[learnerCourseActivityId] BETWEEN (@offset + 1) AND (@offset + @batchSize) AND LCA.[completionStatus] = 1
			GROUP BY
				LCA.[learnerCourseActivityId];

			UPDATE
				LCA
			SET
				courseEndDatetime = LCAB.[courseCompletionDate]
			FROM  
				[MSLCatalog].[LearnerCourseActivity] AS LCA 
			INNER JOIN @lcaBatch AS LCAB 
				ON LCA.[learnerCourseActivityId] = LCAB.[learnerCourseActivityId];			
		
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
    ON OBJECT::[MSLCatalog].[spRectifyCourseCompletionDate] TO [MLXSQLService]
    AS [MLXOwner];
GO