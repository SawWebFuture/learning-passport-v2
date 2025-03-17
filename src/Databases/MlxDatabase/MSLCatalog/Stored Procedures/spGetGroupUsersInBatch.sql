CREATE PROCEDURE [MSLCatalog].[spGetGroupUsersInBatch]  
       @GroupId int, -- Required  
       @FirstUserID int, -- Required  
       @LastUserID int    -- Required  
AS  
  
SELECT UserId  
  FROM [MSLCatalog].[GroupUser] as gu  
  WHERE gu.GroupID = @GroupId  
  AND GU.UserId BETWEEN @FirstUserID AND @LastUserID
  ORDER BY gu.UserId

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetGroupUsersInBatch] TO [MLXSQLService]
    AS [MLXOwner];
GO