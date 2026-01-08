-- Auto-generated from MlxDatabase.sqlproj for local Docker dev
USE [MlxDevelopment];
GO
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'MSLCatalog) EXEC('CREATE SCHEMA [MSLCatalog]');
GO

-- BEGIN MSLCatalog/Scripts/Script.PreDeployment1_FullTextEnabled.sql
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
-- END MSLCatalog/Scripts/Script.PreDeployment1_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Tables/LearnerCourseActivity.sql
CREATE TABLE [MSLCatalog].[LearnerCourseActivity] (
    [UserID]                  INT           NOT NULL,
    [LearnerCourseActivityID] BIGINT        IDENTITY (1, 1) NOT NULL,
    [CompletionStatus]        TINYINT       NOT NULL DEFAULT 0,
    [CourseStartDatetime]     DATETIME      NULL,
    [CourseEndDatetime]       DATETIME      NULL,
    [CreateDatetime]          DATETIME      NOT NULL DEFAULT GETUTCDATE(),
    [ChangeDatetime]          DATETIME      NOT NULL DEFAULT GETUTCDATE(),
	[Score]					  FLOAT			NULL	 DEFAULT 0.0,
    [CourseID]                INT           NOT NULL,
    [CertificateUrl]		  NVARCHAR(2048) NULL, 
    [CertificateDate]		  DATETIME	    NULL, 
	[ExamScore]				  FLOAT				DEFAULT 0.0,
	[IsEligibleForCertificate] TINYINT CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_ELIGIBILITY] DEFAULT ((0)) NOT NULL,
	[CertificateStatus]		  TINYINT CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_DIRTY] DEFAULT ((0)) NOT NULL,
	[NumCompletedLessons]		  SMALLINT DEFAULT (0) NOT NULL,
	[NumCompletedKCs]			  SMALLINT DefAULT (0) NOT NULL,
	[LastLessonID]			  INT			NULL,
    CONSTRAINT [XPKLearnerCourseActivity] PRIMARY KEY NONCLUSTERED ([LearnerCourseActivityID] ASC),
    CONSTRAINT [FK1_Course_LearnerCourseActivity] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
    CONSTRAINT [FK1_Learner_LearnerCourseActivity] FOREIGN KEY ([UserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
    CONSTRAINT [Unique_LearnerCourseActivity_CourseId_UserId] UNIQUE ([CourseID],[UserID])
);
GO

CREATE NONCLUSTERED INDEX [IDXLearnerCourseActivity_UserID]
    ON [MSLCatalog].[LearnerCourseActivity]([UserID] ASC);
GO
CREATE CLUSTERED INDEX [CIDX_LearnerCourseActivity_UserID_CourseID] 
ON [MSLCatalog].[LearnerCourseActivity] ([UserID],[CourseID]);
GO
CREATE NONCLUSTERED INDEX [CIDX_LearnerCourseActivity_CourseID_CompletionStatus_UserID] 
ON [MSLCatalog].[LearnerCourseActivity] ([CourseID],[CompletionStatus],[UserID]);
GO

-- END MSLCatalog/Tables/LearnerCourseActivity.sql
GO

-- BEGIN MSLCatalog/Tables/ErrorLog.sql
CREATE TABLE [MSLCatalog].[ErrorLog] (
    [ErrorLogID]     INT            IDENTITY (1, 1) NOT NULL,
    [ErrorNumber]    NVARCHAR (100) NULL,
    [ErrorSeverity]  NVARCHAR (50)  NULL,
    [ErrorState]     NVARCHAR (50)  NULL,
    [ErrorSource]    NVARCHAR (100) NULL,
    [ErrorLine]      NVARCHAR (50)  NULL,
    [ErrorMessage]   NVARCHAR (MAX) NULL,
    [CreateDatetime] DATETIME       CONSTRAINT [Default_Value_174_1781936471] DEFAULT (getutcdate()) NOT NULL,
    [CreateBy]       NVARCHAR (30)  CONSTRAINT [Default_Value_177_688004892] DEFAULT (user_name()) NOT NULL,
    CONSTRAINT [XPKErrorLog] PRIMARY KEY CLUSTERED ([ErrorLogID] ASC)
);


-- END MSLCatalog/Tables/ErrorLog.sql
GO

-- BEGIN MSLCatalog/Tables/MLXUser.sql
CREATE TABLE [MSLCatalog].[MLXUser] (
    [UserID]              INT            IDENTITY (1, 1) NOT NULL,
    [SignInName]          NVARCHAR (256)  NULL,
    [CreateDatetime]      DATETIME       NOT NULL DEFAULT getutcdate(),
    [ChangeDatetime]      DATETIME       NOT NULL DEFAULT getutcdate(),
    [CreatedBy]           INT			 NOT NULL DEFAULT -1,
    [UpdatedBy]           INT			 NOT NULL DEFAULT -1,
    [UserToken]           NVARCHAR (256) NULL,
    [EmailAddress]        NVARCHAR (512) NOT NULL,
    [FirstName]           NVARCHAR (256) NULL,
    [LastName]            NVARCHAR (256) NULL,
    [ObjectID]			  NVARCHAR (256) NULL,
	[College]             NVARCHAR (256) NULL,
    [IsActive]            BIT            CONSTRAINT [Default_Value_3248_470041241] DEFAULT ((1)) NOT NULL,
    [OrganizationID]      INT            NOT NULL DEFAULT 1,
    [RoleTypeBitMaskList] BIGINT         NOT NULL ,
    [Points] INT NOT NULL DEFAULT 0, 
    [AccessToken]			NVARCHAR(1024) NULL, 
    [IsReferrer]			BIT NOT NULL DEFAULT 0, 
    [Phone]					NVARCHAR(15) NULL, 
	[StateName]				NVARCHAR(255) NULL,
	[CityName]				NVARCHAR(255) NULL,
	[CustomProfileFields]	NVARCHAR(4000) NULL,
    [CollegeId]				NVARCHAR(255) NULL, 
	[ProfilePicUrl]			NVARCHAR(2048) null,
    [IsComplete]			BIT NULL DEFAULT 0,
	[ObjectType]			SMALLINT NOT NULL DEFAULT 0, --Denotes whether the entity is a user or an object using service to service authentication. 0->User, 1->Service
    [TenantId]				NVARCHAR(255) NULL, 
    CONSTRAINT [XPKUser]	PRIMARY KEY CLUSTERED ([UserID] ASC),
	CONSTRAINT [CustomProfileFields for MLXUser must be JSON]
	CHECK ( ISJSON(CustomProfileFields) = NULL OR ISJSON(CustomProfileFields)>0 ),  
	CONSTRAINT [UNIQUE_EmailAddress] UNIQUE ([EmailAddress]),
    CONSTRAINT [FK_MLXUSer_Organization] FOREIGN KEY (OrganizationID) REFERENCES MSLCatalog.Organization(OrganizationID)
);
GO

CREATE INDEX [IdxMLXUser_UserToken_NU] ON  
 [MSLCatalog].[MLXUser]([UserToken] ASC);
GO
CREATE UNIQUE NONCLUSTERED INDEX [MLXUser_ObjectId]
ON [MSLCatalog].[MLXUser]([ObjectID])
WHERE [ObjectID] IS NOT NULL;
GO
CREATE INDEX [MLXUser_CreatedBy_Index]
ON [MSLCatalog].[MLXUser](CreatedBy);
GO
CREATE INDEX [MLXUser_UpdatedBy_Index]
ON[MSLCatalog].[MLXUser](UpdatedBy);
GO
CREATE NONCLUSTERED INDEX [NCIdx_MLXUser_RoleTypeBitMaskList] ON 
[MSLCatalog].[MLXUser] ([RoleTypeBitMaskList])
GO


-- END MSLCatalog/Tables/MLXUser.sql
GO

-- BEGIN MSLCatalog/Tables/MLXRole.sql
CREATE TABLE [MSLCatalog].[MLXRole] (
    [RoleID]         SMALLINT      IDENTITY (1, 1) NOT NULL,
    [RoleName]       NVARCHAR (50) NOT NULL,
    [RoleDesc]       NVARCHAR (50) NULL,
    [CreateDatetime] DATETIME      NOT NULL,
    [ChangeDatetime] DATETIME      NOT NULL,
    [CreatedBy]      NVARCHAR (40) NOT NULL,
    [UpdatedBy]      NVARCHAR (40) NOT NULL,
    [RoleBitMask]    BIGINT        NOT NULL,
    CONSTRAINT [XPKUserRole] PRIMARY KEY CLUSTERED ([RoleID] ASC),
    CONSTRAINT [XAK1UserRole] UNIQUE NONCLUSTERED ([RoleName] ASC)
);




-- END MSLCatalog/Tables/MLXRole.sql
GO

-- BEGIN MSLCatalog/Tables/Organization.sql
CREATE TABLE [MSLCatalog].[Organization] (
    [OrganizationID]           INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationName]         NVARCHAR (255) NOT NULL,
    [OrganizationDesc]         NVARCHAR (MAX) NULL,
    [CreateDatetime]           DATETIME       NOT NULL Default getdate(),
    [ChangeDatetime]           DATETIME       NOT NULL DEFAULT getdate(),
    [CreatedBy]                NVARCHAR (40)  NOT NULL DEFAULT '-1',
    [UpdatedBy]                NVARCHAR (40)  NOT NULL DEFAULT '-1',
    [Settings] VARCHAR(MAX), 
    [Url] NVARCHAR(1024) NULL, 
    [Logo] NVARCHAR(1024) NULL, 
    CONSTRAINT [XPKOrganization] PRIMARY KEY CLUSTERED ([OrganizationID] ASC),
    CONSTRAINT [UNIQUE_OrgName] UNIQUE ([OrganizationName]),
	CONSTRAINT [Organization Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 )
);

GO





-- END MSLCatalog/Tables/Organization.sql
GO

-- BEGIN MSLCatalog/Tables/Course_FullTextEnabled.sql
CREATE TABLE [MSLCatalog].[Course] (
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
	[UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	[CourseStatusID]            SMALLINT        NULL,
	[CourseIconFileURL]         NVARCHAR (2048) NULL,
	[CourseID]                  INT             NOT NULL,
	[MasterCourseID]            INT             NULL,
	[Description]				NVARCHAR(1024) NULL,
	[CourseStartDate]			DATETIME   	NULL,
	[CourseEndDate]				DATETIME	NULL,
	[CourseName]				NVARCHAR(256)  NULL,
	[RegCode]					nvarchar(256)  NULL, 
	[CourseRegistrationFlow] [tinyint] CONSTRAINT [DEFAULT_VALUE_COURSE_REGISTRATION_FLOW] DEFAULT ((2)) NOT NULL,
	[CertificateStatus] [tinyint] CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_STATUS] DEFAULT ((0)) NOT NULL,
	[LearningFlowType] [tinyint] CONSTRAINT [DEFAULT_VALUE_LEARNING_FLOW_STATUS] DEFAULT ((0)) NOT NULL,
	[CertificateTemplateId]			INT				CONSTRAINT [DEFAULT_VALUE_CERTIFICATE_TEMPLATE_ID] DEFAULT ((0)) NOT NULL,
	[ContentLanguage]	INT CONSTRAINT [DEFAULT_VALUE_CONTENT_LANGUAGE] DEFAULT ((1033)) NOT NULL,
	[ParentCourseId]			INT				CONSTRAINT [DEFAULT_VALUE_PARENT_COURSE_ID] DEFAULT ((0)) NOT NULL,
	[OrgId]							INT				CONSTRAINT [DEFAULT_VALUE_COURSE_ORG_ID] DEFAULT ((1)) NOT NULL,
	[IsPublished]		BIT					NOT NULL DEFAULT 0,
	[NumPublishedLessons]			SMALLINT		DEFAULT (0) NOT NULL,
	[NumPublishedKCs]				SMALLINT		DEFAULT (0) NOT NULL,
	[NumCourseEnrollments]			INT		DEFAULT (0) NOT NULL,
	[NumCourseCompletions]			INT		DEFAULT (0) NOT NULL,
	[RowVersion]					ROWVERSION			NOT NULL,
	[FeedbackFormURL]				NVARCHAR(2048)		NULL, 
	[ImportContentType] INT DEFAULT (3) NOT NULL, 
	[ImportContentURL] NVARCHAR(2048) NULL, 
	[Uuid] UNIQUEIDENTIFIER NULL,
	[OfflineSync] BIT DEFAULT(0) NOT NULL,
	[SummaryGenerationStatus] INT NOT NULL DEFAULT 0,
	CONSTRAINT [XPKCourse] PRIMARY KEY CLUSTERED ([CourseID] ASC),
	CONSTRAINT [FK1_CourseStatus_Course] FOREIGN KEY ([CourseStatusID]) REFERENCES [MSLCatalog].[CourseStatus] ([CourseStatusID]),
	CONSTRAINT [FK_MLXUser_Course_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT , 
	CONSTRAINT [FK_MLXUser_Course_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_Course_CertificateTemplate] FOREIGN KEY ([CertificateTemplateId]) REFERENCES [MSLCatalog].[CertificateTemplates] ([TemplateId]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_Course_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT, 
    CONSTRAINT [CK_Course_SummaryGenerationStatus] CHECK (SummaryGenerationStatus in (0, 1, 2, 3))
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseRegistrationFlow_CourseId] ON  
 [MSLCatalog].[Course] ([CourseRegistrationFlow],[CourseId])
GO

CREATE UNIQUE NONCLUSTERED INDEX [Course_Uuid] ON
 [MSLCatalog].[Course]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_IsPublished] ON  
 [MSLCatalog].[Course] ([IsPublished])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_ParentCourseId] ON  
 [MSLCatalog].[Course] ([ParentCourseId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_ContentLanguage] ON  
 [MSLCatalog].[Course] ([ContentLanguage])
GO

CREATE NONCLUSTERED INDEX [NCIdx_Course_OrgId] ON  
 [MSLCatalog].[Course] ([OrgId])
GO

CREATE FULLTEXT INDEX ON 
 [MSLCatalog].[Course]([CourseName], [Description])
 KEY INDEX [XPKCourse]
 WITH CHANGE_TRACKING AUTO
GO

-- END MSLCatalog/Tables/Course_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Tables/CourseStatus.sql
CREATE TABLE [MSLCatalog].[CourseStatus] (
    [CourseStatusID]   SMALLINT       IDENTITY (1, 1) NOT NULL,
    [CourseStatusName] NVARCHAR (50)  NOT NULL,
    [CourseStatusDesc] NVARCHAR (100) NULL,
    [CreateDatetime]   DATETIME       NOT NULL,
    [ChangeDatetime]   DATETIME       NOT NULL,
    [CreatedBy]        NVARCHAR (40)  NOT NULL,
    [UpdatedBy]        NVARCHAR (40)  NOT NULL,
    CONSTRAINT [XPKCourseStatus] PRIMARY KEY CLUSTERED ([CourseStatusID] ASC),
    CONSTRAINT [XAK1CourseStatus] UNIQUE NONCLUSTERED ([CourseStatusName] ASC)
);


-- END MSLCatalog/Tables/CourseStatus.sql
GO

-- BEGIN Security/MLXOwner.sql
CREATE USER [MLXOwner] WITHOUT LOGIN
    WITH DEFAULT_SCHEMA = [MSLCatalog];






-- END Security/MLXOwner.sql
GO

-- BEGIN Security/RoleMemberships.sql



GO
EXECUTE sp_addrolemember @rolename = N'db_owner', @membername = N'MLXOwner';


-- END Security/RoleMemberships.sql
GO

-- BEGIN Security/MSLCatalog.sql
CREATE SCHEMA [MSLCatalog]
    AUTHORIZATION [MLXOwner];
























-- END Security/MSLCatalog.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRethrowError.sql

CREATE PROCEDURE MSLCatalog.spRethrowError AS
BEGIN
    -- Return if there is no error information to retrieve.
    IF ERROR_NUMBER() IS NULL
        RETURN;

    DECLARE 
        @ErrorMessage    NVARCHAR(4000),
        @ErrorNumber     INT,
        @ErrorSeverity   INT,
        @ErrorState      INT,
        @ErrorLine       INT,
        @ErrorProcedure  NVARCHAR(200);

    -- Assign variables to error-handling functions that 
    -- capture information for RAISERROR.
    SELECT 
        @ErrorNumber = ERROR_NUMBER(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE(),
        @ErrorLine = ERROR_LINE(),
        @ErrorProcedure = ISNULL(ERROR_PROCEDURE(), '-');

    -- Build the message string that will contain original
    -- error information.
    SELECT @ErrorMessage = 
        N'Error %d, Level %d, State %d, Procedure %s, Line %d, ' + 
            'Message: '+ ERROR_MESSAGE();

    -- Raise an error: msg_str parameter of RAISERROR will contain
    -- the original error information.
    RAISERROR 
        (
        @ErrorMessage, 
        @ErrorSeverity, 
        1,               
        @ErrorNumber,    -- parameter: original error number.
        @ErrorSeverity,  -- parameter: original error severity.
        @ErrorState,     -- parameter: original error state.
        @ErrorProcedure, -- parameter: original error procedure name.
        @ErrorLine       -- parameter: original error line number.
        );
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRethrowError] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRethrowError.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spLogError.sql

CREATE PROCEDURE [MSLCatalog].[spLogError]
	 @ErrorLogID [int] OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	
	-- Output parameter value of 0 indicates that error 
    -- information was not logged.
	SET @ErrorLogID = 0;
	
	BEGIN TRY
		-- Return if there is no error information to log.
		IF ERROR_NUMBER() IS NULL
			RETURN;
			
		-- Return if inside an uncommittable transaction.
        -- Data insertion/modification is not allowed when 
        -- a transaction is in an uncommittable state.
		IF XACT_STATE() = -1
		BEGIN
			PRINT 'Cannot log error since the current transaction is in an uncommittable state. ' 
			+ 'Rollback the transaction before executing spLogError in order to successfully log error information.';
			RETURN;
		END
		
		INSERT [MSLCatalog].[ErrorLog] 
		(
			[ErrorNumber],
			[ErrorSeverity],
			[ErrorState],  
			[ErrorSource],
			[ErrorLine],
			[ErrorMessage],
			[CreateDatetime],
			[CreateBy]
		  ) 
		VALUES 
		(
			ERROR_NUMBER(),
			ERROR_SEVERITY(),
			ERROR_STATE(),
			ERROR_PROCEDURE(),
			ERROR_LINE(),
			ERROR_MESSAGE(),
			GETUTCDATE(),
			'-1'
		);
		
		-- Pass back the ErrorLogID of the row inserted
		SET @ErrorLogID = @@IDENTITY;
		
		RETURN 0
	END TRY
	
	BEGIN CATCH
		PRINT 'An error occurred in stored procedure LogError: ';
		PRINT 'Error ' + CONVERT(varchar(50), ERROR_NUMBER()) +
		', Severity ' + CONVERT(varchar(5), ERROR_SEVERITY()) +
		', State ' + CONVERT(varchar(5), ERROR_STATE()) + 
		', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
		', Line ' + CONVERT(varchar(5), ERROR_LINE());
		PRINT ERROR_MESSAGE();
		RETURN -1;
	END CATCH
END;
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spLogError] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spLogError.sql
GO

-- BEGIN MSLCatalog/Tables/Subscription.sql
CREATE TABLE [MSLCatalog].[Subscription] (
    [SubscriptionID]               INT            IDENTITY (1, 1) NOT NULL,
    [SubscriptionName]             NVARCHAR (220) NOT NULL,
    [SubscriptionDesc]             NVARCHAR (200) NULL,
    [CreateDatetime]               DATETIME       NOT NULL,
    [ChangeDatetime]               DATETIME       NOT NULL,
    [CreatedBy]                    NVARCHAR (40)  NOT NULL,
    [UpdatedBy]                    NVARCHAR (40)  NOT NULL,
    [OrganizationID]               INT            NOT NULL,
    [OfferID]                      INT            NOT NULL,
    [TotalLicenseNumbersPurchased] INT            NULL,
    [EffectiveStartDatetime]       DATETIME       NULL,
    [EffectiveEndDatetime]         DATETIME       NULL,
    [RemainingLicenseNumbers]      INT            NULL,
    [SubscriptionStatusID]         SMALLINT       NULL,
    [SubscriptionNumber]		   NVARCHAR(50)   NULL,
    SubscriptionContactEmail	   NVARCHAR(255)  NULL,

    CONSTRAINT [XPKSubscription] PRIMARY KEY CLUSTERED ([SubscriptionID] ASC),
);

-- END MSLCatalog/Tables/Subscription.sql
GO

-- BEGIN MSLCatalog/Tables/Product_FullTextEnabled.sql
--*
--[IMPORTANT]
--There is another table script with the similar name but with different FullText queries. Any changes 
--in this script which are not dependent on FullText feature availability need to be done in 
--the other stored procudure also. 
--*

CREATE TABLE [MSLCatalog].[Product] (
    [ProductID]					INT              IDENTITY (1, 1) NOT NULL,
    [ProductName]				NVARCHAR (500)   NOT NULL,
    [CreateDatetime]			DATETIME   DEFAULT GETUTCDATE()       NOT NULL,
    [ChangeDatetime]			DATETIME   DEFAULT GETUTCDATE()       NOT NULL,
    [CreatedBy]                 INT  DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT  DEFAULT (-1) NOT NULL,
    [ProductDesc]				NVARCHAR (4000)  NULL,
    [ProductTypeID]				SMALLINT         NOT NULL,
    [CourseImage]				NVARCHAR(2048) NULL, 
	[IsActive]					[bit] NOT NULL default 1,
    [Tags]						NVARCHAR(512) NULL, 
    CONSTRAINT [XPKCourseCollection] PRIMARY KEY CLUSTERED ([ProductID] ASC)
	);
GO

-- END MSLCatalog/Tables/Product_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Tables/OfferProduct.sql
CREATE TABLE [MSLCatalog].[OfferProduct] (
    [OfferID]        INT           NOT NULL,
    [CourseID]      INT           NOT NULL,
    [CreateDatetime] DATETIME      NOT NULL DEFAULT getdate(),
    [ChangeDatetime] DATETIME      NOT NULL,
    [CreatedBy]      INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]      NVARCHAR (40) NOT NULL,
    [IsRoot]		 BIT   NULL, 
    CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC),
    CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]),
    CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]),
	CONSTRAINT [FK_MLXUser_Offer_Product_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID])
GO

-- END MSLCatalog/Tables/OfferProduct.sql
GO

-- BEGIN MSLCatalog/Tables/Offer.sql
CREATE TABLE [MSLCatalog].[Offer] (
    [OfferID]         INT            IDENTITY (1, 1) NOT NULL,
    [OfferName]       NVARCHAR (255) NOT NULL,
    [LocalizedOfferNames] NVARCHAR (MAX) NULL,
    [OfferDesc]       NVARCHAR (max) NULL,
    [DefaultLanguageCode] NVARCHAR (32) NULL,
    [CreateDatetime] DATETIME       NOT NULL,
    [ChangeDatetime]  DATETIME       NOT NULL,
    [CreatedBy]       NVARCHAR (40)  NOT NULL,
    [UpdatedBy]       NVARCHAR (40)  NOT NULL,
    [Logo] NVARCHAR(1024) NULL, 
    [Url] NVARCHAR(1024) NULL, 
    [ParentOfferId] INT NULL,
    [OrgId] INT CONSTRAINT [DEFAULT_VALUE_CATEGORY_ORG_ID] DEFAULT ((1)) NOT NULL,
	[RowVersion] ROWVERSION	NOT NULL, 
    [Uuid] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [XPKOffer] PRIMARY KEY CLUSTERED ([OfferID] ASC),
    CONSTRAINT [FK_Category_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);

GO

CREATE UNIQUE NONCLUSTERED INDEX [Offer_Uuid] ON
 [MSLCatalog].[Offer]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO
-- END MSLCatalog/Tables/Offer.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearnerCourseActivityProgress.sql
CREATE PROCEDURE MSLCatalog.spUpdateLearnerCourseActivityProgress
	@UserId int, -- required
	@CourseId int, -- required
	@Score FLOAT,
	@ExamScore FLOAT,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
		-- Generic 
		 @RowCount int,
		 @ReturnCode int,
		 @CurrentDatetime datetime,
		 @CurrentUser int
		 
	-- Improve performance
	SET NOCOUNT ON
	
  BEGIN TRY
  
	SET @CurrentDatetime = GETUTCDATE()
	SET @CurrentUser = -1
	
	-- check for required parameters
	IF @CourseId IS NULL 
	BEGIN
		--RAISERROR (N'ERROR: Required input parameter (CourseId) is missing at Module(MLX-Core) SP(spGetLearnerCourseActivityState)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spGetLearnerCourseActivityState', 1,  N'CourseNumber') -- WITH LOG,
		SET @ErrorCode=1
		RETURN @ErrorCode
	END

	IF @UserId IS NULL 
	BEGIN
		SET @ErrorCode=2
		RETURN @ErrorCode
	END
		
	IF @Score IS NULL 
	BEGIN
		--RAISERROR (N'ERROR: Required input parameter (Score) is missing at Module(MLX-Core) SP(spGetLearnerCourseActivityState)', 16, 2)
		--RAISERROR (50003, 16, 2, N'MLX', N'spGetLearnerCourseActivityState', 2,  N'LearnerToken') -- WITH LOG
		SET @ErrorCode=9
		RETURN @ErrorCode
	END
	
	BEGIN TRANSACTION
	IF EXISTS(SELECT * FROM MSLCatalog.LearnerCourseActivity WHERE UserID = @UserId AND CourseID = @CourseID)
	BEGIN
		UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET Score = @Score, ExamScore = @ExamScore, [ChangeDatetime] = @CurrentDatetime
		WHERE UserID = @UserId AND CourseID = @CourseID
	END
	ELSE
	BEGIN
		INSERT MSLCatalog.LearnerCourseActivity (
			UserId,
			CourseId,
			Score,
			ExamScore,
			ChangeDatetime,
			CreateDatetime)
		VALUES
			(@UserId
			,@CourseId
			,@Score
			,@ExamScore
			,@CurrentDatetime
			,@CurrentDatetime)
	END
	COMMIT
	RETURN 0
  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION;
		-- log the error into LOGErrors table 
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spUpdateLearnerCourseActivityProgress] TO [MLXSQLService]
	AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spUpdateLearnerCourseActivityProgress.sql
GO

-- BEGIN Security/MLXSQLService.sql
CREATE USER [MLXSQLService] FOR LOGIN [MLXSQLService] WITH DEFAULT_SCHEMA=[MSLCatalog];
 GO

 Grant Connect to MLXSQLService;
 GO

 Grant VIEW DEFINITION to MLXSQLService;
 GO

EXEC sp_addrolemember N'db_datareader', N'MLXSQLService'
GO
 
EXEC sp_addrolemember N'db_datawriter', N'MLXSQLService'
GO

 



-- END Security/MLXSQLService.sql
GO

-- BEGIN Security/Logins/MLXSqlService.sql
/* Name:                AzureMLXDB-Logins.sql
** Location:            TFS:MLX\Dev\Databases\MLX\AzureMLXDB-Logins.sql
** Purpose:             Setup Azure MLX DB logins
** Notes: 	
** Author:				elainech
** ChangeHistory:		09/07/2012 created
**						09/21/2012, jbenner added MLXLogger
**					    
** <copyright file="AzureMLXDB-Logins.sql" company="Microsoft Corporation">           
**     (c) ? 2012 Microsoft. All rights reserved.  
** </copyright>  
**/

 
-- Create DB logins.  Note that SQL Azure doesn't support DEFAULT_DATABASE, CHECK_EXPIRATION, CHECK_POLICY, etc.


	CREATE LOGIN [MLXSqlService] WITH  PASSWORD = N'Your_password123'

 


-- END Security/Logins/MLXSqlService.sql
GO

-- BEGIN MSLCatalog/Tables/Question.sql
CREATE TABLE [MSLCatalog].[Question] (
    [QuestionId]         INT IDENTITY(1,1)			   NOT NULL,
    [AuthorId]           INT		   NOT NULL,
    [QuestionTypeId]     INT		   NOT NULL,
    [IsActive]           BIT		   NOT NULL,
    [IsPrivate]          BIT		   NOT NULL,
    [CategoryId]         INT           NULL,
    [CreateDatetime]     DATETIME      NOT NULL,
    [QuestionContent]    NVARCHAR(MAX)		   NOT NULL,
    [Answer]			 NVARCHAR(MAX)		   NOT NULL,
	[AnswerOptions]      NVARCHAR(MAX)		   NOT NULL,
	[AnswerComments]     NVARCHAR(MAX)         NOT NULL,
	[ErrorReported]		 BIT DEFAULT 0,
	[ErrorReportExplanation] NVARCHAR(MAX),
	[UsageCount]		 INT		   NOT NULL DEFAULT 0,    

    [IsShuffleAnswers] BIT NOT NULL DEFAULT 0, 
    [Weightage] FLOAT NOT NULL DEFAULT 1, 
    [Uuid] UNIQUEIDENTIFIER NULL, 
    [AdditionalInfo] NVARCHAR(MAX) NULL,
    CONSTRAINT [XPKQuestion] PRIMARY KEY CLUSTERED ([QuestionID] ASC),
    CONSTRAINT [FK1_Question_AuthorID] FOREIGN KEY ([AuthorID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [QUESTION_Uuid] ON
 [MSLCatalog].[Question]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO
-- END MSLCatalog/Tables/Question.sql
GO

-- BEGIN MSLCatalog/Tables/KCQuestions.sql
CREATE TABLE [MSLCatalog].[KCQuestion] (
    [KCQuestionId]       INT IDENTITY(1,1)	   NOT NULL,
    [KCId]               INT				   NOT NULL,
    [QuestionId]         INT				   NOT NULL,
    [DisplayOrder]       INT				   NOT NULL,
	
    CONSTRAINT [XPKKCQuestion] PRIMARY KEY NONCLUSTERED ([KCQuestionId] ASC),
    CONSTRAINT [FK1_KCQuestion_QuestionID] FOREIGN KEY ([QuestionId]) REFERENCES [MSLCatalog].[Question] ([QuestionId]) ON DELETE CASCADE,
    CONSTRAINT [FK1_KCQuestion_KCId] FOREIGN KEY ([KCId]) REFERENCES [MSLCatalog].[KC] ([KCId]) ON DELETE CASCADE,
	CONSTRAINT [Unique_KCQuestion_KCId_QuestionId] UNIQUE CLUSTERED ([KCId], [QuestionId])
);
GO


-- END MSLCatalog/Tables/KCQuestions.sql
GO

-- BEGIN MSLCatalog/Tables/KC.sql
CREATE TABLE [MSLCatalog].[KC] (
    [KCId]					INT IDENTITY(1,1)	NOT NULL,
	[AuthorId]				INT					NOT NULL DEFAULT -1,
    [TotalScore]			INT					NOT NULL DEFAULT 0,
	[TotalQuestions]		INT					NOT NULL DEFAULT 0,
    [CreateDatetime]		DATETIME			NOT NULL DEFAULT GETUTCDATE(),
	[StartDatetime]			DATETIME			NOT NULL,
	[EndDatetime]			DATETIME			NOT NULL,
    [Title]					NVARCHAR(256)		NOT NULL,
	[Description]			NVARCHAR(1024)		NULL,
    [IsExamMode]			BIT					NULL DEFAULT 0, 
    [IsShuffleQuestions]	BIT					NOT NULL DEFAULT 0, 
	[MaxQuestionsOnShuffle] INT					NULL,
    [IsCertificationKc]		BIT					NOT NULL DEFAULT 0, 
    [IsAnswerCorrectnessHidden] BIT				NOT NULL DEFAULT 0, 
	[MessageOnQuizEnd]		NVARCHAR(1024)		NULL,
    [ReminderBeforeDays]	INT					NULL DEFAULT 0, 
    [IsSurvey]				BIT					NOT NULL DEFAULT 0,
	[CourseItemId]			INT					NOT NULL,
	[QuizType]				TINYINT				NOT NULL DEFAULT 0,
	[PassingPercent]		TINYINT				NOT NULL DEFAULT 0,
	[NumOfAttempts]			INT					NOT NULL DEFAULT 2147483647,
    [Uuid]                  UNIQUEIDENTIFIER    NULL,
    CONSTRAINT [XPKKC] PRIMARY KEY ([KCId] ASC),
    CONSTRAINT [FK1_KC_AuthorID] FOREIGN KEY ([AuthorId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE SET DEFAULT,
	CONSTRAINT [UNIQUE_KC_CourseItemId] UNIQUE ([CourseItemId]),
	CONSTRAINT [FK1_KC_CourseItems] FOREIGN KEY ([CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseItemId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [KC_Uuid] ON
 [MSLCatalog].[KC]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO
-- END MSLCatalog/Tables/KC.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetQuestions.sql
CREATE PROCEDURE [MSLCatalog].[spGetQuestions]
@byUserId int
AS
BEGIN
	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0-- must be instructor, or admin or site admin
	begin
		RAISERROR (60000, 16, 1)
		return
	end

	select q.*, 
	stuff((select ',' + cast(t.name as varchar(50)) from mslcatalog.QuestionTags qt, mslcatalog.tags t where qt.questionid = q.questionid and qt.tagid = t.tagid  for xml path('')),
	1,1,'') as tagList from mslcatalog.question q where q.IsActive = 1 and (IsPrivate = 0 OR (IsPrivate = 1 AND AuthorId=@byUserId)) order by q.CreateDatetime desc

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetQuestions] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetQuestions.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spInsertQuestion.sql
CREATE PROCEDURE MSLCatalog.spInsertQuestion
	@AuthorID int, 
	@IsPrivate bit,
	@IsActive bit,
	@CategoryId int,
	@QuestionTypeId int,
	@QuestionContent ntext,  
	@AnswerOptions ntext,  
	@AnswerComments ntext,  
	@Answer ntext,
	@IsShuffleAnswers bit,
	@Weightage float,
	@Uuid NVARCHAR(100),
	@AdditionalInfo NVARCHAR(max),
	@QuestionId int output
AS
BEGIN
    DECLARE
        -- Generic 
         @CurrentDatetime datetime
         
    SET NOCOUNT ON
    
  BEGIN TRY
    -- check for required parameters
	IF @AuthorID IS NULL OR @QuestionContent IS NULL OR @AnswerOptions IS NULL OR @Answer IS NULL OR @QuestionTypeId IS NULL OR @IsActive IS NULL
	BEGIN
		RAISERROR (N'ERROR: Required input parameter is missing at Module(MLX-Core) SP(spInsertQuestion)', 22, 1)
	END

	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @AuthorID 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0 and (@roleTypeBitMaskList & 32) = 0-- must be instructor, or admin or site admin
	begin
		RAISERROR (60000, 16, 1)
		return
	end
    
    SET @CurrentDatetime = getutcdate()
    
	IF EXISTS (SELECT * FROM MSLCatalog.Question WHERE QuestionId = @QuestionId)
	BEGIN
		UPDATE MSLCatalog.Question SET			
			IsPrivate = @IsPrivate, 
			IsActive = @IsActive,
			CategoryId = @CategoryId, 			 
			QuestionTypeId = @QuestionTypeId, 
			QuestionContent = @QuestionContent, 
			AnswerOptions = @AnswerOptions, 
			Answer = @Answer,
			IsShuffleAnswers = @IsShuffleAnswers,
			AnswerComments = @AnswerComments,
			Weightage = @Weightage,
			AdditionalInfo = @AdditionalInfo
		WHERE 
			QuestionId = @QuestionId

		RETURN 0
	END
	ELSE
	BEGIN
		DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.Question
			(AuthorId,
			 IsPrivate, 
			 CategoryId, 
			 CreateDatetime, 
			 IsActive, 
			 QuestionTypeId, 
			 QuestionContent, 
			 AnswerOptions, 
			 Answer,
			 AnswerComments,
			 IsShuffleAnswers,
			 Weightage,
			 Uuid,
			 AdditionalInfo
			)
		VALUES
		(@AuthorID,
 		 @IsPrivate,
		 @CategoryId,
		 @CurrentDatetime,
		 1,
		 @QuestionTypeId,
		 @QuestionContent,  
		 @AnswerOptions,  
		 @Answer,  
		 @AnswerComments,
		 @IsShuffleAnswers,
		 @Weightage,
		 @UniqueId,
		 @AdditionalInfo
		)

		SET @QuestionId = @@IDENTITY
	END
    RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spInsertQuestion] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spInsertQuestion.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddKCQuestions.sql
CREATE PROCEDURE MSLCatalog.spAddKCQuestions
	@KCID int, 
	@QuestionIDsString varchar(max),
	@RemoveOldQuestions bit,
	@CourseId int,
	@byUserId int
AS
BEGIN
         
    SET NOCOUNT ON
    
  BEGIN TRY
	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		RAISERROR (60000, 16, 1) -- access denied
		return
	end
       
	DECLARE @StartDisplayOrder int
	IF @RemoveOldQuestions = 1
	BEGIN
		DELETE MSLCatalog.KCQuestion WHERE KCId = @KCID
		SET @StartDisplayOrder = 0
	END
	ELSE
	BEGIN
		SET @StartDisplayOrder = (select count(*) from MSLCatalog.KCQuestion where KCId = @KCID)
	END


	INSERT MSLCatalog.KCQuestion
		(KCId,
		 QuestionId, 
		 DisplayOrder 
		)
	SELECT @KCId, Value, (Id + @StartDisplayOrder) FROM MSLCatalog.FnSplit(@QuestionIDsString, ',')

	UPDATE MSLCatalog.KC
	SET TotalQuestions = (SELECT COUNT(KCQuestionId) FROM MSLCatalog.KCQuestion WHERE KCID = @KCID)
	WHERE KCID = @KCID

	UPDATE MSLCatalog.Question
	SET UsageCount = (SELECT COUNT(distinct KCId) FROM MSLCatalog.KCQuestion KCQ where KCQ.QuestionId = MSLCatalog.Question.QuestionId)
	WHERE QuestionId in (SELECT QuestionID FROM MSLCatalog.KCQuestion where KCId = @KCID)

    RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddKCQuestions] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddKCQuestions.sql
GO

-- BEGIN MSLCatalog/Tables/CourseItems.sql
CREATE TABLE [MSLCatalog].[CourseItems] (
	[CourseItemId]		INT IDENTITY(1,1)	NOT NULL,
    [CourseId]			INT 				NOT NULL,
	[DisplayOrder]		INT					NOT NULL,
	[IsPublished]		BIT					NOT NULL DEFAULT 0,
    [IsChild] BIT NOT NULL DEFAULT 0,
	[Uuid] UNIQUEIDENTIFIER NULL,
	CONSTRAINT [XPKCourseItems] PRIMARY KEY CLUSTERED ([CourseItemId]),
	CONSTRAINT [FK1_CourseItems_Course] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [Unique_CourseItems_CourseId_CourseItemId] UNIQUE NONCLUSTERED ([CourseId], [CourseItemId])
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseItems_IsPublished] ON  
 [MSLCatalog].[CourseItems] ([IsPublished])
GO
-- END MSLCatalog/Tables/CourseItems.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteCourseItem.sql
CREATE PROCEDURE MSLCatalog.spDeleteCourseItem
	@courseId INT, 
	@courseItemId INT,
	@itemTitle NVARCHAR(1024),
	@byUserId INT
AS
BEGIN
	SET NOCOUNT ON
	BEGIN TRY
		DECLARE @isKC BIT = 0, @KCId INT, @isPublishedCourseItem BIT = 0, @BatchSize INT = 2048, @totalModules INT
		SELECT @isKC = 1 FROM MSLCatalog.KC KC WHERE KC.CourseItemId = @courseItemId
		SELECT @isPublishedCourseItem = 1 FROM MSLCatalog.CourseItems CI WITH (UPDLOCK) WHERE CI.IsPublished = 1 AND CourseItemId = @courseItemId
	
		-- Audit the attempt
		DECLARE @auditLogId INT
		DECLARE @itemIdStr VARCHAR(10) = CONVERT(VARCHAR, @courseItemId)
		DECLARE @actionType VARCHAR(50) = CONCAT('Delete ', IIF(@isKC = 1, 'KC', 'Lesson'))
		EXEC MSLCatalog.spAddAuditLog @byUserId, @actionType, 'Title', @itemTitle, 'Id', @itemIdStr, NULL, NULL, @courseId, @auditLogId OUT
	
		-- Check access
		DECLARE @canAdmin BIT
		EXEC MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin OUT
		IF @canAdmin != 1
		BEGIN
			UPDATE MSLCatalog.AuditLog SET IsAccessDenied = 1 WHERE Id = @auditLogId
			RAISERROR (60000, 16, 1) -- access denied
			RETURN
		END
	
		-- When we delete KC we do not delete questions from Question as earlier we supported same question to be part of mutiple quizzes (which is not allowed not from UI)
		-- But maintaning the legacy behavior and not deleting question with KC now as well.
		-- Can be discussed separately whether this should be one to one mapping or many to one mapping and handled according
		IF @isKC = 1
		BEGIN
			SELECT @KCId = KCId FROM MSLCatalog.KC WHERE CourseItemId = @courseItemId
			WHILE EXISTS (SELECT 1 FROM [MSLCatalog].[LearnerAssessmentResponses] WHERE ModuleId = @KCId)
			BEGIN
				DELETE TOP(@BatchSize) FROM [MSLCatalog].[LearnerAssessmentResponses]
				WHERE ModuleId = @KCId
			END
			WHILE EXISTS (SELECT 1 FROM [MSLCatalog].[LearnerKCAnswers] WHERE ModuleId = @KCId)
			BEGIN
				DELETE TOP(@BatchSize) FROM [MSLCatalog].[LearnerKCAnswers]
				WHERE ModuleId = @KCId
			END
		END
	
		CREATE TABLE #BatchUserIds (UserId INT UNIQUE CLUSTERED)
		SELECT @totalModules =  COUNT(*) FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1
		SET @totalModules = @totalModules - IIF(@isPublishedCourseItem = 1, 1, 0)
	
		WHILE EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE CourseId = @courseId AND CourseItemId = @courseItemId)
		BEGIN
			-- Wrapping batch operation in a single transaction
			BEGIN TRANSACTION

			DELETE TOP(@BatchSize) FROM MSLCatalog.LearnerModuleProgress
			OUTPUT deleted.UserId INTO #BatchUserIds
			WHERE CourseId = @courseId AND CourseItemId = @courseItemId
		
			UPDATE MSLCatalog.LearnerCourseActivity 
			SET	CompletionStatus = CompletionData.CompletionStatus,
			CourseEndDateTime = CompletionData.CourseEndDatetime,
			Score = CompletionData.Score,
			ExamScore = CompletionData.ExamScore
			FROM MSLCatalog.LearnerCourseActivity LCA
			INNER JOIN (
				SELECT  BU.UserId AS UserId,
				ISNULL(ROUND(SUM(CASE WHEN Q.QuizType = 0 THEN LMP.Score END), 1), 0) AS Score,
				ISNULL(ROUND(SUM(CASE WHEN Q.QuizType = 1 THEN LMP.Score END), 1), 0) AS ExamScore,
				IIF(@totalModules > 0 AND @totalModules = SUM(CAST(LMP.IsComplete AS INT)), 1, 0) AS CompletionStatus,
				CASE WHEN SUM(CAST(LMP.IsComplete AS INT)) = @totalModules THEN MAX(LMP.CompletedDate)
				END AS CourseEndDatetime
				FROM #BatchUserIds BU
					LEFT JOIN MSLCatalog.LearnerModuleProgress LMP ON BU.UserId = LMP.UserId and LMP.CourseId = @courseid
					LEFT JOIN MSLCatalog.CourseItems CI ON CI.CourseItemId = LMP.CourseItemId AND CI.CourseId = @courseId AND CI.IsPublished = 1
					LEFT JOIN MSLCatalog.KC Q ON LMP.CourseItemId = Q.CourseItemId
				GROUP BY BU.UserId
			) CompletionData
			ON CompletionData.UserId = LCA.UserId
			WHERE LCA.CourseId = @courseId
		
			TRUNCATE TABLE #BatchUserIds;

			-- Commiting batch level transaction
			COMMIT TRANSACTION
		END
	
		-- Wrapping remaining tasks in a single transaction
		BEGIN TRANSACTION

		DELETE FROM MSLCatalog.CourseItems WHERE CourseId = @CourseId AND CourseItemId = @courseItemId
	
		/*If deletion is successful, reduce counts of published lessons and KCs*/
		IF @isPublishedCourseItem = 1
		BEGIN
			IF @isKC = 1
				UPDATE [MSLCatalog].[Course]
					SET NumPublishedKCs -= 1 
				WHERE CourseId = @CourseId
			ELSE
				UPDATE [MSLCatalog].[Course]
					SET NumPublishedLessons -= 1
				WHERE CourseId = @CourseId
		END
		/* End */
	
		-- If deleting this course item results in no published course items in this course, then mark course back to unpublished
		IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1)
		BEGIN
			UPDATE MSLCatalog.Course
				SET IsPublished = 0
			WHERE CourseID = @courseId
		END

		-- Commiting remaining tasks transaction
		COMMIT TRANSACTION

	    RETURN 0
	END TRY
	BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(MAX) = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
		-- Log the error into ErrorLog table and call the procedure to raise the original error.
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		EXEC MSLCatalog.spRethrowError;
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteCourseItem] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spDeleteCourseItem.sql
GO

-- BEGIN MSLCatalog/Tables/Lesson_FullTextEnabled.sql
/*
***[IMPORTANT]***
There is another table script with the similar name but with different FullText queries. Any changes 
in this script which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE TABLE [MSLCatalog].[Lesson] (
    [LessonId]					INT IDENTITY(1,1)	NOT NULL,
	[AuthorId]					INT					NOT NULL	DEFAULT -1,
    [Title]						NVARCHAR(500)		NOT NULL,
	[Description]				NVARCHAR(2000)		NOT NULL,
	[Url]						NVARCHAR(1024)		NOT NULL,
	[DownloadUrl]				NVARCHAR(1024)		NULL,
	[ThumbnailUrl]				NVARCHAR(1024)		NULL,
	[TotalDuration]				INT					NULL, 
    [Tags]						NVARCHAR(512)		NULL, 
	[VideoAsset]				NVARCHAR(1024)		NULL,
	[AlternativeMediaId]		UNIQUEIDENTIFIER	NULL,
	[IsProtected]				BIT					NOT NULL	DEFAULT 0,
	[RowVersion]				ROWVERSION			NOT NULL,
    [FileType]					NVARCHAR(256)		NULL,
	[CourseItemId]				INT					NOT NULL,
	[Uuid]						UNIQUEIDENTIFIER    NULL,
	[VideoTextTracks]			NVARCHAR(1024)		NULL,
    [LessonType]				INT					NOT NULL	DEFAULT 0,
    [FileExtension]				NVARCHAR(256)		NULL,
	[Metadata]					NVARCHAR(MAX)		NULL,
	[SummaryGenerationStatus]	INT					NOT NULL	DEFAULT 0,
	[SummaryUrl]				NVARCHAR(MAX)		NULL,
	[VideoIndexerVideoId]		NVARCHAR(MAX)		NULL,
	[PlaybackUrl]				NVARCHAR(1024)		NULL
	CONSTRAINT [Video Asset must be formatted as JSON]
	CHECK ( ISJSON(VideoAsset) = NULL OR ISJSON(VideoAsset)>0 )
	CONSTRAINT [Video Text Tracks must be formatted as JSON]
	CHECK ( ISJSON(VideoTextTracks) = NULL OR ISJSON(VideoTextTracks)>0 )
	CONSTRAINT [Metadata must be formatted as JSON]
	CHECK ( ISJSON(Metadata) = NULL OR ISJSON(Metadata)>0 )
    CONSTRAINT [XPKLesson] PRIMARY KEY ([LessonId] ASC),
    CONSTRAINT [FK1_Lesson_AuthorID] FOREIGN KEY ([AuthorId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE SET DEFAULT,
	CONSTRAINT [UNIQUE_Lesson_CourseItemId] UNIQUE ([CourseItemId]),
	CONSTRAINT [FK1_Lesson_CourseItems] FOREIGN KEY ([CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseItemId]) ON DELETE CASCADE, 
    CONSTRAINT [CK_Lesson_SummaryGenerationStatus] CHECK (SummaryGenerationStatus in (0, 1, 2, 3))
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [Lesson_Uuid] ON
 [MSLCatalog].[Lesson]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO

CREATE UNIQUE NONCLUSTERED INDEX [Multimedia_Lesson_AlternativeMediaId] ON
	[MSLCatalog].[Lesson]([AlternativeMediaId])
WHERE [AlternativeMediaId] IS NOT NULL;
GO

CREATE NONCLUSTERED INDEX [Lesson_LessonType] ON
 [MSLCatalog].[Lesson] ([LessonType])
GO

CREATE FULLTEXT INDEX ON mslcatalog.lesson(title, tags, [description])
	KEY INDEX [XPKLesson]
	WITH CHANGE_TRACKING AUTO
GO
-- END MSLCatalog/Tables/Lesson_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetCoursesForDefaultOrg.sql
CREATE PROCEDURE MSLCatalog.spGetCoursesForDefaultOrg
@instructorEmailId varchar(255) -- Required
AS

SELECT C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL,
	(CASE WHEN EXISTS (SELECT * FROM MSLCatalog.CourseItems WHERE CourseId = C.CourseID and IsPublished = 0) THEN 0 ELSE 1 END) AS 'IsPublished',
	(CASE WHEN EXISTS (SELECT * FROM MSLCatalog.CourseInstructors WHERE CourseId = C.CourseID and InstructorEmailId = @instructorEmailId) THEN 1 ELSE 0 END) AS 'HasEditAccess'
FROM MSLCatalog.Course C
JOIN MSLCatalog.OfferProduct OP on C.CourseID = OP.CourseID
WHERE C.CourseID IN (SELECT CourseID FROM MSLCatalog.Course WHERE OrgId = 1) -- select all courses from default org for multi-tenant

RETURN 0
GO

GRANT EXECUTE
ON OBJECT::MSLCatalog.spGetCoursesForDefaultOrg TO [MLXSQLService]
AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetCoursesForDefaultOrg.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCreateMasterCourse.sql
CREATE PROCEDURE [MSLCatalog].[spCreateMasterCourse]
	@MasterCourseName nvarchar(255), -- required
	@CourseDesc nvarchar(4000),
	@OfferId int, 
	@iconUrl nvarchar(1024),
	@ByUserId int,
	@CourseRegistrationFlowType int,
	@CertificateStatus tinyint,
	@LearningFlowType tinyint,
	@CertificateTemplateId int,
	@FeedbackFormURL nvarchar(2048),
	@ContentLanguage int,
	@ParentCourseId  int,
	@ImportContentType int,
	@ImportContentURL nvarchar(2048),
	@Uuid varchar(255),
	@OfflineSync bit = 0,
	@CourseId int OUTPUT,
	@errorCode int = 0 OUTPUT
AS 
BEGIN
	
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId INT, @orgId INT;

	-- fetch parent category's orgId to set for the course
	-- this data is duplicated but in further releases, courses may be an independent entity not tied to a category
	-- hence the orgId field is kept for courses
	SELECT @orgId = OrgId FROM MSLCatalog.Offer WHERE OfferID = @OfferId;
	exec MSLCatalog.spAddAuditLog @byUserId, 'Create [Course]', '[Course] Name', @MasterCourseName, null, null, @orgId, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOffer @ByUserId, @OfferId, 'AddCourse', @canAdmin out
	if @canAdmin != 1
	begin
		DECLARE @roleTypeBitMaskList INT
		SELECT @roleTypeBitMaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE userid = @ByUserId
		IF (@roleTypeBitMaskList & 4) = 0 -- If not course admin?
		BEGIN
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			RETURN
		END
	end
	
	-- Break if the template corresponding to provided template Id does not exist
	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @CertificateTemplateId)
	BEGIN
		SET @errorCode = 1419; -- ErrorResourceCode.ErrorCertificateTemplateNotFound
		RETURN
	END

	BEGIN TRANSACTION
		-- Create product
		-- Leaving product addition as it is for now to prevent data loss scenarios in case of deployment revert.
		INSERT INTO [MSLCatalog].[Product] 
				([ProductName],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[ProductDesc],
				[ProductTypeID],
				[CourseImage])
		VALUES 
				(@MasterCourseName, getdate(), getdate(), @ByUserId,@ByUserId, @CourseDesc, 3, @iconUrl)

		SELECT @CourseId = @@IDENTITY

		-- Hard coded master id, seems OK for pilot but not for production
		DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		DECLARE @InsertedCourseId table([Id] int)
		declare @LASTID int;
		INSERT INTO [MSLCatalog].[Course]
		([CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[CourseStatusID],
				[CourseIconFileURL],
				[CourseID],
				[MasterCourseID],
				[Description],
				[CourseName],
				[CourseRegistrationFlow],
				[CertificateStatus],
				[CertificateTemplateId],
				[ContentLanguage],
				[ParentCourseId],
				[OrgId],
				[LearningFlowType],
				[IsPublished],
				[NumPublishedLessons],
				[NumPublishedKCs],
				[NumCourseEnrollments],
				[NumCourseCompletions],
				[FeedbackFormURL],
				[ImportContentType],
				[ImportContentURL],
				[Uuid],
				[OfflineSync])
		OUTPUT INSERTED.CourseId INTO @InsertedCourseId
		VALUES
				(getutcdate(), getutcdate(), @ByUserId, @ByUserId, 6,
				@iconUrl, @CourseId, NULL, @CourseDesc, @MasterCourseName, @CourseRegistrationFlowType, @CertificateStatus, @CertificateTemplateId,  @ContentLanguage, @ParentCourseId, @orgId, @LearningFlowType, 0,0,0,0,0,@FeedbackFormURL, @ImportContentType, @ImportContentURL, @UniqueId, @OfflineSync)
		SELECT @LASTID = Id FROM @InsertedCourseID

		IF @ParentCourseId = 0
		BEGIN
			UPDATE [MSLCatalog].[Course] set ParentCourseId = @LASTID where CourseID = @LASTID
		END

		IF @ByUserId IS NOT NULL
		BEGIN
			INSERT INTO MSLCatalog.CourseInstructors (CourseId, InstructorEmailId)
			VALUES (@CourseId, (select EmailAddress from MSLCatalog.MLXUser where UserID = @ByUserId))
		END

		-- fetch all contacts which are org admins for the corresponding org or category admins
		DECLARE @adminContacts TABLE (Contact NVARCHAR(512));
		INSERT INTO @adminContacts
		SELECT AdminEmailId FROM MSLCatalog.OrganizationAdmins WHERE OrganizationId = @orgId
		UNION
		SELECT AdminEmailId FROM MSLCatalog.OfferAdmins WHERE OfferId = @OfferId;
		
		-- add category and org admins to course instructors table to provide manage access (if not exists)
		INSERT INTO MSLCatalog.CourseInstructors (InstructorEmailId, CourseId, CreatedDate)
		SELECT AC.Contact, @CourseId, GETUTCDATE()
		FROM @adminContacts AC
		LEFT JOIN MSLCatalog.CourseInstructors CI
		ON CI.InstructorEmailId = AC.Contact AND CI.CourseId = @CourseId
		WHERE CI.InstructorEmailId IS NULL AND CI.CourseId IS NULL;

		-- Update audit log with newly created course id
		update MSLCatalog.AuditLog set CourseId = @CourseId, OrganizationId = @orgId where Id = @auditLogId

		INSERT INTO [MSLCatalog].[OfferProduct] 
				([OfferID],
				[CourseID],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[IsRoot])
		VALUES  
				(@OfferId,
				@CourseId,
				getdate(),
				getdate(),
				@ByUserId,
				@ByUserId,
				NULL)

		SET @errorCode = 0;

	COMMIT TRANSACTION

  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION

   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 

END



GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCreateMasterCourse] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spCreateMasterCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spPublishCourseItems.sql
CREATE PROCEDURE [MSLCatalog].[spPublishCourseItems]
	@CourseId int,
	@byUserId int
AS
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Publish [Course]', null, null, null, null, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit, @publishedLessons int = 0, @publishedKCs int = 0
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

    UPDATE 
		[MSLCatalog].[CourseItems] 
	SET 
		IsPublished = 1
	WHERE
		CourseId = @CourseId

	select @publishedLessons = count(*) from CourseItems join Lesson on CourseItems.CourseItemId = Lesson.CourseItemId and CourseItems.IsPublished = 1
		WHERE CourseItems.CourseId = @CourseId 
	select @publishedKCs = count(*) from CourseItems join KC on CourseItems.CourseItemId = KC.CourseItemId and CourseItems.IsPublished = 1
		WHERE CourseItems.CourseId = @CourseId
	UPDATE 
		[MSLCatalog].[Course]
	SET 
		IsPublished =1, NumPublishedLessons = @publishedLessons , NumPublishedKCs = @publishedKCs
	WHERE 
		CourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spPublishCourseItems] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spPublishCourseItems.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetCourseKCs.sql
CREATE PROCEDURE [MSLCatalog].[spGetCourseKCs]
    @CourseId INT,
	--userId of currently logged in user to get quiz completion percentage for that user if required.
	--If not required can be sent as 0 and completion percentage will also be returned as 0.
	@userId INT
AS
BEGIN
	IF (@userId <> 0)
	BEGIN
		SELECT L.*, CI.IsPublished,CI.DisplayOrder,
			CAST((CASE WHEN ISNULL(LMP.IsComplete, 0) = 1 THEN 100 ELSE 0 END) AS float) AS CompletionPercentage
		FROM
			MSLCatalog.KC L INNER JOIN MSLCatalog.CourseItems CI
				ON L.CourseItemId = CI.CourseItemId
			LEFT OUTER JOIN MSLCatalog.LearnerModuleProgress LMP
				ON L.CourseItemId = LMP.CourseItemId AND LMP.CourseId = @CourseId
					 AND LMP.UserId = @userId
		WHERE
			 CI.CourseId = @CourseId 
		ORDER BY CI.DisplayOrder
	END
	ELSE
	BEGIN
		SELECT L.*, CI.IsPublished,CI.DisplayOrder,CAST(0 AS float) AS CompletionPercentage
		FROM
			MSLCatalog.KC L INNER JOIN MSLCatalog.CourseItems CI
				ON L.CourseItemId = CI.CourseItemId AND CI.CourseId = @CourseId
		WHERE
			CI.CourseId = @CourseId 
		ORDER BY CI.DisplayOrder
	END
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCourseKCs] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetCourseKCs.sql
GO

-- BEGIN MSLCatalog/Tables/Tags.sql
CREATE TABLE [MSLCatalog].[Tags]
(
	[TagId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY , 
    [Name] varchar(50) NOT NULL
	CONSTRAINT [FK1_Tags_Unique] UNIQUE ([Name])
)

-- END MSLCatalog/Tables/Tags.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddQuestionTags.sql
CREATE PROCEDURE MSLCatalog.spAddQuestionTags
	@QuestionId int, 
	@Tags varchar(100),
	@byUserId int
AS
BEGIN
    	     
    SET NOCOUNT ON
    
  BEGIN TRY
    -- check for required parameters
	IF @QuestionID IS NULL OR @Tags IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter is missing at Module(MLX-Core) SP(spAddQuestionTags)', 22, 1)
	END

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add question tags', 'Tags', @Tags, null, null, null, null, null, @auditLogId out

	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0 and (@roleTypeBitMaskList & 32) = 0-- must be instructor, or admin or site admin
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end


	-- create tags that dont exist in tags table
	INSERT INTO MSLCatalog.Tags (Name) (SELECT Value from MSLCatalog.FnSplit(@Tags, ',') where Value not in (select distinct name from MSLCatalog.Tags))
	
	-- delete existing tags for question
	DELETE FROM MSLCatalog.QuestionTags WHERE QuestionId = @QuestionId

	-- insert all tags for question
	INSERT INTO MSLCatalog.QuestionTags (QuestionId, TagId) select @QuestionId,tagid from mslcatalog.tags where name in (select value from mslcatalog.fnsplit(@Tags, ','))
	
    RETURN 0
  END TRY

  BEGIN CATCH
  		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddQuestionTags] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddQuestionTags.sql
GO

-- BEGIN MSLCatalog/Tables/QuestionTags.sql
CREATE TABLE [MSLCatalog].[QuestionTags]
(
	[Id]	INT IDENTITY (1,1) NOT NULL,
    [QuestionId] INT NOT NULL, 
    [TagId] INT NOT NULL, 
	CONSTRAINT [FK1_QuestionTags_Question] FOREIGN KEY ([QuestionId]) REFERENCES [MSLCatalog].[Question] ([QuestionId]),
	CONSTRAINT [FK1_QuestionTags_Tag] FOREIGN KEY ([TagId]) REFERENCES [MSLCatalog].[Tags] ([TagId]), 
    CONSTRAINT [PK_QuestionTags] PRIMARY KEY ([Id]),
	CONSTRAINT [FK1_QuestionTags_Unique] UNIQUE ([QuestionId],[TagId])
)

-- END MSLCatalog/Tables/QuestionTags.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearnerModuleActivityProgress.sql
CREATE PROCEDURE MSLCatalog.spUpdateLearnerModuleActivityProgress
	@UserId int, -- required
	@CourseId int, -- required
	@CourseItemId int, -- required
	@Score real,
	@IsComplete bit,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		 @userAttempts INT,
		 @allowedAttempts INT
		 
    -- Improve performance
    SET NOCOUNT ON
    
  BEGIN TRY
     
    -- check for required parameters
	IF @CourseId IS NULL 
	BEGIN
		--RAISERROR (N'ERROR: Required input parameter (CourseId) is missing at Module(MLX-Core) SP(spGetLearnerCourseActivityState)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spGetLearnerCourseActivityState', 1,  N'CourseNumber') -- WITH LOG,
		SET @ErrorCode=1
		RETURN @ErrorCode
	END

	IF @UserId IS NULL 
	BEGIN
		SET @ErrorCode=2
		RETURN @ErrorCode
	END

	IF @CourseItemId IS NULL 
	BEGIN
		SET @ErrorCode=3
		RETURN @ErrorCode
	END

	BEGIN TRANSACTION
    IF EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId)
	BEGIN
	SELECT @allowedAttempts = NumOfAttempts FROM MSLCatalog.KC KC JOIN MSLCatalog.CourseItems CI ON KC.CourseItemId = CI.CourseItemId AND CI.CourseItemId = @CourseItemId AND CI.IsPublished = 1

	SELECT @userAttempts = UserAttempts FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId

		IF @userAttempts< @allowedAttempts
		BEGIN
		UPDATE [MSLCatalog].[LearnerModuleProgress] 
			SET [Score] = ISNULL(@Score, 0.0)
			WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId
		END
		ELSE
		BEGIN
		SET @ErrorCode=4
		RETURN @ErrorCode
		END


		IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @CourseItemId AND IsComplete = @IsComplete)
		BEGIN
			UPDATE [MSLCatalog].[LearnerModuleProgress] 
				SET [IsComplete] = @IsComplete,
				[CompletedDate] = CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END
				WHERE UserID = @UserId AND CourseID = @CourseID and CourseItemId = @CourseItemId 
		END

	END
	ELSE
	BEGIN
		INSERT MSLCatalog.LearnerModuleProgress (
			UserId,
			CourseId,
			CourseItemId, 
			IsComplete, 
			Score,
			CompletedDate,
			UserAttempts)
		VALUES
			(@UserId
			,@CourseId
			,@CourseItemId
			,@IsComplete
			,ISNULL(@Score, 0.0)
			,CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END,
			0)
	END
	COMMIT
	RETURN 0
  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerModuleActivityProgress] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateLearnerModuleActivityProgress.sql
GO

-- BEGIN MSLCatalog/Tables/LearnerModuleProgress.sql
CREATE TABLE [MSLCatalog].[LearnerModuleProgress] (
    [LMPId]			 BIGINT IDENTITY(1,1)	NOT NULL,
	[UserId]		 INT					NOT NULL,
	[CourseId]		 INT					NOT NULL,
	[CourseItemId]   INT					NOT NULL,
    [IsComplete]     BIT					NULL, 
    [Score]		     FLOAT					NOT NULL DEFAULT 0.0, 
    [AddedDate]		 DATETIME				NOT NULL DEFAULT GETUTCDATE(), 
    [VideoProgressDuration]	INT				NULL, 
    [CompletedDate]	 DATETIME				NULL,
	[UserAttempts]   INT				    NOT NULL DEFAULT 1,
    [Metadata] 		 NVARCHAR(MAX) 			NULL
    CONSTRAINT [PK_LearnerModuleProgress] PRIMARY KEY NONCLUSTERED ([LMPId]),
    CONSTRAINT [FK1_LMP_User] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE CASCADE,
	CONSTRAINT [FK1_LMP_CourseItem_Course] FOREIGN KEY ([CourseId], [CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseId], [CourseItemId]) ON DELETE CASCADE,
	CONSTRAINT [Unique_LearnerModuleProgress_CourseItemId_UserId] UNIQUE ([CourseId], [CourseItemId],[UserId]),
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LMP_User] ON
 [MSLCatalog].[LearnerModuleProgress] ([UserId]) WITH (ONLINE = ON)
GO

CREATE CLUSTERED INDEX [CIdx_LMP_UserId_Course_CourseItem_IsComplete] ON
 [MSLCatalog].[LearnerModuleProgress] ([UserId], [CourseId], [CourseItemId], [IsComplete])
GO
-- END MSLCatalog/Tables/LearnerModuleProgress.sql
GO

-- BEGIN MSLCatalog/Tables/LearnerKCAnswers.sql
CREATE TABLE [MSLCatalog].[LearnerKCAnswers] (
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
    [QuestionId] INT NOT NULL, 
    [IsCorrect] BIT NOT NULL, 
	[Answer] nvarchar(1000) NULL,
	[CorrectAnswer] nvarchar(255) NOT NULL,
	[AddedTime] DateTime NOT NULL DEFAULT getutcdate(),
    [AnswerExplanation] NVARCHAR(4000) NULL, 
    [MigrationStatus] int NOT NULL DEFAULT(0),
    CONSTRAINT [PK_LearnerKCAnswers] PRIMARY KEY CLUSTERED ([CourseId], [UserId], [ModuleId], [QuestionId])
);
GO

CREATE NONCLUSTERED INDEX [nci_wi_LearnerKCAnswers_876A42E964BB48C6EF3271E97F0325CD] ON [MSLCatalog].[LearnerKCAnswers] ([ModuleId], [UserId], [QuestionId]) INCLUDE ([Answer], [AnswerExplanation], [IsCorrect]) WITH (ONLINE = ON)

go

CREATE NONCLUSTERED INDEX IX_MigrationIndex 
    ON MSLCatalog.LearnerKCAnswers (MigrationStatus);

-- END MSLCatalog/Tables/LearnerKCAnswers.sql
GO

-- BEGIN MSLCatalog/Tables/CourseInstructor.sql
CREATE TABLE [MSLCatalog].[CourseInstructors] (
	[CourseId]			INT 				NOT NULL,
	[InstructorEmailId]			VARCHAR(255) 				NOT NULL,
	[CreatedDate] DATETIME NOT NULL DEFAULT getdate(), 
    [CreatedBy] VARCHAR(50) NOT NULL DEFAULT '-1', 
    CONSTRAINT [XPK2CourseInstructors] PRIMARY KEY CLUSTERED ([CourseId] ASC, [InstructorEmailId] ASC),
	CONSTRAINT [FK2_CourseInstructors_CourseId] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID])
);
GO
-- END MSLCatalog/Tables/CourseInstructor.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveCourseInstructor.sql
CREATE procedure [MSLCatalog].[spRemoveCourseInstructor]
	@instructorEmailId varchar(255),
	@courseId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [Course] Instructor', 'Instructor Email Id', @instructorEmailId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteCourseAdmin @byUserId, @courseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
	end

	delete MSLCatalog.CourseInstructors where CourseId = @courseId and InstructorEmailId = @instructorEmailId

	-- set role bit
	if not exists (select * from MSLCatalog.CourseInstructors where InstructorEmailId = @instructorEmailId)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~4 where EmailAddress = @instructorEmailId
	end

  END TRY

  BEGIN CATCH
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveCourseInstructor] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRemoveCourseInstructor.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCollegeToOrganization.sql

CREATE PROCEDURE [MSLCatalog].[spAddCollegeToOrganization]
	@organizationId int, -- required, should exit
	@parentOfferId int,
	@CollegeName nvarchar(255),
	@LocalizedCollegeNames nvarchar(max),
	@DefaultLanguageCode nvarchar(32),
	@byUserId int,
	@logoUrl varchar(MAX),
	@OfferId int OUTPUT,
	@adminEmailId varchar(255),
	@Uuid varchar(255)
AS 
BEGIN
	-- Audit the attempt
	declare @auditLogId int, @offerIdForAudit int
	set @offerIdForAudit = iif(@parentOfferId != -1, @parentOfferId, null)
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College]', '[College] Name', @CollegeName, 'logo', @logoUrl, @organizationId, @offerIdForAudit, null, @auditLogId out

	BEGIN TRY
	IF @parentOfferId = -1 SET @parentOfferId = null
	DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())

	BEGIN TRANSACTION
		INSERT INTO [MSLCatalog].[Offer]
				([OfferName],
				[LocalizedOfferNames],
				[DefaultLanguageCode],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[Logo],
				[OrgId],
				[ParentOfferId],
				[Uuid])
		VALUES 
				(@CollegeName, @LocalizedCollegeNames, @DefaultLanguageCode, getdate(),  getdate(),  @byUserId, @byUserId, @logoUrl, @organizationId, @parentOfferId, @UniqueId)
	
		SELECT @OfferId = @@IDENTITY

		INSERT INTO [MSLCatalog].[Subscription] 
				([SubscriptionName],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[OrganizationID],
				[OfferID],
				[SubscriptionStatusID],
				[RemainingLicenseNumbers])
		VALUES 
				(@CollegeName, getdate(), getdate(), @byUserId, @byUserId, @organizationId, @OfferId, 1, NULL)

		UPDATE MSLCatalog.AuditLog set OfferId = @offerId where Id = @auditLogId
		
		-- add org admins from same organization as the category to offer admins table to provide manage access
		INSERT INTO MSLCatalog.OfferAdmins (AdminEmailId, OfferId, AddedBy, AddedDate) 
		SELECT OA.AdminEmailId, @OfferId, @byUserId, GETUTCDATE() 
		FROM MSLCatalog.OrganizationAdmins OA
		WHERE OrganizationId = @organizationId

		-- Add current user to category Admin, if he's already not an admin
		IF NOT EXISTS (SELECT * FROM MSLCatalog.OfferAdmins WHERE OfferId = @OfferId AND AdminEmailId = @adminEmailId)
		BEGIN
			INSERT INTO MSLCatalog.OfferAdmins (OfferId, AdminEmailId, AddedBy)
			VALUES (@OfferId, @adminEmailId, @byUserId)
		END

	COMMIT TRANSACTION

	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
	END CATCH 
END

;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddCollegeToOrganization] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spAddCollegeToOrganization.sql
GO

-- BEGIN MSLCatalog/Tables/EventLog.sql
CREATE TABLE [MSLCatalog].[EventLog] (
    [LogID] INT IDENTITY (1, 1) NOT NULL,
	[UserId] INT NOT NULL,
	[SessionId] varchar(50) NULL,
	[Type] varchar(100) NOT NULL,
	[SubType] VARCHAR(100) NULL,
	[EventTime] DATETIME DEFAULT (getutcdate()) NOT NULL,
	[CourseId] INT NULL,
	[LessonId] INT NULL,
	[Message1] VARCHAR(200) NULL,
	[Message2] VARCHAR(2000) NULL,
	[MessageText] NTEXT NULL
    CONSTRAINT [XPKEventLog] PRIMARY KEY CLUSTERED ([LogID] ASC)
);


-- END MSLCatalog/Tables/EventLog.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spLogEvent.sql

CREATE PROCEDURE [MSLCatalog].[spLogEvent]
	@UserId INT,
	@SessionId varchar(100),
	@Type varchar(100),
	@SubType VARCHAR(100),
	@CourseId INT,
	@LessonId INT,
	@Message1 VARCHAR(200),
	@Message2 VARCHAR(2000),
	@MessageText NTEXT 
AS
BEGIN
	SET NOCOUNT ON;

	INSERT [MSLCatalog].[EventLog] 
	(
			[UserId],
			[SessionId],
			[Type],
			[SubType],
			[CourseId],
			[LessonId],
			[Message1],
			[Message2],
			[MessageText]
		) 
	VALUES 
	(
		@UserId,
		@SessionId,
		@Type,
		@SubType,
		@CourseId,
		@LessonId,
		@Message1,
		@Message2,
		@MessageText
	);
		
END;
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spLogEvent] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spLogEvent.sql
GO

-- BEGIN MSLCatalog/Tables/LearnerToExamMap.sql
CREATE TABLE [MSLCatalog].[LearnerToExamMap]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [UserId] INT NOT NULL, 
    [CourseId] INT NOT NULL, 
    [KCId] INT NOT NULL, 
    [ExamId] INT NOT NULL
)

-- END MSLCatalog/Tables/LearnerToExamMap.sql
GO

-- BEGIN MSLCatalog/Tables/RootCourse.sql
CREATE TABLE [MSLCatalog].[RootCourse]
(
	[RootCourseID] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR(256) NULL, 
    [Description] TEXT NULL, 
    [IconFileUrl] NVARCHAR(2000) NULL, 
	[Curriculum] TEXT NULL, 
    [Authors] TEXT NULL, 
    [Duration] NVARCHAR(128) NOT NULL, 
    [CreateDatetime] DATETIME NOT NULL,
	CONSTRAINT [XPKRootCourse] PRIMARY KEY CLUSTERED ([RootCourseID] ASC),
    CONSTRAINT [XAK1RootCourse] UNIQUE NONCLUSTERED ([Name] ASC)
)

-- END MSLCatalog/Tables/RootCourse.sql
GO

-- BEGIN MSLCatalog/Tables/RootCourseProduct.sql
CREATE TABLE [MSLCatalog].[RootCourseProduct] (
	[RootCourseID]               INT            NOT NULL,
    [ProductID]                  INT            NOT NULL,
	[CreateDatetime]             DATETIME       NOT NULL,
    CONSTRAINT [XAK1RootCourseProduct] UNIQUE CLUSTERED ([RootCourseID] ASC, [ProductID] ASC)
);

-- END MSLCatalog/Tables/RootCourseProduct.sql
GO

-- BEGIN MSLCatalog/Tables/Referral.sql
CREATE TABLE [MSLCatalog].[Referral]
(
	[UserId] INT NOT NULL , 
    [CourseId] INT NOT NULL, 
    [ReferralCode] VARCHAR(1000) NULL, 
    [AddedDate] DATETIME NULL DEFAULT getdate(), 
    PRIMARY KEY ([CourseId], [UserId])
)

-- END MSLCatalog/Tables/Referral.sql
GO

-- BEGIN MSLCatalog/Tables/ReferralPoints.sql
CREATE TABLE [MSLCatalog].[ReferralPoints]
(
	[UserId] INT NOT NULL , 
	[EmailAddress] NVARCHAR(255) NOT NULL,
	[Points] INT NOT NULL DEFAULT 0,
	[UsersReferred] INT NOT NULL DEFAULT 0,
	[Registrations] INT NULL,
	[ActiveRegistrations] INT NULL,
    [AddedDate] DATETIME NULL DEFAULT getdate(), 
    PRIMARY KEY ([UserId], [EmailAddress])
)

-- END MSLCatalog/Tables/ReferralPoints.sql
GO

-- BEGIN MSLCatalog/Tables/AsyncJobProgress.sql
CREATE TABLE [MSLCatalog].[AsyncJobProgress]
(
	[JobId] 				UNIQUEIDENTIFIER 	NOT NULL,
	[JobType] 				INT 				NOT NULL,
	[Progress] 				FLOAT				NOT NULL	 DEFAULT 0.0,
	[JobStatus]		  		TINYINT 			CONSTRAINT [DEFAULT_VALUE_SUBMITTED] DEFAULT ((0)) NOT NULL,
	[CreateDateTime] 		DATETIME 			NOT NULL DEFAULT (getutcdate()),
	[LastUpdateDateTime] 	DATETIME			NOT NULL DEFAULT (getutcdate()),
	[CompletionDateTime] 	DATETIME			NULL,
    [Metadata] 		 		NVARCHAR(MAX) 		NULL,	
	[TrackingId] 			UNIQUEIDENTIFIER 	NULL,

    CONSTRAINT [XPKAsyncJobProgress] PRIMARY KEY NONCLUSTERED ([JobID]),
);
GO
CREATE CLUSTERED INDEX [CIDX_AsyncJobProgress_CreateDateTime] 
ON [MSLCatalog].[AsyncJobProgress] ([CreateDateTime]);
GO
CREATE NONCLUSTERED INDEX [NCIdx_AsyncJobProgress_JobType] ON  
 [MSLCatalog].[AsyncJobProgress]([JobType]);
GO
CREATE NONCLUSTERED INDEX [NCIdx_AsyncJobProgress_TrackingId]
ON [MSLCatalog].AsyncJobProgress([TrackingId])
GO
-- END MSLCatalog/Tables/AsyncJobProgress.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteOrganization.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteOrganization]
	@organizationId INT,
	@byUserId int
AS 
BEGIN

  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Delete [University]', null, null, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @offersAndCoursesToBeDeleted TABLE
	(
		courseid int,
		offerid int	
	)
	
	insert into @offersAndCoursesToBeDeleted (CourseID, OfferId)
		select CourseID, OfferId from MSLCatalog.OfferProduct where offerID in (select OfferID from MSLCatalog.Offer where OrgId  = @organizationId)

	delete from MSLCatalog.CourseInstructors where CourseId in (select courseid from @offersAndCoursesToBeDeleted)
	delete from MSLCatalog.OfferProduct where CourseId in (select courseid from @offersAndCoursesToBeDeleted)
       
	delete from MSLCatalog.OfferAdmins where OfferId in (select OfferID from MSLCatalog.Offer where OrgId  = @organizationId)
	delete from MSLCatalog.Offer where OfferId in (select OfferID from @offersAndCoursesToBeDeleted)


	delete from MSLCatalog.OrganizationDomains where OrganizationID  = @organizationId
	delete from MSLCatalog.OrganizationAdmins where OrganizationID  = @organizationId
    delete from MSLCatalog.Organization where OrganizationID  = @organizationId

	-- TODO: Remove RootCourseProduct.
	delete from MSLCatalog.RootCourseProduct where ProductID in (select courseid from @offersAndCoursesToBeDeleted)
	-- TODO: Delete this once product table is removed.
	delete from MSLCatalog.Product where ProductID in (select courseid from @offersAndCoursesToBeDeleted)
	delete from MSLCatalog.subscription where OrganizationID  = @organizationId

  END TRY

  BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteOrganization] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spDeleteOrganization.sql
GO

-- BEGIN MSLCatalog/Tables/OrganizationAdmins.sql
CREATE TABLE [MSLCatalog].[OrganizationAdmins](
	[OrganizationAdminId] INT IDENTITY(1, 1) NOT NULL,
	[OrganizationId] INT NOT NULL CONSTRAINT [DEFAULT_ORGADMIN_ORGID] DEFAULT((1)),
	[AdminEmailId] NVARCHAR(512) NOT NULL,
	[AddedDate] DATETIME NOT NULL CONSTRAINT [DF_OrganizationAdmins_AddedDate]  DEFAULT (GETUTCDATE()),
	[AddedBy] NVARCHAR(255) NOT NULL,

    CONSTRAINT [FK_OrganizationAdmins_Organization] FOREIGN KEY (OrganizationId) REFERENCES MSLCatalog.Organization(OrganizationId) ON DELETE CASCADE,
	CONSTRAINT [Unique_OrgId_AdminEmailId] UNIQUE ([OrganizationId], [AdminEmailId]),
    CONSTRAINT [PK_OrganizationAdmins] PRIMARY KEY CLUSTERED ([OrganizationAdminId] ASC)
);

GO
-- END MSLCatalog/Tables/OrganizationAdmins.sql
GO

-- BEGIN MSLCatalog/Tables/OrganizationDomains.sql
CREATE TABLE [MSLCatalog].[OrganizationDomains](
	[OrganizationId] [int] NOT NULL,
	[EmailDomain] [varchar](255) NOT NULL,
	[AddedDate] [datetime] NOT NULL CONSTRAINT [DF_OrganizationDomains_AddedDate]  DEFAULT (getdate()),
	[AddedBy] [nvarchar](255) NOT NULL,

    CONSTRAINT [FK_OrganizationDomains_Organization] FOREIGN KEY (OrganizationId) REFERENCES MSLCatalog.Organization(OrganizationId), 
    CONSTRAINT [PK_OrganizationDomains] PRIMARY KEY ([OrganizationId], [EmailDomain])
);

-- END MSLCatalog/Tables/OrganizationDomains.sql
GO

-- BEGIN MSLCatalog/Tables/AuditLog.sql
CREATE TABLE [MSLCatalog].[AuditLog]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [UserId] INT NOT NULL, 
    [Date] DATETIME NOT NULL DEFAULT getdate(), 
    [ActionType] VARCHAR(50) NOT NULL, 
	[ActionText] NVARCHAR(MAX) NULL,
	[ContextText] NVARCHAR(MAX) NULL,
	[IsAccessDenied] BIT NOT NULL DEFAULT 0,
	[ErrorText] NVARCHAR(MAX) NULL,
	[OrganizationId] INT NULL,
	[OfferId] INT NULL,
	[CourseId] INT NULL,
	[ActionParam1Name] VARCHAR(255) NULL,
    [ActionParam1] NVARCHAR(MAX) NULL, 
	[ActionParam2Name] VARCHAR(255) NULL,
    [ActionParam2] NVARCHAR(MAX) NULL, 
    [UserName] NVARCHAR(2014) NULL, 
    [UserEmail] VARCHAR(1024) NULL
);
GO

CREATE INDEX [AuditLog_UserId_Index]
ON [MSLCatalog].[AuditLog] (UserId);
GO


-- END MSLCatalog/Tables/AuditLog.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddSuperAdmin.sql
CREATE PROCEDURE MSLCatalog.spAddSuperAdmin
	@adminEmail varchar(255),
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add Site Admin', 'Admin Email', @adminEmail, null, null, null, null, null, @auditLogId out

	-- Check access
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

	if (@roleTypeBitMaskList & 64) = 0
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end
	
	-- Retrieve Admin UserId
	DECLARE @adminUserId INT
	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 127 where EmailAddress = @adminEmail

  END TRY

  BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddSuperAdmin] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddSuperAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveSuperAdmin.sql
CREATE PROCEDURE MSLCatalog.spRemoveSuperAdmin
	@adminEmail varchar(255),
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove Site Admin', 'Admin Email', @adminEmail, null, null, null, null, null, @auditLogId out

	-- Check access
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

	if (@roleTypeBitMaskList & 64) = 0
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1)
		return
	end

	if not exists (select * from MSLCatalog.MLXUser where EmailAddress != @adminEmail and RoleTypeBitMaskList & 64 = 64)
	begin
		RAISERROR (60004, 16, 1) -- at least one super admin required in system.
		return
	end

	-- set role bit

		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~64 where EmailAddress = @adminEmail

		declare @dbAdminID int
		select @dbAdminID = UserID from MSLCatalog.MLXUser where EmailAddress = @adminEmail

		if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail)
		begin
			if not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
			begin
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~32 where EmailAddress = @adminEmail
			end

			if not exists (select * from MSLCatalog.GroupAdmin where AdminId = @dbAdminID)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~16 where EmailAddress = @adminEmail
			end

			if not exists (select * from MSLCatalog.LearningPathAdmin where AdminUserID = @dbAdminID)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~8 where EmailAddress = @adminEmail
			end 

			if not exists (select * from MSLCatalog.CourseInstructors where InstructorEmailId = @adminEmail)
			begin 
				update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~4 where EmailAddress = @adminEmail
			end
		end

  END TRY

  BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1				
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveSuperAdmin] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRemoveSuperAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddOrganizationAdmin.sql
CREATE PROCEDURE MSLCatalog.spAddOrganizationAdmin
	@adminEmail varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [University] Admin', 'Admin Email', @adminEmail, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT
	
	if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail and OrganizationId = @organizationId)
	begin
		insert into MSLCatalog.OrganizationAdmins (AddedBy, AdminEmailId, OrganizationId)
		values (@byUserId, @adminEmail, @organizationId)
	end

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 32 where EmailAddress = @adminEmail

  END TRY

  BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddOrganizationAdmin] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddOrganizationAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveOrganizationAdmin.sql
CREATE PROCEDURE MSLCatalog.spRemoveOrganizationAdmin
	@adminEmail varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [University] Admin', 'Admin Email', @adminEmail, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteOrganizationAdmin @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	delete from MSLCatalog.OrganizationAdmins where OrganizationId = @organizationId and AdminEmailId = @adminEmail

	-- remove the organization admin as an admin from the corresponding offers
	DECLARE @offerId int

	DECLARE offerIds CURSOR LOCAL FAST_FORWARD FOR
	SELECT OfferId FROM [MSLCatalog].[Subscription] WHERE OrganizationID = @organizationId

	OPEN offerIds

	FETCH NEXT FROM offerIds INTO @offerId

	WHILE @@FETCH_STATUS = 0 BEGIN
		EXEC MSLCatalog.spRemoveOfferAdmin @adminEmail, @offerId, @byUserId
		FETCH NEXT FROM offerIds INTO @offerId
	END
	CLOSE offerIds
	DEALLOCATE offerIds

	-- reset role bit if not admin for any organization
	if not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail) and not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~32 where EmailAddress = @adminEmail
	end


  END TRY

  BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveOrganizationAdmin] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRemoveOrganizationAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddOfferAdmin.sql
create procedure MSLCatalog.spAddOfferAdmin
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College] Admin', 'Admin Email', @adminEmail, null, null, null, @offerId, null, @auditLogId out
	-- Retrieve Admin UserId
	DECLARE @adminUserId INT
	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT

	if not exists(select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail and OfferId = @offerId)
	begin
		insert into MSLCatalog.OfferAdmins (AddedBy, AdminEmailId, OfferId)
		values (@byUserId, @adminEmail, @offerId)
	end

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 32 where EmailAddress = @adminEmail

  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spAddOfferAdmin TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddOfferAdmin.sql
GO

-- BEGIN MSLCatalog/Tables/OfferAdmins.sql
CREATE TABLE [MSLCatalog].[OfferAdmins](
	[OfferId] [int] NOT NULL,
	[AdminEmailId] [varchar](255) NOT NULL,
	[AddedDate] [datetime] NOT NULL CONSTRAINT [DF_OfferAdmins_AddedDate]  DEFAULT (getdate()),
	[AddedBy] [nvarchar](255) NOT NULL,

    CONSTRAINT [PK_OfferAdmins] PRIMARY KEY ([AdminEmailId], [OfferId])
);

-- END MSLCatalog/Tables/OfferAdmins.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveOfferAdmin.sql
CREATE PROCEDURE MSLCatalog.spRemoveOfferAdmin
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [College] Admin', 'Admin Email', @adminEmail, null, null, null, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanDeleteOfferAdmin @byUserId, @offerId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	delete from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail and OfferId = @offerId

	-- remove the course admins for the corresponding course ids given the offer id
	DECLARE @courseId int

	DECLARE courseIds CURSOR LOCAL FAST_FORWARD FOR
	SELECT CourseID FROM [MSLCatalog].[OfferProduct] WHERE OfferId = @offerId

	OPEN courseIds

	FETCH NEXT FROM courseIds INTO @courseId
	
	WHILE @@FETCH_STATUS = 0 BEGIN
		EXEC MSLCatalog.spRemoveCourseInstructor @adminEmail, @courseId, @byUserId
		FETCH NEXT FROM courseIds INTO @courseId
	END
	CLOSE courseIds
	DEALLOCATE courseIds

	-- reset role bit if not admin for any offer or organization
	if not exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @adminEmail)
		and not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmail)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~32 where EmailAddress = @adminEmail
	end
  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRemoveOfferAdmin] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spRemoveOfferAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetOrganizationsForAdmin.sql
CREATE PROCEDURE [MSLCatalog].[spGetOrganizationsForAdmin]
	@userId int,
	@orgID int,
	@isMultiTenant bit
AS
BEGIN
	declare @roleTypeBitmaskList int
	declare @emailAddress varchar(255)
	
	select @roleTypeBitmaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		select OrganizationID, OrganizationName 
		from MSLCatalog.Organization O
		order by OrganizationName
	end
	else --if exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress) or exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress)
	begin
		select OrganizationID, OrganizationName
		from MSLCatalog.Organization O
		where OrganizationID in (select OrganizationID from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress and 
								(@isMultiTenant = 0 or OrganizationID = @orgID))
		--or OrganizationID in (select OrganizationID from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress and 
							 --(@isMultiTenant = 0 or OrganizationID = @orgID))
		order by OrganizationName
	end
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetOrganizationsForAdmin] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetOrganizationsForAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanAdminOrganization.sql
create procedure mslcatalog.spCanAdminOrganization
	@userId int,
	@organizationId int,
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @emailAddress varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end

	-- Access Denied
	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanAdminOrganization to mlxsqlservice
    as mlxowner
GO
-- END MSLCatalog/Stored Procedures/spCanAdminOrganization.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanAdminOffer.sql
create procedure mslcatalog.spCanAdminOffer
	@userId int,
	@offerId int,
	@action varchar(100),
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @adminEmailId varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @adminEmailId = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end
	
	-- Is s/he offer admin?
	if exists (select * from MSLCatalog.OfferAdmins where OfferId = @offerId and AdminEmailId = @adminEmailId)
	begin
		set @canAdmin = 1
		return
	end

	--exec MSLCatalog.spCanAdminParentOfferInternal @adminEmailId, @offerId, @canAdmin out
	declare @parentOfferId int, @currentOfferId int
	set @currentOfferId = @offerId

	while @currentOfferId is not null 
	begin
		select @parentOfferId = ParentOfferId from MSLCatalog.Offer where OfferID = @currentOfferId
		-- Is offer admin on parent?
		if @parentOfferId is not null and exists (select * from MSLCatalog.OfferAdmins where OfferId = @parentOfferId and AdminEmailId = @adminEmailId)
		begin
			set @canAdmin = 1
			return
		end
		set @currentOfferId = @parentOfferId
	end
	
	if @action = 'AddCourse'
	begin
		if exists (select * from [MSLCatalog].[OfferProduct] op 
					JOIN [MSLCatalog].[CourseInstructors] courseAdmin
					on op.OfferId = @offerId AND courseAdmin.InstructorEmailId = @adminEmailId AND op.CourseId = courseAdmin.CourseID)
		begin
			set @canAdmin = 1
			return
		end
	end

	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanAdminOffer to mlxsqlservice
    as mlxowner
GO
-- END MSLCatalog/Stored Procedures/spCanAdminOffer.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetOffersForAdmin.sql
CREATE PROCEDURE MSLCatalog.spGetOffersForAdmin
	@userId int,
	@organizationId int,
	@parentOfferId int
AS
BEGIN
	declare @canAdmin bit
	set @canAdmin = 0 -- default is no access

	if @parentOfferId is not null and @parentOfferId != -1 -- Parent offerid is given, so check access and return results for children offers only
	begin
		exec MSLCatalog.spCanAdminOffer @userId, @parentOfferId, '', @canAdmin out
		if @canAdmin = 1
		begin
			select OfferID, OfferName, OfferDesc from MSLCatalog.Offer
			where ParentOfferId = @parentOfferId
			order by OfferName

			return
		end
	end
	else if @organizationId is not null
	begin
		exec MSLCatalog.spCanAdminOrganization @userId, @organizationId, @canAdmin out
		if @canAdmin = 1
		begin
			select OfferID, OfferName, OfferDesc from MSLCatalog.Offer
			where offerid in (select offerId from MSLCatalog.Subscription where OrganizationID = @organizationId) 
				and ParentOfferId is null
			order by OfferName

			return
		end
	end

	-- No access, return empty results
	select OfferID, OfferName, OfferDesc from MSLCatalog.Offer where 1=2

END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetOffersForAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetOffersForAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveOrganizationDomain.sql
CREATE PROCEDURE MSLCatalog.spRemoveOrganizationDomain
	@emailDomain varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Remove [University] Email Domain', 'Email Domain', @emailDomain, null, null, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	delete from MSLCatalog.OrganizationDomains where OrganizationId = @organizationId and EmailDomain = @emailDomain
  END TRY

  BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRemoveOrganizationDomain TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRemoveOrganizationDomain.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanAdminCourse.sql
create procedure mslcatalog.spCanAdminCourse
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	
	set @canAdmin = 0 -- set default as 0
	exec MSLCatalog.spCanEditCourse @userId, @courseId, @canAdmin OUT

	-- Can edit course, so can admin also, return. This includes site admin also.
	if (@canAdmin = 1) RETURN

	declare @offerId int
	select @offerId = offerId from MSLCatalog.OfferProduct where CourseID = @courseId

	-- if can admin offer, then can admin course
	exec MSLCatalog.spCanAdminOffer @userId, @offerId, '', @canAdmin out
end
go
grant execute
    on object::mslcatalog.spCanAdminCourse to mlxsqlservice
    as mlxowner
GO

-- END MSLCatalog/Stored Procedures/spCanAdminCourse.sql
GO

-- BEGIN MSLCatalog/Tables/CourseUsers.sql
CREATE TABLE [MSLCatalog].[CourseUsers]
(
	[CourseId] INT NOT NULL , 
    [UserId] INT NOT NULL, 
    [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
    PRIMARY KEY ([CourseId], [UserId]),
	CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON  
[MSLCatalog].[CourseUsers] ([UserId])
GO
-- END MSLCatalog/Tables/CourseUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetCoursesForInstructor.sql
CREATE PROCEDURE MSLCatalog.spGetCoursesForInstructor
    @instructorEmailId varchar(255) -- Required
AS

SELECT C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL, 
	(CASE WHEN exists (SELECT * FROM MSLCatalog.CourseItems where CourseId = c.CourseID and IsPublished = 0) THEN 0 ELSE 1 END) as 'IsPublished'
FROM MSLCatalog.Course C
JOIN MSLCatalog.OfferProduct OP on C.CourseID = OP.CourseID 
WHERE C.CourseID IN (SELECT CourseId FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @instructorEmailId)

RETURN 0
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCoursesForInstructor TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetCoursesForInstructor.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCourseInstructor.sql
create procedure MSLCatalog.spAddCourseInstructor
	@instructorEmailId varchar(255),
	@courseId int,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Course] Instructor', 'Instructor Email Id', @instructorEmailId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse @byUserId, @courseId, @canAdmin OUT
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	if not exists (select * from MSLCatalog.CourseInstructors where CourseId = @courseId and InstructorEmailId = @instructorEmailId)
	begin
		insert into MSLCatalog.CourseInstructors (CourseId, InstructorEmailId, CreatedBy)
		values (@courseId, @instructorEmailId, @instructorEmailId)
	end
	
	-- Retrieve UserId
	DECLARE @UserID INT
	-- create user record and update if user exists
	exec MSLCatalog.spAddUpdateUser @instructorEmailId, null, null, null, '', 1, 0, @UserID OUT

	-- set role bit
	update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 4 where EmailAddress = @instructorEmailId

  END TRY

  BEGIN CATCH
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spAddCourseInstructor TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddCourseInstructor.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetAdminActivity.sql
CREATE PROCEDURE MSLCatalog.spGetAdminActivity
	@byUserId int,
	@organizationId int,
	@offerId int,
	@courseId int,
	@hideCourseLevelInfo bit
AS
BEGIN
	declare @canAdmin bit

	if (@hideCourseLevelInfo is null) set @hideCourseLevelInfo = 0

	if @courseId  is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminCourse @byUserId, @CourseId, @canAdmin out
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
		end

		select top 300 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText, [Date]
		from MSLCatalog.AuditLog
		where CourseId = @courseId and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END

	else if @offerId is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out 
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where OfferId = @offerId and (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END
	
	else if @organizationId is not null
	BEGIN
		-- Check access
		exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
		if @canAdmin != 1
		begin
			RAISERROR (60000, 16, 1) -- access denied
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where OrganizationId = @organizationId and (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc
	END
	
	else if @organizationId is null -- superadmin, all activities needed
	BEGIN
		-- Check access
		declare @roleTypeBitMaskList int
		select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId

		if (@roleTypeBitMaskList & 64) = 0
		begin
			RAISERROR (60000, 16, 1)
			return
		end

		select top 500 id as 'ActivityId', UserId, UserName, UserEmail, ActionType, ActionText, ContextText, OrganizationId, OfferId, CourseId, IsAccessDenied, ErrorText , [Date]
		from MSLCatalog.AuditLog
		where (@hideCourseLevelInfo = 0 or CourseId is not null) and ActionType not like 'Possible Hacking Attempt%'
		order by [date] desc

	END
	
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetAdminActivity TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetAdminActivity.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveUserCourseAssignment.sql
CREATE PROCEDURE MSLCatalog.spRemoveUserCourseAssignment
	@courseId INT,
	@userId INT,
	@byUserId INT,
	@retainUserProgress BIT = 0,
	@errorCode INT = 0 OUTPUT
AS
BEGIN
  SET NOCOUNT ON;
    
  BEGIN TRY
	DELETE MSLCatalog.CourseUsers WHERE CourseId = @courseId AND UserId = @userId;
	DELETE MSLCatalog.UserCourseEnrollments WHERE courseId = @courseId AND userId = @userId;

	-- deletes progress of user from the course that was deassigned
	IF (@retainUserProgress = 0)
	BEGIN
		DELETE MSLCatalog.LearnerModuleProgress WHERE CourseId = @courseId AND UserId = @userId
		DELETE MSLCatalog.LearnerCourseActivity WHERE CourseId = @courseId AND UserId = @userId
		DELETE MSLCatalog.LearnerAssessmentResponses WHERE CourseId = @courseId AND UserId = @userId
	END

	DECLARE @parentCourseId INT = (SELECT parentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId)

	-- Do deassignment of user from child courses if the user is deassigned from parent course
	IF @parentCourseId = @courseId
	BEGIN
		-- deletes progress from child courses if user is de-assigned from parent course
		IF (@retainUserProgress = 0)
		Begin
			DELETE LMP 
			FROM MSLCatalog.LearnerModuleProgress LMP
			INNER JOIN MSLCatalog.Course C
				ON LMP.CourseId = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LMP.UserId = @userId

			DELETE LCA 
			FROM MSLCatalog.LearnerCourseActivity LCA
			INNER JOIN MSLCatalog.Course C
				ON LCA.CourseID = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LCA.UserID = @userId

			DELETE LAR
			FROM MSLCatalog.LearnerAssessmentResponses LAR
			INNER JOIN MSLCatalog.Course C
				ON LAR.CourseID = C.CourseID
			WHERE C.ParentCourseId = @courseId AND LAR.UserID = @userId
		END

	END
	SET @errorCode = 0;

  END TRY

  BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END;
GO

GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRemoveUserCourseAssignment TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spRemoveUserCourseAssignment.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetAdministrableItemsForUser.sql
CREATE PROCEDURE MSLCatalog.spGetAdministrableItemsForUser
	@adminEmailId varchar(255)
AS
BEGIN

	-- check Univ
	select 'organization' as ItemType, OA.OrganizationId as 'OrganizationId', O.OrganizationName as 'OrganizationName', 0 as OfferId, '' as OfferName
	from MSLCatalog.OrganizationAdmins OA, MSLCatalog.Organization O
	where AdminEmailId = @adminEmailId and OA.OrganizationId = O.OrganizationID
	UNION ALL
	-- check offer
	select 'offer' as ItemType, S.OrganizationId as 'OrganizationId', o.OrganizationName as 'OrganizationName', OA.OfferId as OfferId, Offer.OfferName as OfferName
	from MSLCatalog.OfferAdmins OA, MSLCatalog.Organization O, MSLCatalog.Offer Offer, MSLCatalog.Subscription S
	where OA.OfferId = Offer.OfferID and AdminEmailId = @adminEmailId and S.OfferID = OA.OfferId and S.OrganizationID = O.OrganizationID

END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetAdministrableItemsForUser TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetAdministrableItemsForUser.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetOrganizationsForAdminReports.sql
CREATE PROCEDURE MSLCatalog.spGetOrganizationsForAdminReports
	@userId int
AS
BEGIN
	declare @roleTypeBitmaskList int
	declare @emailAddress varchar(255)
	
	select @roleTypeBitmaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		select OrganizationID, OrganizationName, (select count(*) from MSLCatalog.Subscription S where S.OrganizationID = O.OrganizationID) as 'OfferCount' from MSLCatalog.Organization O
		order by 'OfferCount' desc
	end
	else --if exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress) or exists (select * from MSLCatalog.OfferAdmins where AdminEmailId = @emailAddress)
	begin
		select OrganizationID, OrganizationName, (select count(*) from MSLCatalog.Subscription S where S.OrganizationID = O.OrganizationID) as 'OfferCount' from MSLCatalog.Organization O
		where OrganizationID in (select OrganizationID from MSLCatalog.OrganizationAdmins where AdminEmailId = @emailAddress)
		order by 'OfferCount' desc
	end
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].spGetOrganizationsForAdminReports TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetOrganizationsForAdminReports.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateCourseCompletionStatus.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateCourseCompletionStatus]
	@userId int,
	@courseId int
AS
BEGIN

	DECLARE 
		@totalScoreNeeded INT,
		@usersScore REAL,
		@totalModules INT ,
		@totalCompletions INT,
		@isCourseComplete TINYINT,
		@maxCourseItemCompletionDate DATETIME;

	DECLARE @certificationKCs TABLE(KCId INT, TotalScore INT)

	BEGIN
		SELECT @totalModules = COUNT(*) FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1;

		SELECT @totalCompletions = COUNT(*), @maxCourseItemCompletionDate = MAX(completedDate) 
			FROM MSLCatalog.LearnerModuleProgress WHERE userId = @userId AND CourseId = @courseId AND IsComplete = 1;
		
		SELECT @isCourseComplete = IIF((@totalModules > 0 AND @totalModules = @totalCompletions), 1, 0);
	END

	IF EXISTS (SELECT 1 FROM MSLCatalog.LearnerCourseActivity WHERE UserID = @userId AND CourseID = @courseId)
	BEGIN
		UPDATE MSLCatalog.LearnerCourseActivity
		SET CompletionStatus = @isCourseComplete,
			CourseEndDatetime = CASE WHEN @isCourseComplete = 1 THEN @maxCourseItemCompletionDate END
		WHERE UserID = @userId AND CourseID = @courseId
	END

END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateCourseCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spUpdateCourseCompletionStatus.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetReferralLeaderboard.sql
CREATE PROCEDURE mslcatalog.spGetReferralLeaderboard
AS
BEGIN
	select r.UserId, r.Points, r.UsersReferred, r.Registrations, r.ActiveRegistrations, r.AddedDate, u.FirstName, u.LastName, u.College
	from mslcatalog.referralpoints r
	inner join mslcatalog.mlxuser u on u.userid = r.userid
	order by r.Points desc
END
GO
GRANT EXECUTE
    ON OBJECT::mslcatalog.spGetReferralLeaderboard TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetReferralLeaderboard.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteCourse.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteCourse]
    @courseId INT,
	@byUserId int
AS
BEGIN
BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Delete [Course]', null, null, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	DELETE FROM MSLCatalog.CourseGroup WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.RestrictedCourseGroup WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.LearningPathCourseMap WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID = @courseId
	-- TODO: Remove RootCourseProduct
	DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID = @courseId
	-- TODO: Delete this once product table is removed.
	DELETE FROM MSLCatalog.Product WHERE ProductID = @courseId

END TRY
BEGIN CATCH
   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1	
END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteCourse] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spDeleteCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteOffer.sql

CREATE PROCEDURE [MSLCatalog].[spDeleteOffer]
	@offerId INT,
	@byUserId int,
	@errorCode INT = 0 OUTPUT
AS 
BEGIN
	BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId INT, @dbOfferId INT
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Delete [College]', NULL, NULL, NULL, NULL, NULL, @offerId, NULL, @auditLogId OUT
    
	-- Check if offer exists
	SELECT @dbOfferId = OfferID FROM MSLCatalog.Offer WHERE OfferID = @offerId
	IF @dbOfferId IS NULL
	BEGIN
		SET @errorCode = 1386 -- Category not found
		RETURN
	END

	-- Check access
	DECLARE @canAdmin BIT
	EXEC MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin OUT
	IF @canAdmin != 1
	BEGIN
		UPDATE MSLCatalog.AuditLog SET IsAccessDenied = 1 WHERE Id = @auditLogId
		SET @errorCode = 1376 -- User Permission denied for category
		return
	end
	
	DECLARE @coursesToBeDeleted TABLE
	(
		CourseID INT	
	)
	
	INSERT INTO @coursesToBeDeleted (CourseID)
		SELECT CourseID FROM MSLCatalog.OfferProduct WHERE OfferID=@offerId;

	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.OfferAdmins WHERE OfferId = @offerId
	DELETE FROM MSLCatalog.Offer WHERE OfferId = @offerId

	-- TODO: Remove RootCourseProduct.
	DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID in (SELECT CourseID FROM @coursesToBeDeleted)
	-- TODO: Delete this once product and subscription tables are removed.
	DELETE FROM MSLCatalog.Product WHERE ProductID in (SELECT CourseID FROM @coursesToBeDeleted)
	DELETE FROM MSLCatalog.subscription WHERE OfferID  = @offerId

	SET @errorCode = 0

	END TRY

	  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteOffer] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spDeleteOffer.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateOffer.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateOffer]
	@offerId INT,
	@byUserId int,
	@newName nvarchar(max),
	@newLocalizedNames nvarchar(max),
	@defaultLanguageCode nvarchar(32),
	@iconUrl nvarchar(max)
AS 
BEGIN
BEGIN TRY
	declare @oldName nvarchar(max)
	select @oldName = OfferName from MSLCatalog.Offer where OfferID = @offerId

  	-- Audit the attempt
	declare @auditLogId int
	declare @nameAndUrl nvarchar(max)
	set @nameAndUrl = @newName+' : '+@iconUrl
	exec MSLCatalog.spAddAuditLog @byUserId, 'Update [College] name', 'Old Name', @oldName, 'New Name and Url', @nameAndUrl, null, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end


	update MSLCatalog.Offer set OfferName=@newName, LocalizedOfferNames = @newLocalizedNames, DefaultLanguageCode = @defaultLanguageCode, Logo=@iconUrl where OfferID=@offerId;

END TRY
BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateOffer] TO [MLXSQLService]
    AS [MLXOwner];






-- END MSLCatalog/Stored Procedures/spUpdateOffer.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateOrganization.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateOrganization]
	@organizationId INT,
	@byUserId int,
	@newName nvarchar(max)
AS 
BEGIN
-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	declare @oldName nvarchar(max)
	select @oldName = OrganizationName from MSLCatalog.Organization where OrganizationID = @organizationId
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Update [University] name', 'Old Name', @oldName, 'New Name', @newName, @organizationId, null, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	update MSLCatalog.Organization set OrganizationName=@newName where OrganizationID=@organizationId;
END TRY

BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
END CATCH

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateOrganization] TO [MLXSQLService]
    AS [MLXOwner];



-- END MSLCatalog/Stored Procedures/spUpdateOrganization.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spImportStudentsIntoCourse.sql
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
-- END MSLCatalog/Stored Procedures/spImportStudentsIntoCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/FnSplit.sql
CREATE FUNCTION [mslcatalog].[FnSplit] (@List nvarchar(max), @SplitOn nvarchar(5)
)  
 RETURNS @RtnValue table
 (
	Id int identity(1,1),
	Value nvarchar(max)
) 
AS  
BEGIN
	While (Charindex(@SplitOn,@List)>0)
		Begin 
			Insert Into @RtnValue (value)
			Select
			Value = ltrim(rtrim(Substring(@List,1,Charindex(@SplitOn,@List)-1))) 
			Set @List = Substring(@List,Charindex(@SplitOn,@List)+len(@SplitOn),len(@List))
		End 
		Insert Into @RtnValue (Value)
		Select Value = ltrim(rtrim(@List))
	Return
END
-- END MSLCatalog/Stored Procedures/FnSplit.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateItemsOrder.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateItemsOrder]
	@courseId int,
	@courseItemsOrderCsv varchar(MAX),
	@byUserId int
AS 
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Update Lessons order', 'New Order', @courseItemsOrderCsv, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @courseId, @canAdmin out 
	if @canAdmin != 1
	begin
		RAISERROR (60000, 16, 1) -- access denied
		return
	end
	DECLARE @cursorCounter INT = 0
	DECLARE @courseItem int
	DECLARE @CourseItemsCursor CURSOR
	SET @CourseItemsCursor = CURSOR FOR
	SELECT CAST(Value AS INT) from MSLCatalog.FnSplit(@courseItemsOrderCsv,',')
		Open @CourseItemsCursor
		Fetch NEXT FROM @CourseItemsCursor INTO @courseItem
		WHILE @@FETCH_STATUS = 0
		BEGIN
			set @cursorCounter += 1
			UPDATE MSLCatalog.CourseItems set DisplayOrder=@cursorCounter where CourseItemId = @courseItem and CourseId=@courseId 
			Fetch NEXT FROM @CourseItemsCursor INTO @courseItem
		END
	ClOSE @CourseItemsCursor
	DEALLOCATE @CourseItemsCursor
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateItemsOrder] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spUpdateItemsOrder.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCollegesToOrganization.sql

CREATE PROCEDURE [MSLCatalog].[spAddCollegesToOrganization]
	@organizationId int, -- required, should exit
	@parentOfferId int,
	@OfferCSV nvarchar(MAX),
	@byUserId int
AS 
BEGIN
	-- Audit the attempt
	-- Audit the attempt
	declare @auditLogId int, @offerIdForAudit int
	set @offerIdForAudit = iif(@parentOfferId != -1, @parentOfferId, null)
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Colleges]', '[College] Names', @OfferCSV, null, null, @organizationId, @offerIdForAudit, null, @auditLogId out

	BEGIN TRY
	IF @parentOfferId = -1 SET @parentOfferId = null

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
	if @canAdmin != 1
	begin
		exec MSLCatalog.spCanAdminOffer @byUserId, @parentOfferId, '', @canAdmin out
		if @canAdmin != 1
		begin
			-- Audit Failure
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			return
		end
	end

	DECLARE @OfferName NVARCHAR(255)
	DECLARE @OfferCursor CURSOR
	DECLARE @OfferId int

	SET @OfferCursor = CURSOR FOR
	SELECT Value from [MSLCatalog].FnSplit(@OfferCSV, ',')

	Open @OfferCursor
		Fetch NEXT FROM @OfferCursor INTO @OfferName
		WHILE @@FETCH_STATUS = 0
			BEGIN
				INSERT INTO [MSLCatalog].[Offer] 
						([OfferName],
						[CreateDatetime],
						[ChangeDatetime],
						[CreatedBy],
						[UpdatedBy], [ParentOfferId], [Uuid])
				VALUES 
						(@OfferName, getdate(),  getdate(),  @byUserId, @byUserId, @parentOfferId, NEWID())
		   
				SELECT @OfferId = @@IDENTITY

				INSERT INTO [MSLCatalog].[Subscription] 
						([SubscriptionName],
						[CreateDatetime],
						[ChangeDatetime],
						[CreatedBy],
						[UpdatedBy],
						[OrganizationID],
						[OfferID],
						[SubscriptionStatusID],
						[RemainingLicenseNumbers])
				VALUES 
						(@OfferName, getdate(), getdate(),  @byUserId, @byUserId, @organizationId, @OfferId, 1, NULL)

				DECLARE @SubAuditId int
				exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College]', '[College] Name', @OfferName, 'Part of bulk add activity id', @auditLogId, @organizationId, @OfferId, null, @SubAuditId out

			Fetch NEXT FROM @OfferCursor INTO @OfferName
		END
	ClOSE @OfferCursor
	DEALLOCATE @OfferCursor

	END TRY

	BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
	END CATCH 

END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddCollegesToOrganization] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spAddCollegesToOrganization.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddAuditLog.sql
CREATE PROCEDURE [MSLCatalog].[spAddAuditLog]
	@UserId int,
	@ActionType varchar(50),
	@ActionParam1Name varchar(50),
	@ActionParam1 nvarchar(1024),
	@ActionParam2Name varchar(50),
	@ActionParam2 nvarchar(1024),
	@OrganizationId int,
	@OfferId int,
	@CourseId int,
	@AuditLogId int out
AS
	declare @UserName nvarchar(1024), @UserEmail nvarchar(1024), @OrganizationName nvarchar(max), @OfferName nvarchar(max), @CourseName nvarchar(max),
		@ContextText nvarchar(max), @ActionText nvarchar(max)

	-- Get info for context
	if (@CourseId is not null)
	begin
		select @CourseName = ProductName from MSLCatalog.Product where ProductID = @CourseId
	end

	if (@OfferId is null and @CourseId is not null)
	begin
		select top 1 @OfferId = OfferID from MSLCatalog.OfferProduct where CourseID = @CourseId
	end

	if (@OfferId is not null)
	begin
		select @OfferName = OfferName from MSLCatalog.Offer where OfferID = @OfferId
	end

	if (@OrganizationId is null and @OfferId is not null)
	begin
		select top 1 @OrganizationId = OrganizationID from MSLCatalog.Subscription where OfferID = @OfferId
	end

	if (@OrganizationId is not null)
	begin
		select @OrganizationName = OrganizationName from MSLCatalog.Organization where OrganizationID = @OrganizationId
	end

	-- Build ContextText
	set @ContextText = ''

	if (@CourseId is not null)
	begin
		set @ContextText += FORMATMESSAGE('Course: %s (id: %d) ', @CourseName, @CourseId)
	end

	if (@OfferId is not null)
	begin
		set @ContextText += FORMATMESSAGE('College: %s (id: %d) ', @OfferName, @OfferId)
	end

	if (@OrganizationId is not null)
	begin
		set @ContextText += FORMATMESSAGE('University: %s (id: %d) ', @OrganizationName, @OrganizationId)
	end

	-- Build ActionText
	set @ActionText = @ActionType
	if (@ActionParam1Name is not null)
	begin
		set @ActionText += FORMATMESSAGE('. %s: %s', @ActionParam1Name, @ActionParam1)
	end

	if (@ActionParam2Name is not null)
	begin
		set @ActionText += FORMATMESSAGE('. %s: %s', @ActionParam2Name, @ActionParam2)
	end

	-- Get Admin User information
	select @UserName = FirstName + ' ' + LastName, @UserEmail = EmailAddress from MSLCatalog.MLXUser where UserID = @UserId

	-- Finally, insert audit log
	insert into MSLCatalog.AuditLog (UserId, UserName, UserEmail, ActionType, ActionParam1Name, ActionParam1, ActionParam2Name, ActionParam2, ActionText, 
		OrganizationId, OfferId, CourseId, ContextText)
	values(@UserId, @UserName, @UserEmail, @ActionType, @ActionParam1Name, @ActionParam1, @ActionParam2Name, @ActionParam2, @ActionText, 
		@OrganizationId, @OfferId, @CourseId, @ContextText)

	select @AuditLogId = @@IDENTITY
RETURN 0
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAuditLog] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spAddAuditLog.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUpdateLesson.sql
CREATE PROCEDURE [MSLCatalog].[spAddUpdateLesson]
	@ByUserId int, 
	@CourseId int,
	@DisplayOrder int,
	@Title nvarchar(200),  
	@Description nvarchar(2000),
	@Url nvarchar(1024),
	@DownloadUrl nvarchar(1024),
	@ThumbnailUrl nvarchar(1024),
	@Tags nvarchar(512),
	@Uuid nvarchar(200),
	@LessonType int,
	@FileExtension nvarchar(256),
	@Metadata nvarchar(MAX),
	@LessonId int output,
	@CourseItemUuid nvarchar(200),
	@PlaybackUrl nvarchar(1024) = NULL
AS
BEGIN       
  SET NOCOUNT ON
  BEGIN TRY

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add/Update Lesson', 'Lesson Name', @Title, 'Lesson Url', @Url, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @courseItemId int;
	IF (@Uuid is NULL)
	BEGIN
		SET @courseItemId = isnull((select CourseItemId from [MSLCatalog].[Lesson] where LessonId = @LessonId), 0)
	END
	ELSE
	BEGIN
		SET @courseItemId = isnull((select CourseItemId from [MSLCatalog].[Lesson] where Uuid= @Uuid), 0)
	END

    if not exists (select 1 from MSLCatalog.CourseItems where CourseId = @CourseId and CourseItemId = @courseItemId)
	begin
		if (@DisplayOrder = 0)
		begin
			select @DisplayOrder=isnull(max(DisplayOrder),0)+1 from MSLCatalog.CourseItems WHERE CourseId = @CourseId AND DisplayOrder < 9999 -- 9999 is the display order of Summary Lesson
		end

		insert into MSLCatalog.CourseItems (CourseId, DisplayOrder, IsPublished, Uuid)
		values (@CourseId, @DisplayOrder, 0, ISNULL(@CourseItemUuid, NEWID()))
		set @courseItemId = @@Identity
	end
	
	-- Filling up missing CourseItemUUIDs on offline devices
	IF @CourseItemUuid IS NOT NULL AND ((SELECT Uuid FROM MSLCatalog.CourseItems WHERE CourseItemId = @courseItemId) IS NULL)
	BEGIN
		UPDATE MSLCatalog.CourseItems
			SET
				Uuid = @CourseItemUuid
			WHERE
				courseItemId = @courseItemId
	END
    
	IF EXISTS (SELECT 1 FROM MSLCatalog.Lesson WHERE LessonId = @LessonId AND CourseItemId = @courseItemId)
	BEGIN

		UPDATE MSLCatalog.Lesson 
							SET
								AuthorId = @ByUserId,
								Title = @Title, 
								Description = @Description,
								Tags = @Tags,
								Url = @Url,
								DownloadUrl = @DownloadUrl,
								ThumbnailUrl = @ThumbnailUrl,
								LessonType = @LessonType,
								Metadata = @Metadata,
								FileExtension = @FileExtension,
								PlaybackUrl = @PlaybackUrl
							WHERE
								LessonId = @LessonId
		-- LessonType 8 is for video and 10 is for audio
		IF(@LessonType = 8 OR @LessonType = 10)
		BEGIN
			UPDATE MSLCatalog.ActiveMediaJobs 
						SET
							LessonId = @LessonId,
							JobType = 1
						WHERE
							AssetID = @Url
		END	
	END
	ELSE
	BEGIN
	    DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.Lesson
			(AuthorId,
			 Title, 
			 Description,
			 Url,
			 DownloadUrl,
			 ThumbnailUrl,
			 Tags,
			 CourseItemId,
			 Uuid,
			 LessonType,
			 FileExtension,
			 Metadata,
			 PlaybackUrl
			)
		VALUES
		(@ByUserId,
		 @Title,
		 @Description,
		 @Url,
		 @DownloadUrl,
		 @ThumbnailUrl,
		 @Tags,
		 @courseItemId,
		 @UniqueId,
		 @LessonType,
		 @FileExtension,
		 @Metadata,
		 @PlaybackUrl)
	set @LessonId = @@Identity
	
	-- LessonType 8 is for video and 10 is for audio
	IF(@LessonType = 8 OR @LessonType = 10)
		BEGIN
			UPDATE MSLCatalog.ActiveMediaJobs 
						SET
							LessonId = @LessonId,
							JobType = 0
						WHERE
							AssetID = @Url
		END
	END

	RETURN 0
  END TRY

  BEGIN CATCH
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())

		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUpdateLesson] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spAddUpdateLesson.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUpdateKC.sql
CREATE PROCEDURE [MSLCatalog].[spAddUpdateKC]
	@ByUserId int, 
	@CourseId int,
	@DisplayOrder int,
	@TotalScore int,
	@StartDate datetime,
	@EndDate datetime,  
	@Title nvarchar(200),  
	@Description nvarchar(2000),
	@KCId int output,
	@IsCertificationKc bit,
	@IsShuffleQuestions bit = 0,
	@IsAnswerCorrectnessHidden bit = 0,
	@PassingPercent tinyint = 0,
	@QuizType tinyint = 0,
	@NumOfAttempts int,
	@Uuid nvarchar(100),
	@CourseItemUuid nvarchar(200)
AS
BEGIN
         
    SET NOCOUNT ON
    
  BEGIN TRY

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add/Update KC', 'KC Name', @Title, 'KC Start Date', @StartDate, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @courseItemId int = isnull((select CourseItemId from [MSLCatalog].[KC] where KCId = @KCId), 0)
    if not exists (select 1 from MSLCatalog.CourseItems where CourseId = @CourseId and CourseItemId = @courseItemId)
	begin
		if (@DisplayOrder = 0)
		begin
			select @DisplayOrder=isnull(max(DisplayOrder),0)+1 from MSLCatalog.CourseItems WHERE CourseId = @CourseId AND DisplayOrder < 10000 -- 10000 is the display order of Exam Quiz
		end

		insert into MSLCatalog.CourseItems (CourseId, DisplayOrder, IsPublished, Uuid)
		values (@CourseId, @DisplayOrder, 0, ISNULL(@CourseItemUuid, NEWID()))
		set @courseItemId = @@Identity
	end

	-- Filling up missing CourseItemUUIDs on offline devices
	IF @CourseItemUuid IS NOT NULL AND ((SELECT Uuid FROM MSLCatalog.CourseItems WHERE CourseItemId = @courseItemId) IS NULL)
	BEGIN
		UPDATE MSLCatalog.CourseItems
			SET
				Uuid = @CourseItemUuid
			WHERE
				courseItemId = @courseItemId
	END

	IF @QuizType <> 1
			BEGIN
	       SELECT @NumOfAttempts = 2147483647
		   SET   @PassingPercent = 0
			END

	IF EXISTS (SELECT 1 FROM MSLCatalog.KC WHERE KCId = @KCId AND CourseItemId = @courseItemId)
	BEGIN
		UPDATE MSLCatalog.KC
			SET
				AuthorId = @ByUserId,
				Title = @Title, 
				[Description] = @Description,
				StartDatetime = @StartDate,
				EndDatetime = @EndDate,
				TotalScore = @TotalScore,
				IsCertificationKc = @IsCertificationKc,
				PassingPercent = @PassingPercent,
				NumOfAttempts = @NumOfAttempts,
				IsShuffleQuestions = @IsShuffleQuestions,
				IsAnswerCorrectnessHidden = @IsAnswerCorrectnessHidden
			WHERE
				KCId = @KCId
	END
	ELSE
	BEGIN
	    DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.KC
			(AuthorId,
			 TotalScore, 
			 StartDateTime, 
			 EndDateTime, 
			 Title, 
			 [Description],
			 IscertificationKc,
			 CourseItemId,
			 IsShuffleQuestions,
			 IsAnswerCorrectnessHidden,
			 PassingPercent,
			 QuizType,
			 NumOfAttempts,
			 Uuid
			)
		VALUES
		(@ByUserId,
 		 @TotalScore,
		 @StartDate,
		 @EndDate,
		 @Title,
		 @Description,
		 @IsCertificationKc,
		 @courseItemId,
		 @IsShuffleQuestions,
		 @IsAnswerCorrectnessHidden,
		 @PassingPercent,
		 @QuizType,
		 @NumOfAttempts,
		 @UniqueId
		)
	
		SET @KCId = @@Identity

		-- Update certificate eligiblity criteria to 2 in Course if certificate is enabled for that course
		IF @QuizType = 1
		BEGIN
			UPDATE MSLCatalog.Course SET CertificateStatus = 2 WHERE CourseID = @CourseId AND CertificateStatus > 0
		END
	END	

	RETURN 0
  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUpdateKC] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddUpdateKC.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddOrganization.sql
CREATE PROCEDURE MSLCatalog.spAddOrganization
	@organizationName nvarchar(255),
	@logoUrl nvarchar(1024),
	@byUserId int,
	@organizationId int OUT
AS
BEGIN

  SET NOCOUNT ON
  
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [University]', '[University] Name', @organizationName, '[University] logo', @logoUrl, null, null, null, @auditLogId out
	
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId


	if (@roleTypeBitMaskList & 64) = 0 -- is super admin?
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	insert into MSLCatalog.Organization (OrganizationName, Logo)
	values (@organizationName, @logoUrl)

	-- Set the organization id 
	set @organizationId = @@identity
	
	update MSLCatalog.AuditLog
	set OrganizationId = @organizationId
	where id = @auditLogId

  END TRY

  BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddOrganization] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddOrganization.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanEditCourse.sql
create procedure mslcatalog.spCanEditCourse
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	declare @roleTypeBitMaskList int, @emailAddress varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId

	set @canAdmin = 0 -- set default as 0

	if (@roleTypeBitMaskList & 64) = 64 -- is super admin?
	begin
		set @canAdmin = 1
		return
	end

	DECLARE @parentCourseId INT
	SELECT @parentCourseId = ParentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId

	-- Not super admin. Is s/he an instructor?
	if exists (select * from MSLCatalog.CourseInstructors where CourseId = @parentCourseId and InstructorEmailId = @emailAddress)
	begin
		set @canAdmin = 1
		return
	end

	set @canAdmin = 0 -- edit access denied. Not course instructor or site admin. We do not allow edit for org/offer admins. 
	return

end
go
grant execute
    on object::mslcatalog.spCanEditCourse to mlxsqlservice
    as mlxowner
GO
-- END MSLCatalog/Stored Procedures/spCanEditCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanDeleteOrganizationAdmin.sql
create procedure mslcatalog.spCanDeleteOrganizationAdmin
	@userId int,
	@organizationId int,
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @emailAddress varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @emailAddress = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end

	-- Access Denied
	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanDeleteOrganizationAdmin to mlxsqlservice
    as mlxowner
GO
-- END MSLCatalog/Stored Procedures/spCanDeleteOrganizationAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanDeleteOfferAdmin.sql
create procedure mslcatalog.spCanDeleteOfferAdmin
	@userId int,
	@offerId int,
	@canAdmin bit OUT
as
begin
	set @canAdmin = 0 -- set default as 0

	declare @roleTypeBitMaskList int, @adminEmailId varchar(255)
	select @roleTypeBitMaskList = RoleTypeBitMaskList, @adminEmailId = EmailAddress from MSLCatalog.MLXUser where userid = @userId
	if (@roleTypeBitMaskList & 64) = 64 -- Is super admin?
	begin
		set @canAdmin = 1
		return
	end

	--exec MSLCatalog.spCanAdminParentOfferInternal @adminEmailId, @offerId, @canAdmin out
	declare @parentOfferId int, @currentOfferId int
	set @currentOfferId = @offerId

	while @currentOfferId is not null 
	begin
		select @parentOfferId = ParentOfferId from MSLCatalog.Offer where OfferID = @currentOfferId
		-- Is offer admin on parent?
		if @parentOfferId is not null and exists (select * from MSLCatalog.OfferAdmins where OfferId = @parentOfferId and AdminEmailId = @adminEmailId)
		begin
			set @canAdmin = 1
			return
		end
		set @currentOfferId = @parentOfferId
	end

	set @canAdmin = 0
	return
end
go
grant execute
    on object::mslcatalog.spCanDeleteOfferAdmin to mlxsqlservice
    as mlxowner
GO
-- END MSLCatalog/Stored Procedures/spCanDeleteOfferAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCanDeleteCourseAdmin.sql
create procedure mslcatalog.spCanDeleteCourseAdmin
	@userId int,
	@courseId int,
	@canAdmin bit OUT
as
begin
	
	set @canAdmin = 0 -- set default as 0

	declare @offerId int
	select @offerId = offerId from MSLCatalog.OfferProduct where CourseID = @courseId

	-- if can admin offer, then can admin course
	exec MSLCatalog.spCanAdminOffer @userId, @offerId, '', @canAdmin out
end
go
grant execute
    on object::mslcatalog.spCanDeleteCourseAdmin to mlxsqlservice
    as mlxowner
GO

-- END MSLCatalog/Stored Procedures/spCanDeleteCourseAdmin.sql
GO

-- BEGIN MSLCatalog/Tables/KCRetake.sql
CREATE TABLE [MSLCatalog].[KCRetake] (
	[RetakeId]	int not null IDENTITY,
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL, 
    [CourseId] INT NOT NULL, 
    [Score] REAL NULL DEFAULT 0.0, 
    [AddedDate] DATETIME NOT NULL DEFAULT getdate(), 
    [CustomString1] NVARCHAR(128) NULL, 
    [CustomString2] NVARCHAR(128) NULL, 
    [CustomString3] NVARCHAR(128) NULL, 
    [CustomString4] NVARCHAR(128) NULL, 
    [CustomString5] NVARCHAR(128) NULL, 
    [CustomString6] NVARCHAR(128) NULL, 
    [CustomString7] NVARCHAR(128) NULL, 
    [CustomText1] NTEXT NULL, 
    [CustomText2] NTEXT NULL,
    [CustomInt1] NTEXT NULL, 
    [CustomInt2] NTEXT NULL, 
    [CustomInt3] NTEXT NULL, 
    [CustomInt4] NTEXT NULL, 
    CONSTRAINT [PK_KCRetry] PRIMARY KEY CLUSTERED ([RetakeId])
);
GO
-- END MSLCatalog/Tables/KCRetake.sql
GO

-- BEGIN MSLCatalog/Tables/KCRetakeAnswer.sql
CREATE TABLE [MSLCatalog].[KCRetakeAnswer] (
	[RetakeId] INT NOT NULL,
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
    [QuestionId] INT NOT NULL, 
    [IsCorrect] BIT NOT NULL, 
	[Answer] nvarchar(1000) NULL,
	[CorrectAnswer] nvarchar(255) NOT NULL,
	[AddedTime] DateTime NOT NULL DEFAULT getutcdate(),
    [AnswerExplanation] NVARCHAR(4000) NULL, 
    CONSTRAINT [PK_KCRetakeAnswer] PRIMARY KEY CLUSTERED ([RetakeId], [CourseId], [UserId], [ModuleId], [QuestionId])
);
GO
-- END MSLCatalog/Tables/KCRetakeAnswer.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spInsertKCRetakeAnswer.sql

				
CREATE PROCEDURE MSLCatalog.spInsertKCRetakeAnswer
	@UserId int, -- required
	@CourseId int, -- required
	@ModuleId int, -- required
	@QuestionId int,
	@IsCorrect bit,
	@Answer nvarchar(1000),
	@AnswerExplanation nvarchar(4000),
	@CorrectAnswer nvarchar(255),
	@RetakeId int,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int
		 
    -- Improve performance
    SET NOCOUNT ON
    
  BEGIN TRY

  declare @auditLogId int, @auditLogParamValue varchar(max)
  if exists (select * from mslcatalog.KCRetakeAnswer where userid = @userid and courseid = @courseid and ModuleId = @ModuleId and RetakeId = @RetakeId and QuestionId = @QuestionId)
  begin
		set @auditLogParamValue = convert(varchar, @RetakeId)
		exec MSLCatalog.spAddAuditLog  @UserId, 'Possible Hacking Attempt', 'Type', 'Multiple submits on same quiz question retry', 'RetakeId', @auditLogParamValue, 
			null, null, @CourseId, @auditLogId out
		SET @ErrorCode = 1
  end
      
		INSERT mslcatalog.KCRetakeAnswer(
			UserId,
			CourseId,
			ModuleId, 
			QuestionId,
			IsCorrect,
			Answer,
			AnswerExplanation,
			CorrectAnswer,
			RetakeId)
		VALUES
			(@UserId
			,@CourseId
			,@ModuleId
			,@QuestionId
			,@IsCorrect
			,@Answer
			,@AnswerExplanation
			,@CorrectAnswer
			,@RetakeId)

	declare @kcId int, @totalKCQuestions int, @maxScore float, @maxQuestions int, @score float, @courseScore float, @scoreString varchar(255),
	@correctAnswers int, @allAnswers int, @maxWeights float, @answeredWeights float

	set @kcId = @ModuleId
	select @maxWeights = sum(Weightage) from MSLCatalog.Question where QuestionId in (select questionid from MSLCatalog.KCQuestion where KCId = @kcId)
	select @answeredWeights = sum(Weightage) from MSLCatalog.Question where questionId in (select questionid from MSLCatalog.KCRetakeAnswer where ModuleId = @kcId and CourseId = @courseId and IsCorrect = 1 and userid = @userId and RetakeId = @RetakeId)
	select @maxScore = TotalScore from MSLCatalog.KC where KCId = @kcId

	set @score = round(@answeredWeights * @maxScore / @maxWeights, 1)
	set @score = iif(@score > @maxScore, @maxScore, @score)

	update MSLCatalog.KCRetake set Score = @score where RetakeId = @RetakeId and UserId = @UserId and ModuleId = @ModuleId and CourseId = @CourseId

	RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].spInsertKCRetakeAnswer TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spInsertKCRetakeAnswer.sql
GO

-- BEGIN MSLCatalog/Tables/SearchLog.sql
CREATE TABLE [MSLCatalog].[SearchLog]
(
	[ID] INT IDENTITY (1, 1) NOT NULL,
    [UserId] int NULL, 
    [Keywords] nvarchar(512) NOT NULL, 
    [AddedDate] DATETIME NOT NULL DEFAULT getutcdate(), 
	CONSTRAINT [XPKSearchLog] PRIMARY KEY CLUSTERED ([ID] ASC)
)

-- END MSLCatalog/Tables/SearchLog.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddAdminsToExistingLevel1Offers.sql
CREATE PROCEDURE [MSLCatalog].[spAddAdminsToExistingLevel1Offers]
	@adminEmail varchar(255),
	@organizationId int,
	@byUserId int
AS
BEGIN

	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 
	-- 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied

	BEGIN TRY
  		-- Audit the attempt
		declare @auditLogId int
		exec MSLCatalog.spAddAuditLog @byUserId, 'Add [University] Admin', 'Admin Email', @adminEmail, null, null, @organizationId, null, null, @auditLogId out

		-- Check access
		declare @canAdmin bit
		exec MSLCatalog.spCanAdminOrganization @byUserId, @organizationId, @canAdmin out 
		if @canAdmin != 1
		begin
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			return
		end


		-- SET NOCOUNT ON added to prevent extra result sets from
		-- interfering with SELECT statements.
		SET NOCOUNT ON;

		declare @localOfferId int

		if @organizationId is not null
		begin
			declare offerIdCursor cursor local
			for
			select OfferID from MSLCatalog.Offer
				where offerid in (select offerId from MSLCatalog.Subscription where OrganizationID = @organizationId) 					

				-- open cursor
			open offerIdCursor 

			fetch next from offerIdCursor into
			@localOfferId
			
			-- LOOP UNTIL RECORDS ARE AVAILABLE.
			WHILE @@FETCH_STATUS = 0
			begin              
				-- Update Level1 admins as Level2 admin				
				exec MSLCatalog.spAddOfferAdmin @adminEmail,@localOfferId,@byUserId
				
				-- Update Level2 admins as course instructors for existing courses
				-- exec MSLCatalog.spAddAdminsToExistingLevel2Course @adminEmail,@localOfferId,@byUserId				

				fetch next from offerIdCursor into @localOfferId

			end

			-- clean up cursor
			close offerIdCursor
			deallocate offerIdCursor
		end

	END TRY
	BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
    END CATCH 	

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAdminsToExistingLevel1Offers] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddAdminsToExistingLevel1Offers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddAdminsToExistingLevel2Course.sql
CREATE PROCEDURE [MSLCatalog].[spAddAdminsToExistingLevel2Course]
	@adminEmail varchar(255),
	@offerId int,
	@byUserId int
AS
BEGIN

     -- Error Codes: 60000 access denied
     BEGIN TRY
  		-- Audit the attempt
		declare @auditLogId int
		exec MSLCatalog.spAddAuditLog @byUserId, 'Add [College] Admin', 'Admin Email', @adminEmail, null, null, null, @offerId, null, @auditLogId out

		-- Check access
		declare @canAdmin bit
		exec MSLCatalog.spCanAdminOffer @byUserId, @offerId, '', @canAdmin out 
		if @canAdmin != 1
		begin
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			return
		end
		-- SET NOCOUNT ON added to prevent extra result sets from
		-- interfering with SELECT statements.
		SET NOCOUNT ON;

		declare @localCourseId int

		if @offerId is not null
		begin
			declare courseIdCursor cursor local
			for
			select CourseID from MSLCatalog.OfferProduct where OfferID = @offerId

				-- open cursor
			open courseIdCursor 

			fetch next from courseIdCursor into
			@localCourseId

			--LOOP UNTIL RECORDS ARE AVAILABLE.
			while @@FETCH_STATUS = 0
			begin
				-- Role bit is set course instructor in spAddCourseInstructor				
				exec MSLCatalog.spAddCourseInstructor @adminEmail,@localCourseId,@byUserId
				
				fetch next from courseIdCursor into
				@localCourseId

			end

			close courseIdCursor
			deallocate courseIdCursor
		end
	END TRY
	BEGIN CATCH
  		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
    END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAdminsToExistingLevel2Course] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spAddAdminsToExistingLevel2Course.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLessonCompletionStatus.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateLessonCompletionStatus]
	@UserId INT,
	@CourseId INT,
	@CourseItemId INT,
	@IsComplete BIT,
	@VideoProgressDuration INT,
	@Score FLOAT,
	@Metadata nvarchar(MAX),
	@IsLCAUpdated BIT OUTPUT
AS 
BEGIN
	BEGIN TRY
		DECLARE @updateLCA BIT = 0
		DECLARE @lessonID INT

		EXEC MSLCatalog.spUpdateLearnerModuleProgress @UserId, @CourseId, @CourseItemId, @IsComplete, @VideoProgressDuration, @Score, @Metadata, @updateLCA OUTPUT

		IF @updateLCA = 1
		BEGIN
			EXEC MSLCatalog.spUpdateLearnerCourseProgress @UserId, @CourseId
		END

		SET @IsLCAUpdated = @updateLCA

		SELECT @lessonID = [LessonId] FROM [MSLCatalog].[Lesson] WHERE [CourseItemId] = @CourseItemId
		UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET [LastLessonID] = @lessonID
			WHERE UserID = @UserId AND CourseID = @CourseId

		RETURN 0
	END TRY
	BEGIN CATCH
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLessonCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateLessonCompletionStatus.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spSearchLessons_FullTextEnabled.sql
/*
***[IMPORTANT]***
There is another stored procedure script with the similar name but with different FullText queries. Any changes 
in this stored procedure which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE PROCEDURE [MSLCatalog].[spSearchLessons]
	@searchTerm nvarchar(1000),
	@userId int
AS
BEGIN

	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	
	SELECT TOP 50 L.Title, L.LessonId, L.[Description], L.ThumbnailUrl, CI.CourseId, L.CourseItemId, C.CourseRegistrationFlow, CU.UserId
	FROM
		MSLCatalog.Lesson L 
		JOIN MSLCatalog.CourseItems CI ON L.CourseItemId = CI.CourseItemId
		JOIN MSLCatalog.Course C ON CI.CourseId = C.CourseId
		JOIN MSLCatalog.OfferProduct OP ON C.CourseId = OP.CourseId
		LEFT JOIN [MSLCatalog].[CourseUsers] CU ON C.CourseID = CU.CourseId AND CU.UserId = @userId
	WHERE
		 CI.IsPublished = 1 AND C.CourseRegistrationFlow <> 3 AND C.ImportContentType <> 1 AND
		 (
			FREETEXT((L.Title, L.Tags, L.[Description]), @searchTerm) OR
			L.Tags LIKE @searchSubString OR
			L.Title LIKE @searchSubString OR
			L.[Description] LIKE @searchSubString
		 )		 
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchLessons] TO [MLXSQLService]
	AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spSearchLessons_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spSearchCourses_FullTextEnabled.sql
/*
***[IMPORTANT]***
There is another stored procedure script with the similar name but with different FullText queries. Any changes 
in this stored procedure which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE PROCEDURE [MSLCatalog].[spSearchCourses]
	@searchTerm nvarchar(1000),
	@userId int
AS
BEGIN

	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	
	SELECT TOP 50 C.CourseID, C.CourseName, C.[Description], C.CourseIconFileURL, C.CourseRegistrationFlow, CU.UserId, C.ImportContentURL, C.ImportContentType
	FROM
		[MSLCatalog].[Course] C
		JOIN MSLCatalog.OfferProduct OP ON C.CourseID = OP.CourseID
		LEFT JOIN MSLCatalog.CourseUsers CU ON C.CourseID = CU.CourseId AND CU.UserId = @userId

	WHERE
		 C.IsPublished = 1 AND C.CourseRegistrationFlow <> 3 AND
		 (
			FREETEXT((C.CourseName, C.[Description]), @searchTerm) OR
			C.CourseName LIKE @searchSubString OR
			C.[Description] LIKE @searchSubString
		 )

END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchCourses] TO [MLXSQLService]
	AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spSearchCourses_FullTextEnabled.sql
GO

-- BEGIN MSLCatalog/Tables/ActiveMediaJobs.sql
CREATE TABLE [MSLCatalog].[ActiveMediaJobs]
(
	[Id] INT IDENTITY(1,1) NOT NULL, 
    [AssetID] NVARCHAR(100) NOT NULL, 
    [JobId] NVARCHAR(100) NOT NULL, 
	[LessonId] INT NULL,
    [ThumbnailTaskProgress] FLOAT NOT NULL,
	[ThumbnailStatus] NVARCHAR(50) NULL,	
    [EncodingTaskProgress] FLOAT NOT NULL,
	[EncodingStatus] NVARCHAR(50) NULL,
	[ThumbnailTaskId] NVARCHAR(100) NOT NULL, 
    [EncodingTaskId] NVARCHAR(100) NOT NULL,
	[JobType] TINYINT NOT NULL DEFAULT 0,
	[LastUpdateDateTime] [datetime] NULL,
	[CreateDateTime] [datetime] NULL
    CONSTRAINT [XPKActiveMediaJobs] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_Lesson_Id] FOREIGN KEY ([LessonId]) REFERENCES [MSLCatalog].[Lesson] ([LessonId]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LessonId] ON  
[MSLCatalog].[ActiveMediaJobs] ([LessonId])
GO

-- END MSLCatalog/Tables/ActiveMediaJobs.sql
GO

-- BEGIN MSLCatalog/Tables/OrganizationConfig.sql
CREATE TABLE [MSLCatalog].[OrganizationConfig]
(
	[OrganizationID] INT NOT NULL PRIMARY KEY, 
    [OrganizationCode] VARCHAR(MAX) NOT NULL, 
    [Settings] VARCHAR(MAX) NOT NULL, 
	[Idp] VARCHAR(MAX) NOT NULL, 
	[CustomProfileFields] NVARCHAR(MAX),
	[CustomProfileFieldsMigrated] BIT NOT NULL DEFAULT 0,
	[Version]	NVARCHAR(MAX) NULL,
	CONSTRAINT [Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 ),
	CONSTRAINT [CustomProfileFields for OrganizationConfig must be JSON]
	CHECK ( ISJSON(CustomProfileFields) = NULL OR ISJSON(CustomProfileFields)>0 ),  
    CONSTRAINT [FK_OrganizationConfig_ToOrganization] FOREIGN KEY ([OrganizationID]) REFERENCES [MSLCatalog].[Organization]([OrganizationID]) ON DELETE CASCADE 
)

-- END MSLCatalog/Tables/OrganizationConfig.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteUsersFromDB.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteUsersFromDB]
@AdminUserId INT, 
@UserIdToBeDeletedString VARCHAR(MAX)
AS
BEGIN
	-- Audit the attempt
	DECLARE @auditLogId INT
	EXEC MSLCatalog.spAddAuditLog @AdminUserId, 'Delete Users', 'UserId [Admin]', @adminUserId, 'UserId [User to be Deleted]', @UserIdToBeDeletedString, null, null, null, @auditLogId OUT

	DECLARE @roleTypeBitMaskList INT = 0
	
	IF (@AdminUserId = -51) -- -51 denotes the call is for Phone Auth Migration and Admin check needs to be skipped.  
	BEGIN  
		SET @roleTypeBitMaskList = 64  
	END  
	ELSE
	BEGIN
		SELECT @roleTypeBitMaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE userid = @AdminUserId
	END
	
	BEGIN TRY
		IF (@roleTypeBitMaskList & 64) = 64 -- is super admin?
		BEGIN
			DECLARE @Target_Table TABLE  (First_ID INT) ;
			INSERT INTO @Target_Table
			SELECT Value FROM MSLCatalog.FnSplit(@UserIdToBeDeletedString, ',');

			DECLARE @idColumn INT;
			SELECT @idColumn = MIN( First_ID ) FROM  @Target_Table

			WHILE @idColumn IS NOT NULL
			BEGIN
				DECLARE @userEmail NVARCHAR(255) = (SELECT EmailAddress FROM MSLCatalog.MLXUser WHERE UserID = @idColumn)
				DECLARE @DefaultUserId INT = -1

				-- Updating author/creator in these tables to the default user id
				UPDATE [MSLCatalog].[KC] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Lesson] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Question] SET [AuthorId] = @DefaultUserId WHERE [AuthorId] = @idColumn;
				UPDATE [MSLCatalog].[Group] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[GroupUser] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[Course] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[LearningPath] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[LearningPathCourseMap] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[Product] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;
				UPDATE [MSLCatalog].[MLXUser] SET [CreatedBy] = @DefaultUserId WHERE [CreatedBy] = @idColumn;
				UPDATE [MSLCatalog].[MLXUser] SET [UpdatedBy] = @DefaultUserId WHERE [UpdatedBy] = @idColumn;

				DELETE FROM [MSLCatalog].[LearnerKCAnswers] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[LearnerAssessmentResponses] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[KCRetake] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[KCRetakeAnswer] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[LearnerToExamMap] WHERE [UserId] = @idColumn;

				DELETE FROM [MSLCatalog].[Referral] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[ReferralPoints] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[UserStatus] WHERE UserId = @idColumn

				DELETE FROM [MSLCatalog].[EventLog] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[SearchLog] WHERE [UserId] = @idColumn;
				DELETE FROM [MSLCatalog].[NotificationRecipient] WHERE UserId = @idColumn

				DELETE FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @userEmail
				DELETE FROM MSLCatalog.OfferAdmins WHERE AdminEmailId = @userEmail
				DELETE FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @userEmail
				DELETE FROM MSLCatalog.GroupAdmin WHERE AdminId = @idColumn
				DELETE FROM [MSLCatalog].[LearningPathAdmin] WHERE @AdminUserId = @idColumn

				DELETE FROM [MSLCatalog].[LearnerModuleProgress] WHERE UserId = @idColumn
 
				DELETE FROM [MSLCatalog].[LearnerCourseActivity] WHERE UserID = @idColumn

				DELETE FROM [MSLCatalog].[LearningPathUserActivity] WHERE UserID = @idColumn
 
				DELETE FROM [MSLCatalog].[GroupUser] WHERE UserId = @idColumn
 
				DELETE FROM [MSLCatalog].[CourseUsers] WHERE UserId = @idColumn

				DELETE FROM [MSLCatalog].[UserCourseEnrollments] WHERE UserId = @idColumn;
 
				DELETE FROM [MSLCatalog].[MLXUser] WHERE [UserId] = @idColumn;

				SELECT @idColumn = MIN( First_ID ) FROM @Target_Table WHERE First_ID > @idColumn
			END
		END
		ELSE
		BEGIN
			RAISERROR (N'ERROR: SuperAdmin access required', 18, 1)
		END

		RETURN 0
	END TRY

	BEGIN CATCH
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
	
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1	
	END CATCH 
END
;
GO
GRANT EXECUTE
ON OBJECT::[MSLCatalog].[spDeleteUsersFromDB] TO [MLXSQLService]
AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spDeleteUsersFromDB.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearnerCourseProgress.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerCourseProgress]
	@userId INT,
	@courseId INT
AS 
BEGIN
	BEGIN TRY
		DECLARE  @courseScore FLOAT, @baseCourseId INT, @errorCode INT, @examScore FLOAT
		SELECT @courseScore =ISNULL(ROUND(SUM(case when Q.QuizType = 0 then LMP.score end), 1), 0),
		@examScore =ISNULL(ROUND(SUM(case when Q.QuizType = 1 then LMP.score end), 1), 0)
		FROM MSLCatalog.LearnerModuleProgress LMP
		join MSLCatalog.KC Q on LMP.CourseItemId = Q.CourseItemId  WHERE LMP.userId = @userId and LMP.CourseId = @courseId

		EXEC MSLCatalog.spUpdateLearnerCourseActivityProgress @userId, @courseId, @courseScore,@examScore, @errorCode OUT
		EXEC MSLCatalog.spUpdateCourseCompletionStatus @userId, @courseId

		RETURN 0
	END TRY
	BEGIN CATCH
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
    ON OBJECT::[MSLCatalog].[spUpdateLearnerCourseProgress] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateLearnerCourseProgress.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetLearnerReportCardModuleDetails.sql
/* This stored procedure will be used to get the Module Name, Average Quiz Score, Module Completion Percentage, Number of Quizzes Taken and Enrollment Date
 for each module (course) in which the specified user is enrolled . */
CREATE PROCEDURE[MSLCatalog].[spGetLearnerReportCardModuleDetails]
	@userId int
AS
	BEGIN
SET NOCOUNT ON
	
DECLARE @userRegistrationTime DATETIME = (SELECT CreateDatetime FROM MSLCatalog.MLXUser WHERE UserID = @userId)

--cte1 to get ModuleNames and EnrollmentDate
;WITH cte1 AS (select C.CourseID as CourseId, C.CourseName as ModuleName, 
					CASE WHEN C.CourseRegistrationFlow <> 1 THEN CU.CreatedDate
						ELSE CASE WHEN C.CreateDatetime > @userRegistrationTime THEN C.CreateDatetime
								ELSE @userRegistrationTime END
						END AS EnrolledOn
FROM
[MSLCatalog].[Course] C LEFT JOIN [MSLCatalog].[CourseUsers] CU
ON
CU.CourseId = C.CourseID and CU.UserId = @userId
WHERE (CU.UserId = @userId or (C.CourseRegistrationFlow = 1 and @userId > 0)) and C.IsPublished = 1),

--cte2 to get Average Quiz Score, Number of Quizzes Taken and NumberModulesCompleted to be used to calculate ModuleCompletionPercentage in cte4
cte2 AS (SELECT C.CourseId as CourseId, C.CourseName AS ModuleName, C.ParentCourseId AS ParentCourseId, cte1.EnrolledOn AS EnrolledOn, LCA.CourseEndDatetime AS CompletionDateTime,
COUNT(CASE WHEN LMP.IsComplete = 1 THEN LMP.CourseItemId END) AS NumberModulesCompleted,
COUNT(KC.KCId) AS NumberOfQuizzesTaken,
ROUND(CASE WHEN COUNT(KC.KCId) = 0 THEN 0 
ELSE ISNULL(SUM(lmp.Score), 0) / Count(KC.KCId) END, 2) as AvgQuizScore
from cte1
INNER JOIN [MsLCatalog].Course C ON cte1.CourseId = C.CourseID OR cte1.CourseId = C.ParentCourseId
LEFT JOIN [MSLCatalog].[LearnerCourseActivity] LCA ON C.CourseID = LCA.CourseID and LCA.UserID = @userId
LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP
ON LMP.CourseId = C.CourseId AND LMP.UserId = @userId
LEFT JOIN MSLCatalog.KC KC ON LMP.CourseItemId = KC.CourseItemId
GROUP BY C.CourseId, C.CourseName, C.ParentCourseId, cte1.ModuleName, cte1.EnrolledOn, LCA.CourseEndDatetime)

-- select ModuleCompletionPercentage, NumberQuizzesInModule and other computed values in avove ctes
SELECT cte2.CourseId, cte2.ModuleName, cte2.ParentCourseId, cte2.EnrolledOn, cte2.CompletionDateTime, cte2.AvgQuizScore, cte2.NumberOfQuizzesTaken,
ROUND((CAST(cte2.NumberModulesCompleted as float) / COUNT(CI.CourseItemId)) * 100, 2) AS ModuleCompletionPercentage,
COUNT(KC.KCId)  AS NumberQuizzesInModule
FROM
cte2 JOIN [MSLCatalog].[CourseItems] CI
ON cte2.CourseId = CI.CourseId and CI.IsPublished = 1
LEFT JOIN [MSLCatalog].[KC] KC on CI.CourseItemId = kC.CourseItemId
GROUP BY cte2.CourseId, cte2.ModuleName, cte2.EnrolledOn, cte2.CompletionDateTime, cte2.ParentCourseId, cte2.AvgQuizScore, cte2.NumberOfQuizzesTaken, cte2.NumberModulesCompleted

END
GO

GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnerReportCardModuleDetails TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetLearnerReportCardModuleDetails.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetRegisteredLearningPathCourses.sql
/* This sp is to get registered courses for a user and a learning path with completion percentage of that user in the courses */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredLearningPathCourses]
	@userId INT,
	@learningPathId INT,
	@contentLanguage INT
AS
BEGIN
SET NOCOUNT ON
SELECT
	[LearningPath].[Name] AS [LearningPathName],
	[LearningPath].[Description] AS [LearningPathDescription],
	[LearningPath].[LocalizedNames] AS [LocalizedLearningPathNames],
	[LearningPath].[LocalizedDescriptions] AS [LocalizedLearningPathDescriptions],
	[LearningPath].[DefaultLanguageCode] AS [LearningPathDefaultLanguageCode],
	[LearningPath].[IconFileURL] AS [LearningPathLogo],
	[LearningPath].[OrderRestrictionEnabled] AS [LearningPathOrderRestricted],
	[LearningPathCourseMap].[DisplayOrder] AS [CourseDisplayOrder],
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName],
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [OfferDefaultLanguageCode],
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description],
	[Course].[ImportContentType] AS ImportContentType,
	[Course].[ImportContentURL] AS ImportContentURL,
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[NumPublishedLessons] AS [NumPublishedLessons],
	[Course].[ContentLanguage] AS [ContentLanguage],
	[Course].[ParentCourseId] AS [ParentCourseId],
	-- Calculating completion percentage
	-- If count of courseItems in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage]
    FROM [MSLCatalog].[LearningPath] AS [LearningPath]
		INNER JOIN [MSLCatalog].[LearningPathCourseMap] AS [LearningPathCourseMap]
			ON [LearningPath].[LearningPathID] = @learningPathId AND [LearningPath].[LearningPathID] = [LearningPathCourseMap].[LearningPathID]			
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [LearningPathCourseMap].[CourseID] = [Course].[ParentCourseId] AND [Course].[IsPublished] = 1 AND ([Course].[CourseID] = [Course].[ParentCourseId] OR [Course].ContentLanguage = @contentLanguage)
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Course].[CourseID] = [OP].[CourseID]
		INNER JOIN [MSLCatalog].[Offer] AS [Offer]
			ON [OP].[OfferID] = [Offer].[OfferID]
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = @userId AND [LMP].[IsComplete] = 1
    GROUP BY [LearningPath].[Name], [LearningPath].[Description], [LearningPath].[LocalizedNames], [LearningPath].[LocalizedDescriptions], [LearningPath].[DefaultLanguageCode], [LearningPath].[IconFileURL], [LearningPath].[OrderRestrictionEnabled], [LearningPathCourseMap].[DisplayOrder], [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[ImportContentType], [Course].[ImportContentURL], [Course].[CourseName], [Course].[CertificateStatus], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ContentLanguage], [Course].[ParentCourseId]
ORDER BY [Course].[CourseName]
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredLearningPathCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetRegisteredLearningPathCourses.sql
GO

-- BEGIN MSLCatalog/Tables/Group.sql
CREATE TABLE [MSLCatalog].[Group]
(
	[GroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY,
	[GroupName] NVARCHAR (255),
	[Description] NVARCHAR (255),
	[OrgId] INT CONSTRAINT [DEFAULT_GROUP_ORG_ID] DEFAULT ((1)) NOT NULL,
	[Rules] NVARCHAR(4000) NULL,
	[GroupType]	TINYINT	NOT NULL DEFAULT 0,
	[CreatedBy] INT NOT NULL,
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_Groups_CreateDate]  DEFAULT (getutcdate()),
	CONSTRAINT [FK2_Group_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_Group_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);
GO
CREATE NONCLUSTERED INDEX [NCIdx_Group_OrgId] ON  
 [MSLCatalog].[Group]([OrgId] ASC);
GO
-- END MSLCatalog/Tables/Group.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spSearchGroups.sql
/****** Object:  StoredProcedure [MSLCatalog].[spSearchGroups]******/

CREATE PROCEDURE [MSLCatalog].[spSearchGroups]
	@adminId int,
	@isSuperAdministrator bit,
	@searchTerm nvarchar(1000)
AS
BEGIN
	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	if @isSuperAdministrator = 1
	BEGIN
	SELECT DISTINCT G.GroupID, G.GroupName, G.GroupType, G.Rules, G.OrgId, O.OrganizationName
	FROM
		[MSLCatalog].[Group] G join MSLCatalog.Organization O on G.OrgId = O.OrganizationID		
	WHERE		 
		G.GroupName LIKE @searchSubString
	END
	else
	BEGIN
	 SELECT DISTINCT G.GroupID, G.GroupName, G.GroupType, G.Rules, G.OrgId, O.OrganizationName
	FROM
		[MSLCatalog].[GroupAdmin] GA join MSLCatalog.[Group] G on GA.GroupId = G.GroupID
	    join MSLCatalog.[Organization] O on G.OrgId = O.OrganizationID
		where GA.AdminId = @adminId and G.GroupName LIKE @searchSubString
		group by G.GroupID, G.GroupName, G.Description, G.GroupType, G.Rules, G.OrgId, O.OrganizationName 
	END
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchGroups] TO [MLXSQLService]
	AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spSearchGroups.sql
GO

-- BEGIN MSLCatalog/Tables/GroupUser.sql
CREATE TABLE [MSLCatalog].[GroupUser]
(
	[GroupUserID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupID] INT NOT NULL , 
    [UserId] INT NOT NULL, 
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_GroupUser_CreateDate]  DEFAULT (getutcdate()),
	[CreatedBy] INT NOT NULL,
	CONSTRAINT [FK1_GroupUser_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupId])  ON DELETE CASCADE,
	CONSTRAINT [FK2_GroupUser_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
	CONSTRAINT [FK3_GroupUser_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT UC_GroupUser UNIQUE ([GroupID],[UserId])
)
GO
CREATE CLUSTERED INDEX [CIdxGroupUser_GroupIDUserId] ON  
 [MSLCatalog].[GroupUser]([GroupID],[UserId])
GO
CREATE NONCLUSTERED INDEX [NCIdxGroupUser_UserId] ON  
 [MSLCatalog].[GroupUser]([UserId]);
GO
CREATE INDEX [GroupUser_CreatedBy_Index] ON
 [MSLCatalog].[GroupUser](CreatedBy);
GO

-- END MSLCatalog/Tables/GroupUser.sql
GO

-- BEGIN MSLCatalog/Tables/CourseGroup.sql
CREATE TABLE [MSLCatalog].[CourseGroup]
(
	[CourseGroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupID] INT NOT NULL , 
    [CourseId] INT NOT NULL, 
	[CreateDateTime] datetime NOT NULL CONSTRAINT [DF_CourseGroup_AddedDate]  DEFAULT (getutcdate()),
    [Priority] INT NOT NULL DEFAULT 0, 
    CONSTRAINT [FK1_CourseGroup_UserGroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID])  ON DELETE CASCADE,
	CONSTRAINT [FK2_CourseGroup_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT UC_CourseGroup UNIQUE ([GroupID],[CourseId])
);
GO

CREATE CLUSTERED INDEX [CIdxCourseGroup_GroupIDCourseId] ON  
 [MSLCatalog].[CourseGroup]([GroupID],[CourseId])
GO

CREATE NONCLUSTERED INDEX [IdxCourseGroup_CourseId] ON  
 [MSLCatalog].[CourseGroup]([CourseId])
GO

CREATE NONCLUSTERED INDEX [IdxCourseGroup_Priority] ON
 [MSLCatalog].[CourseGroup]([Priority])
GO
-- END MSLCatalog/Tables/CourseGroup.sql
GO

-- BEGIN MSLCatalog/Tables/RestrictedCourseGroup.sql
CREATE TABLE [MSLCatalog].[RestrictedCourseGroup]
(
	[RestrictedCourseGroupID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
    [GroupID] INT NOT NULL, 
    [CourseID] INT NOT NULL, 
    [CreatedDateTime] DATETIME NOT NULL DEFAULT (getutcdate())
	CONSTRAINT [FK1_RestrictedCourseGroup_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
    CONSTRAINT [FK2_RestrictedCourseGroup_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID])  ON DELETE CASCADE,
	CONSTRAINT UC_RestrictedCourseGroup UNIQUE ([GroupID],[CourseID])
)
GO
CREATE CLUSTERED INDEX [CIdxRestrictedCourseGroup_GroupIDCourseID] ON  
 [MSLCatalog].[RestrictedCourseGroup]([GroupID],[CourseID])
GO
CREATE NONCLUSTERED INDEX [NCIdxRestrictedCourseGroup_GroupID] ON  
 [MSLCatalog].[RestrictedCourseGroup]([GroupID]);
GO

-- END MSLCatalog/Tables/RestrictedCourseGroup.sql
GO

-- BEGIN MSLCatalog/Tables/GroupAdmin.sql
CREATE TABLE [MSLCatalog].[GroupAdmin](
	[GroupAdminID] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[GroupId] INT NOT NULL,
	[AdminId] INT NOT NULL,
	[CreateDateTime] [datetime] NOT NULL CONSTRAINT [DF_GroupAdmin_AddedDate]  DEFAULT (getutcdate()),
	CONSTRAINT [FK1_GroupAdmin_GroupID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_GroupAdmin_AdminId] FOREIGN KEY ([AdminId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
	CONSTRAINT UC_GroupAdmin UNIQUE ([GroupId],[AdminId])
);
GO
CREATE CLUSTERED INDEX [CIdxGroupAdmin_GroupIDAdminId] ON  
 [MSLCatalog].[GroupAdmin]([GroupID],[AdminId])
GO
CREATE NONCLUSTERED INDEX [NCIdxGroupAdmin_AdminId] ON  
 [MSLCatalog].[GroupAdmin]([AdminId]);
GO
-- END MSLCatalog/Tables/GroupAdmin.sql
GO

-- BEGIN MSLCatalog/Functions/GetAllDatesBetweenTwoDates.sql
/*
This function is to get the list dates between given start date and end date including both of them.
*/
CREATE FUNCTION [MSLCatalog].[GetAllDatesBetweenTwoDates]
(
	@startDate DATE,
	@endDate DATE
)
RETURNS @returntable TABLE
(
	DateValue DATE
)
AS
BEGIN
	DECLARE @dateRange INT = DATEDIFF(DAY, @startDate, @endDate) + 1
	IF @dateRange IS NOT NULL
	BEGIN
		DECLARE @TableFor10 TABLE (n INT)

		INSERT INTO @TableFor10 -- 10
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL 
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL 
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1

		IF (@dateRange <= 10)
		BEGIN
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM @TableFor10 ORDER BY n
		END
		ELSE IF (@dateRange <= 100)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b) -- 10*10
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e2 ORDER BY n
		END
		ELSE IF (@dateRange < 1000)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b), -- 10*10
			e3(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN e2) -- 10*100
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e3 ORDER BY n
		END
		ELSE IF (@dateRange < 10000)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b), -- 10*10
			e3(n) AS (SELECT 1 FROM e2 CROSS JOIN e2 AS b) -- 100*100
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e3 ORDER BY n
		END
	END
	RETURN
END

-- END MSLCatalog/Functions/GetAllDatesBetweenTwoDates.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUsersToGroup.sql
/* This SP is used to add users to a group, it maps users to group and also maps users to courses*/
CREATE PROCEDURE [MSLCatalog].[spAddUsersToGroup]
	@LoggedInId int, 
	@UserIdsToBeAdded varchar(max),
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Users To Group', 'UserIdsToBeAdded', @UserIdsToBeAdded, 'GroupId', @GroupId, null, null, null, @LogId out
	
	DECLARE @UserId_Table TABLE  (USER_ID INT) 
	INSERT INTO @UserId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@UserIdsToBeAdded, ',')

	--Inserting User Group mapping
	insert into [MSLCatalog].[GroupUser](GroupID, UserId, CreatedBy)
	select @GroupID, UIT.USER_ID, @LoggedInId
	from
	@UserId_Table UIT left join [MSLCatalog].[GroupUser] GU
	on UIT.USER_ID = GU.UserId and GU.GroupID = @GroupId
	where GU.GroupID is null and GU.UserId is null

	--Inserting Course User mapping
	insert into [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
	select CG.CourseId, GU.UserId, GETUTCDATE()
	from
	@UserId_Table UIT join [MSLCatalog].[GroupUser] GU 
	on UIT.USER_ID = GU.UserId
	join [MSLCatalog].[CourseGroup] CG 
	on CG.GroupID = GU.GroupID and GU.GroupID = @GroupId
	join [MSLCatalog].[Course] C
	on CG.CourseId = C.CourseID and C.CourseRegistrationFlow <> 1
	left join [MSLCatalog].[CourseUsers] CU
	on CU.UserId = GU.UserId and CG.CourseId = CU.CourseId
	where CU.UserId is null and CU.CourseId is null
	
	--Inserting Learning Path User mapping
	INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
	SELECT LPGA.LearningPathId, GU.UserId, 0
	FROM
	@UserId_Table UIT join [MSLCatalog].[GroupUser] GU 
	on UIT.USER_ID = GU.UserId
	JOIN [MSLCatalog].[LearningPathGroupAssignment] LPGA
	ON LPGA.GroupID = GU.GroupID and GU.GroupID = @GroupId
	LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
	ON LPGA.LearningPathId = LPUA.LearningPathId AND LPUA.UserId = GU.UserId
	WHERE LPUA.UserId IS NULL AND LPUA.LearningPathId IS NULL

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUsersToGroup] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddUsersToGroup.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCopyCourseGroupToRestrictedCourseGroup.sql
/* This SP is used to copy courses from courseGroup.sql to restrictedCourseGroup.sql
This SP is in place to maintain consistency.
When the "Restricted Course Assignment Access" feature is enabled from UI, 
we also want to copy courseId and groupId from CourseGroup to RestrictedCouresGroup, 
so that the course that are initially allowed, remains enabled by default.*/
CREATE PROCEDURE [MSLCatalog].[spCopyCourseGroupToRestrictedCourseGroup]
	@LoggedInId int
AS
BEGIN
	BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Copy Courses from CourseGroup to RestrictedCourseGroup', 'The restricted course option has been selected', null, null, null, null, null, null, @LogId out       


	--Copying Courses from CoursGroup to RestrictedCourseGroup
	insert into [MSLCatalog].[RestrictedCourseGroup](GroupID, CourseID)
	select CG.GroupID , CG.CourseId
	from [MSLCatalog].[CourseGroup] CG left join [MSLCatalog].[RestrictedCourseGroup] RCG
	on CG.CourseId = RCG.CourseID and CG.GroupID = RCG.GroupID
	where RCG.CourseID is null and RCG.GroupID is null

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCopyCourseGroupToRestrictedCourseGroup] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spCopyCourseGroupToRestrictedCourseGroup.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCoursesToRestrictedCourseGroup.sql
/* This SP is used to add courses to restrictedCourseGroup*/
CREATE PROCEDURE [MSLCatalog].[spAddCoursesToRestrictedCourseGroup]
	@LoggedInId int, 
	@CourseIdsToBeAdded varchar(max),
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Courses To RestrictedCourseGroup', 'CourseIdsToBeAdded', @CourseIdsToBeAdded, 'GroupId', @GroupId, null, null, null, @LogId out       

	DECLARE @CourseId_Table TABLE  (Course_ID INT) 
	INSERT INTO @CourseId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAdded, ',')

	--Inserting Restricted Course Group mapping
	insert into [MSLCatalog].[RestrictedCourseGroup](GroupID, CourseID)
	select @GroupID, CIT.Course_ID
	from
	@CourseId_Table CIT left join [MSLCatalog].[RestrictedCourseGroup] RCG
	on CIT.Course_ID = RCG.CourseID and RCG.GroupID = @GroupId
	where RCG.CourseID is null and RCG.GroupID is null

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddCoursesToRestrictedCourseGroup] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddCoursesToRestrictedCourseGroup.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCourseGroupMapping.sql
/* This SP is used to add courses to a group with Priority, it maps cousrse to group and also maps courses to users*/
CREATE PROCEDURE [MSLCatalog].[spAddCourseGroupMapping]
	@LoggedInId int, 
	@CoursePriorityMap XML,
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	declare @xmlString nvarchar(max) = CAST(@CoursePriorityMap AS NVARCHAR(max));
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Courses To Group', 'CourseIdsToBeAdded', @xmlString, 'GroupId', @GroupId, null, null, null, @LogId out       

	DECLARE @CoursePriorityMapCursor CURSOR
	SET @CoursePriorityMapCursor = CURSOR FOR
	SELECT
	CoursePriorityMap.value('(CourseId)[1]', 'INT') as 'Course_ID',
	CoursePriorityMap.value('(Priority)[1]', 'NVARCHAR(25)') as 'Priority'
	FROM
	@CoursePriorityMap.nodes('/ArrayOfCoursePriorityDataHolder/CoursePriorityDataHolder') as Import(CoursePriorityMap)

	DECLARE @CourseIdPriorityMap_Table TABLE  (Course_ID INT, Course_Priority NVARCHAR(25))
    INSERT INTO @CourseIdPriorityMap_Table
    SELECT
    CoursePriorityMap.value('(CourseId)[1]', 'INT') as 'Course_ID',
    CoursePriorityMap.value('(Priority)[1]', 'NVARCHAR(25)') as 'Priority'
    FROM
	@CoursePriorityMap.nodes('/ArrayOfCoursePriorityDataHolder/CoursePriorityDataHolder') as Import(CoursePriorityMap)

	DECLARE @CID INT
	DECLARE @CPriority nvarchar(25)

	Open @CoursePriorityMapCursor
		Fetch NEXT FROM @CoursePriorityMapCursor INTO @CID, @CPriority
		WHILE @@FETCH_STATUS = 0

		BEGIN
			DECLARE @SelectedPriority nvarchar(25) = null
			select @SelectedPriority = [Priority] from [MSLCatalog].[CourseGroup] where CourseId = @CID and GroupID = @GroupId
			IF (@SelectedPriority is null)
				begin
					INSERT into [MSLCatalog].[CourseGroup](GroupID, CourseId, Priority) values(@GroupId, @CID, @CPriority)
				end
				ELSE
				begin 
					UPDATE [MSLCatalog].[CourseGroup] SET [Priority] = @CPriority where GroupID = @GroupId and CourseId = @CID
				end
			Fetch NEXT FROM @CoursePriorityMapCursor INTO @CID, @CPriority
		END
	ClOSE @CoursePriorityMapCursor
	DEALLOCATE @CoursePriorityMapCursor

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddCourseGroupMapping] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddCourseGroupMapping.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddGroupAdmin.sql
/* This SP is used to add a group admin */
CREATE PROCEDURE [MSLCatalog].[spAddGroupAdmin]
@adminEmail varchar(255),
	@groupId int,
	@byUserId int
AS
BEGIN

-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  BEGIN TRANSACTION; 
  	-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add [Group] Admin', 'Admin Email', @adminEmail, 'groupId', @groupId, null, null, null, @LogId out

	-- create user record if the groupadmin does not already exist in the user table
	declare @adminUserId int
	exec MSLCatalog.spAddUpdateUser @adminEmail, null, null, null, '', 1, 0, @adminUserId OUT

	--insert Group Admin mapping
	if not exists(select * from MSLCatalog.GroupAdmin where AdminId = @adminUserId and GroupId = @groupId )
	begin
		insert into MSLCatalog.GroupAdmin (GroupId, AdminId)
		values ( @groupId, @adminUserId)

		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 16 where EmailAddress = @adminEmail;
	end

	COMMIT TRANSACTION;
	Return 0

  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		ROLLBACK TRANSACTION;

		RETURN -1		
   END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddGroupAdmin] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spAddGroupAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spImportUsersIntoGroup.sql
/* This SP is used to add a group admin */
CREATE PROCEDURE [MSLCatalog].[spImportUsersIntoGroup]
	@groupId INT,
	@input XML,
	@byUserId INT,
    @organizationId INT = 1
AS 
BEGIN
BEGIN TRY
  BEGIN TRANSACTION;
-- Audit the attempt
	DECLARE @auditLogId INT
	DECLARE @xmlString NVARCHAR(max) = CAST(@input AS NVARCHAR(max));
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Import Users from CSV', 'CSV Content', @xmlString, 'groupId', @groupId, null, null, null, @auditLogId OUT

	-- temp table to store user ids generated/ imported
	CREATE TABLE #UserIdTbl  (
		UserToAdd INT
	)

	EXEC MSLCatalog.spAddOrUpdateUsers @input, @byUserId, @organizationId

	 -- Insert into GroupUser table
    INSERT INTO MSLCatalog.GroupUser(GroupID, UserId, CreatedBy)
    SELECT DISTINCT @groupId, UU.UserToAdd, @byUserId
    FROM #UserIdTbl UU
    LEFT JOIN 
    [MSLCatalog].[GroupUser] GU
    ON UU.UserToAdd = GU.UserId AND GU.GroupID = @groupId
    WHERE GU.UserId IS NULL

    --Insert into CourseUser table

    DECLARE @CourseUserGroup TABLE (
	CourseId INT,
    UserId INT
    );

    INSERT INTO @CourseUserGroup(CourseId, UserId)
    SELECT DISTINCT CG.CourseId, UU.UserToAdd
    FROM [MSLCatalog].[CourseGroup] CG
    INNER JOIN [MSLCatalog].[Course] C
    ON CG.CourseId = C.CourseID AND C.CourseRegistrationFlow <> 1
    CROSS JOIN #UserIdTbl UU
    WHERE CG.GroupID = @groupId

    INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId)
    SELECT DISTINCT CUG.CourseId, CUG.UserId
    FROM @CourseUserGroup CUG
    LEFT JOIN
    [MSLCatalog].[CourseUsers] CU
    ON CUG.CourseId = CU.CourseId AND CUG.UserId = CU.UserId
    WHERE CU.UserId IS NULL AND CU.CourseId IS NULL


	DECLARE @CourseIdsToBeUpdated VARCHAR(MAX)
	SELECT @CourseIdsToBeUpdated = COALESCE(@CourseIdsToBeUpdated+',' ,'') + cast([CourseId] AS NVARCHAR(max))
	FROM [MSLCatalog].[CourseGroup] WHERE [GroupID] = @groupId

    --Insert into LearningPathUserActivity table

    DECLARE @LearningPathUserGroup TABLE (
	LearningPathID INT,
    UserID INT
    );

    INSERT INTO @LearningPathUserGroup(LearningPathID, UserID)
    SELECT DISTINCT LPGA.LearningPathID, UU.UserToAdd
    FROM [MSLCatalog].[LearningPathGroupAssignment] LPGA
    CROSS JOIN
    #UserIdTbl UU
    WHERE LPGA.GroupID = @groupId

    INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
    SELECT DISTINCT LPUG.LearningPathID, LPUG.UserID, 0
    FROM @LearningPathUserGroup LPUG
    LEFT JOIN
    [MSLCatalog].[LearningPathUserActivity] LPUA
    ON LPUG.LearningPathID = LPUA.LearningPathID AND LPUG.UserID = LPUA.UserID
    WHERE LPUA.UserID IS NULL AND LPUA.LearningPathID IS NULL	
	
	DROP TABLE IF EXISTS #UserIdTbl
	COMMIT TRANSACTION;
    RETURN 0

END TRY
	BEGIN CATCH
		DROP TABLE IF EXISTS #UserIdTbl
		ROLLBACK TRANSACTION; 
		EXEC MSLCatalog.spRethrowError;
		RETURN -1
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spImportUsersIntoGroup] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spImportUsersIntoGroup.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetCategoriesDetailsReport.sql
CREATE PROCEDURE [MSLCatalog].[spGetCategoriesDetailsReport]
	@userId INT
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @roleTypeBitmaskList INT
	SELECT @roleTypeBitmaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE UserID = @userId
	IF (@roleTypeBitMaskList & 64) <> 64 -- is not super admin?
	BEGIN
		RAISERROR (60000, 16, 1) -- access denied
		RETURN
	END

	SELECT O.OfferID, O.OfferName, COUNT(C.CourseId) AS TotalModules, SUM(C.NumPublishedLessons) AS TotalLessons, SUM(C.NumPublishedKCs) AS TotalQuizCount,
	SUM(C.NumCourseEnrollments) AS CourseEnrollments, SUM(C.NumCourseCompletions) AS CourseCompletions,
	CASE
		WHEN SUM(C.NumCourseEnrollments) > 0 THEN ROUND(CAST(SUM(C.NumCourseCompletions) AS FLOAT)/SUM(C.NumCourseEnrollments)*100, 2)
		ELSE 0.0
	END AS CourseCompletionPercentage
	FROM MSLCatalog.Offer O
		INNER JOIN MSLCatalog.OfferProduct OP ON O.OfferID = OP.OfferID
		INNER JOIN MSLCatalog.Course C ON OP.CourseID = C.CourseID AND C.ParentCourseId = C.CourseID
	GROUP BY O.OfferID, O.OfferName
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCategoriesDetailsReport TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/Analytics/spGetCategoriesDetailsReport.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetLearnerPerformanceGridForGroupWithSearch.sql
/* This stored procedure will be used to get/search the the User Ids, User names, Extended Profile, Number Of Courses Completed, Number of Certificates Received, Avg Quiz Score and Course Completion Percentage for each user in a group considering ONLY the courses mapped to specific group in batches */
CREATE PROCEDURE [MSLCatalog].[spGetLearnerPerformanceGridForGroupWithSearch]
	@groupId INT,
    @skipRows INT,
    @takeRows INT,
	@searchTerm NVARCHAR(100)
AS
BEGIN
SET NOCOUNT ON

-- Creating TEMP table with required columns from MLXUsers table
CREATE TABLE #SearchedUsers
(
	UserId INT,
	FirstName NVARCHAR(256),
	LastName NVARCHAR(256),
	EmailAddress NVARCHAR(512),
	ProfilePicUrl NVARCHAR(2048),
	CustomProfileFields NVARCHAR (4000)
)

CREATE CLUSTERED INDEX [CIdx_SU_UserId] ON #SearchedUsers ([UserId])

IF (@searchTerm IS NULL OR @searchTerm = '')
	-- Populating #SearchedUsers TEMP table with paginated user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER JOIN MSLCatalog.MLXUser MU
				ON GU.UserId = MU.UserID AND GU.GroupID = @groupId AND MU.IsActive = 1
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
ELSE
BEGIN
	DECLARE @searchTermWithContains NVARCHAR(104) = '%' + @searchTerm + '%'
	-- Populating #SearchedUsers TEMP table with searched user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER LOOP JOIN MSLCatalog.MLXUser MU
				ON GroupID = @groupId AND GU.UserId = MU.UserID AND MU.IsActive = 1
			WHERE (MU.FirstName LIKE @searchTermWithContains
				OR MU.LastName LIKE @searchTermWithContains
				OR MU.EmailAddress LIKE @searchTermWithContains
				OR (MU.FirstName +  ' ' + MU.LastName) LIKE @searchTermWithContains)
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
END

-- calculating the number of courses in specified group
DECLARE @totalCoursesInGroup INT = (SELECT COUNT(CourseId) FROM MSLCatalog.CourseGroup WHERE GroupID = @groupId);

-- cte1 to calculate the average quiz score considering ONLY courses mapped to specific group id.
;WITH cte1 AS (SELECT SU.UserId, @totalCoursesInGroup AS CoursesEnrolled,
			ROUND(CASE WHEN COUNT(KC.KCId) = 0 THEN 0 
					ELSE ISNULL(SUM(LMP.Score), 0) / Count(KC.KCId) END, 2) AS AvgQuizScore
			FROM MSLCatalog.LearnerModuleProgress LMP
			INNER JOIN MSLCatalog.KC KC
				ON LMP.CourseItemId = KC.CourseItemId
			INNER JOIN MSLCatalog.CourseGroup CG
				ON LMP.CourseId = CG.CourseId and CG.GroupID = @groupId
			RIGHT JOIN #SearchedUsers SU
				ON SU.UserId = LMP.UserId
			GROUP BY SU.UserId),

-- cte2 to filter rows from LCA correponding to courses mapped to specific group id and calculate courses completed, 
-- certificates received and course completion percentage.
cte2 AS (SELECT SU.UserID as UserID, COUNT(LCA.CourseId) AS CoursesCompleted, 
	COUNT(LCA.CertificateUrl) AS NumberOfCertificatesReceived,
	ROUND((CASE WHEN @totalCoursesInGroup = 0 THEN 0 
			ELSE CAST(COUNT(LCA.CourseId) AS float) / @totalCoursesInGroup END) * 100, 2) AS CourseCompletionPercentage
		FROM MSLCatalog.LearnerCourseActivity LCA
		INNER JOIN MSLCatalog.CourseGroup CG
			ON LCA.CourseId = CG.CourseId and CG.GroupId = @groupId and LCA.CompletionStatus = 1
		RIGHT JOIN #SearchedUsers SU
			ON SU.UserId = LCA.UserId
		GROUP BY SU.UserId)

-- merging results from cte1 and cte2
SELECT SU.UserId, SU.FirstName, SU.LastName, SU.EmailAddress, SU.ProfilePicUrl, SU.CustomProfileFields, cte1.CoursesEnrolled, cte1.AvgQuizScore,
	cte2.CoursesCompleted AS CoursesCompleted,
	cte2.NumberOfCertificatesReceived AS NumberOfCertificatesReceived,
	cte2.CourseCompletionPercentage AS CourseCompletionPercentage
	FROM #SearchedUsers AS SU
	INNER JOIN cte1
		ON SU.UserId = cte1.UserId
	INNER JOIN cte2
		ON SU.UserId = cte2.UserID
	ORDER BY SU.FirstName, SU.LastName
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearnerPerformanceGridForGroupWithSearch] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/Analytics/spGetLearnerPerformanceGridForGroupWithSearch.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetLearnersInCourseAnalytics.sql
/*This sp will be used to get data for learners enrolled in course with optional search.*/
CREATE PROCEDURE [MSLCatalog].[spGetLearnersInCourseAnalytics]
    @CourseId INT,
    @skipRows INT,
    @takeRows INT,
	@searchTerm NVARCHAR(100)
AS
BEGIN
	DECLARE @CourseName NVARCHAR(MAX), @CourseRegistrationFlow INT
	SELECT @CourseName = CourseName, @CourseRegistrationFlow = CourseRegistrationFlow FROM [MSLCatalog].[Course] WHERE CourseId = @courseId AND IsPublished = 1
	
	;WITH cte AS(
		SELECT U.UserID AS UserId, U.EmailAddress AS UserEmail, U.ProfilePicUrl AS UserImage, U.FirstName + ' ' + U.LastName AS LearnerName
		FROM MSLCatalog.MLXUser U
			WHERE U.UserID > 0 AND U.ObjectType = 0 AND @courseRegistrationFlow = 1	-- UserId > 0 check to avoid fetching Default System User (UserId = -1)
		ORDER BY U.UserID
			OFFSET @skipRows ROWS
			FETCH NEXT @takeRows ROWS ONLY
		UNION
		SELECT CU.UserId  AS UserId, U.EmailAddress AS UserEmail, U.ProfilePicUrl AS UserImage, U.FirstName + ' ' + U.LastName As LearnerName
		FROM MSLCatalog.Course C
		INNER JOIN MSLCatalog.CourseUsers CU ON (C.CourseID = CU.CourseId) AND C.CourseId = @CourseId
		JOIN MSLCatalog.MLXUser U
			ON CU.UserId = U.UserID
				WHERE @courseRegistrationFlow <> 1
		ORDER BY U.UserID
			OFFSET @skipRows ROWS
			FETCH NEXT @takeRows ROWS ONLY
	)

	SELECT C.CourseID AS ModuleId, C.CourseName AS ModuleName, C.ParentCourseId AS ParentCourseId, C.ContentLanguage AS ContentLanguage, U.UserID, U.UserEmail, U.UserImage,
	CASE
		WHEN (C.NumPublishedLessons + C.NumPublishedKCs) > 0 THEN CAST(ISNULL(ROUND(SUM(CAST(LMP.IsComplete AS FLOAT)) / (C.NumPublishedLessons + C.NumPublishedKCs) * 100, 2), 0) AS NVARCHAR)
		ELSE 'NOT APPLICABLE'
	END AS CourseCompletionPercentage,
	SUM(CASE WHEN L.LessonId IS NOT NULL AND LMP.IsComplete = 1 THEN 1 ELSE 0 END) AS LessonsCompleted,
	SUM(CASE WHEN KC.KCId IS NOT NULL AND LMP.IsComplete = 1 THEN 1 ELSE 0 END) AS QuizzesCompleted,
	CASE
		WHEN C.NumPublishedKCs > 0 THEN CAST(ISNULL((SUM(LMP.Score) / C.NumPublishedKCs), 0) AS NVARCHAR)
		ELSE 'NOT APPLICABLE'
	END AS AverageScore,
	CASE 
		WHEN SUM(CAST(LMP.IsComplete AS INT)) = (C.NumPublishedLessons + C.NumPublishedKCs) THEN 1
		ELSE 0
	END AS CourseCompleted,
	U.LearnerName
	FROM cte U
		INNER JOIN [MSLCatalog].[Course] C ON C.ParentCourseId = @CourseId
		LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = U.UserId AND LMP.CourseId = C.CourseID
		LEFT JOIN [MSLCatalog].[Lesson] L ON L.CourseItemId = LMP.CourseItemId
		LEFT JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = LMP.CourseItemId
	WHERE (@searchTerm IS NULL OR (U.LearnerName LIKE '%'+@searchTerm+'%' OR U.UserEmail LIKE '%'+@searchTerm+'%'))
	GROUP BY C.CourseID, C.CourseName, C.ParentCourseId, C.NumPublishedLessons, C.NumPublishedKCs,  C.ContentLanguage, U.UserID, U.UserEmail, U.UserImage, U.LearnerName
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnersInCourseAnalytics TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetLearnersInCourseAnalytics.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetLessonAnalytics.sql
CREATE PROCEDURE MSLCatalog.spGetLessonAnalytics
    @CourseId INT
AS
BEGIN
    DECLARE @courseRegistrationFlow TINYINT = (SELECT CourseRegistrationFlow FROM MSLCatalog.Course WHERE CourseID = @CourseId)

    -- Creating TEMP table with required columns for Lesson analytics
    CREATE TABLE #LessonAnalytics
    (
    	LessonId INT,
    	NumberOfLearnersWhoCompletedLesson INT
    )

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        INSERT INTO #LessonAnalytics (LessonId, NumberOfLearnersWhoCompletedLesson)
            SELECT L.LessonId, COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[Lesson] L ON CI.CourseItemId = L.CourseItemId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.CourseId = C.CourseId AND LMP.CourseItemId = L.CourseItemId AND LMP.IsComplete = 1
            WHERE C.ParentCourseId = @CourseId
            GROUP BY L.LessonId
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        INSERT INTO #LessonAnalytics (LessonId, NumberOfLearnersWhoCompletedLesson)
            SELECT L.LessonId, COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C 
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[Lesson] L ON CI.CourseItemId = L.CourseItemId
                INNER JOIN [MSLCatalog].[CourseUsers] CU ON C.ParentCourseId = CU.CourseId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = CU.UserId AND LMP.CourseId = C.CourseId AND LMP.CourseItemId = L.CourseItemId AND LMP.IsComplete = 1
            WHERE C.ParentCourseId = @CourseId
            GROUP BY L.LessonId

    SELECT L.LessonId, L.Title AS LessonName, ISNULL(LA.NumberOfLearnersWhoCompletedLesson, 0) AS NumberOfLearnersWhoCompletedLesson
    FROM [MSLCatalog].[Course] C
        INNER JOIN [MSLCatalog].[CourseItems] CI ON CI.CourseId = C.CourseID AND CI.IsPublished = 1
        INNER JOIN [MSLCatalog].[Lesson] L ON L.CourseItemId = CI.CourseItemId
        LEFT JOIN #LessonAnalytics LA ON LA.LessonId = L.LessonId
    WHERE C.ParentCourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLessonAnalytics TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetLessonAnalytics.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetModuleAnalytics.sql
CREATE PROCEDURE [MSLCatalog].[spGetModuleAnalytics]
	@offerId INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT C.CourseID AS ModuleId, C.CourseName AS ModuleName, C.NumPublishedLessons AS Lessons, C.NumPublishedKCs AS Quizzes,
    C.NumCourseEnrollments AS LearnersEnrolled, C.NumCourseCompletions AS LearnersCompleted,
    ROUND(CASE WHEN C.NumCourseEnrollments = 0 THEN 0.0 ELSE (CAST(C.NumCourseCompletions AS FLOAT)/C.NumCourseEnrollments)*100 END, 2) AS ModuleCompletion, C.ImportContentType
    FROM MSLCatalog.Course C
        INNER JOIN MSLCatalog.OfferProduct OP ON C.CourseID = OP.CourseID
    WHERE OP.OfferID = @offerId AND C.IsPublished = 1 AND C.ParentCourseId = C.CourseID
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetModuleAnalytics TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/Analytics/spGetModuleAnalytics.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetQuizAnalytics.sql
CREATE PROCEDURE MSLCatalog.spGetQuizAnalytics
    @CourseId INT
AS
BEGIN
    DECLARE @courseRegistrationFlow TINYINT = (SELECT CourseRegistrationFlow FROM MSLCatalog.Course WHERE CourseID = @CourseId)

    -- Creating TEMP table with required columns for Quiz analytics
    CREATE TABLE #QuizAnalytics
    (
    	KCId INT,
    	AverageQuizScore NVARCHAR(16),
    	Attempts INT
    )

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        INSERT INTO #QuizAnalytics (KCId, AverageQuizScore, Attempts)
            SELECT KC.KCId, CAST(ROUND(AVG(COALESCE(Score, 0)), 2) AS NVARCHAR(16)), COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[KC] KC ON CI.CourseItemId = KC.CourseItemId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.CourseId = C.CourseId AND LMP.CourseItemId = [KC].CourseItemId
            WHERE C.ParentCourseId = @CourseId
            GROUP BY KC.KCId
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        INSERT INTO #QuizAnalytics (KCId, AverageQuizScore, Attempts)
            SELECT KC.KCId, CAST(ROUND(AVG(COALESCE(Score, 0)), 2) AS NVARCHAR(16)), COUNT(LMP.UserId)
            FROM [MSLCatalog].[Course] C
                INNER JOIN [MSLCatalog].[CourseItems] CI ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
                INNER JOIN [MSLCatalog].[KC] KC ON CI.CourseItemId = KC.CourseItemId
                INNER JOIN [MSLCatalog].[CourseUsers] CU ON C.ParentCourseId = CU.CourseId
                INNER JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = CU.UserId AND LMP.CourseId = C.CourseId AND LMP.CourseItemId = [KC].CourseItemId
            WHERE C.ParentCourseId = @CourseId
            GROUP BY KC.KCId

    SELECT KC.KCId, KC.Title AS QuizName, KC.TotalQuestions, KC.TotalScore, ISNULL(QA.Attempts, 0) AS Attempts,
    CASE
        WHEN QA.Attempts IS NULL THEN 'NOT ATTEMPTED'
        WHEN ((CAST(AverageQuizScore AS FLOAT)/TotalScore)*100> 66.67) THEN 'Easy'
        WHEN ((CAST(AverageQuizScore AS FLOAT)/TotalScore)*100> 33.33) THEN 'Medium'
        ELSE 'Hard'
    END AS QuizDifficulty,
    CASE
        WHEN QA.Attempts IS NULL THEN 'NOT ATTEMPTED'
        ELSE QA.AverageQuizScore
    END AS AverageScore
    FROM [MSLCatalog].[Course] C 
        INNER JOIN [MSLCatalog].[CourseItems] CI ON CI.CourseId = C.CourseID AND CI.IsPublished = 1
        INNER JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = CI.CourseItemId
        LEFT JOIN #QuizAnalytics QA ON QA.KCId = KC.KCId
    WHERE C.ParentCourseId = @CourseId
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetQuizAnalytics TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetQuizAnalytics.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetCourseProgressDetailReportForUser.sql
CREATE PROCEDURE MSLCatalog.spGetCourseProgressDetailReportForUser
    @CourseIdID INT,
	@UserId INT
AS
BEGIN
    --Getting child course with maximum completion percentage for this user
    DECLARE @courseId INT, @courseRegistrationFlow TINYINT
    SELECT TOP 1 @courseId = CCP.CourseId, @courseRegistrationFlow = CCP.CourseRegistrationFlow FROM
       (SELECT C.CourseId, C.CourseRegistrationFlow,
        CASE WHEN (C.NumPublishedLessons + C.NumPublishedKCs) > 0
        THEN
    	    CAST(COUNT(DISTINCT [LMP].LMPId) AS FLOAT) / (C.NumPublishedLessons + C.NumPublishedKCs) * 100
        ELSE
    	    CAST (0 AS FLOAT) END AS [CompletionPercentage]
        FROM MSLCatalog.Course C
            LEFT JOIN MSLCatalog.LearnerModuleProgress LMP
            ON LMP.UserId = @UserId AND C.CourseID = LMP.CourseId
        WHERE C.ParentCourseId = @CourseIdID
        GROUP BY C.CourseID, C.CourseRegistrationFlow, C.NumPublishedLessons, C.NumPublishedKCs) CCP
    ORDER BY CCP.CompletionPercentage DESC

    IF @courseRegistrationFlow IS NOT NULL AND @courseRegistrationFlow = 1
        --Getting data for auto-enrolled courses directly from LMP
        SELECT CI.CourseItemId, COALESCE(KC.KCId, L.LessonId) AS ItemId, CI.DisplayOrder,
	    CAST(CASE WHEN KC.KCId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsKC, LMP.IsComplete, LMP.Score, COALESCE(KC.Title, L.Title) AS Title
        FROM [MSLCatalog].[Course] C
            INNER JOIN [MSLCatalog].[CourseItems] CI
            ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
            LEFT OUTER JOIN MSLCatalog.KC KC
            ON KC.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[Lesson] L
            ON L.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] LMP
            ON LMP.UserId = @UserId AND C.CourseId = LMP.CourseId AND CI.CourseItemId = LMP.CourseItemId
        WHERE C.CourseId = @courseId
        ORDER BY IsKC DESC, CI.DisplayOrder
    ELSE
        --Getting data for self and admin enrolled courses after inner join with CU
        SELECT CI.CourseItemId, COALESCE(KC.KCId, L.LessonId) AS ItemId, CI.DisplayOrder,
	    CAST(CASE WHEN KC.KCId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsKC, LMP.IsComplete, LMP.Score, COALESCE(KC.Title, L.Title) AS Title
        FROM [MSLCatalog].[Course] C
            INNER JOIN [MSLCatalog].[CourseItems] CI
            ON C.CourseID = CI.CourseId AND CI.IsPublished = 1
            INNER JOIN [MSLCatalog].[CourseUsers] CU
            ON C.ParentCourseId = CU.CourseId AND CU.UserId = @UserId
            LEFT OUTER JOIN MSLCatalog.KC KC
            ON KC.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[Lesson] L
            ON L.CourseItemId = CI.CourseItemId
            LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] LMP
            ON LMP.UserId = @UserId AND C.CourseId = LMP.CourseId AND CI.CourseItemId = LMP.CourseItemId
        WHERE C.CourseId = @courseId
        ORDER BY IsKC DESC, CI.DisplayOrder
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCourseProgressDetailReportForUser TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/Analytics/spGetCourseProgressDetailReportForUser.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetCourseUsersProgressForAdmin.sql
CREATE PROCEDURE MSLCatalog.spGetCourseUsersProgressForAdmin
    @courseId INT,
	@adminUserId int,
    @skipRows INT,
    @takeRows INT
AS
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @adminUserId, 'Get Course Learners Progress', 'Course Id', @courseId, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminCourse  @adminUserId, @courseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId
		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	IF OBJECT_ID('tempdb.MSLCatalog.#LearnersResult') IS NOT NULL DROP TABLE #LearnersResult
	CREATE TABLE #LearnersResult
	(
	  ModuleId int, ModuleName nvarchar(max), ParentCourseId int, ContentLanguage int, UserID int,  UserEmail nvarchar(max), UserImage nvarchar(max),CourseCompletionPercentage nvarchar(max), LessonsCompleted int, QuizzesCompleted int,  AverageScore nvarchar(max), CourseCompleted bit, LearnerName nvarchar(max)
	)

	INSERT INTO #LearnersResult exec [MSLCatalog].[spGetLearnersInCourseAnalytics] @courseId, @skipRows, @takeRows, NULL

	-- TODO: This select has SBM specific fields. FUTURE$ Refactor to accomodate selects specific to each deployment.
    SELECT C.CourseID, U.UserID, U.FirstName, U.LastName, U.EmailAddress, C.CourseName, U.CollegeId,
	    ISNULL(LR.LessonsCompleted, 0) AS LessonsCompleted,
		ISNULL(LR.QuizzesCompleted, 0) AS AssessmentsCompleted,
		LR.CourseCompletionPercentage AS ModuleCompletion,
		LR.AverageScore AS AverageScore,
		LCA.CourseEndDatetime As 'CourseEndDateTime',
		U.Phone,
		U.CreateDatetime as 'SiteRegistrationDate',
		LCA.CertificateDate as 'CertificateDate',
		LR.ContentLanguage AS ContentLanguage,
		LR.ParentCourseId AS ParentCourseId
    FROM MSLCatalog.MLXUser U
	INNER JOIN #LearnersResult LR ON U.UserID = LR.UserID
	INNER JOIN MSLCatalog.Course C ON C.CourseID = @courseId
    LEFT OUTER JOIN MSLCatalog.LearnerCourseActivity LCA ON (LCA.UserId = U.UserId and LCA.CourseId = C.CourseID)

	DROP TABLE #LearnersResult

	return 0
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetCourseUsersProgressForAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/Analytics/spGetCourseUsersProgressForAdmin.sql
GO

-- BEGIN MSLCatalog/Tables/Notification.sql
CREATE TABLE [MSLCatalog].[Notification]
(
	[NotificationId] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY,
	[Message] NVARCHAR (4000),
	[CreatedBy] INT NULL DEFAULT -1,
	[OrganizationId] INT NOT NULL,
	[DetailsJSON] NVARCHAR (max),
	[ActionLink] NVARCHAR(2048),
	[Action] TINYINT NOT NULL,
	[Entity] TINYINT NOT NULL,
	[Type] TINYINT NOT NULL,
	[CreateDateTime] datetime NOT NULL DEFAULT (getutcdate()),
	CONSTRAINT [FK1_Notification_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_Notification_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT,  
	CONSTRAINT [JSONFormatting_DetailsJSON]
	CHECK ( ISJSON(DetailsJSON) = NULL OR ISJSON(DetailsJSON)>0 ),
);
GO

/* Non clustered index on Organization for faster querying based on organization */
CREATE NONCLUSTERED INDEX [NCIdx_Notification_OrgId] ON  
 [MSLCatalog].[Notification]([OrganizationId], [NotificationId] ASC);
GO
-- END MSLCatalog/Tables/Notification.sql
GO

-- BEGIN MSLCatalog/Tables/NotificationRecipient.sql
CREATE TABLE [MSLCatalog].[NotificationRecipient]
(
	[NotificationRecipientId] INT IDENTITY (1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[NotificationId] INT NOT NULL,
	[UserId] INT NOT NULL,
	[Status] TINYINT NOT NULL,
	[CreateDateTime] datetime NOT NULL DEFAULT (getutcdate()),
	CONSTRAINT [FK1_NotificationRecipient_NotificationId] FOREIGN KEY ([NotificationId]) REFERENCES [MSLCatalog].[Notification] ([NotificationId]) ON DELETE CASCADE,
	CONSTRAINT [FK2_NotificationRecipient_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,  
	CONSTRAINT [UNIQUE_NotificationId_UserId]
	UNIQUE ([NotificationId], [UserId]),
);
GO

CREATE CLUSTERED INDEX [CIdx_NotificationId_UserId] ON
 [MSLCatalog].[NotificationRecipient]([UserId], [NotificationId] ASC);
GO

/* Non clustered index on User, Status, Notification for faster querying based on userid, status and notificationid */
CREATE NONCLUSTERED INDEX [NonClusteredIdx_User_Status_NotificationRecipient] ON  
 [MSLCatalog].[NotificationRecipient]([UserId], [Status], [NotificationId] ASC)
GO
-- END MSLCatalog/Tables/NotificationRecipient.sql
GO

-- BEGIN MSLCatalog/Triggers/trUpdateCertificateStatusForCourse.sql
CREATE TRIGGER [MSLCatalog].[TR_Course_AfterUpdate] ON [MSLCatalog].[Course] AFTER UPDATE
AS 
BEGIN
	DECLARE @CourseIDs TABLE(
		CourseID int
	)
	INSERT INTO @CourseIDs (CourseID)
	SELECT i.CourseID
		FROM INSERTED i JOIN DELETED d
			ON i.CourseID = d.CourseID
			AND (i.CourseName <> d.CourseName OR i.CertificateStatus <> d.CertificateStatus)
	IF EXISTS (SELECT 1 FROM @CourseIDs)
		BEGIN
			UPDATE [MSLCatalog].[LearnerCourseActivity]
			SET CertificateStatus = 1 
				FROM [MSLCatalog].[LearnerCourseActivity] lca JOIN @CourseIDS courseids
					ON lca.CourseID = courseids.CourseID
		END
END
-- END MSLCatalog/Triggers/trUpdateCertificateStatusForCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateUsersCustomProfileFields.sql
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
-- END MSLCatalog/Stored Procedures/spUpdateUsersCustomProfileFields.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetLearnerEnrollmentsOverTimeForSuperAdmin.sql
/*
This SP gets the cumulative number of unique learners enrolled over time for super admin
*/
CREATE PROCEDURE MSLCatalog.spGetLearnerEnrollmentsOverTimeForSuperAdmin
AS
BEGIN
	SET NOCOUNT ON

	-- Get last updated time to show in analytics view
	DECLARE @lastUpdatedTime DATETIME = GETUTCDATE()
	SELECT @lastUpdatedTime = DATEADD(HOUR, DATEDIFF(HOUR, 0, @lastUpdatedTime) - (DATEPART(HOUR, @lastUpdatedTime) % 6), 0)

	SELECT COUNT(UserID) AS NoOfLearnersEnrolled, CAST(CreateDatetime AS DATE) AS EnrollmentDate
		FROM MSLCatalog.MLXUser
		WHERE UserID > 0 AND ObjectType = 0 AND CreateDatetime < @lastUpdatedTime
		GROUP BY CAST(CreateDatetime AS DATE)
		ORDER BY EnrollmentDate
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnerEnrollmentsOverTimeForSuperAdmin TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/Analytics/spGetLearnerEnrollmentsOverTimeForSuperAdmin.sql
GO

-- BEGIN MSLCatalog/Tables/Taxonomy.sql
CREATE TABLE [MSLCatalog].[Taxonomy]
(
	[TaxonomyId] INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
	[EnumType] NVARCHAR(128) NOT NULL,
	[EnumValue] NVARCHAR(128) NOT NULL,
	[Description] NVARCHAR(1024)
	CONSTRAINT [UNIQUE_EnumType_EnumValue]
	UNIQUE ([EnumType], [EnumValue])
);
GO

/* Non clustered index on EnumType, EnumValue for faster querying based on EnumType and EnumValue */
CREATE NONCLUSTERED INDEX [NonClusteredIdx_EnumType_EnumValue] ON  
 [MSLCatalog].[Taxonomy]([EnumType], [EnumValue] ASC)
GO
-- END MSLCatalog/Tables/Taxonomy.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetRegisteredCourses.sql
/* This sp is to get registered courses for a user with category details and completion percentage of that user in the courses */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredCourses]
	@userId INT,
	@contentLanguage INT
AS
BEGIN
SET NOCOUNT ON
SELECT
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName], 
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [DefaultLanguageCode],
    [Offer].[OfferDesc] AS [OfferDesc], 
    [Offer].[Logo] AS [Logo], 
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description], 
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[CourseRegistrationFlow] AS [CourseRegistrationFlow],
	[Course].[ImportContentType] AS [ImportContentType],
	[Course].[ImportContentURL] AS [ImportContentURL],
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs] = COUNT([LMP].LMPId))
		THEN MAX([LMP].CompletedDate)
	END AS [CourseEndDateTime],
	[Course].[ParentCourseId] AS [ParentCourseId],
	[Course].[ContentLanguage] AS [ContentLanguage],
	-- Calculating completion percentage
	-- If count of courseItmes in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage],
	CAST(([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) AS INT) AS [ChildCount]
    FROM [MSLCatalog].[Offer] AS [Offer]
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Offer].[OfferID] = [OP].[OfferID]
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [OP].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1 AND [Course].[CourseRegistrationFlow] = 1 AND ([Course].[CourseId] = [Course].[ParentCourseId] OR [Course].[ContentLanguage] = @contentLanguage)
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = @userId AND [LMP].[IsComplete] = 1
	GROUP BY [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Offer].[OfferDesc], [Offer].[Logo], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[CourseName], [Course].[CertificateStatus], [Course].[ImportContentURL], [Course].[ImportContentType], [Course].[CourseRegistrationFlow], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ParentCourseId], [Course].[ContentLanguage]
UNION ALL
--Getting non auto-enrolled courses separately
SELECT
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName], 
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [DefaultLanguageCode],
    [Offer].[OfferDesc] AS [OfferDesc], 
    [Offer].[Logo] AS [Logo], 
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description], 
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[CourseRegistrationFlow] AS [CourseRegistrationFlow],
	[Course].[ImportContentType] AS [ImportContentType],
	[Course].[ImportContentURL] AS [ImportContentURL],
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs] = COUNT([LMP].LMPId))
		THEN MAX([LMP].CompletedDate)
	END AS [CourseEndDateTime],
	[Course].[ParentCourseId] AS [ParentCourseId],
	[Course].[ContentLanguage] AS [ContentLanguage],
	-- Calculating completion percentage
	-- If count of courseItmes in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage],
	CAST(([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) AS INT) AS [ChildCount]
    FROM [MSLCatalog].[Offer] AS [Offer]
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Offer].[OfferID] = [OP].[OfferID]
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [OP].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1 AND [Course].[CourseRegistrationFlow] <> 1 AND ([Course].[CourseId] = [Course].[ParentCourseId] OR [Course].[ContentLanguage] = @contentLanguage)
		INNER JOIN [MSLCatalog].[CourseUsers] AS [CU]
			ON [CU].[UserId] = @userId AND ([Course].[ParentCourseId] = [CU].[CourseId])
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = [CU].[UserId] AND [LMP].[IsComplete] = 1
	GROUP BY [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Offer].[OfferDesc], [Offer].[Logo], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[CourseName], [Course].[CertificateStatus], [Course].[ImportContentURL], [Course].[ImportContentType], [Course].[CourseRegistrationFlow], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ParentCourseId], [Course].[ContentLanguage]
ORDER BY [Offer].[OfferName], [Course].[CourseName], [Course].[CourseID]
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetRegisteredCourses.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCheckValidCourseAndUserAccess.sql
CREATE PROCEDURE [MSLCatalog].[spCheckValidCourseAndUserAccess]  
 @courseId INT,  
 @userId INT,  
 @errorCode INT = 0 OUTPUT  
AS  
BEGIN  
 DECLARE @dbCourseId INT, @CourseRegistrationFlow TINYINT, @IsPublished BIT, @dbUserId INT, @EmailAddress NVARCHAR(1024), @RoleTypeBitMask BIGINT  
 SELECT @dbCourseId = CourseID, @CourseRegistrationFlow = CourseRegistrationFlow, @IsPublished = IsPublished FROM MSLCatalog.Course WHERE CourseID = @courseId  
 SELECT @dbUserId = UserID, @RoleTypeBitMask = RoleTypeBitMaskList, @EmailAddress = EmailAddress FROM MSLCatalog.MLXUser WHERE UserID = @userId  
  
 IF @dbCourseId IS NULL  
 BEGIN  
  SET @errorCode = 1310  -- ErrorResourceCode.ErrorCourseNotFound  
  RETURN @errorCode  
 END  
  
 IF @dbUserId IS NULL  
 BEGIN  
  SET @errorCode = 1312  -- ErrorResourceCode.ErrorInvalidUser  
  RETURN @errorCode  
 END  
  
 BEGIN TRY  
 DECLARE @parentCourseId INT  
 SELECT @parentCourseId = ParentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId  
  
 IF ((@IsPublished = 1 AND (@CourseRegistrationFlow = 1 OR EXISTS(SELECT 1 FROM MSLCatalog.CourseUsers WHERE CourseId = @parentCourseId AND UserId = @userId)))  
  OR EXISTS (SELECT 1 FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @EmailAddress AND CourseId = @parentCourseId) OR (@RoleTypeBitMask & 64 = 64)) -- SuperAdmin role bit - 64    
  OR EXISTS (SELECT 1 FROM MSLCatalog.Course WHERE CourseID = @courseID AND OrgID = 1 AND @RoleTypeBitMask & 100 > 0) -- ?Using ?01100100 bitmask filter to check for Course Admin, Category Admin and Super Admin
 BEGIN  
  SET @errorCode = 0  
 END  
 ELSE  
 BEGIN  
  SET @errorCode = 1313  -- ErrorResourceCode.ErrorUserCoursePermissionDenied  
 END  
 END TRY  
 BEGIN CATCH  
  -- Call the procedure to raise the original error.  
  EXEC [MSLCatalog].[spRethrowError];  
  RETURN -1    
 END CATCH   
END  
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCheckValidCourseAndUserAccess] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spCheckValidCourseAndUserAccess.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCheckValidCourseItemAndUserAccess.sql
CREATE PROCEDURE [MSLCatalog].[spCheckValidCourseItemAndUserAccess]
	@itmeId INT,
	@isKC BIT,
	@userId INT
AS
BEGIN
	DECLARE @errorCode INT, @courseItemId INT, @courseId INT

	IF @isKC = 1
	BEGIN
		SELECT @courseId = CI.CourseId, @courseItemId = CI.CourseItemId
		FROM MSLCatalog.CourseItems CI
			INNER JOIN MSLCatalog.KC KC
				ON CI.CourseItemId = KC.CourseItemId
			WHERE KC.KCId = @itmeId AND CI.IsPublished = 1
	END
	ELSE
	BEGIN
		SELECT @courseId = CI.CourseId, @courseItemId = CI.CourseItemId
		FROM MSLCatalog.CourseItems CI
			INNER JOIN MSLCatalog.Lesson L
				ON CI.CourseItemId = L.CourseItemId
			WHERE L.LessonId = @itmeId AND CI.IsPublished = 1
	END

	IF @courseItemId IS NULL
	BEGIN
		SET @errorCode = 1315		-- ErrorResourceCode.ErrorCourseModuleNotFound
	END
	ELSE
	BEGIN
		DECLARE @parentCourseId INT
		SELECT @parentCourseId = C.ParentCourseId FROM MSLCatalog.Course C where CourseID = @courseId

		EXEC MSLCatalog.spCheckValidCourseAndUserAccess @parentCourseId, @userId, @errorCode OUTPUT
	END

	SELECT @errorCode AS ErrorCode, @courseId AS CourseId, @courseItemId AS CourseItemId
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCheckValidCourseItemAndUserAccess] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spCheckValidCourseItemAndUserAccess.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearnerCoursesProgress.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerCoursesProgress]
	@userId INT,
	@courseIds VARCHAR(MAX)
AS 
BEGIN
	BEGIN TRY
		DECLARE @courseIdRow VARCHAR(MAX)

		DECLARE @CourseOuterCursor CURSOR
		SET @CourseOuterCursor = CURSOR FOR
		SELECT Value from MSLCatalog.FnSplit(@courseIds, ',')

		Open @CourseOuterCursor
		Fetch NEXT FROM @CourseOuterCursor INTO @courseIdRow
		WHILE @@FETCH_STATUS = 0
		BEGIN
			exec MSLCatalog.spUpdateLearnerCourseProgress @userId, @courseIdrow
			Fetch NEXT FROM @CourseOuterCursor INTO @courseIdRow
		END
		ClOSE @CourseOuterCursor
		DEALLOCATE @CourseOuterCursor
		RETURN 0
	END TRY
	BEGIN CATCH
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerCoursesProgress] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateLearnerCoursesProgress.sql
GO

-- BEGIN MSLCatalog/Tables/CourseEnrollmentsCompletionsOverTime.sql
 CREATE TABLE [MSLCatalog].[CourseEnrollmentsCompletionsOverTime](
	[CourseEnrollmentsCompletionsOverTimeID] [int] IDENTITY(1,1) NOT NULL,
	[CourseId] [int] NOT NULL,
	[NumOfCourseEnrollments] [bigint] NOT NULL default 0,
	[NumOfCourseCompletions] [bigint] NOT NULL default 0,
	[DateValue] [datetime] NOT NULL default GETUTCDate(),
 CONSTRAINT [XPKCourseEnrollmentsCompletionsOverTime] PRIMARY KEY NONCLUSTERED ([CourseEnrollmentsCompletionsOverTimeID] ASC),
 CONSTRAINT [CIdx_CourseEnrollmentsCompletions_CourseId_DateValue] UNIQUE CLUSTERED ([CourseId],[DateValue])
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseEnrollmentsCompletions_DateValue] ON  
[MSLCatalog].[CourseEnrollmentsCompletionsOverTime] ([DateValue])
GO
-- END MSLCatalog/Tables/CourseEnrollmentsCompletionsOverTime.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetAllUserInfoForCourse.sql
/* This stored procedure will be used to get the the User Id, User Name, Custom Profile Fields, State Name and Group Names of all users and course users based on the input parameters  */
CREATE PROCEDURE [MSLCatalog].[spGetAllUserInfoForCourse]
	@courseId int,
	@skipRows int, 
	@takeRows int,
	@adminContact nvarchar(512) = NULL
AS
BEGIN

SET NOCOUNT ON

CREATE TABLE #TempUsers
(
	UserId INT,
	FirstName NVARCHAR(256),
	LastName NVARCHAR(256),
	EmailAddress NVARCHAR(512),
	StateName NVARCHAR(255),
	CustomProfileFields NVARCHAR (4000),
	IsComplete BIT,
	ObjectType SMALLINT,
	OrganizationId int
)

CREATE CLUSTERED INDEX [CIdx_SU_UserId] ON #TempUsers ([UserId])

INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, StateName, CustomProfileFields, IsComplete, ObjectType, OrganizationId)
SELECT UserID, FirstName, LastName, EmailAddress, StateName, CustomProfileFields, IsComplete, ObjectType, OrganizationId
FROM  MSLCatalog.MLXUser ORDER BY UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY

IF @courseId IS NULL OR @courseId = 0
	BEGIN
	SELECT Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete, STRING_AGG(Grp.GroupName, ';') GroupNames
		FROM #TempUsers Usr
			LEFT JOIN [MSLCatalog].[GroupUser] GUser
				ON Usr.UserID = GUser.UserId
			LEFT JOIN [MSLCatalog].[Group] Grp
				ON GUser.GroupID = Grp.GroupID 
	WHERE Usr.UserID > 0 and Usr.ObjectType = 0
	AND (@adminContact IS NULL OR  (Usr.OrganizationID IN (SELECT OrganizationId FROM [MSLCatalog].[OrganizationAdmins] WHERE AdminEmailId = @adminContact)))
	GROUP BY Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete
	ORDER BY Usr.IsComplete DESC, Usr.FirstName, Usr.LastName ASC 
	END

ELSE
	BEGIN
	SELECT Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete, STRING_AGG(Grp.GroupName, ';') GroupNames
		FROM #TempUsers Usr
			LEFT JOIN [MSLCatalog].[GroupUser] GUser
				ON Usr.UserID = GUser.UserId
			LEFT JOIN [MSLCatalog].[Group] Grp
				ON GUser.GroupID = Grp.GroupID
			JOIN [MSLCatalog].[CourseUsers] CUser
				ON Usr.UserID = CUser.UserId AND CUser.CourseId = @courseId
	GROUP BY Usr.FirstName, Usr.LastName, Usr.EmailAddress, Usr.StateName, Usr.CustomProfileFields, Usr.UserId, Usr.IsComplete
	ORDER BY Usr.IsComplete DESC, Usr.FirstName, Usr.LastName ASC 
	END

END
GO

GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spGetAllUserInfoForCourse] TO [MLXSQLService]
	AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetAllUserInfoForCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetAllQuestionDetailsKCId.sql
CREATE PROCEDURE [MSLCatalog].[spGetAllQuestionDetailsKCId]
	@KCId int
AS
BEGIN
	SELECT Q.QuestionId AS QuestionId, Q.Answer AS Answer
	FROM
	MSLCatalog.KCQuestion as KCQ
	JOIN MSLCatalog.Question as Q
	on KCQ.QuestionId = Q.QuestionId
	AND KCQ.KCId = @KCId
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spGetAllQuestionDetailsKCId] TO [MLXSQLService]
	AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetAllQuestionDetailsKCId.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spInsertMultipleLearnerKCAnswers.sql
CREATE PROCEDURE MSLCatalog.spInsertMultipleLearnerKCAnswers
	@UserId INT, --required
	@CourseId INT, --required
	@ModuleId INT, --required
	@UserAttemptsOverride INT, --required
	@QuestionAnswerJson NVARCHAR(MAX),
	@CorrectlyAnsweredWeights FLOAT,
	@NumberSubmittedAnswers INT,
	@ErrorCode INT OUTPUT,
	@RemainingUserAttempts INT = NULL OUTPUT,
	@BestScore FLOAT = NULL OUTPUT,
	@PrevBestScore FLOAT = NULL OUTPUT,
	@TypeQuiz TINYINT = NULL OUTPUT,
	@isComplete BIT = NULL OUTPUT
AS
BEGIN

	SET NOCOUNT ON

	BEGIN TRY
		IF EXISTS (SELECT 1 FROM MSLCatalog.CourseItems CI JOIN MSLCatalog.KC KC on CI.CourseItemId = KC.CourseItemId WHERE CI.CourseId = @CourseId AND CI.isPublished = 1 AND KC.KCId = @ModuleId)
		BEGIN
			DECLARE
				@idoc INT,
				@courseItemId INT,
				@userAttempts INT = 0,
				@allowedAttempts INT,
				@maxScore FLOAT,
				@maxQuestions INT,
				@maxWeights FLOAT,
				@prevScore FLOAT = 0,
				@score FLOAT,
				@QuizType TINYINT,
				@PassingPercent TINYINT,
				@doNotUpdate BIT = 0

			SELECT @courseItemId = CourseItemId, @allowedAttempts = KC.NumOfAttempts, @maxScore = TotalScore, @maxQuestions = TotalQuestions, @QuizType = KC.QuizType, @PassingPercent = KC.PassingPercent FROM MSLCatalog.KC WHERE KCId = @ModuleId
			SELECT @maxWeights = SUM(Weightage) FROM MSLCatalog.Question q JOIN MSLCatalog.KCQuestion kq ON q.QuestionId = kq.QuestionId AND kq.KCId = @ModuleId
			SELECT @userAttempts = ISNULL(UserAttempts, 0), @prevScore = ISNULL(Score, 0) FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId
			
			-- Set Quiz Type
			SET @TypeQuiz = @QuizType
			SET @PrevBestScore = @prevScore

			IF @userAttempts >= @allowedAttempts OR @UserAttemptsOverride > @allowedAttempts
			BEGIN
				SET @RemainingUserAttempts = 0
				SET @BestScore = @prevScore
				SET @ErrorCode = 1353
				RETURN @ErrorCode
			END

			--Check previous score for exam
			IF (EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId))
			BEGIN
								
				SET @score = ROUND(@CorrectlyAnsweredWeights * @maxScore / @maxWeights, 1)
				SET @score = IIF(@score > @maxScore, @maxScore, @score)

				-- Set Best Score for exam
				SET @BestScore = IIF(@score > @prevScore, @score, @prevScore)
				
				IF (@score < @prevScore)
					SET @doNotUpdate = 1
			END

			IF @doNotUpdate = 0
			BEGIN
				DECLARE @Answer NVARCHAR(1000),
						@CorrectAnswer NVARCHAR(255),
						@QuestionId INT,
						@IsCorrect BIT

				--Update Learner progress for this user on this assessment
							
				IF EXISTS (SELECT 1 FROM MSLCatalog.LearnerAssessmentResponses WHERE UserId = @UserId AND CourseId = @CourseId AND ModuleId = @ModuleId)
				BEGIN
					UPDATE MSLCatalog.LearnerAssessmentResponses
					SET Answer = @QuestionAnswerJson
					WHERE UserId = @UserId AND CourseId = @CourseId AND ModuleId = @ModuleId
				END
				ELSE
				BEGIN
					INSERT MSLCatalog.LearnerAssessmentResponses(UserId, CourseId, ModuleId, Answer)
					VALUES (@UserId, @CourseId, @ModuleId, @QuestionAnswerJson);
				END			

				SET @score = ROUND(@CorrectlyAnsweredWeights * @maxScore / @maxWeights, 1)
				SET @score = IIF(@score > @maxScore, @maxScore, @score)

				--Best score will be same as score in case of quiz as well as in the scenario when an update happens for exam
				SET @BestScore = @score

				IF @QuizType = 1
					SET @isComplete = IIF(@score >= @PassingPercent, 1, 0)
				ELSE
					SET @isComplete = 1

				--Update learner module activity progress
				EXEC MSLCatalog.spUpdateLearnerModuleActivityProgress @userId, @courseId, @courseItemId, @score, @isComplete, @ErrorCode OUT

				--Update learner course progress
				EXEC MSLCatalog.spUpdateLearnerCourseProgress @userId, @courseId
			END
			ELSE
			BEGIN
				SET @isComplete = 0
			END

			IF @UserAttemptsOverride = -1
			BEGIN
				UPDATE MSLCatalog.LearnerModuleProgress SET UserAttempts = @userAttempts + 1 WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @courseItemId
				SET @RemainingUserAttempts = @allowedAttempts - @userAttempts - 1
			END
			ELSE
			BEGIN
				UPDATE MSLCatalog.LearnerModuleProgress SET UserAttempts = @UserAttemptsOverride WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @courseItemId
				SET @RemainingUserAttempts = @allowedAttempts - @UserAttemptsOverride
			END
		END
		ELSE
		BEGIN
			SET @ErrorCode = 1315
			SET @RemainingUserAttempts = -1
			SET @BestScore = -1
		END

		RETURN @ErrorCode
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT>0
		ROLLBACK TRANSACTION

		 DROP TABLE IF EXISTS #TEMP_TABLE

		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
				
		SET @ErrorCode = 1355
		SET @RemainingUserAttempts = null
		SET @BestScore = null
		SET @TypeQuiz = null
		RETURN @ErrorCode
	END CATCH 
END;
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spInsertMultipleLearnerKCAnswers] TO [MLXSQLService]
	AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spInsertMultipleLearnerKCAnswers.sql
GO

-- BEGIN MSLCatalog/Tables/UserStatus.sql
CREATE TABLE [MSLCatalog].[UserStatus]
(
	[UserId]	INT			NOT NULL PRIMARY KEY, 
    [Status]	TINYINT		NOT NULL,
	[TenantId]  NVARCHAR (256) NULL,
	CONSTRAINT [FK1_UserStatus_MLXUser] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE CASCADE
)

-- END MSLCatalog/Tables/UserStatus.sql
GO

-- BEGIN MSLCatalog/Tables/GroupMapping.sql
CREATE TABLE [MSLCatalog].[GroupMapping]
(
	[GroupId]	INT				NOT NULL PRIMARY KEY, 
    [ObjectId]	NVARCHAR (256)	NOT NULL, 
	[TenantId]  NVARCHAR (256)  NULL,
    [Status]	TINYINT			NOT NULL,
	CONSTRAINT [FK1_GroupMapping_Group] FOREIGN KEY ([GroupId]) REFERENCES [MSLCatalog].[Group] ([GroupId]) ON DELETE CASCADE,  
	CONSTRAINT [UNIQUE_GroupMapping_ObjectId] UNIQUE ([ObjectId])
)

-- END MSLCatalog/Tables/GroupMapping.sql
GO

-- BEGIN MSLCatalog/Tables/Tenant.sql
CREATE TABLE [MSLCatalog].[Tenant]
(
	[TenantId]  			   NVARCHAR (256) NOT NULL PRIMARY KEY, 
	[OrgId]					   INT 			  NOT NULL,
	[CreateDatetime]           DATETIME       NOT NULL DEFAULT GETUTCDATE(),
    [ChangeDatetime]           DATETIME       NOT NULL DEFAULT GETUTCDATE(),
    [CreatedBy]                INT 			  NOT NULL DEFAULT -1,
    [UpdatedBy]                INT			  NOT NULL DEFAULT -1,
	CONSTRAINT [FK_Tenant_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE CASCADE
)

-- END MSLCatalog/Tables/Tenant.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCreateGroupWithMappingGroup.sql
/* This sp is used to create a group with a mapping group entry in GroupMapping table
(Currently it is used for Azure AD Teams Groups) Also the creator user is added as admin for that group.*/
CREATE PROCEDURE [MSLCatalog].[spCreateGroupWithMappingGroup]
	@groupName nvarchar(255),
	@groupDescription nvarchar(255),
	@objectId NVARCHAR(255),
	@tenantId NVARCHAR(255),
	@groupType tinyint,
	@byUserId int,
	@orgId INT,
	@groupId int OUT
AS
BEGIN

SET NOCOUNT ON

BEGIN TRY
	SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
	BEGIN TRANSACTION
	SET @groupId = ISNULL((SELECT GroupId FROM MSLCatalog.GroupMapping WHERE ObjectId = @objectId), 0)

	IF @groupId = 0
	BEGIN
		INSERT INTO [MSLCatalog].[Group] (GroupName, Description, OrgId, CreatedBy, GroupType)
		VALUES (@groupName, @groupDescription, @orgId, @byUserId, @groupType)

		SET @groupId = @@IDENTITY

		INSERT INTO [MSLCatalog].[GroupMapping] (GroupId, ObjectId, TenantId, Status)
		VALUES (@groupId, @objectId, @tenantId, 0) -- Status = 0 means NotProcessed
	END
	COMMIT TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM [MSLCatalog].[GroupAdmin] WHERE GroupId = @groupId AND AdminId = @byUserId)
	BEGIN
		INSERT INTO [MSLCatalog].[GroupAdmin] (GroupId, AdminId)
		VALUES (@groupId, @byUserId)

		UPDATE MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 16 where UserID = @byUserId
	END
END TRY

BEGIN CATCH
	IF @@TRANCOUNT>0
		ROLLBACK TRANSACTION
	-- Call the procedure to raise the original error.
	EXEC MSLCatalog.spRethrowError;

	RETURN -1		
END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCreateGroupWithMappingGroup] TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spCreateGroupWithMappingGroup.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUserToGroups.sql
/* This SP is used to add user to multiple groups, it maps user to groups and also maps user to courses associated with groups*/
CREATE PROCEDURE [MSLCatalog].[spAddUserToGroups]
	@LoggedInId int, 
	@GroupIdsList VARCHAR(max),
	@UserId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add User To Groups', 'GroupIdsToBeAdded', @GroupIdsList, 'UserId', @UserId, null, null, null, @LogId OUT

	DECLARE @GroupId_Table TABLE  (GROUP_ID INT) 
	INSERT INTO @GroupId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@GroupIdsList, ',')

	--Inserting User Group mapping
	insert into [MSLCatalog].[GroupUser](GroupID, UserId, CreatedBy)
	select GIT.GROUP_ID, @userId, @LoggedInId
	from
	@GroupId_Table GIT left join [MSLCatalog].[GroupUser] GU
	on GIT.GROUP_ID = GU.GroupId and GU.UserId = @UserId
	where GU.GroupID is null and GU.UserId is null

	--Inserting Course User mapping
	insert into [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
	select distinct(CG.CourseId), @UserId, GETUTCDATE()
	from
	@GroupId_Table GIT 
	join [MSLCatalog].[CourseGroup] CG 
	on GIT.GROUP_ID = CG.GroupID
	join [MSLCatalog].[Course] C
	on CG.CourseId = C.CourseID and C.CourseRegistrationFlow <> 1
	left join [MSLCatalog].[CourseUsers] CU
	on CG.CourseId = CU.CourseId and CU.UserId = @UserId
	where CU.UserId is null and CU.CourseId is null

	--Inserting Learning Path User mapping
	INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
	SELECT LPGA.LearningPathId, @UserId, 0
	FROM
	@GroupId_Table GIT 
	JOIN [MSLCatalog].[LearningPathGroupAssignment] LPGA
	ON GIT.GROUP_ID = LPGA.GroupID
	LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
	ON LPGA.LearningPathId = LPUA.LearningPathId AND LPUA.UserId = @UserId
	WHERE LPUA.UserId IS NULL AND LPUA.LearningPathId IS NULL

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		
		-- Call the procedure to raise the original error.
	    ROLLBACK TRANSACTION; 
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUserToGroups] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddUserToGroups.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearnerModuleProgress.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateLearnerModuleProgress]
	@UserId INT,
	@CourseId INT,
	@CourseItemId INT,
	@IsComplete BIT,
	@VideoProgressDuration INT,
	@Score FLOAT,
	@Metadata nvarchar(MAX),
	@updateLCA BIT OUTPUT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
		IF EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseId AND CourseItemId = @CourseItemId)
		BEGIN
			IF @IsComplete = 1
			BEGIN
				IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @CourseItemId AND IsComplete = 1 AND Score >= @Score)
				BEGIN
					UPDATE [MSLCatalog].[LearnerModuleProgress] 
						SET [IsComplete] = @IsComplete,
							[CompletedDate] = GETUTCDATE(),
							[VideoProgressDuration] = @VideoProgressDuration,
							[Score] = @Score,
							[Metadata] = @Metadata
						WHERE UserID = @UserId AND CourseID = @CourseId and CourseItemId = @CourseItemId
				
					SET @updateLCA = 1 
				END
			END
			ELSE --if @IsComplete = 0
			BEGIN
				UPDATE [MSLCatalog].[LearnerModuleProgress] 
					SET [VideoProgressDuration] = @VideoProgressDuration,
					[Metadata] = @Metadata
					WHERE UserID = @UserId AND CourseID = @CourseId AND CourseItemId = @CourseItemId
			END
		END
		ELSE
		BEGIN
			INSERT mslcatalog.LearnerModuleProgress (
				UserId,
				CourseId,
				CourseItemId,
				IsComplete,
				VideoProgressDuration,
				Score,
				Metadata,
				CompletedDate)
			VALUES
				(@UserId
				,@CourseId
				,@CourseItemId
				,@IsComplete
				,@VideoProgressDuration
				,@Score
				,@Metadata
				,CASE WHEN @IsComplete = 1 THEN GETUTCDATE() END)
			
			SET @updateLCA = 1 
		END
		COMMIT
		RETURN 0
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		RETURN -1
	END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearnerModuleProgress] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spUpdateLearnerModuleProgress.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetUsersByContact.sql
/*The SP takes as input a string of concatenated user contacts and returns the list of corresponding user objects. Useful when fetching users in BULK.*/
CREATE PROCEDURE [MSLCatalog].[spGetUsersByContact]
	@UserContactsToBeAdded nvarchar(max)
AS 
BEGIN
                
DECLARE @UserContact_Table TABLE (user_contact nvarchar(max)) 

INSERT INTO @UserContact_Table
SELECT Value FROM MSLCatalog.FnSplit(@UserContactsToBeAdded, ',')


select [UserID], [EmailAddress], [CustomProfileFields]
from [MSLCatalog].[MLXUser] as usertbl inner join
@UserContact_Table AS UU on usertbl.EmailAddress = UU.user_contact and usertbl.isActive = 1
END;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetUsersByContact] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spGetUsersByContact.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddOrUpdateUsers.sql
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
-- END MSLCatalog/Stored Procedures/spAddOrUpdateUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetAverageGroupCompletionPercentageForCourse.sql
/* This stored procedure will be used to get Average Group Completion.*/
CREATE PROCEDURE [MSLCatalog].[spGetAverageGroupCompletionPercentageForCourse]
	@groupId INT,
	@courseId INT,
	@AverageGroupCompletion FLOAT output

AS
BEGIN
SET NOCOUNT ON

SET @AverageGroupCompletion = (SELECT ROUND((CASE WHEN COUNT(GU.UserId)= 0 THEN 0 
			ELSE CAST(COUNT(LCA.UserID) AS float) / COUNT(GU.UserId) END) * 100, 2)
           FROM       MSLCatalog.GroupUser GU 
           INNER JOIN MSLCatalog.MLXUser MU 
           ON         GU.UserId = MU.UserID AND GroupID = @groupId
		   LEFT JOIN MSLCatalog.LearnerCourseActivity LCA
		   ON		  MU.UserID = LCA.UserID and LCA.CourseID = @courseId and LCA.CompletionStatus =1)
		   
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetAverageGroupCompletionPercentageForCourse] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetAverageGroupCompletionPercentageForCourse.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetLearnerPerformanceGridForGroupInCourseWithSearch.sql
/* This stored procedure will be used to get/search the the User Ids, User names, Extended Profile, Number Of Courses Completed, Number of Certificates Received, Avg Quiz Score and Course Completion Percentage for each user in a group considering ONLY the courses mapped to specific group in batches */
CREATE PROCEDURE [MSLCatalog].[spGetLearnerPerformanceGridForGroupInCourseWithSearch]
	@groupId INT,
	@courseId INT,
    @skipRows INT,
    @takeRows INT,
	@searchTerm NVARCHAR(100)
AS
BEGIN
SET NOCOUNT ON

-- Creating TEMP table with required columns from MLXUsers table
CREATE TABLE #SearchedUsers
(
	UserId INT,
	FirstName NVARCHAR(256),
	LastName NVARCHAR(256),
	EmailAddress NVARCHAR(512),
	ProfilePicUrl NVARCHAR(2048),
	CustomProfileFields NVARCHAR (4000)
)

CREATE CLUSTERED INDEX [CIdx_SU_UserId] ON #SearchedUsers ([UserId])

IF (@searchTerm IS NULL OR @searchTerm = '')
	-- Populating #SearchedUsers TEMP table with paginated user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER JOIN MSLCatalog.MLXUser MU
				ON GU.UserId = MU.UserID AND GU.GroupID = @groupId
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
ELSE
BEGIN
	DECLARE @searchTermWithContains NVARCHAR(104) = '%' + @searchTerm + '%'
	-- Populating #SearchedUsers TEMP table with searched user data from MLXUsers table
	INSERT INTO #SearchedUsers (UserId, FirstName, LastName, EmailAddress, ProfilePicUrl, CustomProfileFields)
		SELECT MU.UserId, MU.FirstName, MU.LastName, MU.EmailAddress, MU.ProfilePicUrl, MU.CustomProfileFields
			FROM MSLCatalog.GroupUser GU
			INNER LOOP JOIN MSLCatalog.MLXUser MU
				ON GroupID = @groupId AND GU.UserId = MU.UserID
			WHERE (MU.FirstName LIKE @searchTermWithContains
				OR MU.LastName LIKE @searchTermWithContains
				OR MU.EmailAddress LIKE @searchTermWithContains
				OR (MU.FirstName +  ' ' + MU.LastName) LIKE @searchTermWithContains)
			ORDER BY GU.UserId OFFSET @skipRows ROWS FETCH NEXT @takeRows ROWS ONLY
END

-- calculating the number of courseItems in specified Course.
DECLARE @totalCourseItemInCourse INT = (SELECT COUNT(CourseItemId) FROM [MSLCatalog].[CourseItems] WHERE CourseId = @courseId AND IsPublished = 1);

;WITH CTE AS (
	SELECT SU.UserId AS UserId,
	CASE
		WHEN COUNT(KC.KCId) = 0 THEN 0
		ELSE SUM(LMP.Score) / COUNT(KC.KCId)
	END AS AvgQuizScore,
	SUM(CAST(LMP.IsComplete AS INT)) AS CourseModuleCompleted,
	CASE
		WHEN @totalCourseItemInCourse > 0 THEN SUM(CAST(LMP.IsComplete AS FLOAT)) / @totalCourseItemInCourse * 100
		ELSE CAST(0 AS FLOAT)
	END AS CourseCompletionPercentage,
	CASE
		WHEN SUM(CAST(LMP.IsComplete AS INT)) = @totalCourseItemInCourse THEN MAX(LMP.CompletedDate)
	END AS CourseEndDatetime
	FROM #SearchedUsers SU
		LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP ON LMP.UserId = SU.UserId AND LMP.CourseId = @courseId
		LEFT JOIN [MSLCatalog].[KC] KC ON KC.CourseItemId = LMP.CourseItemId
	GROUP BY SU.UserId)
	
SELECT SU.UserId, SU.FirstName, SU.LastName, SU.EmailAddress, SU.ProfilePicUrl, SU.CustomProfileFields,
	ROUND(CTE.AvgQuizScore, 2) AS AvgQuizScore,
	CTE.CourseModuleCompleted AS CourseModuleCompleted,
	ROUND(CTE.CourseCompletionPercentage, 2) AS CourseCompletionPercentage,
	CTE.CourseEndDatetime AS CourseEndDatetime,
	@totalCourseItemInCourse AS TotalCourseItemInCourse
	FROM #SearchedUsers AS SU
	INNER JOIN CTE ON SU.UserId = CTE.UserId
	ORDER BY SU.FirstName, SU.LastName
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearnerPerformanceGridForGroupInCourseWithSearch] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/Analytics/spGetLearnerPerformanceGridForGroupInCourseWithSearch.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spImportNotificationRecipients.sql
/* This SP is used to insert XML input notification recipients data to database*/
CREATE PROCEDURE [MSLCatalog].[spImportNotificationRecipients]
	@input XML
AS 
BEGIN
	BEGIN TRY
	insert into [MSLCatalog].[NotificationRecipient] (Notificationid, UserId, Status, CreateDateTime)
	SELECT
	Users.value('(NotificationId)[1]', 'int'),
	Users.value('(UserId)[1]', 'int'),
	Users.value('(Status)[1]', 'tinyint') ,
	Users.value('(CreateDateTime)[1]', 'datetime') 
	FROM
	@input.nodes('/ArrayOfNotificationRecipientEntity/NotificationRecipientEntity') as Import(Users)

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
    ON OBJECT::[MSLCatalog].[spImportNotificationRecipients] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spImportNotificationRecipients.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spMarkLearnerCertificateDirty.sql
/*
The reason to make an SP for this is that Bulk update queries through Entity Framework using Linq query is very non performant.
*/
CREATE PROCEDURE [MSLCatalog].[spMarkLearnerCertificateDirty]
AS
BEGIN
	-- Mark Certificate Status as dirty (i.e. value 1) for which it is not dirty already (i.e. value 0)
	UPDATE MSLCatalog.LearnerCourseActivity
		SET CertificateStatus = 1
	WHERE CertificateStatus = 0

	RETURN 0
END

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spMarkLearnerCertificateDirty] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spMarkLearnerCertificateDirty.sql
GO

-- BEGIN MSLCatalog/Views/CKBSearchIndex.sql
CREATE VIEW [MSLCatalog].[CKBSearchIndex]
	AS
SELECT l.CourseItemId, LessonId, Title, FileType,
CASE
	WHEN FileType = 'ExternalLink' THEN ''
	WHEN CHARINDEX('?', DownloadUrl) = 0 THEN DownloadUrl
	ELSE SUBSTRING(DownloadUrl, 0, CHARINDEX('?', DownloadUrl))
END AS LessonDownloadUrl, 
ThumbnailUrl AS LessonThumbnailUrl,
CASE 
	WHEN CHARINDEX('?', CourseIconFileURL) = 0 THEN CourseIconFileURL
	ELSE SUBSTRING(CourseIconFileURL, 0, CHARINDEX('?', CourseIconFileURL))
END AS CourseThumbnailUrl,
CASE 
	WHEN Tags IS NULL OR TRIM(Tags) = '' THEN '[]' 
	ELSE CONCAT('["', REPLACE(STRING_ESCAPE(Tags, 'json'), ',', '","'), '"]')
END AS Tags,
CASE
	WHEN l.RowVersion >= c.RowVersion AND l.RowVersion >= o.RowVersion THEN l.RowVersion
	WHEN c.RowVersion >= l.RowVersion AND c.RowVersion >= o.RowVersion THEN c.RowVersion
	ELSE o.RowVersion
END AS RowVersion,
c.CourseId, c.CourseName, c.Description as CourseDescription,
o.OfferID as CategoryId, OfferName as CategoryName
FROM MSLCatalog.Lesson l
INNER JOIN MSLCatalog.CourseItems ci ON l.CourseItemId = ci.CourseItemId
INNER JOIN MSLCatalog.Course c on ci.CourseId = c.CourseID
INNER JOIN MSLCatalog.OfferProduct op on c.CourseID = op.CourseID
INNER JOIN MSLCatalog.Offer o on o.OfferID = op.OfferID
WHERE ci.IsPublished = 1

-- END MSLCatalog/Views/CKBSearchIndex.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUpdateUser.sql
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
-- END MSLCatalog/Stored Procedures/spAddUpdateUser.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRelativeContentUrlMigration.sql
CREATE PROCEDURE MSLCatalog.spRelativeContentUrlMigration
	@oldContentEndpointPlaceholder NVARCHAR(2048),
	@newContentEndpointPlaceholder NVARCHAR(2048)
AS
BEGIN
	UPDATE MSLCatalog.Course
	SET CourseIconFileURL = REPLACE(CourseIconFileURL, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.LearnerCourseActivity
	SET CertificateUrl = REPLACE(CertificateUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Lesson
	SET Url = REPLACE(Url, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
	    DownloadUrl = REPLACE(DownloadUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		ThumbnailUrl = REPLACE(ThumbnailUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		VideoTextTracks = REPLACE(VideoTextTracks, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.MLXUser
	SET ProfilePicUrl = REPLACE(ProfilePicUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Notification
	SET DetailsJSON = REPLACE(DetailsJSON, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Offer
	SET Logo = REPLACE(Logo, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.OrganizationConfig
	SET Settings = REPLACE(Settings, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Question
	SET QuestionContent = REPLACE(CONVERT(NVARCHAR(MAX), QuestionContent), @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		AnswerOptions = REPLACE(CONVERT(NVARCHAR(MAX), AnswerOptions), @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRelativeContentUrlMigration TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spRelativeContentUrlMigration.sql
GO

-- BEGIN MSLCatalog/Tables/CertificateTemplates.sql
CREATE TABLE [MSLCatalog].[CertificateTemplates]
(
	[TemplateId]            INT                 NOT NULL IDENTITY(1, 1),
    [Name]                  NVARCHAR(256)       NOT NULL, 
    [TemplateUrl]           NVARCHAR(2048)      NOT NULL, 
    [Language]              NVARCHAR(256)        NOT NULL,
    [CreateDatetime]        DATETIME            NOT NULL DEFAULT GETUTCDATE(), 
    [ChangeDatetime]        DATETIME            NOT NULL DEFAULT GETUTCDATE(),

    [TemplateString]        NVARCHAR(4000)      NULL, 
    [UseTemplateString]     BIT                 NOT NULL  DEFAULT 0,
    CONSTRAINT [PK_CertificateTemplate] PRIMARY KEY ([TemplateId] ASC),
    CONSTRAINT [UNIQUE_TemplateName] UNIQUE ([Name])
);
GO

-- END MSLCatalog/Tables/CertificateTemplates.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddUpdateCertificateTemplate.sql
CREATE PROCEDURE [MSLCatalog].[spAddUpdateCertificateTemplate]		
	@name nvarchar(256),
	@templateUrl nvarchar(2048),
	@language nvarchar(50),
	@templateString nvarchar(4000),
	@useTemplateString bit,
	@errorCode int = 0 OUTPUT,
	@templateId int = -1 OUTPUT	
AS
BEGIN
	BEGIN TRY
		SET NOCOUNT ON
	
		-- Audit log
		DECLARE @auditlogId int;
		EXEC MSLCatalog.spAddAuditLog -1, 'Add/Update Certificate Template', 'Template Name', @name, 'Template Url', @templateUrl, null, null, null, @auditlogId out;

		IF @templateId != -1
		BEGIN
			
			-- Check if template with specified templateId exists
			-- Break if not found
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @templateId)
			BEGIN
				SET @errorCode = 1419; -- ErrorResourceCode.ErrorCertificateTemplateNotFound
				RETURN
			END

			-- Check if template name is unique among all other templates.
			-- This check is required since we are making a full update.
			-- If request payload has same name as before, the expected behaviour is to update it and not throw unique key violation
			-- Hence check if the name is existing in any other template aside from the current referenced one
			IF EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE Name = @name AND TemplateId != @templateId)
			BEGIN
				SET @errorCode = 1418 -- ErrorResourceCode.ErrorUniqueTemplateNameViolation
				RETURN
			END

			UPDATE MSLCatalog.CertificateTemplates SET
				Name = @name,
				TemplateUrl = @templateUrl,
				Language = @language,
				TemplateString = @templateString,
				UseTemplateString = @useTemplateString
			WHERE 
				TemplateId = @templateId;
		END

		ELSE
		BEGIN

			-- Check if template name is unique
			IF EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE Name = @name)
			BEGIN
				SET @errorCode = 1418 -- ErrorResourceCode.ErrorUniqueTemplateNameViolation
				RETURN
			END

			INSERT MSLCatalog.CertificateTemplates
				(Name, TemplateUrl, Language, TemplateString, UseTemplateString)
			VALUES
				(@name, @templateUrl, @language, @templateString, @useTemplateString);

			SELECT @templateId = @@IDENTITY;
		END

		SET @errorCode = 0;

	END TRY

	BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

			        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
	
	END CATCH
END;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddUpdateCertificateTemplate] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddUpdateCertificateTemplate.sql
GO

-- BEGIN MSLCatalog/Tables/LearningPath.sql
CREATE TABLE [MSLCatalog].[LearningPath] (
    [LearningPathID]            INT        IDENTITY (1, 1) NOT NULL,
    [Name]            			NVARCHAR(255) NULL,
    [Description]     			NVARCHAR(1024) NULL,
	[LocalizedNames]            NVARCHAR(MAX) NULL,
	[LocalizedDescriptions]     NVARCHAR(MAX) NULL,
	[DefaultLanguageCode]       NVARCHAR(32) NULL,
    [IconFileURL]         		NVARCHAR(1024) NULL,
    [OrderRestrictionEnabled]	BIT NOT NULL DEFAULT 0,
	[CertificateStatus] 		TINYINT NOT NULL DEFAULT 0,
	[CertificateTemplateId]		INT	CONSTRAINT [DEFAULT_VALUE_LEARNINGPATH_CERTIFICATE_TEMPLATE_ID] DEFAULT ((0)) NOT NULL,
	[LocalizedCertificateTemplateIds] NVARCHAR(MAX) NULL,
	[OrgId]						INT CONSTRAINT [DEFAULT_VALUE_LEARNINGPATH_ORG_ID] DEFAULT ((1)) NOT NULL,
	[EnrollmentType]			BIT	NOT NULL DEFAULT 0,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPath] PRIMARY KEY CLUSTERED ([LearningPathID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPath_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT, 
	CONSTRAINT [FK_MLXUser_LearningPath_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_LearningPath_CertificateTemplate] FOREIGN KEY ([CertificateTemplateId]) REFERENCES [MSLCatalog].[CertificateTemplates] ([TemplateId]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_LearningPath_Organization] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);

GO
-- END MSLCatalog/Tables/LearningPath.sql
GO

-- BEGIN MSLCatalog/Tables/LearningPathCourseMap.sql
CREATE TABLE [MSLCatalog].[LearningPathCourseMap] (
    [LearningPathCourseMapID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [CourseID]         			INT NOT NULL,
	[DisplayOrder]				INT NOT NULL,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CreatedBy]                 INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathCourseMap] PRIMARY KEY CLUSTERED ([LearningPathCourseMapID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT, 
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_Updated_By] FOREIGN KEY ([UpdatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]),
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_LearningPathCourseMap_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathCourseMap_LearningPathId_CourseId] ON  
[MSLCatalog].[LearningPathCourseMap] ([LearningPathID], [CourseId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathCourseMap_CourseId] ON  
[MSLCatalog].[LearningPathCourseMap] ([CourseId])
GO

-- END MSLCatalog/Tables/LearningPathCourseMap.sql
GO

-- BEGIN MSLCatalog/Tables/LearningPathGroupAssignment.sql
CREATE TABLE [MSLCatalog].[LearningPathGroupAssignment] (
    [LearningPathGroupMapID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [GroupID]         			INT NOT NULL,	
	[AddedDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [AddedBy]                 INT      DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathGroupAssignment] PRIMARY KEY CLUSTERED ([LearningPathGroupMapID] ASC),
	CONSTRAINT [FK_MLXUser_LearningPathGroupMap_Addeded_By] FOREIGN KEY ([AddedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT,
	CONSTRAINT [FK_MLXUser_LearningPathGroupMap_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_Group_LearningPathGroupMap_CourseID] FOREIGN KEY ([GroupID]) REFERENCES [MSLCatalog].[Group] ([GroupID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathGroupMap_GroupId_LearningPathId] ON  
[MSLCatalog].[LearningPathGroupAssignment] ([GroupId], [LearningPathID])
GO

-- END MSLCatalog/Tables/LearningPathGroupAssignment.sql
GO

-- BEGIN MSLCatalog/Tables/LearningPathUserActivity.sql
CREATE TABLE [MSLCatalog].[LearningPathUserActivity] (
    [LearningPathUserActivityID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]          	INT NOT NULL,
    [UserID]         			INT NOT NULL,
    [CompletionStatus]			TINYINT NOT NULL DEFAULT(0),
	[CompletionDate]			DATETIME DEFAULT NULL,
	[CreateDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [ChangeDatetime]            DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [CertificateUrl]            NVARCHAR(2048) NULL, 
    [CertificateStatus] TINYINT NOT NULL DEFAULT (0),
	CONSTRAINT [XPKLearningPathUserActivity] PRIMARY KEY NONCLUSTERED ([LearningPathUserActivityID] ASC),
	CONSTRAINT [FK_LearningPath_LearningPathUserActivity_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_LearningPathUserActivity_CourseID] FOREIGN KEY ([UserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO

CREATE CLUSTERED INDEX [CIdx_LearningPathUserActivity_LearningPathId_UserId] ON  
[MSLCatalog].[LearningPathUserActivity] ([UserId], [LearningPathID])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_UserId] ON  
[MSLCatalog].[LearningPathUserActivity] ([UserId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_CompletionStatus] ON  
[MSLCatalog].[LearningPathUserActivity] ([CompletionStatus])
GO

CREATE NONCLUSTERED INDEX [NCIdx_LearningPathUserActivity_CertificateStatus] ON  
[MSLCatalog].[LearningPathUserActivity] ([CertificateStatus])
GO
-- END MSLCatalog/Tables/LearningPathUserActivity.sql
GO

-- BEGIN MSLCatalog/Tables/LearningPathAdmin.sql
CREATE TABLE [MSLCatalog].[LearningPathAdmin] (
    [LearningPathAdminID]   INT IDENTITY (1, 1) NOT NULL,
    [LearningPathID]        INT NOT NULL,
    [AdminUserID]         	INT NOT NULL,
    [AddedDateTime]         DATETIME DEFAULT GETUTCDATE() NOT NULL,
    [AddedBy]               INT DEFAULT (-1) NOT NULL,
	CONSTRAINT [XPKLearningPathAdmin] PRIMARY KEY CLUSTERED ([LearningPathAdminID] ASC),
	CONSTRAINT [FK_LearningPath_LearningPathAdmin_LearningPathID] FOREIGN KEY ([LearningPathID]) REFERENCES [MSLCatalog].[LearningPath] ([LearningPathID]) ON DELETE CASCADE,
	CONSTRAINT [FK_LearningPath_LearningPathAdmin_AdminUserID] FOREIGN KEY ([AdminUserID]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO
-- END MSLCatalog/Tables/LearningPathAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddDivisionAdmin.sql
CREATE PROCEDURE [MSLCatalog].[spAddDivisionAdmin]
	@currentUserId INT,
	@adminContact NVARCHAR(512),
	@orgIds NVARCHAR(MAX),
	@errorCode INT = 0 OUT
AS
BEGIN
	SET NOCOUNT ON

	-- add org ids to temporary table for set logic
	DECLARE @OrgIdTable TABLE (OrgId INT)
	INSERT INTO @OrgIdTable
	SELECT CAST(Value AS INT) FROM MSLCatalog.FnSplit(@orgIds, ',')

	BEGIN TRY

		-- audit the attempt
		DECLARE @LogId INT
		EXEC MSLCatalog.spAddAuditLog @currentUserId, 'Add [ORG] Admin', 'Admin Contact', @adminContact, 'orgIds', @orgIds, null, null, null, @LogId OUT

		-- create user record and update if user exists
		DECLARE @adminId INT
		EXEC MSLCatalog.spAddUpdateUser @adminContact, null, null, null, '', 1, 0, @adminId OUT

		BEGIN TRANSACTION
			
			-- add records to organization admin table (if mapping doesn't already exist)
			INSERT INTO MSLCatalog.OrganizationAdmins (OrganizationId, AdminEmailId, AddedBy)
			SELECT O.OrganizationId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Organization O INNER JOIN @OrgIdTable OIT ON O.OrganizationID = OIT.OrgId
			LEFT JOIN MSLCatalog.OrganizationAdmins OA
			ON O.OrganizationID = OA.OrganizationId and OA.AdminEmailId = @adminContact
			WHERE OA.OrganizationId IS NULL AND OA.AdminEmailId IS NULL

			-- add org admin as category admin for all categories matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.OfferAdmins (OfferId, AdminEmailId, AddedBy)
			SELECT O.OfferId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Offer O INNER JOIN @OrgIdTable OIT ON O.OrgId = OIT.OrgId 
			LEFT JOIN MSLCatalog.OfferAdmins OA
			ON O.OfferId = OA.OfferId AND OA.AdminEmailId = @adminContact
			WHERE OA.OfferId IS NULL AND OA.AdminEmailId IS NULL

			-- add org admin as course admin for all courses matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.CourseInstructors (CourseId, InstructorEmailId, CreatedBy)
			SELECT C.CourseId, @adminContact, @currentUserId
			FROM
			MSLCatalog.Course C INNER JOIN @OrgIdTable OIT ON C.OrgId = OIT.OrgId 
			LEFT JOIN MSLCatalog.CourseInstructors CI
			ON C.CourseId = CI.CourseId AND CI.InstructorEmailId = @adminContact
			WHERE CI.InstructorEmailId IS NULL AND CI.CourseId IS NULL

			-- add org admin as learning path admin for all learning paths matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.LearningPathAdmin (LearningPathID, AdminUserID, AddedBy)
			SELECT LP.LearningPathID, @adminId, @currentUserId
			FROM
			MSLCatalog.LearningPath LP INNER JOIN @OrgIdTable OIT ON LP.OrgId = OIT.OrgId
			LEFT JOIN MSLCatalog.LearningPathAdmin LPA
			ON LP.LearningPathID = LPA.LearningPathID AND LPA.AdminUserID = @adminId
			WHERE LPA.LearningPathID IS NULL AND LPA.AdminUserID IS NULL

			-- add org admin as group admin for all groups matching org ids (insert only when not exist)
			INSERT INTO MSLCatalog.GroupAdmin (GroupId, AdminId)
			SELECT G.GroupId, @adminId
			FROM
			MSLCatalog.[Group] G INNER JOIN @OrgIdTable OIT ON G.OrgId = OIT.OrgId
			LEFT JOIN MSLCatalog.GroupAdmin GA
			ON G.GroupID = GA.GroupId AND GA.AdminId = @adminId
			WHERE GA.GroupId IS NULL AND GA.AdminId IS NULL

			-- org admin can be course, category, group and learningpath admin, so bitmask or'ed with 4 | 8 | 16 | 32 = 60
			UPDATE MSLCatalog.MLXUser SET RoleTypeBitMaskList = RoleTypeBitMaskList | 60 WHERE EmailAddress = @adminContact

			SET @errorCode = 0

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION
		
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		SET @errorCode = 1437 -- ErrorResourceCode.ErrorGenericAddDivisionAdmin

	END CATCH
END
;

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddDivisionAdmin] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddDivisionAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteDivisionAdmin.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteDivisionAdmin]
	@adminContact NVARCHAR(512),
	@currentUserId INT,
	@errorCode INT = 0 OUT
AS
BEGIN
	BEGIN TRY
		-- audit the attempt
		DECLARE @LogId INT
		EXEC MSLCatalog.spAddAuditLog @currentUserId, 'Remove [Org] Admin', 'Admin Contact', @adminContact, null, null, null, null, null, @LogId OUT
		
		DECLARE @adminId INT = -1, @roleBitMask BIGINT = -1
		SELECT @adminId = UserId, @roleBitMask = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE EmailAddress = @adminContact

		DECLARE @OrgIds TABLE (OrgId INT)
		INSERT INTO @OrgIds SELECT OrganizationId FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @adminContact

		BEGIN TRANSACTION
			
			DELETE FROM MSLCatalog.OrganizationAdmins WHERE AdminEmailId = @adminContact

			-- delete from category admins for all categories belonging to orgs administered by the org admin
			DELETE OA
			FROM MSLCatalog.OfferAdmins AS OA
			INNER JOIN MSLCatalog.Offer O ON OA.OfferId = O.OfferID
			INNER JOIN @OrgIds ORG ON ORG.OrgId = O.OrgId
			WHERE OA.AdminEmailId = @adminContact
			-- if user is not administering any categories revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.OfferAdmins WHERE AdminEmailId = @adminContact)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~32
			END

			-- delete from course admins for all courses belonging to orgs administered by the org admin
			DELETE CI
			FROM MSLCatalog.CourseInstructors AS CI
			INNER JOIN MSLCatalog.Course C ON C.CourseID = CI.CourseId
			INNER JOIN @OrgIds ORG ON ORG.OrgId = C.OrgId
			WHERE CI.InstructorEmailId = @adminContact

			-- if user is not administering any courses revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @adminContact)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~4
			END

			-- delete from learning path admins for all learning paths belonging to orgs administered by the org admin
			DELETE LPA
			FROM MSLCatalog.LearningPathAdmin AS LPA
			INNER JOIN MSLCatalog.LearningPath LP ON LP.LearningPathID = LPA.LearningPathID
			INNER JOIN @OrgIds ORG ON ORG.OrgId = LP.OrgId
			WHERE LPA.AdminUserID = @adminId

			-- if user is not administering any learning paths revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.LearningPathAdmin WHERE AdminUserID = @adminId)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~8
			END

			-- delete from group admins for all groups belonging to orgs administered by the org admin
			DELETE GA
			FROM MSLCatalog.GroupAdmin AS GA
			INNER JOIN MSLCatalog.[Group] G ON G.GroupID = GA.GroupId
			INNER JOIN @OrgIds ORG ON ORG.OrgId = G.OrgId
			WHERE GA.AdminId = @adminId

			-- if user is not administering any groups revert role type bit mask
			IF NOT EXISTS (SELECT 1 FROM MSLCatalog.GroupAdmin WHERE AdminId = @adminId)
			BEGIN
				SET @roleBitMask = @roleBitMask & ~16
			END

			UPDATE MSLCatalog.MLXUser SET RoleTypeBitMaskList = @roleBitMask WHERE EmailAddress = @adminContact			

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION
		
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		SET @errorCode = 1439 -- ErrorResourceCode.ErrorGenericDeleteDivisionAdmin

	END CATCH
END
;

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteDivisionAdmin] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spDeleteDivisionAdmin.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddLearningPathAdministrator.sql
create procedure MSLCatalog.spAddLearningPathAdministrator
	@adminEmailId NVARCHAR(255),
	@learningPathId INT,
	@byUserId INT
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 LearningPathAdministrator, 16 GroupAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	DECLARE @auditLogId INT
	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- create user record and update if user exists
	EXEC MSLCatalog.spAddUpdateUser @adminEmailId, null, null, null, '', 1, 0, @adminUserId OUT
	
	IF NOT EXISTS (SELECT * FROM MSLCatalog.LearningPathAdmin WHERE LearningPathID = @learningPathId AND AdminUserID = @adminUserId)
	BEGIN
		INSERT INTO MSLCatalog.LearningPathAdmin (LearningPathID, AdminUserID, AddedBy)
		VALUES (@learningPathId, @adminUserId, @byUserId)
		EXEC MSLCatalog.spAddAuditLog @byUserId, 'Add [LearningPath] Administrator', 'Instructor Email Id', @adminEmailId, null, null, null, null, @learningPathId, @auditLogId OUT		
	END

	-- set role bit
	UPDATE MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList | 8 WHERE EmailAddress = @adminEmailId

  END TRY

  BEGIN CATCH
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spAddLearningPathAdministrator TO [MLXSQLService]
    AS [MLXOwner];


-- END MSLCatalog/Stored Procedures/spAddLearningPathAdministrator.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAssignLearningPathsToGroupUsers.sql
/* This SP is used to add Learning paths to a group's users*/
CREATE PROCEDURE [MSLCatalog].[spAssignLearningPathsToGroupUsers]
	@LoggedInId INT, 
	@LearningPathIds NVARCHAR(max),
	@GroupId INT,
	@OrgId INT
AS
BEGIN         
BEGIN TRY

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add Learning Paths To Group Users', 'LearningPathIds', @LearningPathIds, 'GroupId', @GroupId, @OrgId, null, null, @LogId OUT       

	DECLARE @LearningPathIdsTable TABLE  (LearningPathID INT) 
	INSERT INTO @LearningPathIdsTable
	SELECT Value FROM MSLCatalog.FnSplit(@LearningPathIds, ',')

	DECLARE @BatchSize int = 10000
	DECLARE @UserIds TABLE (UserId INT)
	CREATE TABLE #batchIds (UserId INT UNIQUE CLUSTERED)
	INSERT INTO @UserIds
	SELECT UserId FROM [MSLCatalog].[GroupUser] WHERE GroupID = @GroupId

	WHILE EXISTS (SELECT 1 FROM @UserIds)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @UserIds
		OUTPUT deleted.UserId INTO #batchIds

		--Inserting Learning Path User mapping
		INSERT INTO [MSLCatalog].[LearningPathUserActivity](LearningPathID, UserID, CompletionStatus)
		SELECT LPIT.LearningPathID, U.UserId, 0
		FROM
		@LearningPathIdsTable LPIT CROSS JOIN #batchIds U
		LEFT JOIN [MSLCatalog].[LearningPathUserActivity] LPUA
		ON LPUA.UserID = U.UserId AND LPIT.LearningPathID = LPUA.LearningPathID
		WHERE LPUA.UserID IS NULL AND LPUA.LearningPathID IS NULL

		TRUNCATE TABLE #batchIds;
		WAITFOR DELAY '00:00:04.000'
	END

	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAssignLearningPathsToGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAssignLearningPathsToGroupUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAddCourseUserForLearningPath.sql
/* This SP is used to add course user mapping for newly aded courses to learning path*/
CREATE PROCEDURE [MSLCatalog].[spAddCourseUserForLearningPath]
	@LoggedInId INT, 
	@CourseIdsToBeAdded NVARCHAR(max),
	@LearningPathId INT,
	@OrgId INT
AS
BEGIN         
BEGIN TRY

-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Add Course Users for Learning Path', 'CourseIdsToBeAdded', @CourseIdsToBeAdded, 'LearningPathId', @LearningPathId, @OrgId, null, null, @LogId OUT       

	DECLARE @CourseId_Table TABLE (Course_ID INT)
	INSERT INTO @CourseId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAdded, ',')

	DECLARE @BatchSize int = 10000
	DECLARE @UserIds TABLE (UserId INT)
	CREATE TABLE #batchIds (UserId INT UNIQUE CLUSTERED)
	INSERT INTO @UserIds
	SELECT distinct UserId FROM [MSLCatalog].[LearningPathUserActivity] WHERE LearningPathId = @LearningPathId

	WHILE EXISTS (SELECT 1 FROM @UserIds)
	BEGIN
		-- Starting batch transaction
		BEGIN TRANSACTION

		DELETE TOP(@BatchSize)
		FROM @UserIds
		OUTPUT deleted.UserId INTO #batchIds

		--Inserting Course User mapping
		-- [todo: scaling] remove after march'23 release
		INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
		SELECT CIT.Course_ID, U.UserId, GETUTCDATE()
		FROM @CourseId_Table CIT
		JOIN [MSLCatalog].[Course] C
		ON CIT.Course_ID = C.CourseID AND C.CourseRegistrationFlow <> 1
		CROSS JOIN #batchIds U
		LEFT JOIN [MSLCatalog].[CourseUsers] CU
		ON CU.UserId = U.UserId AND CIT.Course_ID = CU.CourseId
		WHERE CU.UserId IS NULL AND CU.CourseId IS NULL

		-- inserting into UserCourseEnrollments for
		-- learning path enrollments which are admin enrolled
		INSERT INTO [MSLCatalog].[UserCourseEnrollments] (CourseId, UserId, EnrollmentDate)
		SELECT CIT.[Course_ID], U.UserId, GETUTCDATE()
		FROM @CourseId_Table AS CIT
		INNER JOIN [MSLCatalog].[Course] AS C
			ON CIT.[Course_ID] = C.[CourseId] AND C.[CourseRegistrationFlow] <> 1
		CROSS JOIN #batchIds AS U
		LEFT OUTER JOIN [MSLCatalog].[UserCourseEnrollments] AS UCE
			ON UCE.[CourseId] = U.[UserId] AND UCE.[CourseId] = CIT.[Course_ID]
		WHERE NOT EXISTS (
			SELECT 1
			FROM [MSLCatalog].[GroupUser] AS GU
			INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
				ON GU.[GroupId] = LPGA.[GroupId] AND GU.[UserId] = U.UserId AND LPGA.[LearningPathId] = @learningPathId
		) AND UCE.[CourseId] IS NULL AND UCE.[UserId] IS NULL;
		
		TRUNCATE TABLE #batchIds;
		WAITFOR DELAY '00:00:04.000'

		-- Commiting batch transaction
		COMMIT TRANSACTION
	END

	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddCourseUserForLearningPath] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAddCourseUserForLearningPath.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateUserContact.sql
/* This SP is used to update user contact in relevant tables */
CREATE PROCEDURE [MSLCatalog].[spUpdateUserContact]
	@currentContact NVARCHAR(256), 
	@newContact NVARCHAR(256),
	@errorCode INT = 0 OUTPUT
AS
BEGIN         
BEGIN TRY

DECLARE @currentEmail NVARCHAR(256), @newEmail NVARCHAR(256);
SELECT @currentEmail = EmailAddress FROM MSLCatalog.MLXUser WHERE EmailAddress = @currentContact;
SELECT @newEmail = EmailAddress FROM MSLCatalog.MLXUser WHERE EmailAddress = @newContact;
IF (@currentEmail IS NULL)
	BEGIN
		SET @errorCode = 1430		-- ErrorResourceCode.ErrorUserContactNotFound
		RETURN @errorCode
	END
		
ELSE IF (@newEmail IS NOT NULL)
	BEGIN
		SET @errorCode = 1431		-- ErrorResourceCode.ErrorUserContactPreexists
		RETURN @errorCode
	END
ELSE
	BEGIN
		BEGIN TRANSACTION;
			UPDATE MSLCatalog.MLXUser SET [EmailAddress] = @newContact, [ObjectID] = NULL WHERE [EmailAddress] = @currentContact;	
			UPDATE MSLCatalog.CourseInstructors SET [InstructorEmailId] = @newContact WHERE [InstructorEmailId] = @currentContact;	
			UPDATE MSLCatalog.OfferAdmins SET [AdminEmailId] = @newContact WHERE [AdminEmailId] = @currentContact;
			UPDATE MSLCatalog.OrganizationAdmins SET [AdminEmailId] = @newContact WHERE [AdminEmailId] = @currentContact;

		SET @errorCode = 0;
		COMMIT TRANSACTION;
	END
RETURN 0;
END TRY
BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		ROLLBACK TRANSACTION;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT; 

		RETURN -1		
END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spUpdateUserContact TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateUserContact.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateLearningPathCompletionStatus.sql
/* This sp is to get the count of how many users have completed learning paths and insert records into LearningPathUserActivities Table for group assignments*/
CREATE PROCEDURE [MSLCatalog].[spUpdateLearningPathCompletionStatus]
@UserId int, -- required
@CourseId int -- required
AS
BEGIN	
	DECLARE @LearningPathList_Table TABLE (LearningPathID INT);
	
	-- Get the list of learning paths containing this course
	INSERT INTO @LearningPathList_Table
		SELECT [LearningPathID]
		FROM [MSLCatalog].[LearningPathCourseMap]
		WHERE [CourseID] = @CourseId

	-- reactively insert into learningPathUserActivity table when a user has completed
	-- from release subsequent to release/march23, enrolling learning path to group will
	-- not insert LPUA entries for all users of the group (pro-active). Instead, we insert
	-- when a course of the learning path is completed (reactive)
	INSERT INTO [MSLCatalog].[LearningPathUserActivity] ([LearningPathID], [UserID]) 
		SELECT
			LPL.[LearningPathID],
			@UserId
		FROM @LearningPathList_Table AS LPL
		LEFT OUTER JOIN [MSLCatalog].[LearningPathUserActivity] AS LPUA
			ON LPUA.[LearningPathID] = LPL.[LearningPathID] AND LPUA.[UserID] = @UserId
		WHERE EXISTS (
			SELECT 1
			FROM [MSLCatalog].[GroupUser] AS GU
			INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
				ON LPGA.[groupId] = GU.[groupId] AND GU.[userId] = @UserId AND LPGA.[learningPathId] = LPL.[learningPathId]
		) AND LPUA.[UserID] IS NULL AND LPUA.[LearningPathID] IS NULL;

	DECLARE @LearningPathCompletion_Table TABLE (LearningPathID INT, CompletionPercentage FLOAT);

	-- Calculate the Completion percentage for each of these learning paths and the specified user
	INSERT INTO @LearningPathCompletion_Table
		SELECT
			[LearningPath].[LearningPathID] AS [LearningPathID],
			CASE WHEN COUNT([LearningPathCourseMap].[CourseID]) > 0 THEN CAST(SUM([LCA].CompletionStatus) AS FLOAT) / COUNT([LearningPathCourseMap].[CourseID]) * 100 ELSE CAST (0 AS FLOAT) END AS [CompletionPercentage]
			FROM [MSLCatalog].[LearningPathUserActivity] AS [LearningPathUserActivity]
				INNER JOIN @LearningPathList_Table AS [LearningPaths]
					ON [LearningPathUserActivity].[UserID] = @UserId AND [LearningPathUserActivity].[LearningPathID] = [LearningPaths].[LearningPathID]
				INNER JOIN [MSLCatalog].[LearningPath] AS [LearningPath]
					ON [LearningPath].[LearningPathID] = [LearningPathUserActivity].[LearningPathID]
				INNER JOIN [MSLCatalog].[LearningPathCourseMap] AS [LearningPathCourseMap]
					ON [LearningPath].[LearningPathID] = [LearningPathCourseMap].[LearningPathID]			
				INNER JOIN [MSLCatalog].[Course] AS [Course]
					ON [LearningPathCourseMap].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1
				INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
					ON [Course].[CourseID] = [OP].[CourseID]
				LEFT JOIN [MSLCatalog].[LearnerCourseActivity] AS [LCA]
					ON ([Course].[CourseID] = [LCA].[CourseId] OR [Course].[ParentCourseId] = [LCA].[CourseId]) AND ([LCA].[UserID] = [LearningPathUserActivity].[UserID])			
				GROUP BY [LearningPath].[LearningPathID]
	
	-- Update the learning path completion Status
	-- Here completion percentage can be more than 100% if user have completed different version of the same course.
	UPDATE [MSLCatalog].[LearningPathUserActivity]
	SET
		[CompletionStatus] = (CASE WHEN [LearningPathCompletionStatus].[CompletionPercentage] >= 100 THEN 1 ELSE 0 END),
		[ChangeDatetime] = (CASE WHEN [LearningPathCompletionStatus].[CompletionPercentage] >= 100 THEN GETUTCDATE() ELSE ChangeDatetime END)
	FROM [MSLCatalog].[LearningPathUserActivity]
	INNER JOIN @LearningPathCompletion_Table AS [LearningPathCompletionStatus]
		ON [LearningPathCompletionStatus].[LearningPathID] = [MSLCatalog].[LearningPathUserActivity].[LearningPathID] AND [MSLCatalog].[LearningPathUserActivity].[UserID] = @UserId;
	
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearningPathCompletionStatus] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spUpdateLearningPathCompletionStatus.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRemoveLearningPathAdministrator.sql
create procedure MSLCatalog.spRemoveLearningPathAdministrator
	@adminEmailId NVARCHAR(255),
	@learningPathId INT,
	@byUserId INT,
	@orgId INT
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 LearningPathAdministrator, 16 GroupAdministrator, 32 Admin, 64 Super Admin

  SET NOCOUNT ON
    
  BEGIN TRY
	-- Audit the attempt
	DECLARE @auditLogId INT

	-- Retrieve Admin UserId
	DECLARE @adminUserId INT

	-- Get Admin User Id
	SELECT @adminUserId = UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @adminEmailId
	
	-- Remove the admin access of this user for the specified learning path
	DELETE FROM MSLCatalog.LearningPathAdmin WHERE LearningPathID = @learningPathId AND AdminUserID = @adminUserId

	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Remove [LearningPath] Administrator', 'Admin Email Id', @adminEmailId, null, null, @orgId, null, @learningPathId, @auditLogId OUT		
	
	-- reset role bit if not admin for any offer or organization
	if not exists (select * from MSLCatalog.LearningPathAdmin where AdminUserID = @adminUserId)
		and not exists (select * from MSLCatalog.OrganizationAdmins where AdminEmailId = @adminEmailId)
	begin
		update MSLCatalog.MLXUser set RoleTypeBitMaskList = RoleTypeBitMaskList & ~8 where EmailAddress = @adminEmailId
	end

  END TRY

  BEGIN CATCH
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRemoveLearningPathAdministrator TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spRemoveLearningPathAdministrator.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetLearningPathUsers.sql
CREATE PROCEDURE [MSLCatalog].[spGetLearningPathUsers]
       @LearningPathId int, -- Required
       @PageSize int,       -- Required
       @Offset int          -- Required
AS

;WITH LPUsers AS 
(
  SELECT UserId, CreateDatetime
  FROM [MSLCatalog].[LearningPathUserActivity] as l
  WHERE l.LearningPathID = @LearningPathId
  ORDER BY l.LearningPathID
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY
)
SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, LPUsers.CreateDatetime
  FROM [MSLCatalog].[MLXUser] AS U
  INNER JOIN LPUsers ON U.UserId = LPUsers.UserId AND U.IsActive = 1;

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetLearningPathUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetLearningPathUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetCourseUsers.sql
CREATE PROCEDURE [MSLCatalog].[spGetCourseUsers]
       @CourseId int, -- Required
       @PageSize int, -- Required
       @Offset int    -- Required
AS

;WITH UserInfo AS 
(
  SELECT UserId, CreatedDate
  FROM [MSLCatalog].[CourseUsers] as cu
  WHERE cu.CourseId = @CourseId
  ORDER BY cu.CourseId
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY
)
SELECT u.UserId, u.FirstName, u.LastName, u.EmailAddress, UserInfo.CreatedDate
  FROM [MSLCatalog].[MLXUser] AS u
  INNER JOIN UserInfo ON u.UserId = UserInfo.UserId AND u.IsActive = 1;

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCourseUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetCourseUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAssignCoursesToGroupUsers.sql
/* This SP is used to assign courses to a group's users */
CREATE PROCEDURE [MSLCatalog].[spAssignCoursesToGroupUsers]
	@LoggedInId INT, 
	@CourseIdsToBeAssigned NVARCHAR(max),
	@GroupId INT
AS
BEGIN         
BEGIN TRY

	-- Audit the attempt
	DECLARE @LogId INT
	EXEC MSLCatalog.spAddAuditLog @LoggedInId, 'Assign Course to Group Users', 'CourseIdsToBeAssigned', @CourseIdsToBeAssigned, 'GroupId', @GroupId, null, null, null, @LogId OUT       

	DECLARE @CourseIds_Table TABLE  (Course_ID INT) 
	INSERT INTO @CourseIds_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAssigned, ',')

	DECLARE @BatchSize int = 10000
	DECLARE @UserIds TABLE (UserId INT)
	CREATE TABLE #batchIds (UserId INT UNIQUE CLUSTERED)
	INSERT INTO @UserIds
	SELECT UserId FROM [MSLCatalog].[GroupUser] WHERE GroupID = @GroupId
	
	WHILE EXISTS (SELECT 1 FROM @UserIds)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @UserIds
		OUTPUT deleted.UserId INTO #batchIds

		--Inserting Course User mapping
		INSERT INTO [MSLCatalog].[CourseUsers](CourseId, UserId, CreatedDate)
		SELECT CIT.Course_ID, U.UserId, GETUTCDATE()
		FROM @CourseIds_Table CIT
		JOIN [MSLCatalog].[Course] C
		ON CIT.Course_ID = C.CourseID AND C.CourseRegistrationFlow <> 1
		CROSS JOIN #batchIds U 
		LEFT JOIN [MSLCatalog].[CourseUsers] CU
		ON CIT.Course_ID = CU.CourseId AND CU.UserId = U.UserId
		WHERE CU.UserId IS NULL AND CU.CourseId IS NULL

		TRUNCATE TABLE #batchIds;
		WAITFOR DELAY '00:00:04.000'
	END
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(max)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAssignCoursesToGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spAssignCoursesToGroupUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetGroupUsers.sql
CREATE PROCEDURE [MSLCatalog].[spGetGroupUsers]
       @GroupId int, -- Required
       @PageSize int, -- Required
       @Offset int    -- Required
AS

SELECT UserId
  FROM [MSLCatalog].[GroupUser] as gu
  WHERE gu.GroupID = @GroupId
  ORDER BY gu.UserId
  OFFSET @Offset ROWS
  FETCH NEXT @PageSize ROWS ONLY

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetGroupUsers] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spGetGroupUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetGroupUsersInBatch.sql
CREATE PROCEDURE [MSLCatalog].[spGetGroupUsersInBatch]  
       @GroupId int, -- Required  
       @FirstUserID int, -- Required  
       @LastUserID int    -- Required  
AS  
  
SELECT UserId  
  FROM [MSLCatalog].[GroupUser] as gu  
  WHERE gu.GroupID = @GroupId  
  AND GU.UserId BETWEEN @FirstUserID AND @LastUserID
  ORDER BY gu.UserId

GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetGroupUsersInBatch] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetGroupUsersInBatch.sql
GO

-- BEGIN MSLCatalog/Triggers/trUpdateCertificateStatusForLearningPath.sql
CREATE TRIGGER [MSLCatalog].[TR_LearningPath_AfterUpdate] ON [MSLCatalog].[LearningPath] AFTER UPDATE
AS 
BEGIN
	DECLARE @LearningPathIDs TABLE(
		LearningPathID int
	)
	INSERT INTO @LearningPathIDs (LearningPathID)
	SELECT i.LearningPathID
		FROM INSERTED i JOIN DELETED d
			ON i.LearningPathID = d.LearningPathID
			AND (i.Name <> d.Name OR i.CertificateStatus <> d.CertificateStatus)
	IF EXISTS (SELECT 1 FROM @LearningPathIDs)
		BEGIN
			UPDATE [MSLCatalog].[LearningPathUserActivity]
			SET CertificateStatus = 1 
				FROM [MSLCatalog].[LearningPathUserActivity] lpua JOIN @LearningPathIDs learningPathIds
					ON lpua.LearningPathID = learningPathIds.LearningPathID
		END
END
-- END MSLCatalog/Triggers/trUpdateCertificateStatusForLearningPath.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spUpdateCourseTableAnalytics.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateCourseTableAnalytics]
AS
BEGIN
	SET NOCOUNT ON
	-- Get total user count for auto-enrolled courses
	DECLARE @totalUserCount INT
	SELECT @totalUserCount = COUNT(*) FROM MSLCatalog.MLXUser where UserID > 0 AND ObjectType = 0

	-- Creating temp table with clustered index to hold new course table analytics data
	CREATE TABLE #CourseAnalytics
	(
		CourseId INT,
		NumCourseEnrollments INT,
		NumCourseCompletions INT
	)

	CREATE CLUSTERED INDEX [CIdx_CA_CourseId] ON #CourseAnalytics (CourseId)

	-- Populating zeros for child courses
	INSERT INTO #CourseAnalytics (CourseId, NumCourseEnrollments, NumCourseCompletions)
		SELECT CourseID, 0, 0
		FROM MSLCatalog.Course
		WHERE CourseID <> ParentCourseId

	INSERT INTO #CourseAnalytics (CourseId, NumCourseEnrollments, NumCourseCompletions)
	-- Populating enrollments and completions for auto-enrolled parent courses
		SELECT C.ParentCourseId, @totalUserCount, COUNT(LCA.UserID)
		FROM MSLCatalog.Course C
			LEFT JOIN MSLCatalog.LearnerCourseActivity LCA ON C.CourseID = LCA.CourseID AND LCA.CompletionStatus = 1
		WHERE C.CourseRegistrationFlow = 1
		GROUP BY C.ParentCourseId
		UNION ALL
	-- Populating enrollments and completions for remaining parent courses
		SELECT C.ParentCourseId, COUNT(DISTINCT CU.UserId), COUNT(DISTINCT LCA.UserId)
		FROM MSLCatalog.Course C
			INNER JOIN MSLCatalog.CourseUsers CU ON C.ParentCourseId = CU.CourseID
			LEFT JOIN MSLCatalog.LearnerCourseActivity LCA ON C.CourseID = LCA.CourseID AND CU.UserId = LCA.UserID AND LCA.CompletionStatus = 1
		WHERE C.CourseRegistrationFlow <> 1
		GROUP BY C.ParentCourseId

	-- Updating computed data in main Course table
	UPDATE MSLCatalog.Course
	SET Course.NumCourseEnrollments = ISNULL(CourseCompletions.NumCourseEnrollments, 0),
		Course.NumCourseCompletions = ISNULL(CourseCompletions.NumCourseCompletions, 0)
	FROM (SELECT C.CourseID, CA.NumCourseEnrollments, CA.NumCourseCompletions
			FROM MSLCatalog.Course C
			LEFT JOIN #CourseAnalytics CA ON C.CourseID = CA.CourseId) AS CourseCompletions
	WHERE Course.CourseID = CourseCompletions.CourseID

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateCourseTableAnalytics] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/Analytics/spUpdateCourseTableAnalytics.sql
GO

-- BEGIN MSLCatalog/Tables/OrganizationConfigNew.sql
CREATE TABLE [MSLCatalog].[OrganizationConfigNew]
(
	[OrganizationID] INT NOT NULL PRIMARY KEY, 
	[CustomProfileFields] NVARCHAR(MAX),
	[CustomProfileFieldsV3] NVARCHAR(MAX),
	
    CONSTRAINT [CustomProfileFields for OrganizationConfigNew must be JSON]
	CHECK (ISJSON(CustomProfileFields) = NULL OR ISJSON(CustomProfileFields) > 0),
	
	CONSTRAINT [CustomProfileFieldsV3 for OrganizationConfigNew must be JSON]
	CHECK (ISJSON(CustomProfileFieldsV3) = NULL OR ISJSON(CustomProfileFieldsV3) > 0),

    CONSTRAINT [FK_OrganizationConfigNew_ToOrganization] FOREIGN KEY ([OrganizationID]) REFERENCES [MSLCatalog].[Organization]([OrganizationID]) ON DELETE CASCADE 
)
-- END MSLCatalog/Tables/OrganizationConfigNew.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteProgress.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteProgress]
    @contentId INT,
	@userIdentity NVARCHAR(256),
	@isLearningPath BIT,
	@byUserId INT,
	@errorCode INT = 0 OUT
AS
BEGIN
BEGIN TRY

	DECLARE @Courses_Table TABLE  (CourseID INT) 
	DECLARE @CoursesInLP_Table TABLE  (CourseID INT)  
	DECLARE @LearningPathsForUser_Table TABLE  (LearningPathID INT) 
	DECLARE @LearningPathsRecomputeProgress_Table TABLE  (LearningPathID INT) 
	DECLARE @auditLogId INT	
	DECLARE @userId INT;

	SET @userId = (
		SELECT UserID FROM [MSLCatalog].[MLXUser] WHERE EmailAddress = @userIdentity
	);

	IF @userId IS NULL 
	BEGIN
		SET @errorCode = 1430
		RETURN @errorCode
	END

	IF (@isLearningPath <> 0)
	BEGIN
		-- Audit the attempt

		EXEC [MSLCatalog].[spAddAuditLog] @byUserId, 'Delete Progress', 'LearningPathId', @contentId, 'UserIdentity [Progress to be Deleted]', @userId, null, null, null, @auditLogId OUT
		
		INSERT INTO @Courses_Table
		SELECT DISTINCT CourseID FROM [MSLCatalog].[LearningPathCourseMap] WHERE LearningPathID = @contentId;

		INSERT INTO @CoursesInLP_Table
		SELECT CourseID FROM @Courses_Table
	END
	ELSE
	BEGIN
		-- Audit the attempt

		EXEC [MSLCatalog].[spAddAuditLog] @byUserId, 'Delete Progress', 'CourseId', @contentId, 'UserIdentity [Progress to be Deleted]', @userId, null, null, null, @auditLogId OUT
		
		INSERT INTO @Courses_Table VALUES(@contentId);
	END

	INSERT INTO @LearningPathsForUser_Table
		SELECT DISTINCT LearningPathID FROM [MSLCatalog].[LearningPathUserActivity] WHERE UserID = @userId;

	IF (NOT EXISTS (SELECT 1 FROM @Courses_Table))  
	BEGIN
		SET @errorCode = 1460
		RETURN @errorCode
	END

	DECLARE @BatchSize int = 50

	CREATE TABLE #batchIds (CourseId int);
	CREATE CLUSTERED INDEX ix_batchIdIndex ON #batchIds (CourseId);

	WHILE EXISTS (SELECT 1 FROM @Courses_Table)
	BEGIN
		-- Starting batch transaction
		BEGIN TRANSACTION

		DELETE TOP(@BatchSize)
		FROM @Courses_Table
		OUTPUT deleted.CourseID INTO #batchIds

		DELETE LMP 
		FROM [MSLCatalog].[LearnerModuleProgress] AS LMP
		INNER JOIN #batchIds AS C
		ON C.CourseID = LMP.CourseId 
		WHERE UserId=@userId;

		DELETE LCA 
		FROM [MSLCatalog].[LearnerCourseActivity] AS LCA 
		INNER JOIN #batchIds AS C
		ON C.CourseID = LCA.CourseId 
		WHERE UserId=@userId;
	
		DELETE LAR 
		FROM [MSLCatalog].[LearnerAssessmentResponses] AS LAR
		INNER JOIN #batchIds AS C
		ON C.CourseID = LAR.CourseId 
		WHERE UserId=@userId;

		DELETE LKCA 
		FROM [MSLCatalog].[LearnerKCAnswers] AS LKCA 
		INNER JOIN #batchIds AS C
		ON C.CourseID = LKCA.CourseId 
		WHERE UserId=@userId;

		TRUNCATE TABLE #batchIds;

		-- Commiting batch transaction
		COMMIT TRANSACTION
	END

	-- Starting transaction for remaining tasks
	BEGIN TRANSACTION

	IF (@isLearningPath <> 0)
	BEGIN
		UPDATE [MSLCatalog].[LearningPathUserActivity] 
		SET CompletionStatus=0, CompletionDate=NULL, CertificateStatus=1, ChangeDatetime = GETUTCDATE()
		WHERE LearningPathID=@contentId and UserID=@userId;	

		-- Compute the list of learning paths whose progress needs to be recomputed
		INSERT INTO @LearningPathsRecomputeProgress_Table
		SELECT LPU_T.LearningPathID
		FROM @CoursesInLP_Table C_T 
		INNER JOIN MSLCatalog.LearningPathCourseMap LPCM
		ON C_T.CourseID = LPCM.CourseID
		INNER JOIN @LearningPathsForUser_Table LPU_T
		ON LPCM.LearningPathID = LPU_T.LearningPathID
	END
	ELSE
	BEGIN
		-- Compute the list of learning paths whose progress needs to be recomputed
		INSERT INTO @LearningPathsRecomputeProgress_Table
		SELECT LPU_T.LearningPathID
		FROM MSLCatalog.LearningPathCourseMap LPCM
		INNER JOIN @LearningPathsForUser_Table LPU_T
		ON LPCM.LearningPathID = LPU_T.LearningPathID
		WHERE LPCM.CourseID = @contentId
	END

	-- Recompute progress for learning paths
		update LPUA
		SET LPUA.CompletionStatus=0, LPUA.CompletionDate=NULL, LPUA.CertificateStatus=1, LPUA.ChangeDatetime = GETUTCDATE()
		FROM MSLCatalog.LearningPathUserActivity AS LPUA
		INNER JOIN @LearningPathsRecomputeProgress_Table LPRP_T
		ON LPUA.LearningPathID = LPRP_T.LearningPathID
		WHERE LPUA.UserID = @userId

	SET @errorCode = 0

	-- Commiting transaction for remaining tasks
	COMMIT TRANSACTION
	
END TRY
BEGIN CATCH
   		-- Audit failure
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		UPDATE [MSLCatalog].[AuditLog] SET ErrorText = @error WHERE id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];

		RETURN -1	
END CATCH
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteProgress] TO [MLXSQLService]
    AS [MLXOwner];



-- END MSLCatalog/Stored Procedures/spDeleteProgress.sql
GO

-- BEGIN MSLCatalog/Tables/LearnerAssessmentResponses.sql
CREATE TABLE [MSLCatalog].[LearnerAssessmentResponses]
(
	[UserId] INT NOT NULL,
    [ModuleId] INT NOT NULL,
    [CourseId] INT NOT NULL, 
	[Answer] NVARCHAR(MAX) NULL,
	[MigratedTime] DateTime NOT NULL DEFAULT '2000-01-01 12:00:00',
	[AddedTime] DateTime NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_LearnerAssessmentResponses] PRIMARY KEY CLUSTERED ([UserId], [CourseId], [ModuleId])
);
GO
-- END MSLCatalog/Tables/LearnerAssessmentResponses.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spCustomProfileFieldMappingIDSequence.sql
CREATE PROCEDURE [MSLCatalog].[spCustomProfileFieldMappingIDSequence]
    @nextMappingId int
AS
BEGIN
	DECLARE @sql nvarchar(512);
	DECLARE @sequenceExist int;

	BEGIN
	SELECT @sequenceExist = COUNT(*) FROM sys.objects WHERE object_id = OBJECT_ID(N'[MSLCatalog].[CustomProfileFieldMappingID]') AND type = 'SO';
    IF @sequenceExist=0
		SET @sql =  concat('CREATE SEQUENCE [MSLCatalog].[CustomProfileFieldMappingID] AS int START WITH  ', @nextMappingId,' INCREMENT BY 1');
		EXEC (@sql);
    END
END

GO
GRANT CREATE SEQUENCE
	ON SCHEMA::[MSLCatalog] TO [MLXSQLService];

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCustomProfileFieldMappingIDSequence] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spCustomProfileFieldMappingIDSequence.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetCustomProfileFieldMappingID.sql
CREATE PROCEDURE [MSLCatalog].[spGetCustomProfileFieldMappingID]
@nextMAppingID int OUTPUT
AS
BEGIN
	SELECT @nextMAppingID = (NEXT VALUE FOR [MSLCatalog].[CustomProfileFieldMappingID])
END

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCustomProfileFieldMappingID] TO [MLXSQLService];

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetCustomProfileFieldMappingID] TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spGetCustomProfileFieldMappingID.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spMigrateLearnerAssessmentResponses.sql
create procedure MSLCatalog.spMigrateLearnerAssessmentResponses
	@migrationCodeNotMigrated int,
	@migrationCodeSuccess int,
	@migrationCodeFailure int,
	@errorCode1 int = 0 OUTPUT,
	@errorCode2 int = 0 OUTPUT
AS
BEGIN
  SET NOCOUNT ON
	begin try
	set @errorCode1 = 0
	set @errorCode2 = 0
	while (1 = 1)
	begin
		declare @courseIdIter int;
		set @courseIdIter = null
		select top 1 @courseIdIter = CourseId from MSLCatalog.LearnerKCAnswers where MigrationStatus = @migrationCodeNotMigrated
		if (@courseIdIter is null)
		begin
			break;
		end

		while exists ((select 1 from MSLCatalog.LearnerKCAnswers where CourseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated))
		begin
			begin try
			begin tran

				;with mycte as(
				select distinct (select
				QuestionId as QuestionId,
				Answer as Answer,
				IsCorrect as IsCorrect,
				CorrectAnswer as CorrectAnswer
					from
						(select
						LKCA1.CourseId, LKCA1.UserId, LKCA1.ModuleId, LKCA1.QuestionId, LKCA1.IsCorrect, LKCA1.Answer, LKCA1.CorrectAnswer
						from MSLCatalog.LearnerKCAnswers LKCA1
						inner join
						(
							select distinct top 2000 CourseId, UserId
							from MSLCatalog.LearnerKCAnswers
							where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
							order by CourseId,UserId
						) LKCA2
						on LKCA1.CourseId = @courseIdIter and LKCA1.UserId = LKCA2.UserId) temp1
						where temp1.UserId = temp2.UserId and temp1.CourseId = temp2.CourseId and temp1.ModuleId = temp2.ModuleId
						for json path) 
				as Combinedjson, UserId, CourseId, ModuleId, MAX(AddedTime) as AddedTime
					from 
						(select
						LKCA1.CourseId, LKCA1.UserId, LKCA1.ModuleId, LKCA1.QuestionId, LKCA1.IsCorrect, LKCA1.Answer, LKCA1.CorrectAnswer, LKCA1.AddedTime
						from MSLCatalog.LearnerKCAnswers LKCA1
						inner join
						(
							select distinct top 2000 CourseId, UserId
							from MSLCatalog.LearnerKCAnswers
							where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
							order by CourseId,UserId
						) LKCA2
						on LKCA1.CourseId = @courseIdIter and LKCA1.UserId = LKCA2.UserId) temp2
						group by UserId, CourseId, ModuleId)


				insert into MSLCatalog.LearnerAssessmentResponses (UserId, CourseId, ModuleId, Answer, MigratedTime, AddedTime)
				select mycte.UserId, mycte.CourseId, mycte.ModuleId, mycte.combinedjson, GETUTCDATE(), mycte.AddedTime
				from
				mycte left join
				MSLCatalog.LearnerAssessmentResponses lar
				on mycte.UserId = lar.UserId and mycte.CourseId = lar.CourseId and mycte.ModuleId = lar.ModuleId
				where lar.UserId IS NULL and lar.CourseId IS NULL and lar.ModuleId IS NULL


				update lkca
				set lkca.MigrationStatus = @migrationCodeSuccess
				from MSLCatalog.LearnerKCAnswers AS lkca
				inner join MSLCatalog.LearnerAssessmentResponses as lar
				on lkca.UserId = lar.UserId and lkca.CourseId = lar.CourseId and lkca.ModuleId = lar.ModuleId
				where lkca.MigrationStatus = @migrationCodeNotMigrated;

			commit tran
			end try
			begin catch

				set @errorCode1 = 1509;

				IF(@@TRANCOUNT > 0)
					rollback tran;

				-- Audit failure
				declare @error1 nvarchar(max)
				select @error1 = FORMATMESSAGE('%d: %s', error_number(), error_message())
		
				-- log the error into ErrorLog table
				DECLARE @ErrorLogIDOut1 int
				EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut1 OUTPUT;

				-- Update Migration Status to indicate that this batch of rows could not be migrated
				update lkca1
				set lkca1.MigrationStatus = @migrationCodeFailure
				from MSLCatalog.LearnerKCAnswers AS lkca1
				inner join (
				select distinct top 2000 CourseId, UserId
				from MSLCatalog.LearnerKCAnswers
				where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
				order by CourseId,UserId
				) lkca2
				on lkca1.UserId = lkca2.UserId and lkca1.CourseId = lkca2.CourseId 

			end catch
		end
	end 
	end try
	begin catch

		set @errorCode2 = 1510;

		-- Audit failure
		declare @error2 nvarchar(max)
		select @error2 = FORMATMESSAGE('%d: %s', error_number(), error_message())
		
		-- log the error into ErrorLog table
		declare @ErrorLogIDOut2 int
		execute [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut2 OUTPUT;

	end catch	  
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spMigrateLearnerAssessmentResponses TO [MLXSQLService]
    AS [MLXOwner];

-- END MSLCatalog/Stored Procedures/spMigrateLearnerAssessmentResponses.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spOrgSanitizationGroupUser.sql
/* This SP is used to remove entry from GroupUser table where there is a mismatch between user & group's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationGroupUser]
	@BatchSize INT
AS
BEGIN         
BEGIN TRY

	DECLARE @GroupMembership TABLE (GroupID INT, UserID INT)
	CREATE TABLE #batchEntries (GroupID INT, UserID INT)
	
	INSERT INTO @GroupMembership
	SELECT gu.GroupID, gu.UserID from [MSLCatalog].[Group] g
	JOIN [MSLCatalog].[GroupUser] gu ON g.GroupID = gu.GroupID AND g.OrgID != 1
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = gu.UserId
	WHERE g.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @GroupMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @GroupMembership
		OUTPUT deleted.GroupID, deleted.UserID INTO #batchEntries
		
		DELETE gu FROM [MSLCatalog].[GroupUser] gu
		JOIN #batchEntries be ON be.UserID = gu.UserID AND be.GroupID = gu.GroupID

		TRUNCATE TABLE #batchEntries;
	END
	RETURN 0

END TRY
 BEGIN CATCH		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spOrgSanitizationGroupUser] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spOrgSanitizationGroupUser.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spOrgSanitizationCourseUserActivity.sql
/* This SP is used to remove entry from CourseUsers, LearnerCourseActivity, LearnerModuleProgress, LearnerAssessmentResponses table where there is a mismatch between user & course's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationCourseUserActivity]
	@BatchSize INT,
	@IsGlobalContentEnabled BIT
AS
BEGIN         
BEGIN TRY

	DECLARE @CourseMembership TABLE (CourseID INT, UserID INT)
	CREATE TABLE #batchEntries (CourseID INT, UserID INT)
	
	INSERT INTO @CourseMembership
	SELECT cu.CourseId, cu.UserId from [MSLCatalog].[Course] c
	JOIN [MSLCatalog].[CourseUsers] cu ON (@IsGlobalContentEnabled = 0 OR (@IsGlobalContentEnabled = 1 AND c.OrgId!= 1)) AND c.CourseID = cu.CourseId
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = cu.UserId
	WHERE c.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @CourseMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @CourseMembership
		OUTPUT deleted.CourseID, deleted.UserID INTO #batchEntries
		
		DELETE cu FROM [MSLCatalog].[CourseUsers] cu
		JOIN #batchEntries be ON be.UserID = cu.UserId AND be.CourseID = cu.CourseId
		
		TRUNCATE TABLE #batchEntries;
	END
	RETURN 0

END TRY
 BEGIN CATCH		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spOrgSanitizationCourseUserActivity] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spOrgSanitizationCourseUserActivity.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spOrgSanitizationLearningPathUserActivity.sql
/* This SP is used to remove entry from LearningPathUserActivity table where there is a mismatch between user & learning path's organizationID for non-default organizations */
CREATE PROCEDURE [MSLCatalog].[spOrgSanitizationLearningPathUserActivity]
	@BatchSize INT,
	@IsGlobalContentEnabled BIT
AS
BEGIN         
BEGIN TRY

	DECLARE @LearningPathMembership TABLE (LearningPathID INT, UserID INT)
	CREATE TABLE #batchEntries (LearningPathID INT, UserID INT)
	
	INSERT INTO @LearningPathMembership
	SELECT lpua.LearningPathID, lpua.UserID from [MSLCatalog].[LearningPath] lp
	JOIN [MSLCatalog].[LearningPathUserActivity] lpua ON (@IsGlobalContentEnabled = 0 OR (@IsGlobalContentEnabled = 1 AND lp.OrgId!= 1)) AND lp.LearningPathID = lpua.LearningPathID
	JOIN [MSLCatalog].[MLXUser] u on u.UserID = lpua.UserId
	WHERE lp.OrgId != u.OrganizationID
	
	WHILE EXISTS (SELECT 1 FROM @LearningPathMembership)
	BEGIN	
		DELETE TOP(@BatchSize)
		FROM @LearningPathMembership
		OUTPUT deleted.LearningPathID, deleted.UserID INTO #batchEntries
		
		DELETE lpua FROM [MSLCatalog].[LearningPathUserActivity] lpua
		JOIN #batchEntries be ON be.UserID = lpua.UserID AND be.LearningPathID = lpua.LearningPathID

		TRUNCATE TABLE #batchEntries;
	END
	RETURN 0

END TRY
 BEGIN CATCH		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spOrgSanitizationLearningPathUserActivity] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spOrgSanitizationLearningPathUserActivity.sql
GO

-- BEGIN dbo/Tables/AspNetUserTokens.sql
CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId]        NVARCHAR (450) NOT NULL,
    [LoginProvider] NVARCHAR (128) NOT NULL,
    [Name]          NVARCHAR (128) NOT NULL,
    [Value]         NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED ([UserId] ASC, [LoginProvider] ASC, [Name] ASC),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


-- END dbo/Tables/AspNetUserTokens.sql
GO

-- BEGIN dbo/Tables/AspNetUsers.sql
CREATE TABLE [dbo].[AspNetUsers] (
    [Id]                      NVARCHAR (450)     NOT NULL,
    [UserName]                NVARCHAR (256)     NULL,
    [NormalizedUserName]      NVARCHAR (256)     NULL,
    [Email]                   NVARCHAR (256)     NULL,
    [NormalizedEmail]         NVARCHAR (256)     NULL,
    [EmailConfirmed]          BIT                NOT NULL,
    [PasswordHash]            NVARCHAR (MAX)     NULL,
    [SecurityStamp]           NVARCHAR (MAX)     NULL,
    [ConcurrencyStamp]        NVARCHAR (MAX)     NULL,
    [PhoneNumber]             NVARCHAR (MAX)     NULL,
    [PhoneNumberConfirmed]    BIT                NOT NULL,
    [TwoFactorEnabled]        BIT                NOT NULL,
    [LockoutEnd]              DATETIMEOFFSET (7) NULL,
    [LockoutEnabled]          BIT                NOT NULL,
    [AccessFailedCount]       INT                NOT NULL,
    [PasswordChangeRequired]  BIT                NOT NULL DEFAULT 0,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex]
    ON [dbo].[AspNetUsers]([NormalizedUserName] ASC) WHERE ([NormalizedUserName] IS NOT NULL);


GO
CREATE NONCLUSTERED INDEX [EmailIndex]
    ON [dbo].[AspNetUsers]([NormalizedEmail] ASC);


-- END dbo/Tables/AspNetUsers.sql
GO

-- BEGIN dbo/Tables/AspNetUserRoles.sql
CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] NVARCHAR (450) NOT NULL,
    [RoleId] NVARCHAR (450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId]
    ON [dbo].[AspNetUserRoles]([RoleId] ASC);


-- END dbo/Tables/AspNetUserRoles.sql
GO

-- BEGIN dbo/Tables/AspNetUserLogins.sql
CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider]       NVARCHAR (128) NOT NULL,
    [ProviderKey]         NVARCHAR (128) NOT NULL,
    [ProviderDisplayName] NVARCHAR (MAX) NULL,
    [UserId]              NVARCHAR (450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId]
    ON [dbo].[AspNetUserLogins]([UserId] ASC);


-- END dbo/Tables/AspNetUserLogins.sql
GO

-- BEGIN dbo/Tables/AspNetUserClaims.sql
CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [UserId]     NVARCHAR (450) NOT NULL,
    [ClaimType]  NVARCHAR (MAX) NULL,
    [ClaimValue] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId]
    ON [dbo].[AspNetUserClaims]([UserId] ASC);


-- END dbo/Tables/AspNetUserClaims.sql
GO

-- BEGIN dbo/Tables/AspNetRoles.sql
CREATE TABLE [dbo].[AspNetRoles] (
    [Id]               NVARCHAR (450) NOT NULL,
    [Name]             NVARCHAR (256) NULL,
    [NormalizedName]   NVARCHAR (256) NULL,
    [ConcurrencyStamp] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex]
    ON [dbo].[AspNetRoles]([NormalizedName] ASC) WHERE ([NormalizedName] IS NOT NULL);


-- END dbo/Tables/AspNetRoles.sql
GO

-- BEGIN dbo/Tables/AspNetRoleClaims.sql
CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [RoleId]     NVARCHAR (450) NOT NULL,
    [ClaimType]  NVARCHAR (MAX) NULL,
    [ClaimValue] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId]
    ON [dbo].[AspNetRoleClaims]([RoleId] ASC);


-- END dbo/Tables/AspNetRoleClaims.sql
GO

-- BEGIN MSLCatalog/Tables/EdgeDevice.sql
CREATE TABLE [MSLCatalog].[EdgeDevice]
(
	[DeviceId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[DeviceName] NVARCHAR(256) NOT NULL UNIQUE,
	[DevicePrefix] NVARCHAR(10) UNIQUE,
	[CreatedAt] DATETIME2 NOT NULL DEFAULT getutcdate(),
	[UpdatedAt] DATETIME2 NOT NULL DEFAULT getutcdate(),
	[IsActive] BIT NOT NULL DEFAULT 1,
	[UsedSpace] [int] NOT NULL DEFAULT 0,
	[AvailableSpace] [int] NOT NULL DEFAULT 0,
	[TotalSpace] [int] NOT NULL DEFAULT 0
)

-- END MSLCatalog/Tables/EdgeDevice.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateUsersOrganization.sql
CREATE PROCEDURE MSLCatalog.spUpdateUsersOrganization 
    @userIds varchar(max),
    @toOrgId int,
    @isGlobalContent bit
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY
    DECLARE @UserId int

    -- Create a temp table with user ids.
    DECLARE @UserIds_Table TABLE (
      UserId int
    )
    
    INSERT INTO @UserIds_Table
      SELECT value
        FROM MSLCatalog.FnSplit(@userIds, ',')

    DECLARE @UserIds_Table_Cursor CURSOR
    SET @UserIds_Table_Cursor = CURSOR FOR
      SELECT UserId
        FROM @UserIds_Table

    OPEN @UserIds_Table_Cursor
    FETCH NEXT FROM @UserIds_Table_Cursor INTO @UserId
    WHILE @@FETCH_STATUS = 0
    BEGIN
      DECLARE @fromOrgId int = NULL
      SELECT @fromOrgId = OrganizationID
        FROM MSLCatalog.MLXUser
        WHERE UserID = @UserId

      -- Moving user from
      --    1. Default org
      --        a. Global content switched on
      --            Do not deassign any course - Do nothing
      --        b. Global content switched off
      --            Deassign all the courses
      --    2. Custom org
      --        a. Global content switched on
      --            Do not deassign courses from default org
      --        b. Global content switched off
      --            Deassign all the courses

      -- 1.b and 2.b
      IF @isGlobalContent != 1
        DELETE FROM MSLCatalog.CourseUsers
          WHERE UserId = @UserId;
        
        DELETE FROM [MSLCatalog].[UserCourseEnrollments]
          WHERE [UserId] = @UserId;

      -- 2.a
      IF @fromOrgId != 1 AND @isGlobalContent = 1
        
        -- [todo: scaling] remove after march23 release
        DELETE FROM MSLCatalog.CourseUsers
          WHERE CourseId IN
            (SELECT CourseId 
               FROM MSLCatalog.Course
               WHERE OrgId != 1
               AND OrgId = @fromOrgId)
          AND UserId = @UserId

        DELETE FROM [MSLCatalog].[UserCourseEnrollments]
          WHERE CourseId IN
            (SELECT CourseId 
               FROM [MSLCatalog].[Course]
               WHERE OrgId != 1
               AND OrgId = @fromOrgId)
          AND UserId = @UserId

      FETCH NEXT FROM @UserIds_Table_Cursor INTO @UserId
    END

    -- Remove user entries from all assigned learning paths.
    DELETE FROM MSLCatalog.LearningPathUserActivity
      WHERE LearningPathId IN
        (SELECT LearningPathId
          FROM MSLCatalog.LearningPath
          WHERE OrgId = @fromOrgId)
      AND UserId IN
        (SELECT UserId 
          FROM @UserIds_Table)

    -- Remove user entries from all assigned groups.
    DELETE FROM MSLCatalog.GroupUser
    WHERE GroupId IN 
      (SELECT GroupId
        FROM MSLCatalog.[Group]
        WHERE OrgId = @fromOrgId)
      AND UserId IN 
       (SELECT UserId
         FROM @UserIds_Table)

    UPDATE MSLCatalog.MLXUser
      SET OrganizationID = @toOrgId
      WHERE UserId IN 
        (SELECT UserId
          FROM @UserIds_Table)

    -- Cleaning up.
    DELETE @UserIds_Table
    CLOSE @UserIds_Table_Cursor
    DEALLOCATE @UserIds_Table_Cursor
  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
ON OBJECT :: MSLCatalog.spUpdateUsersOrganization TO MLXSQLService AS MLXOwner;

-- END MSLCatalog/Stored Procedures/spUpdateUsersOrganization.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spAssignCourseToUsers.sql
CREATE PROCEDURE MSLCatalog.spAssignCourseToUsers   
    @courseId int,  
    @userIds varchar(max)  
AS  
BEGIN  
  BEGIN TRY  
    DECLARE @UserId int  
  
    -- Create a temp table with user ids.  
    DECLARE @UserIds_Table TABLE (  
      UserId int  
    )  
  
    -- Add user ids to temp table.  
    INSERT INTO @UserIds_Table  
      SELECT  
        value  
      FROM MSLCatalog.FnSplit(@userIds, ',')  
  
    DECLARE @UserIds_Table_Cursor CURSOR  
    SET @UserIds_Table_Cursor = CURSOR FOR  
    SELECT  
      UserId  
    FROM @UserIds_Table  
  
    OPEN @UserIds_Table_Cursor  
    FETCH NEXT FROM @UserIds_Table_Cursor INTO @userId  
    WHILE @@FETCH_STATUS = 0  
    BEGIN
      IF (NOT EXISTS (SELECT  
          1  
        FROM MSLCatalog.CourseUsers  
        WHERE CourseId = @courseId  
        AND UserId = @userId)  
        )  
      BEGIN  
        INSERT INTO MSLCatalog.CourseUsers 
          VALUES (@courseId, @userId, GETUTCDATE())
      END 
      
      -- this will be only table to insert to when admin assigns
      -- course user inserts will be removed in later release
      IF (NOT EXISTS (SELECT  
          1  
        FROM MSLCatalog.UserCourseEnrollments  
        WHERE CourseId = @courseId  
        AND UserId = @userId)  
        )  
      BEGIN  
        INSERT INTO MSLCatalog.UserCourseEnrollments  
          VALUES (@courseId, @userId, GETUTCDATE())  
      END 
	  
	  IF (EXISTS (SELECT
	  1 FROM MSLCatalog.LearnerCourseActivity
	  WHERE CourseID = @courseId
	  AND UserID = @UserId)
	  )
		BEGIN
			UPDATE MSLCatalog.LearnerCourseActivity
            SET CourseEndDatetime =
                CASE WHEN CompletionStatus = 1 THEN GETUTCDATE()
                ELSE NULL END,
            CourseStartDatetime = GETUTCDATE()
            WHERE CourseID = @courseId
			AND UserID = @UserId
		END
      FETCH NEXT FROM @UserIds_Table_Cursor INTO @userId  
    END  
  
    -- Cleaning up.  
    DELETE @UserIds_Table  
    CLOSE @UserIds_Table_Cursor  
    DEALLOCATE @UserIds_Table_Cursor  
  END TRY  
  BEGIN CATCH  
    DECLARE @error nvarchar(max)  
    SELECT  
      @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())  
  
    -- log the error into ErrorLog table  
    DECLARE @ErrorLogIDOut int  
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;  
  
    -- Call the procedure to raise the original error.  
    EXEC MSLCatalog.spRethrowError;  
  
    RETURN -1  
  END CATCH  
END
GO
GRANT EXECUTE
ON OBJECT :: MSLCatalog.spAssignCourseToUsers TO MLXSQLService AS MLXOwner;

-- END MSLCatalog/Stored Procedures/spAssignCourseToUsers.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetOrganizationUserInfo.sql
-- This sp return user
--  UserId, 
--  FirstName,
--  LastName,
--  EmailAddress,
--  CustomProfileFields,
--  Groups
-- of the users in an organization. 

CREATE PROCEDURE MSLCatalog.spGetOrganizationUserInfo
  @orgId INT,
  @skip INT, 
  @take INT
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY

    -- Creating temp table to store user info
    CREATE TABLE #TempUsers
    (
      UserId INT,
      FirstName NVARCHAR(256),
      LastName NVARCHAR(256),
      EmailAddress NVARCHAR(512),
      CustomProfileFields NVARCHAR (MAX)
    )

    CREATE CLUSTERED INDEX [CIdx_SU_UserId] 
      ON #TempUsers ([UserId])

    -- Insert users from 'MLXUser' belonging to the selected organization.
    INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, CustomProfileFields)
      SELECT UserID, FirstName, LastName, EmailAddress, CustomProfileFields
        FROM  MSLCatalog.MLXUser 
        WHERE OrganizationID = @orgId AND UserID > 0 AND ObjectType = 0 
        ORDER BY UserId 
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY

    -- For each user find all the groups user is part of,
    -- find group names and contact them with ';'
    SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields, STRING_AGG(G.GroupName, ';') GroupNames
      FROM #TempUsers U
        LEFT JOIN MSLCatalog.GroupUser GU
          ON U.UserID = GU.UserId
        LEFT JOIN MSLCatalog.[Group] G
          ON GU.GroupID = G.GroupID
      GROUP BY U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields
      ORDER BY U.UserId DESC

  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
  ON OBJECT::MSLCatalog.spGetOrganizationUserInfo TO MLXSQLService AS MLXOwner;

-- END MSLCatalog/Stored Procedures/Analytics/spGetOrganizationUserInfo.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetSelectedUserInfo.sql
-- This sp return user
--  UserId, 
--  FirstName,
--  LastName,
--  EmailAddress,
--  CustomProfileFields,
--  Groups
-- of the users in an organization.

CREATE PROCEDURE MSLCatalog.spGetSelectedUserInfo
    @contacts VARCHAR(max)
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY

    -- Create a temp table with user contacts.
    DECLARE @Contacts_Table TABLE (
      Contact VARCHAR(256)
    )
    INSERT INTO @Contacts_Table
      SELECT value
      FROM MSLCatalog.FnSplit(@contacts, ',')

    -- Creating temp table to store user info
    CREATE TABLE #TempUsers
    (
      UserId INT,
      FirstName NVARCHAR(256),
      LastName NVARCHAR(256),
      EmailAddress NVARCHAR(512),
      CustomProfileFields NVARCHAR (MAX)
    )

    CREATE CLUSTERED INDEX [CIdx_SU_UserId] 
      ON #TempUsers ([UserId])

    -- Insert selected users from 'MLXUser'.
    INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, CustomProfileFields)
      SELECT UserID, FirstName, LastName, EmailAddress, CustomProfileFields
        FROM  MSLCatalog.MLXUser 
        WHERE EmailAddress IN
          (SELECT Contact 
            FROM @Contacts_Table)

    -- For each user find all the groups user is part of,
    -- find group names and contact them with ';'
    SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields, STRING_AGG(G.GroupName, ';') GroupNames
      FROM #TempUsers U
        LEFT JOIN MSLCatalog.GroupUser GU
          ON U.UserID = GU.UserId
        LEFT JOIN MSLCatalog.[Group] G
          ON GU.GroupID = G.GroupID
      GROUP BY U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields
      ORDER BY U.UserId DESC

      -- Cleaning up.
    DELETE @Contacts_Table

  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
  ON OBJECT::MSLCatalog.spGetSelectedUserInfo TO MLXSQLService AS MLXOwner;

-- END MSLCatalog/Stored Procedures/Analytics/spGetSelectedUserInfo.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/Analytics/spGetOrganizationSelectedUserInfo.sql
-- This sp return user
--  UserId, 
--  FirstName,
--  LastName,
--  EmailAddress,
--  CustomProfileFields,
--  Groups
-- of the users in an organization.

CREATE PROCEDURE MSLCatalog.spGetOrganizationSelectedUserInfo
    @orgId INT,
    @contacts VARCHAR(max)
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY

    -- Create a temp table with user contacts.
    DECLARE @Contacts_Table TABLE (
      Contact VARCHAR(256)
    )
    INSERT INTO @Contacts_Table
      SELECT value
      FROM MSLCatalog.FnSplit(@contacts, ',')

    -- Creating temp table to store user info
    CREATE TABLE #TempUsers
    (
      UserId INT,
      FirstName NVARCHAR(256),
      LastName NVARCHAR(256),
      EmailAddress NVARCHAR(512),
      CustomProfileFields NVARCHAR (MAX)
    )

    CREATE CLUSTERED INDEX [CIdx_SU_UserId] 
      ON #TempUsers ([UserId])

    -- Insert select users from 'MLXUser' belonging to the selected organization.
    INSERT INTO #TempUsers (UserId, FirstName, LastName, EmailAddress, CustomProfileFields)
      SELECT UserID, FirstName, LastName, EmailAddress, CustomProfileFields
        FROM  MSLCatalog.MLXUser 
        WHERE OrganizationID = @orgId AND 
          EmailAddress IN
            (SELECT Contact 
              FROM @Contacts_Table)

    -- For each user find all the groups user is part of,
    -- find group names and contact them with ';'
    SELECT U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields, STRING_AGG(G.GroupName, ';') GroupNames
      FROM #TempUsers U
        LEFT JOIN MSLCatalog.GroupUser GU
          ON U.UserID = GU.UserId
        LEFT JOIN MSLCatalog.[Group] G
          ON GU.GroupID = G.GroupID
      GROUP BY U.UserId, U.FirstName, U.LastName, U.EmailAddress, U.CustomProfileFields
      ORDER BY U.UserId DESC

    -- Cleaning up.
    DELETE @Contacts_Table

  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
  ON OBJECT::MSLCatalog.spGetOrganizationSelectedUserInfo TO MLXSQLService AS MLXOwner;

-- END MSLCatalog/Stored Procedures/Analytics/spGetOrganizationSelectedUserInfo.sql
GO

-- BEGIN MSLCatalog/Tables/GlobalConfig.sql
CREATE TABLE [MSLCatalog].[GlobalConfig]
(
	[GCId] INT NOT NULL PRIMARY KEY, 
    [Settings] VARCHAR(MAX) NOT NULL, 
	[Idp] VARCHAR(MAX) NOT NULL, 
	[Version]	NVARCHAR(MAX) NULL,
	CONSTRAINT [GlobalConfig Settings must be formatted as JSON]
	CHECK ( ISJSON(Settings) = NULL OR ISJSON(Settings)>0 )
)

-- END MSLCatalog/Tables/GlobalConfig.sql
GO

-- BEGIN MSLCatalog/Tables/OfflineContent.sql
 CREATE TABLE [MSLCatalog].[OfflineContent](
	[ContentId] [int] IDENTITY(1,1) NOT NULL,
	[ContentUuid] [uniqueidentifier],
	[CourseUuid] [uniqueidentifier],
	[CategoryUuid] [uniqueidentifier],
	[CategoryName] [nvarchar](256),
	[ActionType] [tinyint] NOT NULL CHECK ([ActionType] IN(0, 1, 2)) DEFAULT 0,
	[CreatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[UpdatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[IsLatest] [bit] NOT NULL DEFAULT 1,
PRIMARY KEY CLUSTERED 
(
	[ContentId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF))

-- END MSLCatalog/Tables/OfflineContent.sql
GO

-- BEGIN MSLCatalog/Tables/EdgeDeviceContentSyncState.sql
CREATE TABLE [MSLCatalog].EdgeDeviceContentSyncState(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DeviceName] [nvarchar](256) NOT NULL,
	[ContentId] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[UpdatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[IsContentSynced] [bit] NOT NULL DEFAULT 0,
	[RetryCount] [tinyint] NOT NULL DEFAULT 0
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY], 
    CONSTRAINT [FK_EdgeDeviceContentSyncState_ToOfflineContent_ContentId] FOREIGN KEY ([ContentId]) REFERENCES [MSLCatalog].[OfflineContent] ([ContentId]) 
)

GO

CREATE INDEX [IX_EdgeDeviceContentSyncState_DeviceName] ON [MSLCatalog].[EdgeDeviceContentSyncState] ([DeviceName])

-- END MSLCatalog/Tables/EdgeDeviceContentSyncState.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spDeleteUsersSoft.sql
CREATE PROCEDURE [MSLCatalog].[spDeleteUsersSoft]
@UserIds VARCHAR(MAX)
AS
BEGIN
    BEGIN TRY
        -- Starting transaction
        BEGIN TRANSACTION

        DECLARE @UserIdTable TABLE (id INT);
		DECLARE @BatchTable TABLE (id INT);
        DECLARE @SoftDeletedUserContactIdentifier varchar(20) 
        SET @SoftDeletedUserContactIdentifier = '__deleted'

        -- Converting UserIds string provided to table
        INSERT INTO @UserIdTable
        SELECT Value FROM MSLCatalog.FnSplit(@UserIds, ',');

        -- Setting batch size. 
        -- Note: Keep in mind SQL server performs lock escalation to table level if page locks exceeds 5000
        DECLARE @batchSize INT;
        SET @batchSize = 1000;

        -- looping until UserIdTable is not empty
        WHILE EXISTS (SELECT 1 FROM @UserIdTable)
		BEGIN
            -- Creating batch of UserIDs, sorted by Id to optimize disk reads
            INSERT INTO @BatchTable
			SELECT TOP (@BatchSize) Id FROM @UserIdTable ORDER BY Id

            -- Performing soft Delete
            Update MLXUser
            SET isActive = 0,
                EmailAddress = CONCAT(EmailAddress, @SoftDeletedUserContactIdentifier),
                ObjectID = CASE WHEN ObjectID IS NOT NULL THEN CONCAT(ObjectID, @SoftDeletedUserContactIdentifier) END
            FROM MLXUser MU
            JOIN @BatchTable BU ON MU.UserID = BU.id

            -- Removing batch of ids from UserIdTable 
            DELETE @UserIdTable 
			FROM @UserIdTable U
            JOIN @BatchTable BU ON U.id = BU.id;

            -- Emptying processed UserIds in BatchTable
            DELETE @BatchTable;
        END

        -- Commiting transaction
        COMMIT TRANSACTION 
    END TRY
	BEGIN CATCH
        -- Rolling back transaction
        ROLLBACK TRANSACTION
	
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
    ON OBJECT::MSLCatalog.spDeleteUsersSoft TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spDeleteUsersSoft.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spGetRegisteredCoursesV2.sql
/* This sp is to get registered courses for a user with category details and completion percentage of that user in the courses */
/* this is an optimized version as compared to reading from CourseUsers table */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredCoursesV2]
	@userId INT,
	@contentLanguage INT
AS
BEGIN
	SET NOCOUNT ON;

	WITH registeredCoursesIdsAndPriority AS (
		-- Get all auto-enroll course Ids
		-- auto-enroll courses do not support content localization
		-- so content language filter is not needed. however, (courseId, parentCourseId)
		-- filter so that an index scan is triggered rather than using the SQL hash set operator
		-- which is costly in terms of execution speed
		SELECT
			c.[courseId] AS [courseId],
			0 AS [priority]
		FROM mslcatalog.course AS c
		WHERE c.[courseId] = c.[parentCourseId] AND c.[isPublished] = 1 AND c.[courseRegistrationFlow] = 1

		UNION ALL

		-- Get all courses registered via groups
		-- (all courses assigned to groups will be published and self/admin enroll
		-- hence isPublished and courseRegistrationFlow check is not required)
		SELECT
			c.[courseId] AS [courseId],
			MAX(cg.[priority]) AS [priority]
		FROM mslcatalog.groupUser AS gu
		INNER JOIN mslcatalog.courseGroup AS cg
			ON cg.[groupId] = gu.[groupId] AND gu.[userId] = @userId
		INNER JOIN mslcatalog.course AS c
			ON c.[parentCourseId] = cg.[courseId]
		GROUP BY c.[courseId]

		UNION ALL

		-- Get all self registered/admin assigned courses (excluding ones enrolled via group)
		SELECT
			c.[courseId] AS [courseId],
			0 AS [priority]
		FROM mslcatalog.userCourseEnrollments AS uce
		INNER JOIN mslcatalog.course AS c
			ON c.[parentCourseId] = uce.[courseId] AND uce.[userId] = @userId		
	)

	SELECT
		o.[offerId],
		o.[offerName],
		o.[localizedOfferNames],
		o.[defaultLanguageCode],
		c.[courseId],
		c.[courseName],
		c.[Description] as [courseDescription],
		c.[courseIconFileURL],
		c.[certificateStatus],
		c.[courseRegistrationFlow],
		c.[importContentType],
		c.[importContentURL],
		c.[parentCourseId],
		c.[contentLanguage],
		lca.[courseEndDateTime],
		rci.[priority],
		
		-- Calculating completion percentage
		-- If count of courseItmes in the course is greater than 0,
		-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
		-- else select 0 as completion percentage
		-- Casting as float so that percentage is computed as float and decimal points are not truncated
		CASE WHEN (c.[numPublishedLessons] + c.[numPublishedKCs]) > 0
			THEN CAST(COUNT(DISTINCT lmp.[lmpId]) AS FLOAT) / (c.[numPublishedLessons] + c.[numPublishedKCs]) * 100
		ELSE CAST(0 AS FLOAT) END AS [completionPercentage],

		CAST((c.[numPublishedLessons] + c.[numPublishedKCs]) AS INT) AS [childCount]

	FROM registeredCoursesIdsAndPriority AS rci

	INNER JOIN mslcatalog.course AS c
		ON c.[courseId] = rci.[courseId]
	LEFT OUTER JOIN mslcatalog.learnerModuleProgress AS lmp
		ON lmp.[courseId] = rci.[courseId] AND lmp.[userId] = @userId AND lmp.[isComplete] = 1
	LEFT OUTER JOIN mslcatalog.learnerCourseActivity AS lca
		ON lca.[userId] = @userId AND lca.[courseId] = rci.[courseId]
	INNER JOIN mslcatalog.offerProduct AS op
		ON op.[courseId] = rci.[courseId]
	INNER JOIN mslcatalog.offer AS o
		ON o.[offerId] = op.[offerId]

	WHERE c.[courseId] = c.[parentCourseId] OR c.[contentLanguage] = @contentLanguage

	GROUP BY
		o.[offerId],
		o.[offerName],
		o.[localizedOfferNames],
		o.[defaultLanguageCode],
		c.[courseId],
		c.[courseName],
		c.[Description],
		c.[courseIconFileURL],
		c.[certificateStatus],
		c.[courseRegistrationFlow],
		c.[importContentType],
		c.[importContentURL],
		c.[parentCourseId],
		c.[contentLanguage],
		c.[numPublishedLessons],
		c.[numPublishedKCs],
		lca.[courseEndDateTime],
		rci.[priority]

	ORDER BY o.[offerName], c.[courseName];

END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredCoursesV2] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spGetRegisteredCoursesV2.sql
GO

-- BEGIN MSLCatalog/Tables/UserCourseEnrollments.sql
/*
***[IMPORTANT]***
This table is the V2 of MSLCatalog.CourseUsers which will store only non-group assigned enrollments
Eventually, the MSLCatalog.CourseUsers table will be dropped and this will be the primary enrollment
mapping table. Until then, both this table and the MSLCatalog.CourseUsers table should be modified in
all modify paths (insert, delete) to maintain rollback compatibility.
*/

CREATE TABLE [MSLCatalog].[UserCourseEnrollments]
(
    [UserCourseEnrollmentId] INT IDENTITY(1, 1) NOT NULL PRIMARY KEY NONCLUSTERED,
	[CourseId] INT NOT NULL, 
    [UserId] INT NOT NULL, 
    [EnrollmentDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
	CONSTRAINT [FK_Course_UserCourseEnrollments_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_UserCourseEnrollments_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE,
    CONSTRAINT [Unique_UserCourseEnrollments_CourseIdUserId] UNIQUE ([CourseId], [UserId])
);
GO

CREATE CLUSTERED INDEX [CIdx_UserCourseEnrollments_CourseIdUserId] ON
    [MSLCatalog].[UserCourseEnrollments] ([CourseId], [UserId])
GO

CREATE NONCLUSTERED INDEX [NCIdx_UserCourseEnrollments_UserId] ON  
    [MSLCatalog].[UserCourseEnrollments] ([UserId])
GO;
-- END MSLCatalog/Tables/UserCourseEnrollments.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spListRegisteredLearningPathCourses.sql
CREATE PROCEDURE [MSLCatalog].[spListRegisteredLearningPathCourses]
	@userId INT
AS
BEGIN
	SET NOCOUNT ON;

    WITH enrolledLearningPathIds AS (
        SELECT
            LPGA.[learningPathId]
        FROM [MSLCatalog].[GroupUser] AS GU
        INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA
            ON LPGA.[groupId] = GU.[groupId] AND GU.[userId] = @userId

        UNION

        SELECT
            [learningPathId]
        FROM [MSLCatalog].[LearningPathUserActivity]
        WHERE [userId] = @userId
    )

	SELECT
        LP.[learningPathId],
        LPCM.[courseId],
        LP.[name] AS [learningPathName],
        LP.[description] AS [learningPathDescription],
        LP.[localizedNames] AS [learningPathLocalizedNames],
        LP.[localizedDescriptions] AS [learningPathLocalizedDescriptions],
        LP.[defaultLanguageCode] AS [learningPathDefaultLanguageCode],
        LP.[iconFileUrl] AS [learningPathLogo],
        LP.[orderRestrictionEnabled] AS [isOrderRestrictionEnabled]
            
    FROM enrolledLearningPathIds AS LPID
    INNER JOIN mslcatalog.learningPath AS LP
        ON LP.[learningPathId] = LPID.[learningPathId]
    INNER JOIN mslcatalog.learningPathCourseMap AS LPCM
        ON LPCM.[learningPathId] = LP.[learningPathId]

END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spListRegisteredLearningPathCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO

-- END MSLCatalog/Stored Procedures/spListRegisteredLearningPathCourses.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spMigrateCourseUserEntries.sql
CREATE PROCEDURE [MSLCatalog].[spMigrateCourseUserEntries]
	@offset INT,
	@batchSize INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @adminAndSelfEnrollmentMigrationEntries TABLE (courseId INT, userId INT, enrollmentDate DATETIME);
	
	BEGIN TRY

		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[MLXUser]'))
		BEGIN
			--- Get all migration entries
			INSERT INTO
				@adminAndSelfEnrollmentMigrationEntries
			SELECT
				CU.[courseId],
				CU.[userId],
				CU.[createdDate]
			FROM [MSLCatalog].[CourseUsers] AS CU
			WHERE CU.[UserId] BETWEEN (@offset + 1) AND (@offset + @batchSize) AND NOT EXISTS (
				SELECT 1
				FROM [MSLCatalog].[GroupUser] AS GU
				INNER JOIN [MSLCatalog].[CourseGroup] AS CG
					ON CG.[groupId] = GU.[groupId] AND CG.[courseId] = CU.[courseId] AND GU.[userId] = CU.[userId]
			);

			--- insert into UserCourseEnrollments table
			--- left outer join to UserCourseEnrollments table to ensure we are performing
			--- INSERT IF NOT EXISTS and duplicate entry insertion doesn't fail the query
			INSERT INTO [MSLCatalog].[UserCourseEnrollments] (courseId, userId, enrollmentDate)
			SELECT
				ME.[courseId],
				ME.[userId],
				ME.[enrollmentDate]
			FROM @adminAndSelfEnrollmentMigrationEntries AS ME
			LEFT OUTER JOIN [MSLCatalog].[UserCourseEnrollments] AS UCE
				ON UCE.[courseId] = ME.[courseId] AND UCE.[userId] = ME.[userId]
			WHERE UCE.[courseId] IS NULL AND UCE.[userId] IS NULL;
	
			RETURN 1;
		END

		RETURN 0;
	END TRY
	BEGIN CATCH

		--- return -1 to signal stored procedure error
		RETURN -1;
		
	END CATCH
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spMigrateCourseUserEntries] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spMigrateCourseUserEntries.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spRectifyCourseCompletionDate.sql
/* This SP is used to update CourseEndDatetime column in LearnerCourseActivity table as maximum of CompletedDate column in LearnerModuleProgress table 
*/
CREATE PROCEDURE [MSLCatalog].[spRectifyCourseCompletionDate]
	@offset INT,
	@batchSize INT
AS
BEGIN         
	SET NOCOUNT ON;

	DECLARE @lcaBatch TABLE (learnerCourseActivityId INT, courseCompletionDate DATETIME);

	BEGIN TRY
	
		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[LearnerCourseActivity]'))
		BEGIN
			-- get the completion date for the course
			-- basis the maximum of completed date of its underlying lessons/assessments
			INSERT INTO @lcaBatch
			SELECT
				LCA.[learnerCourseActivityId],
				MAX(LMP.[completedDate])
			FROM
				[MSLCatalog].[LearnerCourseActivity] AS LCA 
			INNER JOIN [MSLCatalog].[LearnerModuleProgress] AS LMP 
				ON LCA.[userId] = LMP.[userId] AND LCA.[courseId] = LMP.[courseId] 
			WHERE LCA.[learnerCourseActivityId] BETWEEN (@offset + 1) AND (@offset + @batchSize) AND LCA.[completionStatus] = 1
			GROUP BY
				LCA.[learnerCourseActivityId];

			UPDATE
				LCA
			SET
				courseEndDatetime = LCAB.[courseCompletionDate]
			FROM  
				[MSLCatalog].[LearnerCourseActivity] AS LCA 
			INNER JOIN @lcaBatch AS LCAB 
				ON LCA.[learnerCourseActivityId] = LCAB.[learnerCourseActivityId];			
		
			RETURN 1;
		END
		
		RETURN 0;
	END TRY
	BEGIN CATCH

		--- return -1 to signal stored procedure error
		RETURN -1;
		
	END CATCH
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spRectifyCourseCompletionDate] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spRectifyCourseCompletionDate.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spConvertContactToLowerCase.sql
/* This SP is used to convert the EmailAddress column value to lower case in the MLXUser table */
CREATE PROCEDURE [MSLCatalog].[spConvertContactToLowerCase]
	@offset INT,
	@batchSize INT
AS
BEGIN         
	SET NOCOUNT ON;

	BEGIN TRY
	
		-- IDENT_CURRENT() returns the last identity value generated for a specific table in any session and any scope
		IF (@offset <= IDENT_CURRENT('[MSLCatalog].[MLXUser]'))
		BEGIN
		
			UPDATE
				[MSLCatalog].[MLXUser]
			SET
				EmailAddress = LOWER(EmailAddress)
			WHERE 
				UserID BETWEEN (@offset + 1) AND (@offset + @batchSize) AND ObjectType = 0;			
		
			RETURN 1;
		END
		
		RETURN 0;
	END TRY
	BEGIN CATCH

		--- return -1 to signal stored procedure error
		RETURN -1;
		
	END CATCH
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spConvertContactToLowerCase] TO [MLXSQLService]
    AS [MLXOwner];
GO
-- END MSLCatalog/Stored Procedures/spConvertContactToLowerCase.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spUpdateOrgAdminsForCategory.sql
CREATE PROCEDURE [MSLCatalog].[spUpdateOrgAdminsForCategory]
	@offerId int,
	@toOrgId int,
	@fromOrgId int,
	@isGlobalContentEnabledFlag BIT,
	@byUserId int
AS
BEGIN

-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
-- Error Codes: 60000 access denied

  SET NOCOUNT ON
    
  BEGIN TRY
  	-- Audit the attempt
	DECLARE @auditLogId int;
	EXEC MSLCatalog.spAddAuditLog @byUserId, 'Update Category Admins', 'Category', @offerId, 'From Org', @fromOrgId, @toOrgId, null, null, @auditLogId out;

	-- Remove the admins for the course from the old org
	DELETE ci
	FROM MSLCatalog.CourseInstructors ci
		INNER JOIN MSLCatalog.OrganizationAdmins oa ON ci.InstructorEmailId = oa.AdminEmailId AND oa.OrganizationId = @fromOrgId
		INNER JOIN MSLCatalog.OfferProduct op ON ci.CourseId = op.CourseId AND op.OfferId = @offerId; 
		

	-- Remove offer admins from old org
	DELETE oa
	FROM MSLCatalog.OfferAdmins oa
		INNER JOIN MSLCatalog.OrganizationAdmins ora ON oa.AdminEmailId = ora.AdminEmailId 
			AND ora.OrganizationId = @fromOrgId 
			AND oa.OfferId = @offerId;

	-- Add New Org's admins as Category's Admins
	WITH 
	OfferAdminsToAdd AS (
		SELECT AdminEmailId
		FROM MSLCatalog.OrganizationAdmins
		WHERE OrganizationId = @toOrgId
			AND NOT EXISTS (
				SELECT 1
				FROM MSLCatalog.OfferAdmins
				WHERE AdminEmailId = OrganizationAdmins.AdminEmailId
					AND OfferId = @offerId
			)
	)
	INSERT INTO MSLCatalog.OfferAdmins (AddedBy, AdminEmailId, OfferId)
	SELECT @byUserId, AdminEmailId, @offerId
	FROM OfferAdminsToAdd;
	
	-- Add New Org's admins as Course's Admins
	With
	CourseInstructorsToAdd AS (
		SELECT oa.AdminEmailId, op.CourseID, oa.AdminEmailId AS CreatedBy
		FROM MSLCatalog.OrganizationAdmins oa
		CROSS APPLY (
			SELECT op.CourseID
			FROM MSLCatalog.OfferProduct op
			WHERE op.OfferID = @offerId
		) op
		WHERE oa.OrganizationId = @toOrgId
			AND NOT EXISTS (
				SELECT 1
				FROM MSLCatalog.CourseInstructors ci
				WHERE ci.InstructorEmailId = oa.AdminEmailId
					AND ci.CourseID = op.CourseID
			)
	)
	INSERT INTO MSLCatalog.CourseInstructors (InstructorEmailId, CourseId, CreatedBy)
	SELECT AdminEmailId, CourseID, CreatedBy
	FROM CourseInstructorsToAdd;

  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateOrgAdminsForCategory] TO [MLXSQLService]
    AS [MLXOwner];
-- END MSLCatalog/Stored Procedures/spUpdateOrgAdminsForCategory.sql
GO

-- BEGIN MSLCatalog/Tables/PendingMigrations.sql
CREATE TABLE [MSLCatalog].[PendingMigrations]
(
	[PendingMigrationId] INT IDENTITY(1, 1) NOT NULL,
	[TaskType] INT NOT NULL,
	[JobStatus] TINYINT DEFAULT 0 NOT NULL,
	[Offset] INT DEFAULT 0 NOT NULL,
	[LastProcessedBatch] INT DEFAULT 0 NOT NULL,
	[CreateDateTime] DATETIME DEFAULT GETUTCDATE() NOT NULL,
	[ChangeDateTime] DATETIME DEFAULT GETUTCDATE() NOT NULL,

	CONSTRAINT [NCIdx_PK_PendingMigrations] PRIMARY KEY NONCLUSTERED ([PendingMigrationId] ASC),
	CONSTRAINT [Unique_TaskType_PendingMigrations] UNIQUE ([TaskType])
);
GO

CREATE CLUSTERED INDEX [CIdx_PendingMigrations_TaskType]
	ON [MSLCatalog].[PendingMigrations] ([TaskType] ASC, [JobStatus])
GO

-- END MSLCatalog/Tables/PendingMigrations.sql
GO

-- BEGIN MSLCatalog/Tables/OfflineSyncTrack.sql
CREATE TABLE [MSLCatalog].[OfflineSyncTrack](

	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RequestId] [int] NOT NULL,
	[UniqueId] [uniqueidentifier] NOT NULL,
	[ContentTypeId] [int] NOT NULL,
	[SyncedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF))
-- END MSLCatalog/Tables/OfflineSyncTrack.sql
GO

-- BEGIN MSLCatalog/Stored Procedures/spMigrateUserContact.sql
/* This SP is used to migrate user contact to new contact */
CREATE PROCEDURE [MSLCatalog].[spMigrateUserContact]  
    @currentContact NVARCHAR(256),   
    @newContact NVARCHAR(256),  
    @errorCode INT = 0 OUTPUT  
AS  
BEGIN      
BEGIN TRY  
    BEGIN TRANSACTION  
        DECLARE @AdminUserId INT = -51 -- -51 denotes the call is for Phone Auth Migration and Admin check needs to be skipped  
        DECLARE @UserIdToBeDeletedString VARCHAR(MAX) = (SELECT UserID FROM MSLCatalog.MLXUser WHERE EmailAddress = @newContact)  
        EXEC @errorCode =  MSLCatalog.spDeleteUsersFromDB @AdminUserId, @UserIdToBeDeletedString -- Delete user with new contact if exists  
  
        IF (@errorCode = 0)  
        BEGIN  
            EXEC MSLCatalog.spUpdateUserContact @currentContact, @newContact, @errorCode out  
  
            IF (@errorCode = 1431)  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'A user with same contact already exists' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
            ELSE IF (@errorCode = 1430)  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'No existing user found with given contact' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
            ELSE  
            BEGIN  
                UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 1 where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
            END  
        END  
        ELSE  
        BEGIN  
            UPDATE MSLCatalog.ContactMigrationMapping set MigrationStatus = 2, ErrorMessage = 'Failed to delete user' where NewContact = @newContact; -- MigrationStatus -> 2 indicates failed status  
        END  
    COMMIT TRANSACTION  
END TRY  
  
BEGIN CATCH  
    IF @@TRANCOUNT > 0  
        ROLLBACK TRANSACTION  
    -- Call the procedure to raise the original error.  
    EXEC MSLCatalog.spRethrowError;  
      
    -- log the error into ErrorLog table  
    DECLARE @ErrorLogIDOut int  
    EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;   
  
    RETURN -1        
END CATCH  
  
RETURN @errorCode  
END  
;  
GO  
GRANT EXECUTE  
    ON OBJECT::MSLCatalog.spMigrateUserContact TO [MLXSQLService]  
    AS [MLXOwner];  

-- END MSLCatalog/Stored Procedures/spMigrateUserContact.sql
GO

-- BEGIN MSLCatalog/Tables/ContactMigrationMapping.sql
CREATE TABLE [MSLCatalog].[ContactMigrationMapping]
(
    [MappingId]             INT IDENTITY (1, 1)     NOT NULL    PRIMARY KEY,
    [OldContact]            NVARCHAR(512)           NOT NULL, 
    [NewContact]            NVARCHAR(512)           NOT NULL, 
	[MigrationStatus]       TINYINT                 NOT NULL    DEFAULT 0,
    [ErrorMessage]          NVARCHAR(100),
    [MigrationTriggeredBy]  INT                     NOT NULL,
    [CreateDateTime] 		DATETIME 			    NOT NULL    DEFAULT (GETUTCDATE()),
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_NewContact_OldContact] ON  
 [MSLCatalog].[ContactMigrationMapping] ([NewContact], [OldContact])
GO

CREATE UNIQUE INDEX [UQ_NewContact] ON 
 [MSLCatalog].[ContactMigrationMapping] ([NewContact])
GO

CREATE UNIQUE INDEX [UQ_OldContact] ON 
 [MSLCatalog].[ContactMigrationMapping] ([OldContact])
GO

-- END MSLCatalog/Tables/ContactMigrationMapping.sql
GO

-- BEGIN MSLCatalog/Scripts/PostDeploymentScripts/Script.PostDeployment1.sql
/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

DECLARE @DefaultOrgId INT
SET @DefaultOrgId = 1;

/*Script for creating default organization if there isn't any and link subscriptions to one organization*/
IF NOT EXISTS (SELECT * FROM [MSLCatalog].Organization WHERE [OrganizationName] = 'Default')
BEGIN
	INSERT INTO [MSLCatalog].[Organization]
           ([OrganizationName]
           ,[OrganizationDesc]
           ,[CreatedBy]
           ,[UpdatedBy]
           ,[Url]
           ,[Logo])
     VALUES
           ('Default'
           ,'Default Organization'
           ,'dbo'
           ,'dbo'
           ,NULL
           ,NULL);

	UPDATE [MSLCatalog].[Subscription]
		SET [OrganizationID] = @DefaultOrgId
END

/* Creating default user */
DECLARE @DEFAULTUSERID int = -1;
DECLARE @SUPERADMINROLETYPEBITMASK int = 127;
IF NOT EXISTS (SELECT 1 FROM MSLCatalog.MLXUser WHERE UserID = @DEFAULTUSERID)
BEGIN
	SET IDENTITY_INSERT MSLCatalog.MLXUser ON 
	INSERT INTO MSLCatalog.MLXUser (UserId, CreateDateTime, ChangeDateTime, CreatedBy, EmailAddress, IsActive, OrganizationID, RoleTypeBitMaskList, FirstName, LastName)
	VALUES (@DEFAULTUSERID, GETUTCDATE(), GETUTCDATE(), @DEFAULTUSERID, 'System', 1, 1, @SUPERADMINROLETYPEBITMASK, 'System', 'System')
	SET IDENTITY_INSERT MSLCatalog.MLXUser OFF
END

/* Creating default certificate template */
DECLARE @DefaultTemplateId int = 0;
IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @DefaultTemplateId)
BEGIN
	SET IDENTITY_INSERT MSLCatalog.CertificateTemplates ON
	INSERT INTO MSLCatalog.CertificateTemplates (TemplateId, Name, TemplateUrl, Language, ChangeDatetime, CreateDatetime)
	VALUES (@DefaultTemplateId, 'Default Template', '/Content/Certificate/DefaultCertificateTemplate.pdf', 'en-US', GETUTCDATE(), GETUTCDATE())
	SET IDENTITY_INSERT MSLCatalog.CertificateTemplates OFF
END

if not exists (select * from MSLCatalog.CourseStatus)
begin
INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Approved', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Blue Sky', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Cancelled', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Locked', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('On Hold', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Planned', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Retired', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Shipped', null, getdate(), getdate(), '-1', '-1')
end

--check if dummy admin present. If yes, change the email address
declare @oldadminId int, @dummyAdminId int
select @oldadminId = UserID from MSLCatalog.MLXUser where EmailAddress = 'msri.mec@outlook.com'
if @oldadminId is null
begin
	select @dummyAdminId = UserID from MSLCatalog.MLXUser where EmailAddress = 'SangamAdmin'
	if @dummyAdminId is null --new deployment
	begin
		insert into MSLCatalog.MLXUser(ChangeDatetime, CreatedBy, EmailAddress, OrganizationID, RoleTypeBitMaskList) values (getdate(), -1, 'SangamAdmin', 1, @SUPERADMINROLETYPEBITMASK)
		select @dummyAdminId = @@IDENTITY
	end
	else
	begin
		update MSLCatalog.MLXUser SET RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = 'SangamAdmin'
	end
end
else --old (dummy) admin id exists
begin
	update MSLCatalog.MLXUser SET EmailAddress = 'SangamAdmin', RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = 'msri.mec@outlook.com'
	update MSLCatalog.AuditLog SET UserEmail = 'SangamAdmin' where UserEmail = 'msri.mec@outlook.com'
	update MSLCatalog.CourseInstructors SET InstructorEmailId = 'SangamAdmin' where InstructorEmailId = 'msri.mec@outlook.com'

	set @dummyAdminId = (select UserID from MSLCatalog.MLXUser where EmailAddress = 'SangamAdmin')
end


--create super admin based on input parameter if not yet exists
if exists (select * from MSLCatalog.MLXUser where EmailAddress = N'admin@local')
begin
	declare @roleType int
	set @roleType = (select RoleTypeBitMaskList from MSLCatalog.MLXUser where EmailAddress = N'admin@local')
	if(@roleType != @SUPERADMINROLETYPEBITMASK)
		begin
			update MSLCatalog.MLXUser set RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = N'admin@local'
		end
end
else
begin
	insert into MSLCatalog.MLXUser(ChangeDatetime, CreatedBy, EmailAddress, OrganizationID, RoleTypeBitMaskList) values (getdate(), -1, N'admin@local', 1, @SUPERADMINROLETYPEBITMASK)
end


--delete the Sangam Introduction Course from existing deployment
if exists (select * from mslcatalog.Course WHERE [CourseName] = 'Sangam Introduction Course')
begin
	declare @courseId INT

	select @courseId = C.CourseId
	from MSLCatalog.Course C
	where [CourseName] = 'Sangam Introduction Course'
	
	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID = @courseId
	-- TODO remove RootCourseProduct.
????DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID = @courseId
????-- TODO: Delete this once product table is removed.
????DELETE FROM MSLCatalog.Product WHERE ProductID = @courseId
end

/*Script for Adding Taxonomy elements*/
IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseEnrollment')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseEnrollment', 'Course Enrollment Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAssignment')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAssignment', 'Course Assignment Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseCompleted')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseCompleted', 'Course Completed Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'ForumReply')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'ForumReply', 'Forum Reply Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'ForumPost')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'ForumPost', 'New Forum Post Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAdded', 'New Course Added Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseUpdated')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseUpdated', 'Course Updated Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'QuizUnlocked')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'QuizUnlocked', 'Quiz Unlocked Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseDeadlineApproaching', 'Course Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'LessonDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'LessonDeadlineApproaching', 'Lesson Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'QuizDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'QuizDeadlineApproaching', 'Quiz Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseRecommendation')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseRecommendation', 'Course Recommendation Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAdminAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAdminAdded', 'Course Administrator Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupAdminAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupAdminAdded', 'Group Administrator Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAnnouncement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAnnouncement', 'Course Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupAnnouncement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupAnnouncement', 'Group Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupCourseAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupCourseAdded', 'Group Course Added Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Group')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Group', 'Group Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Course')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Course', 'Course Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Lesson')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Lesson', 'Lesson Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Quiz')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Quiz', 'Quiz Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Analytics')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Analytics', 'Analytics Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Forum')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Forum', 'Forum Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Jobs')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Jobs', 'Jobs Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'NotificationType' and [EnumValue] = 'Announcement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('NotificationType', 'Announcement', 'Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'NotificationType' and [EnumValue] = 'Notification')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('NotificationType', 'Notification', 'Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'Unread')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'Unread', 'Notification Unread Status update for the user')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'Read')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'Read', 'Notification Read Status update for the user')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'ActionPerformed')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'ActionPerformed', 'Notification Action Performed Status update for the user')
END
/* Taxonomy Script ends */

/* Delete unused table if exists */
DROP TABLE IF EXISTS MSLCatalog.QuestionType

/* Clean unused stored procedures */
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteKCQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionDetailForUser]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionsByIds]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionsFilter]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spImportQuestionsFromCsv]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spRemoveKCQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateQuestionError]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseEnrollmentsAndCompletionsOverTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseEnrollmentsAndCompletionsOverTimeForCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseUsersMappingWithTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnerEnrollmentsOverTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersCountForAdmin]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersCountForCategoryReport]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersInCategoryAnalytics]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteAllDataForPilot]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteUsers]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spEnrollUser]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetIsRegistered]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateAggregateScoreForAllCourses]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateReferrerPoints]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetAllCoursesForAdminReport]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseReportForCourseAdmin]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetReportForModulesInCategory]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spAddOrganizationDomain]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCertificateDetails]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetEnrolledCoursesForBaseCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateAggregateScore]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spCreateAuxiliaryCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spCreateMasterCourses]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateCourseEnrollments]
/* Clean unused stored procedures ends */

DECLARE @orgId INT = (SELECT TOP(1) OrganizationID FROM MSLCatalog.Organization)
IF EXISTS (SELECT * FROM MSLCatalog.OrganizationConfig WHERE OrganizationID = @orgId)
BEGIN
	 DECLARE @versionInfo NVARCHAR(2000) = (SELECT [Version] FROM MSLCatalog.OrganizationConfig WHERE OrganizationID = @orgId)
	 UPDATE MSLCatalog.OrganizationConfig 
	 SET Version = JSON_MODIFY(@versionInfo, '$.DatabaseVersion', CONCAT(CONVERT(NVARCHAR(50), GETUTCDATE(), 120), 'Z'))
	 WHERE OrganizationID = @orgId
END

IF OBJECT_ID('MSLCatalog.Offer') IS NOT NULL 
BEGIN
	Update MSLCatalog.Offer SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Course') IS NOT NULL 
BEGIN
	Update MSLCatalog.Course SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.CourseItems') IS NOT NULL 
BEGIN
	Update MSLCatalog.CourseItems SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.KC') IS NOT NULL
BEGIN
	Update MSLCatalog.KC SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Lesson') IS NOT NULL
BEGIN
	Update MSLCatalog.Lesson SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Question') IS NOT NULL
BEGIN
	Update MSLCatalog.Question SET Uuid = NEWID() WHERE Uuid IS NULL;
END

------- region: insert pending migration entries -------
IF OBJECT_ID('MSLCatalog.PendingMigrations') IS NOT NULL
BEGIN
	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 0) -- UserCourseEnrollmentMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (0, 0, 0, 0, GETUTCDATE(), GETUTCDATE());
	END

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 1) -- UserCourseCompletionDateMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (1, 0, 0, 0, GETUTCDATE(), GETUTCDATE());
	END

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 2) -- UserContactCaseMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (2, 0, 1, 0, GETUTCDATE(), GETUTCDATE());
	End

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 3) -- OfflineContentUuidDataMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType)
		VALUES (3);
	END
END
------- end-region: insert pending migration entries -------

GO

-- END MSLCatalog/Scripts/PostDeploymentScripts/Script.PostDeployment1.sql
GO

