CREATE PROCEDURE [MSLCatalog].[spGetCourseUsers]
       @CourseId int, -- Required
       @PageSize int, -- Required
       @Offset int    -- Required
AS

;WITH UserInfo AS 
(
  SELECT UserId, CreatedDate
  FROM [MSLCatalog].[CourseUsers] as cu
  WHERE cu.CourseId = @CourseId
  ORDER BY cu.CourseId
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY
)
SELECT u.UserId, u.FirstName, u.LastName, u.EmailAddress, UserInfo.CreatedDate
  FROM [MSLCatalog].[MLXUser] AS u
  INNER JOIN UserInfo ON u.UserId = UserInfo.UserId AND u.IsActive = 1;

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCourseUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO
