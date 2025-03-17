CREATE TABLE [MSLCatalog].[RootCourseProduct] (
	[RootCourseID]               INT            NOT NULL,
    [ProductID]                  INT            NOT NULL,
	[CreateDatetime]             DATETIME       NOT NULL,
    CONSTRAINT [XAK1RootCourseProduct] UNIQUE CLUSTERED ([RootCourseID] ASC, [ProductID] ASC)
);
