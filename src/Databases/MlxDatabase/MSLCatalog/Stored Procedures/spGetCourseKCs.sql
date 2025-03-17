CREATE PROCEDURE [MSLCatalog].[spGetCourseKCs]
    @CourseId INT,
	--userId of currently logged in user to get quiz completion percentage for that user if required.
	--If not required can be sent as 0 and completion percentage will also be returned as 0.
	@userId INT
AS
BEGIN
	IF (@userId <> 0)
	BEGIN
		SELECT L.*, CI.IsPublished,CI.DisplayOrder,
			CAST((CASE WHEN ISNULL(LMP.IsComplete, 0) = 1 THEN 100 ELSE 0 END) AS float) AS CompletionPercentage
		FROM
			MSLCatalog.KC L INNER JOIN MSLCatalog.CourseItems CI
				ON L.CourseItemId = CI.CourseItemId
			LEFT OUTER JOIN MSLCatalog.LearnerModuleProgress LMP
				ON L.CourseItemId = LMP.CourseItemId AND LMP.CourseId = @CourseId
					 AND LMP.UserId = @userId
		WHERE
			 CI.CourseId = @CourseId 
		ORDER BY CI.DisplayOrder
	END
	ELSE
	BEGIN
		SELECT L.*, CI.IsPublished,CI.DisplayOrder,CAST(0 AS float) AS CompletionPercentage
		FROM
			MSLCatalog.KC L INNER JOIN MSLCatalog.CourseItems CI
				ON L.CourseItemId = CI.CourseItemId AND CI.CourseId = @CourseId
		WHERE
			CI.CourseId = @CourseId 
		ORDER BY CI.DisplayOrder
	END
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCourseKCs] TO [MLXSQLService]
    AS [MLXOwner];
GO