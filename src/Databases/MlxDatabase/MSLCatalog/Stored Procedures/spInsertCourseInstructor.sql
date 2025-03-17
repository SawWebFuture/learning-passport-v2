CREATE PROCEDURE MSLCatalog.spInsertCourseInstructor
	@InstructorId int, 
	@CourseId int
AS
BEGIN

	IF NOT EXISTS (SELECT * FROM MSLCatalog.CourseInstructors WHERE InstructorId = @InstructorId and courseid = @CourseId)
	BEGIN
		INSERT MSLCatalog.CourseInstructors (CourseId, InstructorId) VALUES (@CourseId,@InstructorId)
	END
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spInsertCourseInstructor] TO [MLXSQLService]
    AS [MLXOwner];

