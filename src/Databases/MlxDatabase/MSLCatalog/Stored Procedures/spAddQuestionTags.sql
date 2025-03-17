CREATE PROCEDURE MSLCatalog.spAddQuestionTags
	@QuestionId int, 
	@Tags varchar(100),
	@byUserId int
AS
BEGIN
    	     
    SET NOCOUNT ON
    
  BEGIN TRY
    -- check for required parameters
	IF @QuestionID IS NULL OR @Tags IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter is missing at Module(MLX-Core) SP(spAddQuestionTags)', 22, 1)
	END

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add question tags', 'Tags', @Tags, null, null, null, null, null, @auditLogId out

	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0 and (@roleTypeBitMaskList & 32) = 0-- must be instructor, or admin or site admin
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end


	-- create tags that dont exist in tags table
	INSERT INTO MSLCatalog.Tags (Name) (SELECT Value from MSLCatalog.FnSplit(@Tags, ',') where Value not in (select distinct name from MSLCatalog.Tags))
	
	-- delete existing tags for question
	DELETE FROM MSLCatalog.QuestionTags WHERE QuestionId = @QuestionId

	-- insert all tags for question
	INSERT INTO MSLCatalog.QuestionTags (QuestionId, TagId) select @QuestionId,tagid from mslcatalog.tags where name in (select value from mslcatalog.fnsplit(@Tags, ','))
	
    RETURN 0
  END TRY

  BEGIN CATCH
  		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddQuestionTags] TO [MLXSQLService]
    AS [MLXOwner];

