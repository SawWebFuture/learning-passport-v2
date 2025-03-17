CREATE TABLE [MSLCatalog].[OfferAdmins](
	[OfferId] [int] NOT NULL,
	[AdminEmailId] [varchar](255) NOT NULL,
	[AddedDate] [datetime] NOT NULL CONSTRAINT [DF_OfferAdmins_AddedDate]  DEFAULT (getdate()),
	[AddedBy] [nvarchar](255) NOT NULL,

    CONSTRAINT [PK_OfferAdmins] PRIMARY KEY ([AdminEmailId], [OfferId])
);
