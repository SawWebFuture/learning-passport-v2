CREATE PROCEDURE MSLCatalog.spGetAdministrableItemsForUser
	@adminEmailId varchar(255)
AS
BEGIN

	-- check Univ
	select 'organization' as ItemType, OA.OrganizationId as 'OrganizationId', O.OrganizationName as 'OrganizationName', 0 as OfferId, '' as OfferName
	from MSLCatalog.OrganizationAdmins OA, MSLCatalog.Organization O
	where AdminEmailId = @adminEmailId and OA.OrganizationId = O.OrganizationID
	UNION ALL
	-- check offer
	select 'offer' as ItemType, S.OrganizationId as 'OrganizationId', o.OrganizationName as 'OrganizationName', OA.OfferId as OfferId, Offer.OfferName as OfferName
	from MSLCatalog.OfferAdmins OA, MSLCatalog.Organization O, MSLCatalog.Offer Offer, MSLCatalog.Subscription S
	where OA.OfferId = Offer.OfferID and AdminEmailId = @adminEmailId and S.OfferID = OA.OfferId and S.OrganizationID = O.OrganizationID

END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetAdministrableItemsForUser TO [MLXSQLService]
    AS [MLXOwner];
GO