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

 


