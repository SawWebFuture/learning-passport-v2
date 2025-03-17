
CREATE PROCEDURE MSLCatalog.spGetOrganizationsByAdminProgram
	@AdminToken nvarchar(100), -- required
	@RoleName nvarchar(50) -- required "ITA Administrator" or "SA Administrator"
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129)
		-- specific

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
        
    -- check for required parameter
	IF @AdminToken IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (AdminToken) is missing at Module(MLX-Core) SP(spGetOrganizationsByAdminProgram)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @RoleName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (RoleName) is missing at Module(MLX-Core) SP(spGetOrganizationsByAdminProgram)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
    -- query data 
    SELECT
		o.OrganizationID,
		o.OrganizationName
    FROM
		MSLCatalog.AdministratorOrganizationRole a
	INNER JOIN MSLCatalog.MLXUser m
	ON a.AdminMLXUserID = m.UserID
	INNER JOIN MSLCatalog.Organization o
	ON o.OrganizationID = a.OrganizationID
	INNER JOIN MSLCatalog.MLXRole r
	ON r.RoleID = a.RoleID
	WHERE m.UserToken = @AdminToken
	AND r.RoleName = @RoleName
    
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
    ON OBJECT::[MSLCatalog].[spGetOrganizationsByAdminProgram] TO [MLXAdmin]
    AS [MLXOwner];

