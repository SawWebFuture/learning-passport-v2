CREATE TABLE [MSLCatalog].[Referral]
(
	[UserId] INT NOT NULL , 
    [CourseId] INT NOT NULL, 
    [ReferralCode] VARCHAR(1000) NULL, 
    [AddedDate] DATETIME NULL DEFAULT getdate(), 
    PRIMARY KEY ([CourseId], [UserId])
)
