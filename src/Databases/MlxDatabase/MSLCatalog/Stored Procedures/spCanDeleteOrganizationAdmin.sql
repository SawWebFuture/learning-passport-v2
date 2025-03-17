create procedure mslcatalog.spCanDeleteOrganizationAdmin
	@userId int,
	@organizationId int,
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @emailAddress varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end

	-- Access Denied
	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanDeleteOrganizationAdmin to mlxsqlservice
    as mlxowner
GO