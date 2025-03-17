CREATE PROCEDURE [MSLCatalog].[spAddAdminsToExistingLevel2Course]
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS
BEGIN

     -- Error Codes: 60000 access denied
     BEGIN TRY
  		-- Audit the attempt
		declare @auditLogId int
		exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College] Admin', 'Admin Email', @adminEmail, null, null, null, @offerId, null, @auditLogId out

		-- Check access
		declare @canAdmin bit
		exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out 
		if @canAdmin != 1
		begin
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			return
		end
		-- SET NOCOUNT ON added to prevent extra result sets from
		-- interfering with SELECT statements.
		SET NOCOUNT ON;

		declare @localCourseId int

		if @offerId is not null
		begin
			declare courseIdCursor cursor local
			for
			select CourseID from MSLCatalog.OfferProduct where OfferID = @offerId

				-- open cursor
			open courseIdCursor 

			fetch next from courseIdCursor into
			@localCourseId

			--LOOP UNTIL RECORDS ARE AVAILABLE.
			while @@FETCH_STATUS = 0
			begin
				-- Role bit is set course instructor in spAddCourseInstructor				
				exec MSLCatalog.spAddCourseInstructor @adminEmail,@localCourseId,@byUserId
				
				fetch next from courseIdCursor into
				@localCourseId

			end

			close courseIdCursor
			deallocate courseIdCursor
		end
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
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAdminsToExistingLevel2Course] TO [MLXSQLService]
    AS [MLXOwner];
