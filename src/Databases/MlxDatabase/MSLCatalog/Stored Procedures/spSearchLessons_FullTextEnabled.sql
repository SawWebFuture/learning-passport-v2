/*
***[IMPORTANT]***
There is another stored procedure script with the similar name but with different FullText queries. Any changes 
in this stored procedure which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE PROCEDURE [MSLCatalog].[spSearchLessons]
	@searchTerm nvarchar(1000),
	@userId int
AS
BEGIN

	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	
	SELECT TOP 50 L.Title, L.LessonId, L.[Description], L.ThumbnailUrl, CI.CourseId, L.CourseItemId, C.CourseRegistrationFlow, CU.UserId
	FROM
		MSLCatalog.Lesson L 
		JOIN MSLCatalog.CourseItems CI ON L.CourseItemId = CI.CourseItemId
		JOIN MSLCatalog.Course C ON CI.CourseId = C.CourseId
		JOIN MSLCatalog.OfferProduct OP ON C.CourseId = OP.CourseId
		LEFT JOIN [MSLCatalog].[CourseUsers] CU ON C.CourseID = CU.CourseId AND CU.UserId = @userId
	WHERE
		 CI.IsPublished = 1 AND C.CourseRegistrationFlow <> 3 AND C.ImportContentType <> 1 AND
		 (
			FREETEXT((L.Title, L.Tags, L.[Description]), @searchTerm) OR
			L.Tags LIKE @searchSubString OR
			L.Title LIKE @searchSubString OR
			L.[Description] LIKE @searchSubString
		 )		 
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchLessons] TO [MLXSQLService]
	AS [MLXOwner];
GO
