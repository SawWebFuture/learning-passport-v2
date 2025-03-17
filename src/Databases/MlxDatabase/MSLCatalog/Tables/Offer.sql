CREATE TABLE [MSLCatalog].[Offer] (
    [OfferID]         INT            IDENTITY (1, 1) NOT NULL,
    [OfferName]       NVARCHAR (255) NOT NULL,
    [LocalizedOfferNames] NVARCHAR (MAX) NULL,
    [OfferDesc]       NVARCHAR (max) NULL,
    [DefaultLanguageCode] NVARCHAR (32) NULL,
    [CreateDatetime] DATETIME       NOT NULL,
    [ChangeDatetime]  DATETIME       NOT NULL,
    [CreatedBy]       NVARCHAR (40)  NOT NULL,
    [UpdatedBy]       NVARCHAR (40)  NOT NULL,
    [Logo] NVARCHAR(1024) NULL, 
    [Url] NVARCHAR(1024) NULL, 
    [ParentOfferId] INT NULL,
    [OrgId] INT CONSTRAINT [DEFAULT_VALUE_CATEGORY_ORG_ID] DEFAULT ((1)) NOT NULL,
	[RowVersion] ROWVERSION	NOT NULL, 
    [Uuid] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [XPKOffer] PRIMARY KEY CLUSTERED ([OfferID] ASC),
    CONSTRAINT [FK_Category_Organization_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [MSLCatalog].[Organization] ([OrganizationID]) ON DELETE SET DEFAULT
);

GO

CREATE UNIQUE NONCLUSTERED INDEX [Offer_Uuid] ON
 [MSLCatalog].[Offer]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO