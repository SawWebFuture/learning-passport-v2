/*
***[IMPORTANT]***
There is another stored procedure script with the similar name but with different FullText queries. Any changes 
in this stored procedure which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE PROCEDURE [MSLCatalog].[spSearchCourses]
	@searchTerm nvarchar(1000),
	@userId int
AS
BEGIN

	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	
	SELECT TOP 50 C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL, C.CourseRegistrationFlow, CU.UserId, C.ImportContentURL, C.ImportContentType
	FROM
		[MSLCatalog].[Course] C
		JOIN MSLCatalog.OfferProduct OP ON C.CourseID = OP.CourseID
		LEFT JOIN MSLCatalog.CourseUsers CU ON C.CourseID = CU.CourseId AND CU.UserId = @userId

	WHERE
		 C.IsPublished = 1 AND C.CourseRegistrationFlow <> 3 AND
		 (
			FREETEXT((C.CourseName, C.[Description]), @searchTerm) OR
			C.CourseName LIKE @searchSubString OR
			C.[Description] LIKE @searchSubString
		 )

END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchCourses] TO [MLXSQLService]
	AS [MLXOwner];
GO
