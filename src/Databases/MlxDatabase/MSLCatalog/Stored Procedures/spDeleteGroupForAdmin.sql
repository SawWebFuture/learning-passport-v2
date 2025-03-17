
CREATE PROCEDURE MSLCatalog.spDeleteGroupForAdmin
	@GroupID int -- requied                         
AS
BEGIN
	
	DECLARE @GroupList table
	(
		GroupID int
	);
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
		IF @GroupID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (GroupID) is missing at Module(MLX-Core) SP(spDeleteGroupForAdmin)', 16, 1)
		END
	
		;WITH DeleteGroups ( GroupID)
		AS
		(
			SELECT e.GroupID
			FROM MSLCatalog.MLXGroup  AS e
			WHERE GroupID = @GroupID
			UNION ALL
			SELECT e.GroupID
			FROM MSLCatalog.MLXGroup AS e
			INNER JOIN DeleteGroups d
				ON e.ParentGroupID = d.GroupID
		)

		INSERT INTO @GroupList SELECT GroupID FROM DeleteGroups;

		BEGIN TRANSACTION
			DELETE FROM 
				MSLCatalog.GroupManagedUser
			WHERE GroupID  IN (SELECT GroupID FROM @GroupList);
			
			DELETE FROM 
				MSLCatalog.MLXGroup 
			WHERE GroupID  IN (SELECT GroupID FROM @GroupList);
		    
		-- Commit transaction
		IF @@TRANCOUNT > 0
		BEGIN
			COMMIT TRANSACTION;
		END
	-- It will delete the group record by GroupID in MLXGroup table and also cascade records in GroupManagedUser table and other tables that use Group.
	-- also need to handle parent group tree during deletion
			
	RETURN 0
  END TRY

  BEGIN CATCH

		IF @@TRANCOUNT <> 0 ROLLBACK TRANSACTION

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
    ON OBJECT::[MSLCatalog].[spDeleteGroupForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

