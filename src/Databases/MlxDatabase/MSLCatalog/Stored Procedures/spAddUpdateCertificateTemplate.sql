CREATE PROCEDURE [MSLCatalog].[spAddUpdateCertificateTemplate]		
	@name nvarchar(256),
	@templateUrl nvarchar(2048),
	@language nvarchar(50),
	@templateString nvarchar(4000),
	@useTemplateString bit,
	@errorCode int = 0 OUTPUT,
	@templateId int = -1 OUTPUT	
AS
BEGIN
	BEGIN TRY
		SET NOCOUNT ON
	
		-- Audit log
		DECLARE @auditlogId int;
		EXEC MSLCatalog.spAddAuditLog -1, 'Add/Update Certificate Template', 'Template Name', @name, 'Template Url', @templateUrl, null, null, null, @auditlogId out;

		IF @templateId != -1
		BEGIN
			
			-- Check if template with specified templateId exists
			-- Break if not found
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @templateId)
			BEGIN
				SET @errorCode = 1419; -- ErrorResourceCode.ErrorCertificateTemplateNotFound
				RETURN
			END

			-- Check if template name is unique among all other templates.
			-- This check is required since we are making a full update.
			-- If request payload has same name as before, the expected behaviour is to update it and not throw unique key violation
			-- Hence check if the name is existing in any other template aside from the current referenced one
			IF EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE Name = @name AND TemplateId != @templateId)
			BEGIN
				SET @errorCode = 1418 -- ErrorResourceCode.ErrorUniqueTemplateNameViolation
				RETURN
			END

			UPDATE MSLCatalog.CertificateTemplates SET
				Name = @name,
				TemplateUrl = @templateUrl,
				Language = @language,
				TemplateString = @templateString,
				UseTemplateString = @useTemplateString
			WHERE 
				TemplateId = @templateId;
		END

		ELSE
		BEGIN

			-- Check if template name is unique
			IF EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE Name = @name)
			BEGIN
				SET @errorCode = 1418 -- ErrorResourceCode.ErrorUniqueTemplateNameViolation
				RETURN
			END

			INSERT MSLCatalog.CertificateTemplates
				(Name, TemplateUrl, Language, TemplateString, UseTemplateString)
			VALUES
				(@name, @templateUrl, @language, @templateString, @useTemplateString);

			SELECT @templateId = @@IDENTITY;
		END

		SET @errorCode = 0;

	END TRY

	BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

			        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
	
	END CATCH
END;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUpdateCertificateTemplate] TO [MLXSQLService]
    AS [MLXOwner];