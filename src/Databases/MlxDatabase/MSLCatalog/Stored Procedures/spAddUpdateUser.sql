CREATE PROCEDURE MSLCatalog.spAddUpdateUser
	@emailAddress NVARCHAR(256),
	@firstName NVARCHAR (256),
	@lastName NVARCHAR (256),
	@objectID NVARCHAR(256),
	@profilePicUrl NVARCHAR(1024),
	@updateIfExists BIT,
	@objectType SMALLINT,
	@UserID int OUT
AS
BEGIN
	DECLARE @dbObjectID NVARCHAR(256), @roleTypeBitMaskList int, @dbFirstName NVARCHAR (256), @dbLastName NVARCHAR (256), @dbEmailAddress NVARCHAR(256), @dbProfilePicUrl NVARCHAR(1024)

	IF (ISNULL(TRIM(@objectID), '') != '')
	BEGIN
		SELECT @dbObjectID = ObjectID, @UserID = UserID, @dbFirstName = FirstName, 
		@dbLastName = LastName, @dbEmailAddress = EmailAddress, @dbProfilePicUrl = ProfilePicUrl
		FROM MSLCatalog.MLXUser WHERE ObjectID = @objectID
	END 
	IF (ISNULL(TRIM(@dbObjectID), '') != '')
	BEGIN 
		IF (@dbFirstName = '' OR @dbLastName = '' OR @dbProfilePicUrl != @profilePicUrl)
		BEGIN
			UPDATE MSLCatalog.MLXUser SET 
				FirstName = COALESCE(NULLIF(FirstName,''),@firstName), 
				LastName = COALESCE(NULLIF(LastName,''),@lastName),
				ProfilePicUrl = CASE
									WHEN ProfilePicUrl LIKE '%blob.core.windows.net%' THEN ProfilePicUrl
									WHEN @profilePicUrl LIKE '' THEN ProfilePicUrl
									ELSE @profilePicUrl
								END,
				ChangeDatetime = GETDATE()
			WHERE ObjectID = @objectID
		END	

		IF (@dbEmailAddress != @emailAddress)
		BEGIN
			/* TODO : If a user already exists with the same @emailAddress, we need to merge the two rows.
			We need to update the userId of the duplicate user in all the tables, and delete the duplicate user.
			This is a very rare scenario, and admin can always remove the duplicate user. */
			IF (NOT EXISTS(SELECT 1 FROM MSLCatalog.MLXUser WHERE EmailAddress = @emailAddress))
			BEGIN
				UPDATE MSLCatalog.MLXUser SET 
					EmailAddress = COALESCE(NULLIF(@emailAddress,''),NULLIF(EmailAddress,'')),
					ChangeDatetime = GETDATE()
				WHERE ObjectID = @objectID
			END
		END
	END
	ELSE
	BEGIN
		SELECT @dbObjectID = ObjectID, @UserID = UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @emailaddress
		IF (@@ROWCOUNT > 0)
		BEGIN
			IF ((@updateIfExists = 1) OR (@dbObjectID IS NULL) OR (@dbObjectID != @objectID))
			BEGIN
				UPDATE MSLCatalog.MLXUser SET
					FirstName = COALESCE(NULLIF(FirstName,''),@firstName),
					LastName = COALESCE(NULLIF(LastName,''),@lastName),
					ObjectID = CASE
									WHEN @objectID IS NOT NULL AND TRIM(@objectID) != '' THEN @objectID
									ELSE ObjectID
								END,
					ProfilePicUrl = CASE
										WHEN ProfilePicUrl LIKE '%blob.core.windows.net%' THEN ProfilePicUrl
										WHEN @profilePicUrl LIKE '' THEN ProfilePicUrl
										ELSE @profilePicUrl
									END,
					ChangeDatetime = GETDATE()
				WHERE EmailAddress = @emailAddress
			END
		END
		ELSE
		BEGIN
			IF @objectType = 1
				BEGIN
					SET @roleTypeBitMaskList = 64
				END
			ELSE
				BEGIN
					SET @roleTypeBitMaskList = 1
				END

			DECLARE @InsertedUserID table([Id] int)

			INSERT INTO MSLCatalog.MLXUser
					([CreateDatetime]
					,[ChangeDatetime]
					,[CreatedBy]
					,[UpdatedBy]
					,[EmailAddress]
					,[FirstName]
					,[LastName]
					,[ObjectID]
					,[ProfilePicurl]
					,[IsActive]
					,[OrganizationID]
					,[RoleTypeBitMaskList]
					,[ObjectType])		
			OUTPUT INSERTED.UserID INTO @InsertedUserID
					VALUES
						(GETUTCDATE()
						,GETDATE()
						,-1
						,-1
						,@emailAddress
						,@firstName
						,@lastName
						,@objectID
						,@profilePicUrl
						,1
						,1
						,@roleTypeBitMaskList
						,@objectType)

		SELECT @UserID = Id FROM @InsertedUserID
		END
	END
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spAddUpdateUser TO [MLXSQLService]
    AS [MLXOwner];