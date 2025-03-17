create procedure MSLCatalog.spRemoveLearningPathAdministrator
	@adminEmailId NVARCHAR(255),
	@learningPathId INT,
	@byUserId INT,
	@orgId INT
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 LearningPathAdministrator, 16 GroupAdministrator, 32 Admin, 64 Super Admin

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	DECLARE @auditLogId INT

	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- Get Admin User Id
	SELECT @adminUserId = UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @adminEmailId
	
	-- Remove the admin access of this user for the specified learning path
	DELETE FROM MSLCatalog.LearningPathAdmin WHERE LearningPathID = @learningPathId AND AdminUserID = @adminUserId

	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Remove [LearningPath] Administrator', 'Admin Email Id', @adminEmailId, null, null, @orgId, null, @learningPathId, @auditLogId OUT		
	
	-- reset role bit if not admin for any offer or organization
	if not exists (select * from MSLCatalog.LearningPathAdmin where AdminUserID = @adminUserId)
		and not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmailId)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~8 where EmailAddress = @adminEmailId
	end

  END TRY

  BEGIN CATCH
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRemoveLearningPathAdministrator TO [MLXSQLService]
    AS [MLXOwner];
