
CREATE PROCEDURE MSLCatalog.spGetLanguagePreferenceForAdmin
	@AdminMLXUserID int -- required
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @AdminManagedUserID int

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @AdminMLXUserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (AdminMLXUserID) is missing at Module(MLX-Core) SP(spGetLanguagePreferenceForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spGetLanguagePreferenceForAdmin', 1,  N'LearnerToken') -- WITH LOG
	END
	
    SELECT TOP 1
		@AdminManagedUserID = AdminManagedUserID
	FROM MSLCatalog.AdministratorOrganizationRole
	WHERE AdminMLXUserID = @AdminMLXUserID
	
	SELECT 
		a.LanguageID,
		l.LanguageName
	FROM MSLCatalog.AdminLanguagePreference a
	INNER JOIN MSLCatalog.MLXLanguage l
	ON l.LanguageID = a.LanguageID
	WHERE a.ManagedUserID = @AdminManagedUserID

	RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLanguagePreferenceForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

