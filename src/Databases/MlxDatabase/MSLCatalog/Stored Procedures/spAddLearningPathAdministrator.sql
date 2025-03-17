create procedure MSLCatalog.spAddLearningPathAdministrator
	@adminEmailId NVARCHAR(255),
	@learningPathId INT,
	@byUserId INT
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 LearningPathAdministrator, 16 GroupAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	DECLARE @auditLogId INT
	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- create user record and update if user exists
	EXEC MSLCatalog.spAddUpdateUser @adminEmailId, null, null, null, '', 1, 0, @adminUserId OUT
	
	IF NOT EXISTS (SELECT * FROM MSLCatalog.LearningPathAdmin WHERE LearningPathID = @learningPathId AND AdminUserID = @adminUserId)
	BEGIN
		INSERT INTO MSLCatalog.LearningPathAdmin (LearningPathID, AdminUserID, AddedBy)
		VALUES (@learningPathId, @adminUserId, @byUserId)
		EXEC MSLCatalog.spAddAuditLog @byUserId, 'Add [LearningPath] Administrator', 'Instructor Email Id', @adminEmailId, null, null, null, null, @learningPathId, @auditLogId OUT		
	END

	-- set role bit
	UPDATE MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 8 WHERE EmailAddress = @adminEmailId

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
    ON OBJECT::MSLCatalog.spAddLearningPathAdministrator TO [MLXSQLService]
    AS [MLXOwner];

