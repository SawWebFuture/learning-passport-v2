--*
--[IMPORTANT]
--There is another table script with the similar name but with different FullText queries. Any changes 
--in this script which are not dependent on FullText feature availability need to be done in 
--the other stored procudure also. 
--*

CREATE TABLE [MSLCatalog].[Product] (
    [ProductID]					INT              IDENTITY (1, 1) NOT NULL,
    [ProductName]				NVARCHAR (500)   NOT NULL,
    [CreateDatetime]			DATETIME   DEFAULT GETUTCDATE()       NOT NULL,
    [ChangeDatetime]			DATETIME   DEFAULT GETUTCDATE()       NOT NULL,
    [CreatedBy]                 INT  DEFAULT (-1) NOT NULL,
    [UpdatedBy]                 INT  DEFAULT (-1) NOT NULL,
    [ProductDesc]				NVARCHAR (4000)  NULL,
    [ProductTypeID]				SMALLINT         NOT NULL,
    [CourseImage]				NVARCHAR(2048) NULL, 
	[IsActive]					[bit] NOT NULL default 1,
    [Tags]						NVARCHAR(512) NULL, 
    CONSTRAINT [XPKCourseCollection] PRIMARY KEY CLUSTERED ([ProductID] ASC)
	);
GO
