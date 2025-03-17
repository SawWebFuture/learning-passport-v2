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

