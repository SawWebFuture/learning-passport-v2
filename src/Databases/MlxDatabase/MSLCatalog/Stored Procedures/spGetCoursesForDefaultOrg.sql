CREATE PROCEDURE MSLCatalog.spGetCoursesForDefaultOrg
@instructorEmailId varchar(255) -- Required
AS

SELECT C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL,
	(CASE WHEN EXISTS (SELECT * FROM MSLCatalog.CourseItems WHERE CourseId = C.CourseID and IsPublished = 0) THEN 0 ELSE 1 END) AS 'IsPublished',
	(CASE WHEN EXISTS (SELECT * FROM MSLCatalog.CourseInstructors WHERE CourseId = C.CourseID and InstructorEmailId = @instructorEmailId) THEN 1 ELSE 0 END) AS 'HasEditAccess'
FROM MSLCatalog.Course C
JOIN MSLCatalog.OfferProduct OP on C.CourseID = OP.CourseID
WHERE C.CourseID IN (SELECT CourseID FROM MSLCatalog.Course WHERE OrgId = 1) -- select all courses from default org for multi-tenant

RETURN 0
GO

GRANT EXECUTE
ON OBJECT::MSLCatalog.spGetCoursesForDefaultOrg TO [MLXSQLService]
AS [MLXOwner];
GO
