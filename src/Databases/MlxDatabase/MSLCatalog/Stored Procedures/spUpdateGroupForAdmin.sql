
CREATE PROCEDURE MSLCatalog.spUpdateGroupForAdmin
	@OrganizationID	int, -- required
	@GroupID int, -- requied
	@GroupName nvarchar(50), -- required
	@GroupDesc nvarchar(200), -- optional
	@ParentGroupName nvarchar(50), -- optional,
	@AssignUserList xml -- optional (a list of UserID in ManagedUser table)	                          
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
    
	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
		
		-- check for required parameter for Admin case
		IF @GroupID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (GroupID) is missing at Module(MLX-Core) SP(spUpdateGroupForAdmin)', 16, 1)
		END
		
		IF @OrganizationID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spUpdateGroupForAdmin)', 16, 1)
		END
		
		IF @GroupName IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (GroupName) is missing at Module(MLX-Core) SP(spUpdateGroupForAdmin)', 16, 1)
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
				Grp.GroupName = @GroupName
				AND Grp.OrganizationID = @OrganizationID
		END
	    
		-- Insert into MLXGroup Table
		UPDATE MSLCatalog.MLXGroup
		SET
			GroupName = @GroupName,
			GroupDesc = @GroupDesc,
			ParentGroupID = @ParentGroupID,
			ChangeDatetime = @CurrentDatetime,
			UpdatedBy = @CurrentUser
		WHERE
			GroupID = @GroupID
		
		SET @GroupID = @@IDENTITY;
		
		IF (@AssignUserList IS NOT NULL)
		BEGIN
		
			DELETE FROM 
				MSLCatalog.GroupManagedUser
			WHERE 
				GroupID = @GroupID
		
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
    ON OBJECT::[MSLCatalog].[spUpdateGroupForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

