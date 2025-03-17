 CREATE TABLE [MSLCatalog].[OfflineContent](
	[ContentId] [int] IDENTITY(1,1) NOT NULL,
	[ContentUuid] [uniqueidentifier],
	[CourseUuid] [uniqueidentifier],
	[CategoryUuid] [uniqueidentifier],
	[CategoryName] [nvarchar](256),
	[ActionType] [tinyint] NOT NULL CHECK ([ActionType] IN(0, 1, 2)) DEFAULT 0,
	[CreatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[UpdatedAt] [datetime2](7) NOT NULL DEFAULT (getutcdate()),
	[IsLatest] [bit] NOT NULL DEFAULT 1,
PRIMARY KEY CLUSTERED 
(
	[ContentId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF))
