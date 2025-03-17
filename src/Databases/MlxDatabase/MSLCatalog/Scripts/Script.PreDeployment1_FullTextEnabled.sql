/*
 Pre-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be executed before the build script.	
 Use SQLCMD syntax to include a file in the pre-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the pre-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

/*
***[IMPORTANT]***
There is another script with the similar name but with different FullText queries. Any changes 
in this script which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

IF NOT EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE [name] = 'fullTextCatalog')
BEGIN
	CREATE fulltext catalog fullTextCatalog AS DEFAULT
END

IF OBJECT_ID('MSLCatalog.Group') IS NOT NULL AND OBJECT_ID('MSLCatalog.GroupMapping') IS NOT NULL
BEGIN
	DELETE FROM [MSLCatalog].[Group] WHERE GroupID IN
		(SELECT G2.GroupId
		FROM (SELECT MIN(GroupId) AS GroupId, ObjectId FROM MSLCatalog.GroupMapping GROUP BY ObjectId HAVING COUNT(GroupId) > 1) AS G1
			INNER JOIN MSLCatalog.GroupMapping G2
			ON G1.ObjectId = G2.ObjectId AND G1.GroupId <> G2.GroupId)
END

DROP TRIGGER IF EXISTS [MSLCatalog].[TR_MLXUser_AfterUpdate];

/* 
	Create the Organization with ID 1, if there's no such entry. if there's an entry update the organization Name to 'Default'
	Note: It will be a No-op after one time execution, better to remove after this release.
*/

IF OBJECT_ID('MSLCatalog.Organization') IS NOT NULL 
	AND OBJECT_ID('MSLCatalog.OrganizationConfig') IS NOT NULL 
	AND OBJECT_ID('MSLCatalog.OrganizationAdmins') IS NOT NULL
	AND OBJECT_ID('MSLCatalog.OrganizationDomains') IS NOT NULL
	AND OBJECT_ID('MSLCatalog.Notification') IS NOT NULL
	AND OBJECT_ID('MSLCatalog.Group') IS NOT NULL
	AND OBJECT_ID('MSLCatalog.AuditLog') IS NOT NULL
	AND OBJECT_ID('MSLCatalog.MLXUser') IS NOT NULL
	AND COL_LENGTH('MSLCatalog.Course', 'OrgId') IS NULL 
	/*  Once this script is executed, it will add a new Column "OrgId" in the Course table
		This way, we can prevent these queries running multiple times
	*/
BEGIN
	DECLARE @DefaultOrgId INT
	SET @DefaultOrgId = 1;

	IF EXISTS (SELECT * FROM [MSLCatalog].[Organization] WHERE [OrganizationID] = @DefaultOrgId)
	BEGIN
		UPDATE [MSLCatalog].[Organization] 
		SET OrganizationName = 'Default' 
		WHERE [OrganizationID] = @DefaultOrgId
	END
	ELSE
	BEGIN
		SET IDENTITY_INSERT [MSLCatalog].[Organization] ON;

		INSERT INTO [MSLCatalog].[Organization] (OrganizationID, OrganizationName, OrganizationDesc, CreatedBy, UpdatedBy)
		SELECT TOP 1 @DefaultOrgId,'Default', OrganizationDesc, CreatedBy, UpdatedBy
		FROM [MSLCatalog].[Organization] WHERE OrganizationID!=@DefaultOrgId;

		SET IDENTITY_INSERT [MSLCatalog].[Organization] OFF;
	END

	/*  Update OrganizationConfig table to refer to the Organization with ID 1 
		If there are more than 1 entry with out Organization ID 1 in this table, it should throw error, so that manual action can be taken
	*/
	IF NOT EXISTS (SELECT * FROM [MSLCatalog].[OrganizationConfig] WHERE [OrganizationID] = @DefaultOrgId)
	BEGIN
		UPDATE [MSLCatalog].[OrganizationConfig]
		SET [OrganizationID] = @DefaultOrgId
	END

	/* Clear OrganizationAdmins Table */
	TRUNCATE TABLE [MSLCatalog].[OrganizationAdmins]

	/* Update all OrganizationDomains to refer to the Organization with ID 1 */
	UPDATE [MSLCatalog].[OrganizationDomains]
	SET [OrganizationId] = @DefaultOrgId
	WHERE [OrganizationId] != @DefaultOrgId

	/* Update all Notification to refer to the Organization with ID 1 */

	UPDATE [MSLCatalog].[Notification]
	SET [OrganizationId] = @DefaultOrgId
	WHERE [OrganizationId] != @DefaultOrgId

	/* Update all groups to refer to the Organization with ID 1 */
	UPDATE [MSLCatalog].[Group]
	SET [OrgId] = @DefaultOrgId
	WHERE [OrgId] != @DefaultOrgId

	/* All users should refer to the organization with ID 1 */
	UPDATE [MSLCatalog].[MLXUser]
	SET [OrganizationID] = @DefaultOrgId
	WHERE [OrganizationID] != @DefaultOrgId

	/* All subscriptions should refer to the organization with ID 1 */
	UPDATE [MSLCatalog].[Subscription]
	SET [OrganizationID] = @DefaultOrgId
	WHERE [OrganizationID] != @DefaultOrgId

	/*  On CASCASE DELETE on [MSLCatalog].[OrganizationConfig] ensures entries to OrgConfig will be deleted with following as well */
	DELETE FROM [MSLCatalog].[Organization]
	WHERE [OrganizationID] <> @DefaultOrgId

	/* Update OrganizationId in Audit Log */
	UPDATE [MSLCatalog].[AuditLog]
		SET [OrganizationId] = @DefaultOrgId
END

/*  Update the ObjectID value to NULL where the value is set to Empty string. This is required to create a filtered index for non null values.
	When there are multiple objects in the DB with the same object ID update the value to NULL so that it gets correctly set next time the user logs In.
*/
IF OBJECT_ID('MSLCatalog.MLXUser') IS NOT NULL
BEGIN
	UPDATE MSLCatalog.MLXUser SET ObjectID = NULL WHERE ObjectID = ''
	UPDATE MSLCatalog.MLXUser SET ObjectID = NULL WHERE ObjectID IN (SELECT ObjectID from MSLCatalog.MLXUser GROUP BY ObjectID HAVING COUNT(ObjectID) > 1)
END
GO