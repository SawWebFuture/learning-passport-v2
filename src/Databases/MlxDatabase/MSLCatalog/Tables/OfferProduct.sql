CREATE TABLE [MSLCatalog].[OfferProduct] (
    [OfferID]        INT           NOT NULL,
    [CourseID]      INT           NOT NULL,
    [CreateDatetime] DATETIME      NOT NULL DEFAULT getdate(),
    [ChangeDatetime] DATETIME      NOT NULL,
    [CreatedBy]      INT      DEFAULT (-1) NOT NULL,
    [UpdatedBy]      NVARCHAR (40) NOT NULL,
    [IsRoot]		 BIT   NULL, 
    CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC),
    CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]),
    CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]),
	CONSTRAINT [FK_MLXUser_Offer_Product_Created_By] FOREIGN KEY ([CreatedBy]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE SET DEFAULT
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID])
GO
