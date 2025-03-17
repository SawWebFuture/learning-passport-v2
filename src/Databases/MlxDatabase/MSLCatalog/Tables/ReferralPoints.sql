CREATE TABLE [MSLCatalog].[ReferralPoints]
(
	[UserId] INT NOT NULL , 
	[EmailAddress] NVARCHAR(255) NOT NULL,
	[Points] INT NOT NULL DEFAULT 0,
	[UsersReferred] INT NOT NULL DEFAULT 0,
	[Registrations] INT NULL,
	[ActiveRegistrations] INT NULL,
    [AddedDate] DATETIME NULL DEFAULT getdate(), 
    PRIMARY KEY ([UserId], [EmailAddress])
)
