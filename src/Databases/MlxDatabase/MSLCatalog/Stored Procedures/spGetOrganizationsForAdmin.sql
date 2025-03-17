CREATE PROCEDURE [MSLCatalog].[spGetOrganizationsForAdmin]
	@userId int,
	@orgID int,
	@isMultiTenant bit
AS
BEGIN
	declare @roleTypeBitmaskList int
	declare @emailAddress varchar(255)
	
	select @roleTypeBitmaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		select OrganizationID, OrganizationName 
		from MSLCatalog.Organization O
		order by OrganizationName
	end
	else --if exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress) or exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress)
	begin
		select OrganizationID, OrganizationName
		from MSLCatalog.Organization O
		where OrganizationID in (select OrganizationID from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress and 
								(@isMultiTenant = 0 or OrganizationID = @orgID))
		--or OrganizationID in (select OrganizationID from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress and 
							 --(@isMultiTenant = 0 or OrganizationID = @orgID))
		order by OrganizationName
	end
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetOrganizationsForAdmin] TO [MLXSQLService]
    AS [MLXOwner];
GO