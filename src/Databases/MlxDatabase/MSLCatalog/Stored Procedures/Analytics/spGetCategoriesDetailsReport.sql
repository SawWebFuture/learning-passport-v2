CREATE PROCEDURE [MSLCatalog].[spGetCategoriesDetailsReport]
	@userId INT
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @roleTypeBitmaskList INT
	SELECT @roleTypeBitmaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE UserID = @userId
	IF (@roleTypeBitMaskList & 64) <> 64 -- is not super admin?
	BEGIN
		RAISERROR (60000, 16, 1) -- access denied
		RETURN
	END

	SELECT O.OfferID, O.OfferName, COUNT(C.CourseId) AS TotalModules, SUM(C.NumPublishedLessons) AS TotalLessons, SUM(C.NumPublishedKCs) AS TotalQuizCount,
	SUM(C.NumCourseEnrollments) AS CourseEnrollments, SUM(C.NumCourseCompletions) AS CourseCompletions,
	CASE
		WHEN SUM(C.NumCourseEnrollments) > 0 THEN ROUND(CAST(SUM(C.NumCourseCompletions) AS FLOAT)/SUM(C.NumCourseEnrollments)*100, 2)
		ELSE 0.0
	END AS CourseCompletionPercentage
	FROM MSLCatalog.Offer O
		INNER JOIN MSLCatalog.OfferProduct OP ON O.OfferID = OP.OfferID
		INNER JOIN MSLCatalog.Course C ON OP.CourseID = C.CourseID AND C.ParentCourseId = C.CourseID
	GROUP BY O.OfferID, O.OfferName
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCategoriesDetailsReport TO [MLXSQLService]
    AS [MLXOwner];
GO
