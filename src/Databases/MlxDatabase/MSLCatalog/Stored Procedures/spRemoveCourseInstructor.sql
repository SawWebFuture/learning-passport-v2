CREATE procedure [MSLCatalog].[spRemoveCourseInstructor]
	@instructorEmailId varchar(255),
	@courseId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [Course] Instructor', 'Instructor Email Id', @instructorEmailId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteCourseAdmin @byUserId, @courseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
	end

	delete MSLCatalog.CourseInstructors where CourseId = @courseId and InstructorEmailId = @instructorEmailId

	-- set role bit
	if not exists (select * from MSLCatalog.CourseInstructors where InstructorEmailId = @instructorEmailId)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~4 where EmailAddress = @instructorEmailId
	end

  END TRY

  BEGIN CATCH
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
;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveCourseInstructor] TO [MLXSQLService]
    AS [MLXOwner];

