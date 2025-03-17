CREATE PROCEDURE MSLCatalog.spGetAdminActivity
	@byUserId int,
	@organizationId int,
	@offerId int,
	@courseId int,
	@hideCourseLevelInfo bit
AS
BEGIN
	declare @canAdmin bit

	if (@hideCourseLevelInfo is null) set @hideCourseLevelInfo = 0

	if @courseId  is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminCourse @byUserId, @CourseId, @canAdmin out
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
		end

		select top 300 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText, [Date]
		from MSLCatalog.AuditLog
		where CourseId = @courseId and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END

	else if @offerId is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out 
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where OfferId = @offerId and (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END
	
	else if @organizationId is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where OrganizationId = @organizationId and (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END
	
	else if @organizationId is null -- superadmin, all activities needed
	BEGIN
		-- Check access
		declare @roleTypeBitMaskList int
		select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

		if (@roleTypeBitMaskList & 64) = 0
		begin
			RAISERROR (60000, 16, 1)
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc

	END
	
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetAdminActivity TO [MLXSQLService]
    AS [MLXOwner];
GO