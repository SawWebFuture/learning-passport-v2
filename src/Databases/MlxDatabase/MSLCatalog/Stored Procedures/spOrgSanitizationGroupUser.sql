/* This SP is used to remove entry from GroupUser table where there is a mismatch between user & group's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationGroupUser]
	@BatchSize INT
AS
BEGIN         
BEGIN TRY

	DECLARE @GroupMembership TABLE (GroupID INT, UserID INT)
	CREATE TABLE #batchEntries (GroupID INT, UserID INT)
	
	INSERT INTO @GroupMembership
	SELECT gu.GroupID, gu.UserID from [MSLCatalog].[Group] g
	JOIN [MSLCatalog].[GroupUser] gu ON g.GroupID = gu.GroupID AND g.OrgID != 1
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = gu.UserId
	WHERE g.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @GroupMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @GroupMembership
		OUTPUT deleted.GroupID, deleted.UserID INTO #batchEntries
		
		DELETE gu FROM [MSLCatalog].[GroupUser] gu
		JOIN #batchEntries be ON be.UserID = gu.UserID AND be.GroupID = gu.GroupID

		TRUNCATE TABLE #batchEntries;
	END
	RETURN 0

END TRY
 BEGIN CATCH		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spOrgSanitizationGroupUser] TO [MLXSQLService]
    AS [MLXOwner];