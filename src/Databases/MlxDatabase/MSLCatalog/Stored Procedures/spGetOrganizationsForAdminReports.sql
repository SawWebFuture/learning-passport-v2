CREATE PROCEDURE MSLCatalog.spGetOrganizationsForAdminReports
	@userId int
AS
BEGIN
	declare @roleTypeBitmaskList int
	declare @emailAddress varchar(255)
	
	select @roleTypeBitmaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		select OrganizationID, OrganizationName, (select count(*) from MSLCatalog.Subscription S where S.OrganizationID = O.OrganizationID) as 'OfferCount' from MSLCatalog.Organization O
		order by 'OfferCount' desc
	end
	else --if exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress) or exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress)
	begin
		select OrganizationID, OrganizationName, (select count(*) from MSLCatalog.Subscription S where S.OrganizationID = O.OrganizationID) as 'OfferCount' from MSLCatalog.Organization O
		where OrganizationID in (select OrganizationID from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress)
		order by 'OfferCount' desc
	end
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].spGetOrganizationsForAdminReports TO [MLXSQLService]
    AS [MLXOwner];
GO