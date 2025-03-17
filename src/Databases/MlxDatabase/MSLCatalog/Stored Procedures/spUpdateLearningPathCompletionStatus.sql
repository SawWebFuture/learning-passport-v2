/* This sp is to get the count of how many users have completed learning paths and insert records into LearningPathUserActivities Table for group assignments*/
CREATE PROCEDURE [MSLCatalog].[spUpdateLearningPathCompletionStatus]
@UserId int, -- required
@CourseId int -- required
AS
BEGIN	
	DECLARE @LearningPathList_Table TABLE (LearningPathID INT);
	
	-- Get the list of learning paths containing this course
	INSERT INTO @LearningPathList_Table
		SELECT [LearningPathID]
		FROM [MSLCatalog].[LearningPathCourseMap]
		WHERE [CourseID] = @CourseId

	-- reactively insert into learningPathUserActivity table when a user has completed
	-- from release subsequent to release/march23, enrolling learning path to group will
	-- not insert LPUA entries for all users of the group (pro-active). Instead, we insert
	-- when a course of the learning path is completed (reactive)
	INSERT INTO [MSLCatalog].[LearningPathUserActivity] ([LearningPathID], [UserID]) 
		SELECT
			LPL.[LearningPathID],
			@UserId
		FROM @LearningPathList_Table AS LPL
		LEFT OUTER JOIN [MSLCatalog].[LearningPathUserActivity] AS LPUA
			ON LPUA.[LearningPathID] = LPL.[LearningPathID] AND LPUA.[UserID] = @UserId
		WHERE EXISTS (
			SELECT 1
			FROM [MSLCatalog].[GroupUser] AS GU
			INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
				ON LPGA.[groupId] = GU.[groupId] AND GU.[userId] = @UserId AND LPGA.[learningPathId] = LPL.[learningPathId]
		) AND LPUA.[UserID] IS NULL AND LPUA.[LearningPathID] IS NULL;

	DECLARE @LearningPathCompletion_Table TABLE (LearningPathID INT, CompletionPercentage FLOAT);

	-- Calculate the Completion percentage for each of these learning paths and the specified user
	INSERT INTO @LearningPathCompletion_Table
		SELECT
			[LearningPath].[LearningPathID] AS [LearningPathID],
			CASE WHEN COUNT([LearningPathCourseMap].[CourseID]) > 0 THEN CAST(SUM([LCA].CompletionStatus) AS FLOAT) / COUNT([LearningPathCourseMap].[CourseID]) * 100 ELSE CAST (0 AS FLOAT) END AS [CompletionPercentage]
			FROM [MSLCatalog].[LearningPathUserActivity] AS [LearningPathUserActivity]
				INNER JOIN @LearningPathList_Table AS [LearningPaths]
					ON [LearningPathUserActivity].[UserID] = @UserId AND [LearningPathUserActivity].[LearningPathID] = [LearningPaths].[LearningPathID]
				INNER JOIN [MSLCatalog].[LearningPath] AS [LearningPath]
					ON [LearningPath].[LearningPathID] = [LearningPathUserActivity].[LearningPathID]
				INNER JOIN [MSLCatalog].[LearningPathCourseMap] AS [LearningPathCourseMap]
					ON [LearningPath].[LearningPathID] = [LearningPathCourseMap].[LearningPathID]			
				INNER JOIN [MSLCatalog].[Course] AS [Course]
					ON [LearningPathCourseMap].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1
				INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
					ON [Course].[CourseID] = [OP].[CourseID]
				LEFT JOIN [MSLCatalog].[LearnerCourseActivity] AS [LCA]
					ON ([Course].[CourseID] = [LCA].[CourseId] OR [Course].[ParentCourseId] = [LCA].[CourseId]) AND ([LCA].[UserID] = [LearningPathUserActivity].[UserID])			
				GROUP BY [LearningPath].[LearningPathID]
	
	-- Update the learning path completion Status
	-- Here completion percentage can be more than 100% if user have completed different version of the same course.
	UPDATE [MSLCatalog].[LearningPathUserActivity]
	SET
		[CompletionStatus] = (CASE WHEN [LearningPathCompletionStatus].[CompletionPercentage] >= 100 THEN 1 ELSE 0 END),
		[ChangeDatetime] = (CASE WHEN [LearningPathCompletionStatus].[CompletionPercentage] >= 100 THEN GETUTCDATE() ELSE ChangeDatetime END)
	FROM [MSLCatalog].[LearningPathUserActivity]
	INNER JOIN @LearningPathCompletion_Table AS [LearningPathCompletionStatus]
		ON [LearningPathCompletionStatus].[LearningPathID] = [MSLCatalog].[LearningPathUserActivity].[LearningPathID] AND [MSLCatalog].[LearningPathUserActivity].[UserID] = @UserId;
	
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearningPathCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];
GO