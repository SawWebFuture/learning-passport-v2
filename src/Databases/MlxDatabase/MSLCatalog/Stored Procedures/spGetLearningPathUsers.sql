CREATE PROCEDURE [MSLCatalog].[spGetLearningPathUsers]
       @LearningPathId int, -- Required
       @PageSize int,       -- Required
       @Offset int          -- Required
AS

;WITH LPUsers AS 
(
  SELECT UserId, CreateDatetime
  FROM [MSLCatalog].[LearningPathUserActivity] as l
  WHERE l.LearningPathID = @LearningPathId
  ORDER BY l.LearningPathID
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY
)
SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, LPUsers.CreateDatetime
  FROM [MSLCatalog].[MLXUser] AS U
  INNER JOIN LPUsers ON U.UserId = LPUsers.UserId AND U.IsActive = 1;

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearningPathUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO
