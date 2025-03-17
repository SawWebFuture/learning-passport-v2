CREATE PROCEDURE [MSLCatalog].[spCustomProfileFieldMappingIDSequence]
    @nextMappingId int
AS
BEGIN
	DECLARE @sql nvarchar(512);
	DECLARE @sequenceExist int;

	BEGIN
	SELECT @sequenceExist = COUNT(*) FROM sys.objects WHERE object_id = OBJECT_ID(N'[MSLCatalog].[CustomProfileFieldMappingID]') AND type = 'SO';
    IF @sequenceExist=0
		SET @sql =  concat('CREATE SEQUENCE [MSLCatalog].[CustomProfileFieldMappingID] AS int START WITH  ', @nextMappingId,' INCREMENT BY 1');
		EXEC (@sql);
    END
END

GO
GRANT CREATE SEQUENCE
	ON SCHEMA::[MSLCatalog] TO [MLXSQLService];

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCustomProfileFieldMappingIDSequence] TO [MLXSQLService]
    AS [MLXOwner];
