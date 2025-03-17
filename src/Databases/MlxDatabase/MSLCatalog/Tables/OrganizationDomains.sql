CREATE TABLE [MSLCatalog].[OrganizationDomains](
	[OrganizationId] [int] NOT NULL,
	[EmailDomain] [varchar](255) NOT NULL,
	[AddedDate] [datetime] NOT NULL CONSTRAINT [DF_OrganizationDomains_AddedDate]  DEFAULT (getdate()),
	[AddedBy] [nvarchar](255) NOT NULL,

    CONSTRAINT [FK_OrganizationDomains_Organization] FOREIGN KEY (OrganizationId) REFERENCES MSLCatalog.Organization(OrganizationId), 
    CONSTRAINT [PK_OrganizationDomains] PRIMARY KEY ([OrganizationId], [EmailDomain])
);
