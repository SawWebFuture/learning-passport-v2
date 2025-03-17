CREATE TABLE [MSLCatalog].[SearchLog]
(
	[ID] INT IDENTITY (1, 1) NOT NULL,
    [UserId] int NULL, 
    [Keywords] nvarchar(512) NOT NULL, 
    [AddedDate] DATETIME NOT NULL DEFAULT getutcdate(), 
	CONSTRAINT [XPKSearchLog] PRIMARY KEY CLUSTERED ([ID] ASC)
)
