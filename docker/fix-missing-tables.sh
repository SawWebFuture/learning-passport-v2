#!/usr/bin/env bash
# Quick fix script to add missing tables that failed during schema initialization

set -euo pipefail

if [[ -z "${SA_PASSWORD:-}" ]]; then
  SA_PASSWORD="Your_password123"
fi

echo "Adding missing tables to MlxDevelopment database..."

/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -Q "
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
AND OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL
AND OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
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
    CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]),
    CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID])
  );
  CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
  PRINT 'Created MSLCatalog.OfferProduct table';
END
ELSE
BEGIN
  PRINT 'MSLCatalog.OfferProduct table already exists or dependencies missing';
END
GO

PRINT 'Missing tables fix completed';
GO
"
