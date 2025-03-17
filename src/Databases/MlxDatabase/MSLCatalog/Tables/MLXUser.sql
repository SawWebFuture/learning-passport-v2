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

