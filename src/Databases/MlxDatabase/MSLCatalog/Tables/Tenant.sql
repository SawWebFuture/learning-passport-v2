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
