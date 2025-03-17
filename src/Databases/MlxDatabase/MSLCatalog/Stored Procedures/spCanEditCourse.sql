create procedure mslcatalog.spCanEditCourse
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	declare @roleTypeBitMaskList int, @emailAddress varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	set @canAdmin = 0 -- set default as 0

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		set @canAdmin = 1
		return
	end

	DECLARE @parentCourseId INT
	SELECT @parentCourseId = ParentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId

	-- Not super admin. Is s/he an instructor?
	if exists (select * from MSLCatalog.CourseInstructors where CourseId = @parentCourseId and InstructorEmailId = @emailAddress)
	begin
		set @canAdmin = 1
		return
	end

	set @canAdmin = 0 -- edit access denied. Not course instructor or site admin. We do not allow edit for org/offer admins. 
	return

end
go
grant execute
    on object::mslcatalog.spCanEditCourse to mlxsqlservice
    as mlxowner
GO