-- Quick fix for missing Offer and OfferProduct tables
-- Run this using: docker exec -i mlx-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Your_password123" -d MlxDevelopment -i /dev/stdin < docker/fix-offer-tables.sql

USE [MlxDevelopment];
GO

-- Create Offer table if missing
IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NULL
BEGIN
    CREATE TABLE [MSLCatalog].[Offer] (
        [OfferID] INT IDENTITY (1, 1) NOT NULL,
        [OfferName] NVARCHAR (255) NOT NULL,
        [LocalizedOfferNames] NVARCHAR (MAX) NULL,
        [OfferDesc] NVARCHAR (max) NULL,
        [DefaultLanguageCode] NVARCHAR (32) NULL,
        [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
        [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
        [CreatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
        [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
        [Logo] NVARCHAR(1024) NULL,
        [Url] NVARCHAR(1024) NULL,
        [ParentOfferId] INT NULL,
        [OrgId] INT NOT NULL DEFAULT 1,
        [RowVersion] ROWVERSION NOT NULL,
        [Uuid] UNIQUEIDENTIFIER NULL,
        CONSTRAINT [XPKOffer] PRIMARY KEY CLUSTERED ([OfferID] ASC)
    );
    CREATE UNIQUE NONCLUSTERED INDEX [Offer_Uuid] ON [MSLCatalog].[Offer]([Uuid]) WHERE [Uuid] IS NOT NULL;
    PRINT 'Created MSLCatalog.Offer table';
END
ELSE
BEGIN
    PRINT 'MSLCatalog.Offer table already exists';
END
GO

-- Create OfferProduct table if missing
IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NULL
BEGIN
    DECLARE @OfferExists BIT = CASE WHEN OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL THEN 1 ELSE 0 END;
    DECLARE @CourseExists BIT = CASE WHEN OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL THEN 1 ELSE 0 END;
    
    IF @OfferExists = 1 AND @CourseExists = 1
    BEGIN
        -- Create table without foreign keys first, then add them
        CREATE TABLE [MSLCatalog].[OfferProduct] (
            [OfferID] INT NOT NULL,
            [CourseID] INT NOT NULL,
            [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [CreatedBy] INT NOT NULL DEFAULT (-1),
            [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
            [IsRoot] BIT NULL,
            CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC)
        );
        
        -- Add foreign keys separately
        ALTER TABLE [MSLCatalog].[OfferProduct]
        ADD CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]);
        
        ALTER TABLE [MSLCatalog].[OfferProduct]
        ADD CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]);
        
        CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
        PRINT 'Created MSLCatalog.OfferProduct table with foreign keys';
    END
    ELSE
    BEGIN
        PRINT 'ERROR: Cannot create OfferProduct';
        PRINT 'Offer exists: ' + CAST(@OfferExists AS VARCHAR);
        PRINT 'Course exists: ' + CAST(@CourseExists AS VARCHAR);
        
        -- Try to create without foreign keys if dependencies are missing
        IF @OfferExists = 1
        BEGIN
            CREATE TABLE [MSLCatalog].[OfferProduct] (
                [OfferID] INT NOT NULL,
                [CourseID] INT NOT NULL,
                [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
                [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
                [CreatedBy] INT NOT NULL DEFAULT (-1),
                [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
                [IsRoot] BIT NULL,
                CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC),
                CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID])
            );
            CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
            PRINT 'Created MSLCatalog.OfferProduct table without Course foreign key (will add later)';
        END
    END
END
ELSE
BEGIN
    PRINT 'MSLCatalog.OfferProduct table already exists';
END
GO

PRINT 'Fix completed - check output above for results';
GO
