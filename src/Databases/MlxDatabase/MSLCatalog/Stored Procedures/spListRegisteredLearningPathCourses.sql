CREATE PROCEDURE [MSLCatalog].[spListRegisteredLearningPathCourses]
	@userId INT
AS
BEGIN
	SET NOCOUNT ON;

    WITH enrolledLearningPathIds AS (
        SELECT
            LPGA.[learningPathId]
        FROM [MSLCatalog].[GroupUser] AS GU
        INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
            ON LPGA.[groupId] = GU.[groupId] AND GU.[userId] = @userId

        UNION

        SELECT
            [learningPathId]
        FROM [MSLCatalog].[LearningPathUserActivity]
        WHERE [userId] = @userId
    )

	SELECT
        LP.[learningPathId],
        LPCM.[courseId],
        LP.[name] AS [learningPathName],
        LP.[description] AS [learningPathDescription],
        LP.[localizedNames] AS [learningPathLocalizedNames],
        LP.[localizedDescriptions] AS [learningPathLocalizedDescriptions],
        LP.[defaultLanguageCode] AS [learningPathDefaultLanguageCode],
        LP.[iconFileUrl] AS [learningPathLogo],
        LP.[orderRestrictionEnabled] AS [isOrderRestrictionEnabled]
            
    FROM enrolledLearningPathIds AS LPID
    INNER JOIN mslcatalog.learningPath AS LP
        ON LP.[learningPathId] = LPID.[learningPathId]
    INNER JOIN mslcatalog.learningPathCourseMap AS LPCM
        ON LPCM.[learningPathId] = LP.[learningPathId]

END
GO;

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spListRegisteredLearningPathCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO;
