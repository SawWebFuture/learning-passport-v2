/*
***[IMPORTANT]***
There is another table script with the similar name but with different FullText queries. Any changes 
in this script which are not dependent on FullText feature availability need to be done in 
the other stored procudure also. 
*/

CREATE TABLE [MSLCatalog].[Lesson] (
    [LessonId]					INT IDENTITY(1,1)	NOT NULL,
	[AuthorId]					INT					NOT NULL	DEFAULT -1,
    [Title]						NVARCHAR(500)		NOT NULL,
	[Description]				NVARCHAR(2000)		NOT NULL,
	[Url]						NVARCHAR(1024)		NOT NULL,
	[DownloadUrl]				NVARCHAR(1024)		NULL,
	[ThumbnailUrl]				NVARCHAR(1024)		NULL,
	[TotalDuration]				INT					NULL, 
    [Tags]						NVARCHAR(512)		NULL, 
	[VideoAsset]				NVARCHAR(1024)		NULL,
	[AlternativeMediaId]		UNIQUEIDENTIFIER	NULL,
	[IsProtected]				BIT					NOT NULL	DEFAULT 0,
	[RowVersion]				ROWVERSION			NOT NULL,
    [FileType]					NVARCHAR(256)		NULL,
	[CourseItemId]				INT					NOT NULL,
	[Uuid]						UNIQUEIDENTIFIER    NULL,
	[VideoTextTracks]			NVARCHAR(1024)		NULL,
    [LessonType]				INT					NOT NULL	DEFAULT 0,
    [FileExtension]				NVARCHAR(256)		NULL,
	[Metadata]					NVARCHAR(MAX)		NULL,
	[SummaryGenerationStatus]	INT					NOT NULL	DEFAULT 0,
	[SummaryUrl]				NVARCHAR(MAX)		NULL,
	[VideoIndexerVideoId]		NVARCHAR(MAX)		NULL,
	[PlaybackUrl]				NVARCHAR(1024)		NULL
	CONSTRAINT [Video Asset must be formatted as JSON]
	CHECK ( ISJSON(VideoAsset) = NULL OR ISJSON(VideoAsset)>0 )
	CONSTRAINT [Video Text Tracks must be formatted as JSON]
	CHECK ( ISJSON(VideoTextTracks) = NULL OR ISJSON(VideoTextTracks)>0 )
	CONSTRAINT [Metadata must be formatted as JSON]
	CHECK ( ISJSON(Metadata) = NULL OR ISJSON(Metadata)>0 )
    CONSTRAINT [XPKLesson] PRIMARY KEY ([LessonId] ASC),
    CONSTRAINT [FK1_Lesson_AuthorID] FOREIGN KEY ([AuthorId]) REFERENCES [MSLCatalog].[MLXUser] ([UserId]) ON DELETE SET DEFAULT,
	CONSTRAINT [UNIQUE_Lesson_CourseItemId] UNIQUE ([CourseItemId]),
	CONSTRAINT [FK1_Lesson_CourseItems] FOREIGN KEY ([CourseItemId]) REFERENCES [MSLCatalog].[CourseItems] ([CourseItemId]) ON DELETE CASCADE, 
    CONSTRAINT [CK_Lesson_SummaryGenerationStatus] CHECK (SummaryGenerationStatus in (0, 1, 2, 3))
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [Lesson_Uuid] ON
 [MSLCatalog].[Lesson]([Uuid])
WHERE [Uuid] IS NOT NULL;
GO

CREATE UNIQUE NONCLUSTERED INDEX [Multimedia_Lesson_AlternativeMediaId] ON
	[MSLCatalog].[Lesson]([AlternativeMediaId])
WHERE [AlternativeMediaId] IS NOT NULL;
GO

CREATE NONCLUSTERED INDEX [Lesson_LessonType] ON
 [MSLCatalog].[Lesson] ([LessonType])
GO

CREATE FULLTEXT INDEX ON mslcatalog.lesson(title, tags, [description])
	KEY INDEX [XPKLesson]
	WITH CHANGE_TRACKING AUTO
GO