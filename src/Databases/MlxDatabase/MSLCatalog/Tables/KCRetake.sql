CREATE TABLE [MSLCatalog].[KCRetake] (
	[RetakeId]	int not null IDENTITY,
	[UserId]		INT		NOT NULL,
    [ModuleId] INT NOT NULL, 
    [CourseId] INT NOT NULL, 
    [Score] REAL NULL DEFAULT 0.0, 
    [AddedDate] DATETIME NOT NULL DEFAULT getdate(), 
    [CustomString1] NVARCHAR(128) NULL, 
    [CustomString2] NVARCHAR(128) NULL, 
    [CustomString3] NVARCHAR(128) NULL, 
    [CustomString4] NVARCHAR(128) NULL, 
    [CustomString5] NVARCHAR(128) NULL, 
    [CustomString6] NVARCHAR(128) NULL, 
    [CustomString7] NVARCHAR(128) NULL, 
    [CustomText1] NTEXT NULL, 
    [CustomText2] NTEXT NULL,
    [CustomInt1] NTEXT NULL, 
    [CustomInt2] NTEXT NULL, 
    [CustomInt3] NTEXT NULL, 
    [CustomInt4] NTEXT NULL, 
    CONSTRAINT [PK_KCRetry] PRIMARY KEY CLUSTERED ([RetakeId])
);
GO