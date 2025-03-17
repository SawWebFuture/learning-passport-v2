
CREATE PROCEDURE MSLCatalog.spInsertGroupForAdmin
	@OrganizationID int, -- required
	@CreatedByAdminID int, -- required, this is the Admin ID at this time, it may be something different in the future
	@GroupName nvarchar(50), -- required
	@GroupDesc nvarchar(200), -- optional
	@ParentGroupName nvarchar(50), -- optional
	@AssignUserList xml, -- optional (a list of UserID in ManagedUser table)
	@GroupID int OUTPUT -- output parameter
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
			RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spInsertGroupForAdmin)', 16, 1)
		END
		
		IF @CreatedByAdminID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (CreatedByAdminID) is missing at Module(MLX-Core) SP(spInsertGroupForAdmin)', 16, 1)
		END
		
		IF @GroupName IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (GroupName) is missing at Module(MLX-Core) SP(spInsertGroupForAdmin)', 16, 1)
		END
		
		
    
		-- Begin a new transaction since we are going to insert into multiple tables
		BEGIN TRANSACTION
	    
		DECLARE @ParentGroupID INT
		SET @ParentGroupID = NULL
	    
		IF (@ParentGroupName IS NOT NULL)
		BEGIN
			SELECT TOP 1
				@ParentGroupID = GroupID 
			FROM
				MSLCatalog.MLXGroup Grp WITH (NOLOCK)
			WHERE
				Grp.GroupName = @ParentGroupName
				AND Grp.OrganizationID = @OrganizationID
		END
	    
		-- Insert into MLXGroup Table
		INSERT INTO MSLCatalog.MLXGroup (
			ParentGroupID,
			GroupName,
			GroupDesc,
			CreateDatetime,
			ChangeDatetime,
			CreatedBy,
			UpdatedBy,
			OrganizationID,
			CreatedByMLXUserID
		)
		VALUES (
			@ParentGroupID,
			@GroupName,
			@GroupDesc,
			@CurrentDatetime,
			@CurrentDatetime,
			@CurrentUser,
			@CurrentUser,
			@OrganizationID,
			@CreatedByAdminID
		);
		
		SET @GroupID = @@IDENTITY;
		
		IF (@AssignUserList IS NOT NULL)
		BEGIN
		
			-- Insert users list into GroupManagedUser
			INSERT INTO MSLCatalog.GroupManagedUser (
				GroupID,
				ManagedUserID,
				CreateDatetime,
				ChangeDatetime,
				CreatedBy,
				UpdatedBy
			)
			SELECT 
				@GroupID, 
				UserInfo.UserNode.value('.', 'INT') AS ManagedUserId,
				@CurrentDatetime,
				@CurrentDatetime,
				@CurrentUser,
				@CurrentUser
			FROM   @AssignUserList.nodes('/UserIds/UserId') as UserInfo(UserNode)
		END
	    
	    
		-- Commit transaction
		IF @@TRANCOUNT > 0
		BEGIN
			COMMIT TRANSACTION;
		END
    
		RETURN 0
	END TRY

  BEGIN CATCH
  
		-- Error occured so rollback
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
  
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
    ON OBJECT::[MSLCatalog].[spInsertGroupForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

