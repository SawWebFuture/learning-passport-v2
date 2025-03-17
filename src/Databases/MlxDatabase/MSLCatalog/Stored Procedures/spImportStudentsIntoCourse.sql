CREATE PROCEDURE [MSLCatalog].[spImportStudentsIntoCourse]
	@courseId INT,
	@byUserId INT,
	@input XML
AS 
BEGIN
	BEGIN TRY
	DECLARE @courseRegistration INT
	DECLARE @fName NVARCHAR(1024)
	DECLARE @lName NVARCHAR(1024)
	DECLARE @emailAddress NVARCHAR(1024)
	DECLARE @customProfile NVARCHAR(1024)
	DECLARE @CourseCursor CURSOR

	SET @CourseCursor = CURSOR FOR
	SELECT
	Users.value('(FirstName)[1]', 'nvarchar(1024)') AS 'FirstName',
	Users.value('(LastName)[1]', 'nvarchar(1024)') AS 'LastName',
	Users.value('(Contact)[1]', 'nvarchar(1024)') AS 'Contact',
	Users.value('(CustomProfileFields)[1]', 'nvarchar(1024)') AS 'CustomProfile'
	FROM
	@input.nodes('/ArrayOfCsvUserData/CsvUserData') AS Import(Users)

	OPEN @CourseCursor
	FETCH NEXT FROM @CourseCursor INTO @fName, @lName, @emailAddress, @customProfile
	WHILE @@FETCH_STATUS = 0
	BEGIN
		DECLARE @StudentId INT = NULL
		SELECT @StudentId=UserID FROM MSLCatalog.MLXUser WHERE EmailAddress=@emailAddress
		IF (@StudentId IS NULL)
		BEGIN
			INSERT INTO MSLCatalog.MLXUser (EmailAddress, CreateDatetime, ChangeDatetime, CreatedBy, IsActive, OrganizationID, RoleTypeBitMaskList, Points, IsReferrer, FirstName, LastName, CustomProfileFields)
			VALUES (@emailAddress, GETUTCDATE(), GETDATE(), @byUserId, 1, 1, 3, 0, 0, @fName, @lName, @customProfile)
		END
		ELSE
		BEGIN 
			-- Update first name, last name and custom profile fields for user if the parameters are not null and not empty
			UPDATE MSLCatalog.MLXUser SET  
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
							END
			WHERE UserID = @StudentId
		END

		-- do the course-user mapping
		SELECT @StudentId = UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @emailAddress
		IF (NOT EXISTS(SELECT 1 FROM MSLCatalog.CourseUsers WHERE CourseId = @courseId AND UserId = @StudentId))
		BEGIN
			INSERT INTO MSLCatalog.CourseUsers VALUES (@courseId, @StudentId, GETUTCDATE())
		END

		IF NOT EXISTS (SELECT 1 FROM MSLCatalog.UserCourseEnrollments WHERE CourseId = @courseId AND UserId = @StudentId)
		BEGIN
			INSERT INTO MSLCatalog.UserCourseEnrollments VALUES (@courseId, @StudentId, GETUTCDATE());
		END

		FETCH NEXT FROM @CourseCursor INTO @fName, @lName, @emailAddress, @customProfile
	END

	ClOSE @CourseCursor
	DEALLOCATE @CourseCursor
	
	RETURN 0
	END TRY

	BEGIN CATCH
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spImportStudentsIntoCourse] TO [MLXSQLService]
    AS [MLXOwner];