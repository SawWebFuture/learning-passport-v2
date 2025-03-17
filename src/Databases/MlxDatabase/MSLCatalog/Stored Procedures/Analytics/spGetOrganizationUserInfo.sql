-- This sp return user
--  UserId, 
--  FirstName,
--  LastName,
--  EmailAddress,
--  CustomProfileFields,
--  Groups
-- of the users in an organization. 

CREATE PROCEDURE MSLCatalog.spGetOrganizationUserInfo
  @orgId INT,
  @skip INT, 
  @take INT
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY

    -- Creating temp table to store user info
    CREATE TABLE #TempUsers
    (
      UserId INT,
      FirstName NVARCHAR(256),
      LastName NVARCHAR(256),
      EmailAddress NVARCHAR(512),
      CustomProfileFields NVARCHAR (MAX)
    )

    CREATE CLUSTERED INDEX [CIdx_SU_UserId] 
      ON #TempUsers ([UserId])

    -- Insert users from 'MLXUser' belonging to the selected organization.
    INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, CustomProfileFields)
      SELECT UserID, FirstName, LastName, EmailAddress, CustomProfileFields
        FROM  MSLCatalog.MLXUser 
        WHERE OrganizationID = @orgId AND UserID > 0 AND ObjectType = 0 
        ORDER BY UserId 
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY

    -- For each user find all the groups user is part of,
    -- find group names and contact them with ';'
    SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields, STRING_AGG(G.GroupName, ';') GroupNames
      FROM #TempUsers U
        LEFT JOIN MSLCatalog.GroupUser GU
          ON U.UserID = GU.UserId
        LEFT JOIN MSLCatalog.[Group] G
          ON GU.GroupID = G.GroupID
      GROUP BY U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields
      ORDER BY U.UserId DESC

  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
  ON OBJECT::MSLCatalog.spGetOrganizationUserInfo TO MLXSQLService AS MLXOwner;
