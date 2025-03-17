
CREATE PROCEDURE MSLCatalog.spGetManagedUsersByFilter
	@ProgramName nvarchar(50), -- required, "ITA", "SA"
	@Filter nvarchar(30) -- required, "All Users", "All Admins", "All Students", "Active Users", "Active Admins", "Active Students"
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
    
    IF @ProgramName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (ProgramName) is missing at Module(MLX-Core) SP(spGetManagedUsersByFilter)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @Filter IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (Filter) is missing at Module(MLX-Core) SP(spGetManagedUsersByFilter)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	--  "All Users", "All Admins", "All Students", "Active Users", "Active Admins", "Active Students"

    -- query data 
    IF @Filter = N'All Users'
    BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName IN (N'ITA Administrator', N'ITA Learner')
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName IN (N'SA Administrator', N'SA Learner')
		END	
	END
	ELSE IF @Filter = N'All Students'
	BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'ITA Learner'
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'SA Learner'
		END
	END
	ELSE IF @Filter = N'All Admins'
	BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'ITA Administrator'
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'SA Administrator'
		END
	END
	ELSE IF @Filter = N'Active Users'
	BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName IN (N'ITA Administrator', N'ITA Learner')
			AND IsActive = 1
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName IN (N'SA Administrator', N'SA Learner')
			AND IsActive = 1
		END
	END
	ELSE IF @Filter = N'Active Students'
	BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'ITA Learner'
			AND IsActive = 1
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'SA Learner'
			AND IsActive = 1
		END
	END
	ELSE IF @Filter = N'Active Admins'
	BEGIN
		IF @ProgramName = N'ITA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'ITA Administrator'
			AND IsActive = 1
		END
		ELSE IF @ProgramName = N'SA'
		BEGIN
			SELECT 
				ManagedUserID,
				LastName,
				FirstName,
				EmailAddress,
				IsActive,
				u.RoleID,
				u.ClassDepartment
			FROM MSLCatalog.ManagedUser u
			INNER JOIN MSLCatalog.MLXRole r
			ON u.RoleID = r.RoleID
			WHERE r.RoleName = N'SA Administrator'
			AND IsActive = 1
		END
	END
	ELSE
	BEGIN
		RAISERROR (N'ERROR: Invalid Filter is entered at Module(MLX-Core) SP(spGetManagedUsersByFilter)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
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
    ON OBJECT::[MSLCatalog].[spGetManagedUsersByFilter] TO [MLXAdmin]
    AS [MLXOwner];

