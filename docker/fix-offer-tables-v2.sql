-- Quick fix for missing OfferProduct table
-- This version creates the table even if Course doesn't exist yet (will add FK later)

USE [MlxDevelopment];
GO

-- Create OfferProduct table if missing
IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NULL
BEGIN
    -- Check if Offer exists
    IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL
    BEGIN
        -- Create table with Offer FK only (Course FK can be added later if Course exists)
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
        
        -- Try to add Course FK if Course table exists
        IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
        BEGIN
            ALTER TABLE [MSLCatalog].[OfferProduct]
            ADD CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]);
            PRINT 'Created MSLCatalog.OfferProduct table with both foreign keys';
        END
        ELSE
        BEGIN
            PRINT 'Created MSLCatalog.OfferProduct table (Course FK will be added when Course table exists)';
        END
        
        CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
    END
    ELSE
    BEGIN
        PRINT 'ERROR: Cannot create OfferProduct - Offer table is missing';
    END
END
ELSE
BEGIN
    PRINT 'MSLCatalog.OfferProduct table already exists';
    
    -- Try to add Course FK if it doesn't exist
    IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Course_OfferProduct')
    BEGIN
        ALTER TABLE [MSLCatalog].[OfferProduct]
        ADD CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]);
        PRINT 'Added missing FK_Course_OfferProduct foreign key';
    END
END
GO

PRINT 'Fix completed';
GO
