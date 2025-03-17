CREATE PROCEDURE [MSLCatalog].[spDeleteCourse]
    @courseId INT,
	@byUserId int
AS
BEGIN
BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Delete [Course]', null, null, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	DELETE FROM MSLCatalog.CourseGroup WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.RestrictedCourseGroup WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.LearningPathCourseMap WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID = @courseId
	-- TODO: Remove RootCourseProduct
	DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID = @courseId
	-- TODO: Delete this once product table is removed.
	DELETE FROM MSLCatalog.Product WHERE ProductID = @courseId

END TRY
BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1	
END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteCourse] TO [MLXSQLService]
    AS [MLXOwner];
