CREATE TABLE [MSLCatalog].[ErrorLog] (
    [ErrorLogID]     INT            IDENTITY (1, 1) NOT NULL,
    [ErrorNumber]    NVARCHAR (100) NULL,
    [ErrorSeverity]  NVARCHAR (50)  NULL,
    [ErrorState]     NVARCHAR (50)  NULL,
    [ErrorSource]    NVARCHAR (100) NULL,
    [ErrorLine]      NVARCHAR (50)  NULL,
    [ErrorMessage]   NVARCHAR (MAX) NULL,
    [CreateDatetime] DATETIME       CONSTRAINT [Default_Value_174_1781936471] DEFAULT (getutcdate()) NOT NULL,
    [CreateBy]       NVARCHAR (30)  CONSTRAINT [Default_Value_177_688004892] DEFAULT (user_name()) NOT NULL,
    CONSTRAINT [XPKErrorLog] PRIMARY KEY CLUSTERED ([ErrorLogID] ASC)
);

