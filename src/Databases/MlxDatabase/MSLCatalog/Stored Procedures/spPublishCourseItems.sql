CREATE PROCEDURE [MSLCatalog].[spPublishCourseItems]
	@CourseId int,
	@byUserId int
AS
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Publish [Course]', null, null, null, null, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit, @publishedLessons int = 0, @publishedKCs int = 0
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

    UPDATE 
		[MSLCatalog].[CourseItems] 
	SET 
		IsPublished = 1
	WHERE
		CourseId = @CourseId

	select @publishedLessons = count(*) from CourseItems join Lesson on CourseItems.CourseItemId = Lesson.CourseItemId and CourseItems.IsPublished = 1
		WHERE CourseItems.CourseId = @CourseId 
	select @publishedKCs = count(*) from CourseItems join KC on CourseItems.CourseItemId = KC.CourseItemId and CourseItems.IsPublished = 1
		WHERE CourseItems.CourseId = @CourseId
	UPDATE 
		[MSLCatalog].[Course]
	SET 
		IsPublished =1, NumPublishedLessons = @publishedLessons , NumPublishedKCs = @publishedKCs
	WHERE 
		CourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spPublishCourseItems] TO [MLXSQLService]
    AS [MLXOwner];
GO