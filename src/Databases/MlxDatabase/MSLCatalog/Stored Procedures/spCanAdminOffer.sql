create procedure mslcatalog.spCanAdminOffer
	@userId int,
	@offerId int,
	@action varchar(100),
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @adminEmailId varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @adminEmailId = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end
	
	-- Is s/he offer admin?
	if exists (select * from MSLCatalog.OfferAdmins where OfferId = @offerId and AdminEmailId = @adminEmailId)
	begin
		set @canAdmin = 1
		return
	end

	--exec MSLCatalog.spCanAdminParentOfferInternal @adminEmailId, @offerId, @canAdmin out
	declare @parentOfferId int, @currentOfferId int
	set @currentOfferId = @offerId

	while @currentOfferId is not null 
	begin
		select @parentOfferId = ParentOfferId from MSLCatalog.Offer where OfferID = @currentOfferId
		-- Is offer admin on parent?
		if @parentOfferId is not null and exists (select * from MSLCatalog.OfferAdmins where OfferId = @parentOfferId and AdminEmailId = @adminEmailId)
		begin
			set @canAdmin = 1
			return
		end
		set @currentOfferId = @parentOfferId
	end
	
	if @action = 'AddCourse'
	begin
		if exists (select * from [MSLCatalog].[OfferProduct] op 
					JOIN [MSLCatalog].[CourseInstructors] courseAdmin
					on op.OfferId = @offerId AND courseAdmin.InstructorEmailId = @adminEmailId AND op.CourseId = courseAdmin.CourseID)
		begin
			set @canAdmin = 1
			return
		end
	end

	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanAdminOffer to mlxsqlservice
    as mlxowner
GO