/* This sp is used to create a group with a mapping group entry in GroupMapping table
(Currently it is used for Azure AD Teams Groups) Also the creator user is added as admin for that group.*/
CREATE PROCEDURE [MSLCatalog].[spCreateGroupWithMappingGroup]
	@groupName nvarchar(255),
	@groupDescription nvarchar(255),
	@objectId NVARCHAR(255),
	@tenantId NVARCHAR(255),
	@groupType tinyint,
	@byUserId int,
	@orgId INT,
	@groupId int OUT
AS
BEGIN

SET NOCOUNT ON

BEGIN TRY
	SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
	BEGIN TRANSACTION
	SET @groupId = ISNULL((SELECT GroupId FROM MSLCatalog.GroupMapping WHERE ObjectId = @objectId), 0)

	IF @groupId = 0
	BEGIN
		INSERT INTO [MSLCatalog].[Group] (GroupName, Description, OrgId, CreatedBy, GroupType)
		VALUES (@groupName, @groupDescription, @orgId, @byUserId, @groupType)

		SET @groupId = @@IDENTITY

		INSERT INTO [MSLCatalog].[GroupMapping] (GroupId, ObjectId, TenantId, Status)
		VALUES (@groupId, @objectId, @tenantId, 0) -- Status = 0 means NotProcessed
	END
	COMMIT TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM [MSLCatalog].[GroupAdmin] WHERE GroupId = @groupId AND AdminId = @byUserId)
	BEGIN
		INSERT INTO [MSLCatalog].[GroupAdmin] (GroupId, AdminId)
		VALUES (@groupId, @byUserId)

		UPDATE MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 16 where UserID = @byUserId
	END
END TRY

BEGIN CATCH
	IF @@TRANCOUNT>0
		ROLLBACK TRANSACTION
	-- Call the procedure to raise the original error.
	EXEC MSLCatalog.spRethrowError;

	RETURN -1		
END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCreateGroupWithMappingGroup] TO [MLXSQLService]
    AS [MLXOwner];

