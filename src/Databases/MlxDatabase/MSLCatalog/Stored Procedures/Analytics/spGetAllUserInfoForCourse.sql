/* This stored procedure will be used to get the the User Id, User Name, Custom Profile Fields, State Name and Group Names of all users and course users based on the input parameters  */
CREATE PROCEDURE [MSLCatalog].[spGetAllUserInfoForCourse]
	@courseId int,
	@skipRows int, 
	@takeRows int,
	@adminContact nvarchar(512) = NULL
AS
BEGIN

SET NOCOUNT ON

CREATE TABLE #TempUsers
(
	UserId INT,
	FirstName NVARCHAR(256),
	LastName NVARCHAR(256),
	EmailAddress NVARCHAR(512),
	StateName NVARCHAR(255),
	CustomProfileFields NVARCHAR (4000),
	IsComplete BIT,
	ObjectType SMALLINT,
	OrganizationId int
)

CREATE CLUSTERED INDEX [CIdx_SU_UserId] ON #TempUsers ([UserId])

INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, StateName, CustomProfileFields, IsComplete, ObjectType, OrganizationId)
SELECT UserID, FirstName, LastName, EmailAddress, StateName, CustomProfileFields, IsComplete, ObjectType, OrganizationId
FROM  MSLCatalog.MLXUser ORDER BY UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY

IF @courseId IS NULL OR @courseId = 0
	BEGIN
	SELECT Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete, STRING_AGG(Grp.GroupName, ';') GroupNames
		FROM #TempUsers Usr
			LEFT JOIN [MSLCatalog].[GroupUser] GUser
				ON Usr.UserID = GUser.UserId
			LEFT JOIN [MSLCatalog].[Group] Grp
				ON GUser.GroupID = Grp.GroupID 
	WHERE Usr.UserID > 0 and Usr.ObjectType = 0
	AND (@adminContact IS NULL OR  (Usr.OrganizationID IN (SELECT OrganizationId FROM [MSLCatalog].[OrganizationAdmins] WHERE AdminEmailId = @adminContact)))
	GROUP BY Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete
	ORDER BY Usr.IsComplete DESC, Usr.FirstName, Usr.LastName ASC 
	END

ELSE
	BEGIN
	SELECT Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete, STRING_AGG(Grp.GroupName, ';') GroupNames
		FROM #TempUsers Usr
			LEFT JOIN [MSLCatalog].[GroupUser] GUser
				ON Usr.UserID = GUser.UserId
			LEFT JOIN [MSLCatalog].[Group] Grp
				ON GUser.GroupID = Grp.GroupID
			JOIN [MSLCatalog].[CourseUsers] CUser
				ON Usr.UserID = CUser.UserId AND CUser.CourseId = @courseId
	GROUP BY Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete
	ORDER BY Usr.IsComplete DESC, Usr.FirstName, Usr.LastName ASC 
	END

END
GO

GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spGetAllUserInfoForCourse] TO [MLXSQLService]
	AS [MLXOwner];