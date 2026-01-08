-- Script to create missing tables that may have failed during initial schema creation
-- Run this after the main schema initialization if tables are missing

USE [MlxDevelopment];
GO

-- Create OfferProduct table if it doesn't exist
IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NULL
BEGIN
    CREATE TABLE [MSLCatalog].[OfferProduct] (
        [CourseID] INT NOT NULL,
        [OfferID] INT NOT NULL,
        CONSTRAINT [PK_OfferProduct] PRIMARY KEY CLUSTERED ([CourseID] ASC, [OfferID] ASC),
        CONSTRAINT [FK_OfferProduct_Course] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
        CONSTRAINT [FK_OfferProduct_Offer] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]) ON DELETE CASCADE
    );
    PRINT 'Created MSLCatalog.OfferProduct table';
END
ELSE
BEGIN
    PRINT 'MSLCatalog.OfferProduct table already exists';
END
GO

-- Create Offer table if it doesn't exist
IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NULL
BEGIN
    CREATE TABLE [MSLCatalog].[Offer] (
        [OfferID] INT IDENTITY (1, 1) NOT NULL,
        [OfferName] NVARCHAR (255) NOT NULL,
        [LocalizedOfferNames] NVARCHAR (MAX) NULL,
        [OfferDesc] NVARCHAR (max) NULL,
        [DefaultLanguageCode] NVARCHAR (32) NULL,
        [CreateDatetime] DATETIME NOT NULL,
        [ChangeDatetime] DATETIME NOT NULL,
        [CreatedBy] NVARCHAR (40) NOT NULL,
        [UpdatedBy] NVARCHAR (40) NOT NULL,
        [OrgId] INT NOT NULL,
        [ParentOfferId] INT NULL,
        [Logo] NVARCHAR (2048) NULL,
        [Uuid] UNIQUEIDENTIFIER NULL,
        CONSTRAINT [PK_Offer] PRIMARY KEY CLUSTERED ([OfferID] ASC),
        CONSTRAINT [FK_Offer_Organization] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE CASCADE
    );
    PRINT 'Created MSLCatalog.Offer table';
END
ELSE
BEGIN
    PRINT 'MSLCatalog.Offer table already exists';
END
GO

-- Create OfferAdmins table if it doesn't exist
IF OBJECT_ID('MSLCatalog.OfferAdmins', 'U') IS NULL
BEGIN
    CREATE TABLE [MSLCatalog].[OfferAdmins] (
        [AdminEmailId] NVARCHAR (255) NOT NULL,
        [OfferId] INT NOT NULL,
        [AddedBy] NVARCHAR (255) NULL,
        [AddedDate] DATETIME NULL,
        CONSTRAINT [PK_OfferAdmins] PRIMARY KEY CLUSTERED ([AdminEmailId] ASC, [OfferId] ASC),
        CONSTRAINT [FK_OfferAdmins_Offer] FOREIGN KEY ([OfferId]) REFERENCES [MSLCatalog].[Offer] ([OfferID]) ON DELETE CASCADE
    );
    PRINT 'Created MSLCatalog.OfferAdmins table';
END
ELSE
BEGIN
    PRINT 'MSLCatalog.OfferAdmins table already exists';
END
GO

PRINT 'Missing tables check completed';
GO
