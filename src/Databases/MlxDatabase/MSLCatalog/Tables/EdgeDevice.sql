CREATE TABLE [MSLCatalog].[EdgeDevice]
(
	[DeviceId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[DeviceName] NVARCHAR(256) NOT NULL UNIQUE,
	[DevicePrefix] NVARCHAR(10) UNIQUE,
	[CreatedAt] DATETIME2 NOT NULL DEFAULT getutcdate(),
	[UpdatedAt] DATETIME2 NOT NULL DEFAULT getutcdate(),
	[IsActive] BIT NOT NULL DEFAULT 1,
	[UsedSpace] [int] NOT NULL DEFAULT 0,
	[AvailableSpace] [int] NOT NULL DEFAULT 0,
	[TotalSpace] [int] NOT NULL DEFAULT 0
)
