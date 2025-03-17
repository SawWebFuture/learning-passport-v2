/* This stored procedure will be used to get/search the the User Ids, User names, Extended Profile, Number Of Courses Completed, Number of Certificates Received, Avg Quiz Score and Course Completion Percentage for each user in a group considering ONLY the courses mapped to specific group in batches */
CREATE PROCEDURE [MSLCatalog].[spGetLearnerPerformanceGridForGroupInCourseWithSearch]
	@groupId INT,
	@courseId INT,
    @skipRows INT,
    @takeRows INT,
	@searchTerm NVARCHAR(100)
AS
BEGIN
SET NOCOUNT ON

-- Creating TEMP table with required columns from MLXUsers table
CREATE TABLE #SearchedUsers
(
	UserId INT,
	FirstName NVARCHAR(256),
	LastName NVARCHAR(256),
	EmailAddress NVARCHAR(512),
	ProfilePicUrl NVARCHAR(2048),
	CustomProfileFields NVARCHAR (4000)
)

CREATE CLUSTERED INDEX [CIdx_SU_UserId] ON #SearchedUsers ([UserId])

IF (@searchTerm IS NULL OR @searchTerm = '')
	-- Populating #SearchedUsers TEMP table with paginated user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER JOIN MSLCatalog.MLXUser MU
				ON GU.UserId = MU.UserID AND GU.GroupID = @groupId
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
ELSE
BEGIN
	DECLARE @searchTermWithContains NVARCHAR(104) = '%' + @searchTerm + '%'
	-- Populating #SearchedUsers TEMP table with searched user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER LOOP JOIN MSLCatalog.MLXUser MU
				ON GroupID = @groupId AND GU.UserId = MU.UserID
			WHERE (MU.FirstName LIKE @searchTermWithContains
				OR MU.LastName LIKE @searchTermWithContains
				OR MU.EmailAddress LIKE @searchTermWithContains
				OR (MU.FirstName +  ' ' + MU.LastName) LIKE @searchTermWithContains)
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
END

-- calculating the number of courseItems in specified Course.
DECLARE @totalCourseItemInCourse INT = (SELECT COUNT(CourseItemId) FROM [MSLCatalog].[CourseItems] WHERE CourseId = @courseId AND IsPublished = 1);

;WITH CTE AS (
	SELECT SU.UserId AS UserId,
	CASE
		WHEN COUNT(KC.KCId) = 0 THEN 0
		ELSE SUM(LMP.Score) / COUNT(KC.KCId)
	END AS AvgQuizScore,
	SUM(CAST(LMP.IsComplete AS INT)) AS CourseModuleCompleted,
	CASE
		WHEN @totalCourseItemInCourse > 0 THEN SUM(CAST(LMP.IsComplete AS FLOAT)) / @totalCourseItemInCourse * 100
		ELSE CAST(0 AS FLOAT)
	END AS CourseCompletionPercentage,
	CASE
		WHEN SUM(CAST(LMP.IsComplete AS INT)) = @totalCourseItemInCourse THEN MAX(LMP.CompletedDate)
	END AS CourseEndDatetime
	FROM #SearchedUsers SU
		LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = SU.UserId AND LMP.CourseId = @courseId
		LEFT JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = LMP.CourseItemId
	GROUP BY SU.UserId)
	
SELECT SU.UserId, SU.FirstName, SU.LastName, SU.EmailAddress, SU.ProfilePicUrl, SU.CustomProfileFields,
	ROUND(CTE.AvgQuizScore, 2) AS AvgQuizScore,
	CTE.CourseModuleCompleted AS CourseModuleCompleted,
	ROUND(CTE.CourseCompletionPercentage, 2) AS CourseCompletionPercentage,
	CTE.CourseEndDatetime AS CourseEndDatetime,
	@totalCourseItemInCourse AS TotalCourseItemInCourse
	FROM #SearchedUsers AS SU
	INNER JOIN CTE ON SU.UserId = CTE.UserId
	ORDER BY SU.FirstName, SU.LastName
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearnerPerformanceGridForGroupInCourseWithSearch] TO [MLXSQLService]
    AS [MLXOwner];