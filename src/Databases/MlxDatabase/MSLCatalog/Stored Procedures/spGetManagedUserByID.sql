
CREATE PROCEDURE MSLCatalog.spGetManagedUserByID
	@ManagedUserID int, -- required
	@EmailAddress nvarchar(200) OUTPUT,-- output
	@FirstName nvarchar(40) OUTPUT, -- output
	@LastName nvarchar(40) OUTPUT, -- output
	@ClassDepartment nvarchar(40) OUTPUT, -- output
	@IsActive bit OUTPUT -- output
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
    
    IF @ManagedUserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (ManagedUserID) is missing at Module(MLX-Core) SP(spGetManagedUserByID)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	SELECT 
		@EmailAddress = EmailAddress, 
		@FirstName = FirstName,
		@LastName = LastName,
		@ClassDepartment = ClassDepartment,
		@IsActive = IsActive
	FROM MSLCatalog.ManagedUser
	WHERE ManagedUserID = @ManagedUserID
	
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
    ON OBJECT::[MSLCatalog].[spGetManagedUserByID] TO [MLXAdmin]
    AS [MLXOwner];

