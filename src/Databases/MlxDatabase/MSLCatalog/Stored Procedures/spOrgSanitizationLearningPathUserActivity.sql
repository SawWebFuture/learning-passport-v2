/* This SP is used to remove entry from LearningPathUserActivity table where there is a mismatch between user & learning path's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationLearningPathUserActivity]
	@BatchSize INT,
	@IsGlobalContentEnabled BIT
AS
BEGIN         
BEGIN TRY

	DECLARE @LearningPathMembership TABLE (LearningPathID INT, UserID INT)
	CREATE TABLE #batchEntries (LearningPathID INT, UserID INT)
	
	INSERT INTO @LearningPathMembership
	SELECT lpua.LearningPathID, lpua.UserID from [MSLCatalog].[LearningPath] lp
	JOIN [MSLCatalog].[LearningPathUserActivity] lpua ON (@IsGlobalContentEnabled = 0 OR (@IsGlobalContentEnabled = 1 AND lp.OrgId!= 1)) AND lp.LearningPathID = lpua.LearningPathID
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = lpua.UserId
	WHERE lp.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @LearningPathMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @LearningPathMembership
		OUTPUT deleted.LearningPathID, deleted.UserID INTO #batchEntries
		
		DELETE lpua FROM [MSLCatalog].[LearningPathUserActivity] lpua
		JOIN #batchEntries be ON be.UserID = lpua.UserID AND be.LearningPathID = lpua.LearningPathID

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
    ON OBJECT::[MSLCatalog].[spOrgSanitizationLearningPathUserActivity] TO [MLXSQLService]
    AS [MLXOwner];