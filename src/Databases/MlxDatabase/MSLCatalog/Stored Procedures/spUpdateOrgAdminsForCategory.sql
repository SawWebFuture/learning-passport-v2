CREATE PROCEDURE [MSLCatalog].[spUpdateOrgAdminsForCategory]
	@offerId int,
	@toOrgId int,
	@fromOrgId int,
	@isGlobalContentEnabledFlag BIT,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	DECLARE @auditLogId int;
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Update Category Admins', 'Category', @offerId, 'From Org', @fromOrgId, @toOrgId, null, null, @auditLogId out;

	-- Remove the admins for the course from the old org
	DELETE ci
	FROM MSLCatalog.CourseInstructors ci
		INNER JOIN MSLCatalog.OrganizationAdmins oa ON ci.InstructorEmailId = oa.AdminEmailId AND oa.OrganizationId = @fromOrgId
		INNER JOIN MSLCatalog.OfferProduct op ON ci.CourseId = op.CourseId AND op.OfferId = @offerId; 
		

	-- Remove offer admins from old org
	DELETE oa
	FROM MSLCatalog.OfferAdmins oa
		INNER JOIN MSLCatalog.OrganizationAdmins ora ON oa.AdminEmailId = ora.AdminEmailId 
			AND ora.OrganizationId = @fromOrgId 
			AND oa.OfferId = @offerId;

	-- Add New Org's admins as Category's Admins
	WITH 
	OfferAdminsToAdd AS (
		SELECT AdminEmailId
		FROM MSLCatalog.OrganizationAdmins
		WHERE OrganizationId = @toOrgId
			AND NOT EXISTS (
				SELECT 1
				FROM MSLCatalog.OfferAdmins
				WHERE AdminEmailId = OrganizationAdmins.AdminEmailId
					AND OfferId = @offerId
			)
	)
	INSERT INTO MSLCatalog.OfferAdmins (AddedBy, AdminEmailId, OfferId)
	SELECT @byUserId, AdminEmailId, @offerId
	FROM OfferAdminsToAdd;
	
	-- Add New Org's admins as Course's Admins
	With
	CourseInstructorsToAdd AS (
		SELECT oa.AdminEmailId, op.CourseID, oa.AdminEmailId AS CreatedBy
		FROM MSLCatalog.OrganizationAdmins oa
		CROSS APPLY (
			SELECT op.CourseID
			FROM MSLCatalog.OfferProduct op
			WHERE op.OfferID = @offerId
		) op
		WHERE oa.OrganizationId = @toOrgId
			AND NOT EXISTS (
				SELECT 1
				FROM MSLCatalog.CourseInstructors ci
				WHERE ci.InstructorEmailId = oa.AdminEmailId
					AND ci.CourseID = op.CourseID
			)
	)
	INSERT INTO MSLCatalog.CourseInstructors (InstructorEmailId, CourseId, CreatedBy)
	SELECT AdminEmailId, CourseID, CreatedBy
	FROM CourseInstructorsToAdd;

  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateOrgAdminsForCategory] TO [MLXSQLService]
    AS [MLXOwner];