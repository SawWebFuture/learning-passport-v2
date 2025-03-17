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



