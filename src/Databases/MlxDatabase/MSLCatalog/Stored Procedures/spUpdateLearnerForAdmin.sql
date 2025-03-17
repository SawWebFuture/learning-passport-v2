
CREATE PROCEDURE MSLCatalog.spUpdateLearnerForAdmin
	@LearnerID int, -- required
	@EmailAddress nvarchar(200),-- optional, if you leave it to NULL, NULL will override this colume value
	@FirstName nvarchar(40), -- optional
	@LastName nvarchar(40), -- optional
	@ClassDepartment nvarchar(40), -- optional
	@IsActive bit -- optional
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
    
    -- check for required parameter for Admin case
    
	IF @LearnerID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearnerID) is missing at Module(MLX-Core) SP(spUpdateLearnerForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateLearnerForAdmin', 1,  N'UserToken') -- WITH LOG
	END
	
	UPDATE MSLCatalog.ManagedUser
		SET 
		 EmailAddress = @EmailAddress
		,FirstName = @FirstName
		,LastName = @LastName
		,ClassDepartment = @ClassDepartment
		,IsActive = @IsActive
	    ,[UpdatedBy] = @CurrentUser
   	    ,[ChangeDatetime] = @CurrentDatetime
   WHERE ManagedUserID = @LearnerID
		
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
    ON OBJECT::[MSLCatalog].[spUpdateLearnerForAdmin] TO [MLXAdmin]
    AS [MLXOwner];

