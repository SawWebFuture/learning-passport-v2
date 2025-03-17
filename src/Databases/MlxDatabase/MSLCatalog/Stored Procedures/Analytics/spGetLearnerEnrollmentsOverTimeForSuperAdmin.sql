/*
This SP gets the cumulative number of unique learners enrolled over time for super admin
*/
CREATE PROCEDURE MSLCatalog.spGetLearnerEnrollmentsOverTimeForSuperAdmin
AS
BEGIN
	SET NOCOUNT ON

	-- Get last updated time to show in analytics view
	DECLARE @lastUpdatedTime DATETIME = GETUTCDATE()
	SELECT @lastUpdatedTime = DATEADD(HOUR, DATEDIFF(HOUR, 0, @lastUpdatedTime) - (DATEPART(HOUR, @lastUpdatedTime) % 6), 0)

	SELECT COUNT(UserID) AS NoOfLearnersEnrolled, CAST(CreateDatetime AS DATE) AS EnrollmentDate
		FROM MSLCatalog.MLXUser
		WHERE UserID > 0 AND ObjectType = 0 AND CreateDatetime < @lastUpdatedTime
		GROUP BY CAST(CreateDatetime AS DATE)
		ORDER BY EnrollmentDate
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnerEnrollmentsOverTimeForSuperAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO