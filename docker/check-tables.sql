-- Check which tables exist
USE [MlxDevelopment];
GO

SELECT 'Checking tables...' AS Status;
GO

IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL
    PRINT 'MSLCatalog.Offer EXISTS'
ELSE
    PRINT 'MSLCatalog.Offer MISSING';
GO

IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
    PRINT 'MSLCatalog.Course EXISTS'
ELSE
    PRINT 'MSLCatalog.Course MISSING';
GO

IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NOT NULL
    PRINT 'MSLCatalog.OfferProduct EXISTS'
ELSE
    PRINT 'MSLCatalog.OfferProduct MISSING';
GO

-- Count all tables in MSLCatalog schema
SELECT COUNT(*) AS TableCount FROM sys.tables WHERE schema_id = SCHEMA_ID('MSLCatalog');
GO
