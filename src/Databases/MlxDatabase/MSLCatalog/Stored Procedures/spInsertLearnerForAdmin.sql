
CREATE PROCEDURE MSLCatalog.spInsertLearnerForAdmin
	@OrganizationID int, -- required
	@CreatedByAdminID int, -- required, this is the Admin ID at this time, it may be something different in the future
	@RoleName nvarchar(50), -- required, "ITA Learner" or "SA Learner", etc.
	@EmailAddress nvarchar(200),-- required
	@FirstName nvarchar(40), -- required
	@LastName nvarchar(40), -- required
	@ClassDepartment nvarchar(40), -- optional
	@IsActive bit, -- optional, default is 1 (active),
	@LearnerID int OUTPUT -- output parameter
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @RoleID int
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter for Admin case
    IF @OrganizationID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
    IF @CreatedByAdminID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CreatedByAdminID) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	IF @RoleName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (RoleName) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	IF @FirstName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (FirstName) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	IF @LastName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LastName) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	IF @EmailAddress IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (EmailAddress) is missing at Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	-- set default value
	IF @IsActive IS NULL
		SET @IsActive = 1
	
	-- get RoleID based on @RoleName
	SELECT @RoleID = RoleID
	FROM MSLCatalog.MLXRole
	WHERE RoleName = @RoleName
	
	IF @RoleID IS NULL
	BEGIN
		RAISERROR (N'ERROR: RoleName passed is not found at MLXRole table in the Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spInsertLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	IF EXISTS (SELECT * FROM MSLCatalog.ManagedUser 
				WHERE OrganizationID = @OrganizationID
				AND EmailAddress = @EmailAddress)
	BEGIN
		-- violate unique key here
		-- TODO: need to figure out how to let the caller layer to catch this specific error and prompt a message at UI layer
		-- one alternative is to call another SP to find out if it violates the key before this sp is called
		RAISERROR (N'ERROR: The Email Address passed is not unique within this Organization, in the Module(MLX-Core) SP(spInsertLearnerForAdmin)', 16, 1)
	END
				
	INSERT MSLCatalog.ManagedUser
	(    
		 OrganizationID
		,CreatedByMLXUserID
		,RoleID
		,EmailAddress
		,FirstName
		,LastName
		,ClassDepartment
		,IsActive
	    ,[CreatedBy]
	    ,[UpdatedBy]
	    ,[CreateDatetime]
   	    ,[ChangeDatetime]
	)
	VALUES
	(
		 @OrganizationID
		,@CreatedByAdminID
		,@RoleID
		,@EmailAddress
		,@FirstName
		,@LastName
		,@ClassDepartment
		,@IsActive
		,@CurrentUser
		,@CurrentUser
		,@CurrentDatetime
		,@CurrentDatetime
	);
	
	SELECT @LearnerID = @@IDENTITY
		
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
    ON OBJECT::[MSLCatalog].[spInsertLearnerForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

