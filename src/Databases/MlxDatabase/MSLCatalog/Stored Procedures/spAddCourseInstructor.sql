create procedure MSLCatalog.spAddCourseInstructor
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
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Course] Instructor', 'Instructor Email Id', @instructorEmailId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse @byUserId, @courseId, @canAdmin OUT
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	if not exists (select * from MSLCatalog.CourseInstructors where CourseId = @courseId and InstructorEmailId = @instructorEmailId)
	begin
		insert into MSLCatalog.CourseInstructors (CourseId, InstructorEmailId, CreatedBy)
		values (@courseId, @instructorEmailId, @instructorEmailId)
	end
	
	-- Retrieve UserId
	DECLARE @UserID INT
	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @instructorEmailId, null, null, null, '', 1, 0, @UserID OUT

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 4 where EmailAddress = @instructorEmailId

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
    ON OBJECT::MSLCatalog.spAddCourseInstructor TO [MLXSQLService]
    AS [MLXOwner];

