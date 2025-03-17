/* This SP is used to insert or update users from xml */
CREATE PROCEDURE [MSLCatalog].[spAddOrUpdateUsers]
	@userData XML,
	@byUserId int,
	@organizationId int = 1
AS
BEGIN

  DECLARE @trancount BIT = 0

  BEGIN TRY

  IF @@TRANCOUNT=0
	BEGIN
		BEGIN TRANSACTION;
		SET @trancount=1
	END
  
-- Audit the attempt
	declare @auditLogId int
	declare @xmlString nvarchar(max) = CAST(@userData AS NVARCHAR(max));
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add or update users from CSV', 'CSV Content', @xmlString, null, null, null, null, null, @auditLogId out
	DECLARE @fName NVARCHAR(1024)
	DECLARE @lName NVARCHAR(1024)
	DECLARE @emailAddress NVARCHAR(1024)
    DECLARE @customProfile NVARCHAR(1024)

    DECLARE @PresentDate AS DATETIME
    SET @PresentDate = GETUTCDATE()
        
	-- TODO : sanray - this cursor can be removed
	DECLARE @UserCursor CURSOR
	SET @UserCursor = CURSOR FOR
	SELECT
	Users.value('(FirstName)[1]', 'nvarchar(1024)') as 'FirstName',
	Users.value('(LastName)[1]', 'nvarchar(1024)') as 'LastName',
	Users.value('(Contact)[1]', 'nvarchar(1024)') as 'Contact',
	Users.value('(CustomProfileFields)[1]', 'nvarchar(1024)') as 'CustomProfile'
	FROM
	@userData.nodes('/ArrayOfCsvUserData/CsvUserData') as Import(Users)

	Open @UserCursor
		Fetch NEXT FROM @UserCursor INTO @fName, @lName, @emailAddress, @customProfile
		WHILE @@FETCH_STATUS = 0
			BEGIN
			DECLARE @StudentId int = null
				
				select @StudentId=UserID from MSLCatalog.MLXUser where EmailAddress=@emailAddress
				IF (@StudentId is null)
				begin
					INSERT INTO MSLCatalog.MLXUser(EmailAddress,CreateDatetime,ChangeDatetime,CreatedBy,IsActive,OrganizationID,RoleTypeBitMaskList,Points,IsReferrer,FirstName,LastName, CustomProfileFields)
					values(@emailAddress,@PresentDate,@PresentDate,@byUserId,1,@organizationId,3,0,0,@fName,@lName, @customProfile)
				end
				ELSE
				begin 
				-- update first name, last name and custom profile fields for user if the parameters are not null and not empty
				update mslcatalog.mlxuser set  
				FirstName = CASE
						WHEN ISNULL(@fName, '') != '' THEN @fName
						ELSE FirstName
					END,
				LastName = CASE
						WHEN ISNULL(@lName, '') != '' THEN @lName
						ELSE LastName
					END,
				CustomProfileFields = CASE
								  WHEN ISNULL(@customProfile, '') != '' THEN @customProfile
								  ELSE CustomProfileFields
						      END,
				OrganizationID = CASE
								WHEN @organizationId != 1 THEN @organizationId
								ELSE OrganizationID
							END
				where UserID = @StudentId
				end

				select @StudentId=UserID from MSLCatalog.MLXUser where EmailAddress=@emailAddress

				-- Insert UserId to temp table
				IF OBJECT_ID('tempdb..#UserIdTbl') IS NOT NULL
					insert into #UserIdTbl values (@StudentId)
				
				--ends here
			Fetch NEXT FROM @UserCursor INTO @fName, @lName, @emailAddress, @customProfile
		END
	ClOSE @UserCursor
	DEALLOCATE @UserCursor

	IF @trancount=1
	COMMIT TRANSACTION
	RETURN 0

	END TRY
	BEGIN CATCH		
		IF @trancount=1
		ROLLBACK TRANSACTION
		EXEC MSLCatalog.spRethrowError;
		RETURN -1
	END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddOrUpdateUsers] TO [MLXSQLService]
    AS [MLXOwner];