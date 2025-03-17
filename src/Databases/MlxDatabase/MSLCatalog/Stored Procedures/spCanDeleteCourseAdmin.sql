create procedure mslcatalog.spCanDeleteCourseAdmin
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	
	set @canAdmin = 0 -- set default as 0

	declare @offerId int
	select @offerId = offerId from MSLCatalog.OfferProduct where CourseID = @courseId

	-- if can admin offer, then can admin course
	exec MSLCatalog.spCanAdminOffer @userId, @offerId, '', @canAdmin out
end
go
grant execute
    on object::mslcatalog.spCanDeleteCourseAdmin to mlxsqlservice
    as mlxowner
GO
