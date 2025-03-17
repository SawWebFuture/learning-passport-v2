
CREATE PROCEDURE MSLCatalog.spGetAllGroupsByOrganizationID
	@OrganizationID int -- required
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
		
		SELECT 
			Grp.GroupID,
			Grp.GroupName,
			Grp.GroupDesc,
			Grp.ParentGroupID,
			ParentGrp.GroupName as ParentGroupName
		FROM
			MSLCatalog.MLXGroup Grp
		LEFT OUTER JOIN
			MSLCatalog.MLXGroup ParentGrp
		ON
			Grp.ParentGroupID = ParentGrp.GroupID
		WHERE
			Grp.OrganizationID = @OrganizationID
			AND ( ParentGrp.OrganizationID IS NULL OR ParentGrp.OrganizationID = @OrganizationID)
    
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
    ON OBJECT::[MSLCatalog].[spGetAllGroupsByOrganizationID] TO [MLXSQLService]
    AS [MLXOwner];