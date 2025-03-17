CREATE PROCEDURE MSLCatalog.spGetCoursesForInstructor
    @instructorEmailId varchar(255) -- Required
AS

SELECT C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL, 
	(CASE WHEN exists (SELECT * FROM MSLCatalog.CourseItems where CourseId = c.CourseID and IsPublished = 0) THEN 0 ELSE 1 END) as 'IsPublished'
FROM MSLCatalog.Course C
JOIN MSLCatalog.OfferProduct OP on C.CourseID = OP.CourseID 
WHERE C.CourseID IN (SELECT CourseId FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @instructorEmailId)

RETURN 0
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCoursesForInstructor TO [MLXSQLService]
    AS [MLXOwner];
GO
