create procedure mslcatalog.spCanAdminCourse
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	
	set @canAdmin = 0 -- set default as 0
	exec MSLCatalog.spCanEditCourse @userId, @courseId, @canAdmin OUT

	-- Can edit course, so can admin also, return. This includes site admin also.
	if (@canAdmin = 1) RETURN

	declare @offerId int
	select @offerId = offerId from MSLCatalog.OfferProduct where CourseID = @courseId

	-- if can admin offer, then can admin course
	exec MSLCatalog.spCanAdminOffer @userId, @offerId, '', @canAdmin out
end
go
grant execute
    on object::mslcatalog.spCanAdminCourse to mlxsqlservice
    as mlxowner
GO
