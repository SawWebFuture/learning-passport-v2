CREATE TABLE [MSLCatalog].[EventLog] (
    [LogID] INT IDENTITY (1, 1) NOT NULL,
	[UserId] INT NOT NULL,
	[SessionId] varchar(50) NULL,
	[Type] varchar(100) NOT NULL,
	[SubType] VARCHAR(100) NULL,
	[EventTime] DATETIME DEFAULT (getutcdate()) NOT NULL,
	[CourseId] INT NULL,
	[LessonId] INT NULL,
	[Message1] VARCHAR(200) NULL,
	[Message2] VARCHAR(2000) NULL,
	[MessageText] NTEXT NULL
    CONSTRAINT [XPKEventLog] PRIMARY KEY CLUSTERED ([LogID] ASC)
);

