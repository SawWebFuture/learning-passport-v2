CREATE PROCEDURE [MSLCatalog].[spAddDivisionAdmin]
	@currentUserId INT,
	@adminContact NVARCHAR(512),
	@orgIds NVARCHAR(MAX),
	@errorCode INT = 0 OUT
AS
BEGIN
	SET NOCOUNT ON

	-- add org ids to temporary table for set logic
	DECLARE @OrgIdTable TABLE (OrgId INT)
	INSERT INTO @OrgIdTable
	SELECT CAST(Value AS INT) FROM MSLCatalog.FnSplit(@orgIds, ',')

	BEGIN TRY

		-- audit the attempt
		DECLARE @LogId INT
		EXEC MSLCatalog.spAddAuditLog @currentUserId, 'Add [ORG] Admin', 'Admin Contact', @adminContact, 'orgIds', @orgIds, null, null, null, @LogId OUT

		-- create user record and update if user exists
		DECLARE @adminId INT
		EXEC MSLCatalog.spAddUpdateUser @adminContact, null, null, null, '', 1, 0, @adminId OUT

		BEGIN TRANSACTION
			
			-- add records to organization admin table (if mapping doesn't already exist)
			INSERT INTO MSLCatalog.OrganizationAdmins (OrganizationId, AdminEmailId, AddedBy)
			SELECT O.OrganizationId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Organization O INNER JOIN @OrgIdTable OIT ON O.OrganizationID = OIT.OrgId
			LEFT JOIN MSLCatalog.OrganizationAdmins OA
			ON O.OrganizationID = OA.OrganizationId and OA.AdminEmailId = @adminContact
			WHERE OA.OrganizationId IS NULL AND OA.AdminEmailId IS NULL

			-- add org admin as category admin for all categories matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.OfferAdmins (OfferId, AdminEmailId, AddedBy)
			SELECT O.OfferId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Offer O INNER JOIN @OrgIdTable OIT ON O.OrgId = OIT.OrgId 
			LEFT JOIN MSLCatalog.OfferAdmins OA
			ON O.OfferId = OA.OfferId AND OA.AdminEmailId = @adminContact
			WHERE OA.OfferId IS NULL AND OA.AdminEmailId IS NULL

			-- add org admin as course admin for all courses matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.CourseInstructors (CourseId, InstructorEmailId, CreatedBy)
			SELECT C.CourseId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Course C INNER JOIN @OrgIdTable OIT ON C.OrgId = OIT.OrgId 
			LEFT JOIN MSLCatalog.CourseInstructors CI
			ON C.CourseId = CI.CourseId AND CI.InstructorEmailId = @adminContact
			WHERE CI.InstructorEmailId IS NULL AND CI.CourseId IS NULL

			-- add org admin as learning path admin for all learning paths matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.LearningPathAdmin (LearningPathID, AdminUserID, AddedBy)
			SELECT LP.LearningPathID, @adminId, @currentUserId
			FROM
			MSLCatalog.LearningPath LP INNER JOIN @OrgIdTable OIT ON LP.OrgId = OIT.OrgId
			LEFT JOIN MSLCatalog.LearningPathAdmin LPA
			ON LP.LearningPathID = LPA.LearningPathID AND LPA.AdminUserID = @adminId
			WHERE LPA.LearningPathID IS NULL AND LPA.AdminUserID IS NULL

			-- add org admin as group admin for all groups matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.GroupAdmin (GroupId, AdminId)
			SELECT G.GroupId, @adminId
			FROM
			MSLCatalog.[Group] G INNER JOIN @OrgIdTable OIT ON G.OrgId = OIT.OrgId
			LEFT JOIN MSLCatalog.GroupAdmin GA
			ON G.GroupID = GA.GroupId AND GA.AdminId = @adminId
			WHERE GA.GroupId IS NULL AND GA.AdminId IS NULL

			-- org admin can be course, category, group and learningpath admin, so bitmask or'ed with 4 | 8 | 16 | 32 = 60
			UPDATE MSLCatalog.MLXUser SET RoleTypeBitMaskList = RoleTypeBitMaskList | 60 WHERE EmailAddress = @adminContact

			SET @errorCode = 0

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION
		
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		SET @errorCode = 1437 -- ErrorResourceCode.ErrorGenericAddDivisionAdmin

	END CATCH
END
;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddDivisionAdmin] TO [MLXSQLService]
    AS [MLXOwner];