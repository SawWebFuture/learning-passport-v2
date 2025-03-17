create procedure mslcatalog.spCanDeleteOfferAdmin
	@userId int,
	@offerId int,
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

	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanDeleteOfferAdmin to mlxsqlservice
    as mlxowner
GO