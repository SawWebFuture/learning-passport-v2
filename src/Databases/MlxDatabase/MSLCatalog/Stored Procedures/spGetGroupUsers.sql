CREATE PROCEDURE [MSLCatalog].[spGetGroupUsers]
       @GroupId int, -- Required
       @PageSize int, -- Required
       @Offset int    -- Required
AS

SELECT UserId
  FROM [MSLCatalog].[GroupUser] as gu
  WHERE gu.GroupID = @GroupId
  ORDER BY gu.UserId
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO
