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