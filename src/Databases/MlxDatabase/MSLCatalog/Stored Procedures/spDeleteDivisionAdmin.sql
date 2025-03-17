CREATE PROCEDURE [MSLCatalog].[spDeleteDivisionAdmin]
	@adminContact NVARCHAR(512),
	@currentUserId INT,
	@errorCode INT = 0 OUT
AS
BEGIN
	BEGIN TRY
		-- audit the attempt
		DECLARE @LogId INT
		EXEC MSLCatalog.spAddAuditLog @currentUserId, 'Remove [Org] Admin', 'Admin Contact', @adminContact, null, null, null, null, null, @LogId OUT
		
		DECLARE @adminId INT = -1, @roleBitMask BIGINT = -1
		SELECT @adminId = UserId, @roleBitMask = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE EmailAddress = @adminContact

		DECLARE @OrgIds TABLE (OrgId INT)
		INSERT INTO @OrgIds SELECT OrganizationId FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @adminContact

		BEGIN TRANSACTION
			
			DELETE FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @adminContact

			-- delete from category admins for all categories belonging to orgs administered by the org admin
			DELETE OA
			FROM MSLCatalog.OfferAdmins AS OA
			INNER JOIN MSLCatalog.Offer O ON OA.OfferId = O.OfferID
			INNER JOIN @OrgIds ORG ON ORG.OrgId = O.OrgId
			WHERE OA.AdminEmailId = @adminContact
			-- if user is not administering any categories revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.OfferAdmins WHERE AdminEmailId = @adminContact)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~32
			END

			-- delete from course admins for all courses belonging to orgs administered by the org admin
			DELETE CI
			FROM MSLCatalog.CourseInstructors AS CI
			INNER JOIN MSLCatalog.Course C ON C.CourseID = CI.CourseId
			INNER JOIN @OrgIds ORG ON ORG.OrgId = C.OrgId
			WHERE CI.InstructorEmailId = @adminContact

			-- if user is not administering any courses revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @adminContact)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~4
			END

			-- delete from learning path admins for all learning paths belonging to orgs administered by the org admin
			DELETE LPA
			FROM MSLCatalog.LearningPathAdmin AS LPA
			INNER JOIN MSLCatalog.LearningPath LP ON LP.LearningPathID = LPA.LearningPathID
			INNER JOIN @OrgIds ORG ON ORG.OrgId = LP.OrgId
			WHERE LPA.AdminUserID = @adminId

			-- if user is not administering any learning paths revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearningPathAdmin WHERE AdminUserID = @adminId)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~8
			END

			-- delete from group admins for all groups belonging to orgs administered by the org admin
			DELETE GA
			FROM MSLCatalog.GroupAdmin AS GA
			INNER JOIN MSLCatalog.[Group] G ON G.GroupID = GA.GroupId
			INNER JOIN @OrgIds ORG ON ORG.OrgId = G.OrgId
			WHERE GA.AdminId = @adminId

			-- if user is not administering any groups revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.GroupAdmin WHERE AdminId = @adminId)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~16
			END

			UPDATE MSLCatalog.MLXUser SET RoleTypeBitMaskList = @roleBitMask WHERE EmailAddress = @adminContact			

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

		SET @errorCode = 1439 -- ErrorResourceCode.ErrorGenericDeleteDivisionAdmin

	END CATCH
END
;

GO;

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteDivisionAdmin] TO [MLXSQLService]
    AS [MLXOwner];
