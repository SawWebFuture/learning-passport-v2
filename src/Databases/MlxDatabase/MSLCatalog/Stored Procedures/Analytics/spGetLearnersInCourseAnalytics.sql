/*This sp will be used to get data for learners enrolled in course with optional search.*/
CREATE PROCEDURE [MSLCatalog].[spGetLearnersInCourseAnalytics]
    @CourseId INT,
    @skipRows INT,
    @takeRows INT,
	@searchTerm NVARCHAR(100)
AS
BEGIN
	DECLARE @CourseName NVARCHAR(MAX), @CourseRegistrationFlow INT
	SELECT @CourseName = CourseName, @CourseRegistrationFlow = CourseRegistrationFlow FROM [MSLCatalog].[Course] WHERE CourseId = @courseId AND IsPublished = 1
	
	;WITH cte AS(
		SELECT U.UserID AS UserId, U.EmailAddress AS UserEmail, U.ProfilePicUrl AS UserImage, U.FirstName + ' ' + U.LastName AS LearnerName
		FROM MSLCatalog.MLXUser U
			WHERE U.UserID > 0 AND U.ObjectType = 0 AND @courseRegistrationFlow = 1	-- UserId > 0 check to avoid fetching Default System User (UserId = -1)
		ORDER BY U.UserID
			OFFSET @skipRows ROWS
			FETCH NEXT @takeRows ROWS ONLY
		UNION
		SELECT CU.UserId  AS UserId, U.EmailAddress AS UserEmail, U.ProfilePicUrl AS UserImage, U.FirstName + ' ' + U.LastName As LearnerName
		FROM MSLCatalog.Course C
		INNER JOIN MSLCatalog.CourseUsers CU ON (C.CourseID = CU.CourseId) AND C.CourseId = @CourseId
		JOIN MSLCatalog.MLXUser U
			ON CU.UserId = U.UserID
				WHERE @courseRegistrationFlow <> 1
		ORDER BY U.UserID
			OFFSET @skipRows ROWS
			FETCH NEXT @takeRows ROWS ONLY
	)

	SELECT C.CourseID AS ModuleId, C.CourseName AS ModuleName, C.ParentCourseId AS ParentCourseId, C.ContentLanguage AS ContentLanguage, U.UserID, U.UserEmail, U.UserImage,
	CASE
		WHEN (C.NumPublishedLessons + C.NumPublishedKCs) > 0 THEN CAST(ISNULL(ROUND(SUM(CAST(LMP.IsComplete AS FLOAT)) / (C.NumPublishedLessons + C.NumPublishedKCs) * 100, 2), 0) AS NVARCHAR)
		ELSE 'NOT APPLICABLE'
	END AS CourseCompletionPercentage,
	SUM(CASE WHEN L.LessonId IS NOT NULL AND LMP.IsComplete = 1 THEN 1 ELSE 0 END) AS LessonsCompleted,
	SUM(CASE WHEN KC.KCId IS NOT NULL AND LMP.IsComplete = 1 THEN 1 ELSE 0 END) AS QuizzesCompleted,
	CASE
		WHEN C.NumPublishedKCs > 0 THEN CAST(ISNULL((SUM(LMP.Score) / C.NumPublishedKCs), 0) AS NVARCHAR)
		ELSE 'NOT APPLICABLE'
	END AS AverageScore,
	CASE 
		WHEN SUM(CAST(LMP.IsComplete AS INT)) = (C.NumPublishedLessons + C.NumPublishedKCs) THEN 1
		ELSE 0
	END AS CourseCompleted,
	U.LearnerName
	FROM cte U
		INNER JOIN [MSLCatalog].[Course] C ON C.ParentCourseId = @CourseId
		LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = U.UserId AND LMP.CourseId = C.CourseID
		LEFT JOIN [MSLCatalog].[Lesson] L ON L.CourseItemId = LMP.CourseItemId
		LEFT JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = LMP.CourseItemId
	WHERE (@searchTerm IS NULL OR (U.LearnerName LIKE '%'+@searchTerm+'%' OR U.UserEmail LIKE '%'+@searchTerm+'%'))
	GROUP BY C.CourseID, C.CourseName, C.ParentCourseId, C.NumPublishedLessons, C.NumPublishedKCs,  C.ContentLanguage, U.UserID, U.UserEmail, U.UserImage, U.LearnerName
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnersInCourseAnalytics TO [MLXSQLService]
    AS [MLXOwner];