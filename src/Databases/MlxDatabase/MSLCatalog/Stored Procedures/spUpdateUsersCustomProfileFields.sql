CREATE PROCEDURE [MSLCatalog].[spUpdateUsersCustomProfileFields]
	@updatedFields nvarchar(max), --this contains added as well as updated fields, since if we delete a field and we want to recalculate the value of IsComplete, we need all the fields
	@deletedFields nvarchar(max),
	@fieldChangeRequiresChangesToUserTable bit,
	@mandatoryFieldAdded bit
AS
BEGIN
	--update OrganizationConfig table
	IF @updatedFields = '[]'
		BEGIN
			UPDATE [MSLCatalog].[OrganizationConfig] SET CustomProfileFields = NULL
		END
	ELSE
		BEGIN
			UPDATE [MSLCatalog].[OrganizationConfig] SET CustomProfileFields = @updatedFields
		END

	IF @mandatoryFieldAdded = 1
		BEGIN
			UPDATE [MSLCatalog].[MLXUser] SET IsComplete = 0
		END

	IF @deletedFields != '[]' OR @fieldChangeRequiresChangesToUserTable = 1
		BEGIN
			--Details fetched from User Table
			DECLARE @userId INT
			DECLARE @customProfileFields NVARCHAR(4000)
			DECLARE @firstName NVARCHAR(256)
			DECLARE @lastName NVARCHAR(256)
	
			--Details about the current updated/deleted field
			DECLARE @updatedField NVARCHAR(MAX)
			DECLARE @deletedField NVARCHAR(MAX)
			DECLARE @fieldMappingId INT
			DECLARE @updatedFieldOptions NVARCHAR(256)
			DECLARE @fieldIsMandatory BIT
			DECLARE @fieldPath NVARCHAR(256)
			DECLARE @fieldType INT

			--Value corresponding to a mappingId in the CustomProfileFields column for the user
			DECLARE @existingFieldValueForUser NVARCHAR(256)
	
			--Updated value to be put back to user's row in MLXUser table
			DECLARE @updatedCustomProfileFieldColumn NVARCHAR(4000)
			DECLARE @isComplete BIT

			--Store the set of fields into a form of array
			CREATE TABLE #updatedProfileField
			(
				ProfileField NVARCHAR(MAX)
			)
			INSERT INTO #updatedProfileField SELECT value AS ProfileField FROM OPENJSON(@updatedFields)

			CREATE TABLE #deletedProfileField
			(
				ProfileField NVARCHAR(MAX)
			)
			INSERT INTO #deletedProfileField SELECT value AS ProfileField FROM OPENJSON(@deletedFields)

			--Iterate for all users - START
			DECLARE @cursor1 CURSOR
			SET @cursor1 = CURSOR FOR SELECT UserId, CustomProfileFields, FirstName, LastName FROM [MSLCatalog].[MLXUser]
			OPEN @cursor1
			FETCH NEXT FROM @cursor1 INTO @userId, @customProfileFields, @firstName, @lastName
			WHILE @@FETCH_STATUS = 0
			BEGIN

				IF ((@firstName IS NOT NULL) AND (@firstName != '') AND (@lastName IS NOT NULL) AND (@lastName != ''))
					BEGIN
						SET @isComplete = 1
					END  
				ELSE 
					BEGIN
						SET @isComplete = 0
					END

				-------updating customprofilefields to null when it is empty
				IF ( @customProfileFields = '')
				    BEGIN
						SET @customProfileFields = NULL
					END

				SET @updatedCustomProfileFieldColumn = @customProfileFields

				--Iterate for all updated fields - START
				DECLARE @cursorForUpdatedFields CURSOR
				SET @cursorForUpdatedFields = CURSOR FOR SELECT ProfileField FROM #updatedProfileField
				OPEN @cursorForUpdatedFields
				FETCH NEXT FROM @cursorForUpdatedFields INTO @updatedField
				WHILE @@FETCH_STATUS = 0
				BEGIN

					SET @fieldMappingId = (SELECT JSON_VALUE(@updatedField, '$.MappingId'))
					SET @fieldIsMandatory = (SELECT JSON_VALUE(@updatedField, '$.Mandatory'))
					SET @fieldPath = ('$."' + CAST(@fieldMappingId AS VARCHAR) + '"')
					SET @existingFieldValueForUser = (SELECT JSON_VALUE(@customProfileFields, @fieldPath))
					SET @fieldType = (SELECT JSON_VALUE(@updatedField, '$.Type'))

					IF @existingFieldValueForUser IS NULL 
						BEGIN
							IF @fieldIsMandatory = 1
								BEGIN
									SET @isComplete = 0
								END
						END	
					ELSE
						BEGIN
							--If dropdown
							IF @fieldType = 1
								BEGIN
									IF @existingFieldValueForUser NOT IN (SELECT value FROM OPENJSON(@updatedField, '$.PossibleValues'))
										BEGIN
											SET @updatedCustomProfileFieldColumn = JSON_MODIFY(@updatedCustomProfileFieldColumn, @fieldPath, NULL)
											IF @fieldIsMandatory = 1
												BEGIN
													SET @isComplete = 0
												END
										END
								END
						END	
							
					FETCH NEXT FROM @cursorForUpdatedFields INTO @updatedField
				END
				CLOSE @cursorForUpdatedFields
				--Iterate for all updated fields - END


				--Iterate for all deleted fields - START
				DECLARE @cursorForDeletedFields CURSOR
				SET @cursorForDeletedFields = CURSOR FOR SELECT ProfileField FROM #deletedProfileField
				OPEN @cursorForDeletedFields
				FETCH NEXT FROM @cursorForDeletedFields INTO @deletedField
				WHILE @@FETCH_STATUS = 0
					BEGIN
						SET @fieldMappingId = (SELECT JSON_VALUE(@deletedField, '$.MappingId'))
						SET @fieldPath = ('$."' + CAST(@fieldMappingId AS VARCHAR) + '"')
						SET @updatedCustomProfileFieldColumn = JSON_MODIFY(@updatedCustomProfileFieldColumn, @fieldPath, NULL)

						FETCH NEXT FROM @cursorForDeletedFields INTO @deletedField
					END
				--Iterate for all deleted fields - END
		
				IF @mandatoryFieldAdded = 1
					SET @isComplete = 0
		
				IF @updatedCustomProfileFieldColumn = '{}'
					SET @updatedCustomProfileFieldColumn = NULL
		
				UPDATE [MSLCatalog].[MLXUser]
				SET CustomProfileFields = @updatedCustomProfileFieldColumn, IsComplete = @isComplete
				WHERE UserID = @userId
		
				FETCH NEXT FROM @cursor1 INTO @userId, @customProfileFields, @firstName, @lastName
			END
			CLOSE @cursor1
			--Iterate for all users - END
		END
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateUsersCustomProfileFields] TO [MLXSQLService]
    AS [MLXOwner]
GO