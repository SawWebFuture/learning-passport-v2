CREATE PROCEDURE MSLCatalog.spGetOffersForAdmin
	@userId int,
	@organizationId int,
	@parentOfferId int
AS
BEGIN
	declare @canAdmin bit
	set @canAdmin = 0 -- default is no access

	if @parentOfferId is not null and @parentOfferId != -1 -- Parent offerid is given, so check access and return results for children offers only
	begin
		exec MSLCatalog.spCanAdminOffer @userId, @parentOfferId, '', @canAdmin out
		if @canAdmin = 1
		begin
			select OfferID, OfferName, OfferDesc from MSLCatalog.Offer
			where ParentOfferId = @parentOfferId
			order by OfferName

			return
		end
	end
	else if @organizationId is not null
	begin
		exec MSLCatalog.spCanAdminOrganization @userId, @organizationId, @canAdmin out
		if @canAdmin = 1
		begin
			select OfferID, OfferName, OfferDesc from MSLCatalog.Offer
			where offerid in (select offerId from MSLCatalog.Subscription where OrganizationID = @organizationId) 
				and ParentOfferId is null
			order by OfferName

			return
		end
	end

	-- No access, return empty results
	select OfferID, OfferName, OfferDesc from MSLCatalog.Offer where 1=2

END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetOffersForAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO