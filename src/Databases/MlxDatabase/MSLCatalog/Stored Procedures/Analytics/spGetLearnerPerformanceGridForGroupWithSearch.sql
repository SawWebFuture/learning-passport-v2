/* This stored procedure will be used to get/search the the User Ids, User names, Extended Profile, Number Of Courses Completed, Number of Certificates Received, Avg Quiz Score and Course Completion Percentage for each user in a group considering ONLY the courses mapped to specific group in batches */
CREATE PROCEDURE [MSLCatalog].[spGetLearnerPerformanceGridForGroupWithSearch]
	@groupId INT,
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
				ON GU.UserId = MU.UserID AND GU.GroupID = @groupId AND MU.IsActive = 1
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
ELSE
BEGIN
	DECLARE @searchTermWithContains NVARCHAR(104) = '%' + @searchTerm + '%'
	-- Populating #SearchedUsers TEMP table with searched user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER LOOP JOIN MSLCatalog.MLXUser MU
				ON GroupID = @groupId AND GU.UserId = MU.UserID AND MU.IsActive = 1
			WHERE (MU.FirstName LIKE @searchTermWithContains
				OR MU.LastName LIKE @searchTermWithContains
				OR MU.EmailAddress LIKE @searchTermWithContains
				OR (MU.FirstName +  ' ' + MU.LastName) LIKE @searchTermWithContains)
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
END

-- calculating the number of courses in specified group
DECLARE @totalCoursesInGroup INT = (SELECT COUNT(CourseId) FROM MSLCatalog.CourseGroup WHERE GroupID = @groupId);

-- cte1 to calculate the average quiz score considering ONLY courses mapped to specific group id.
;WITH cte1 AS (SELECT SU.UserId, @totalCoursesInGroup AS CoursesEnrolled,
			ROUND(CASE WHEN COUNT(KC.KCId) = 0 THEN 0 
					ELSE ISNULL(SUM(LMP.Score), 0) / Count(KC.KCId) END, 2) AS AvgQuizScore
			FROM MSLCatalog.LearnerModuleProgress LMP
			INNER JOIN MSLCatalog.KC KC
				ON LMP.CourseItemId = KC.CourseItemId
			INNER JOIN MSLCatalog.CourseGroup CG
				ON LMP.CourseId = CG.CourseId and CG.GroupID = @groupId
			RIGHT JOIN #SearchedUsers SU
				ON SU.UserId = LMP.UserId
			GROUP BY SU.UserId),

-- cte2 to filter rows from LCA correponding to courses mapped to specific group id and calculate courses completed, 
-- certificates received and course completion percentage.
cte2 AS (SELECT SU.UserID as UserID, COUNT(LCA.CourseId) AS CoursesCompleted, 
	COUNT(LCA.CertificateUrl) AS NumberOfCertificatesReceived,
	ROUND((CASE WHEN @totalCoursesInGroup = 0 THEN 0 
			ELSE CAST(COUNT(LCA.CourseId) AS float) / @totalCoursesInGroup END) * 100, 2) AS CourseCompletionPercentage
		FROM MSLCatalog.LearnerCourseActivity LCA
		INNER JOIN MSLCatalog.CourseGroup CG
			ON LCA.CourseId = CG.CourseId and CG.GroupId = @groupId and LCA.CompletionStatus = 1
		RIGHT JOIN #SearchedUsers SU
			ON SU.UserId = LCA.UserId
		GROUP BY SU.UserId)

-- merging results from cte1 and cte2
SELECT SU.UserId, SU.FirstName, SU.LastName, SU.EmailAddress, SU.ProfilePicUrl, SU.CustomProfileFields, cte1.CoursesEnrolled, cte1.AvgQuizScore,
	cte2.CoursesCompleted AS CoursesCompleted,
	cte2.NumberOfCertificatesReceived AS NumberOfCertificatesReceived,
	cte2.CourseCompletionPercentage AS CourseCompletionPercentage
	FROM #SearchedUsers AS SU
	INNER JOIN cte1
		ON SU.UserId = cte1.UserId
	INNER JOIN cte2
		ON SU.UserId = cte2.UserID
	ORDER BY SU.FirstName, SU.LastName
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearnerPerformanceGridForGroupWithSearch] TO [MLXSQLService]
    AS [MLXOwner];
GO