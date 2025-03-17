CREATE PROCEDURE [MSLCatalog].[spRemoveCourseInstructorsForOffer]
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS BEGIN
	DECLARE @productId int

	DECLARE productIds CURSOR LOCAL FAST_FORWARD FOR
	SELECT productId FROM [MSLCatalog].[OfferProduct] WHERE OfferId = @offerId

	OPEN productIds

	FETCH NEXT FROM productIds INTO @productId
	
	WHILE @@FETCH_STATUS = 0 BEGIN
		EXEC MSLCatalog.spRemoveCourseInstructor @adminEmail, @productid, @byUserId OUT
		FETCH NEXT FROM productIds INTO @productId
	END
	CLOSE productIds
	DEALLOCATE productIds
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveCourseInstructorsForOffer] TO [MLXSQLService]
    AS [MLXOwner];