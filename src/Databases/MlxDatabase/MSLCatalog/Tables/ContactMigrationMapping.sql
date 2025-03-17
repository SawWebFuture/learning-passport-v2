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
