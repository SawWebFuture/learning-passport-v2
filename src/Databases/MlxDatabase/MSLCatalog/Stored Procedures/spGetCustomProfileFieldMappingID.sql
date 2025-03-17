CREATE PROCEDURE [MSLCatalog].[spGetCustomProfileFieldMappingID]
@nextMAppingID int OUTPUT
AS
BEGIN
	SELECT @nextMAppingID = (NEXT VALUE FOR [MSLCatalog].[CustomProfileFieldMappingID])
END

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCustomProfileFieldMappingID] TO [MLXSQLService];

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCustomProfileFieldMappingID] TO [MLXSQLService]
    AS [MLXOwner];
