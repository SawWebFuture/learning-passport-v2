
CREATE PROCEDURE MSLCatalog.spGetGroupDetailByGroupName
	@OrganizationID int, -- required
	@GroupName nvarchar(50),-- required
	@GroupDesc nvarchar(200) OUTPUT, -- output
	@ParentGroupName nvarchar(50) OUTPUT -- output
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
		DECLARE @GroupID INT
    
		-- Select Group Info
		SELECT
			@GroupID = G.GroupID,
			@GroupDesc = G.GroupDesc,
			@ParentGroupName = ParentG.GroupName
		FROM
			MSLCatalog.MLXGroup G
		LEFT OUTER JOIN
			MSLCatalog.MLXGroup ParentG
		ON
			G.ParentGroupID = ParentG.GroupID
		WHERE
			G.OrganizationID = @OrganizationID
			AND G.GroupName = @GroupName
			
		-- Select Group's User Info
		SELECT 
			MU.FirstName,
			MU.LastName,
			MU.IsActive,
			MR.RoleName AS UserType,
			MU.EmailAddress,
			MU.ClassDepartment
		FROM
			MSLCatalog.ManagedUser MU
		INNER JOIN
			MSLCatalog.GroupManagedUser GMU
		ON
			GMU.ManagedUserID = MU.ManagedUserID
		INNER JOIN
			MSLCatalog.MLXRole MR
		ON
			GMU.ManagedUserID = MR.RoleID
		WHERE
			GMU.GroupID = @GroupID
			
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
    ON OBJECT::[MSLCatalog].[spGetGroupDetailByGroupName] TO [MLXAdmin]
    AS [MLXOwner];

