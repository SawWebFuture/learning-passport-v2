CREATE VIEW [MSLCatalog].[CKBSearchIndex]
	AS
SELECT l.CourseItemId, LessonId, Title, FileType,
CASE
	WHEN FileType = 'ExternalLink' THEN ''
	WHEN CHARINDEX('?', DownloadUrl) = 0 THEN DownloadUrl
	ELSE SUBSTRING(DownloadUrl, 0, CHARINDEX('?', DownloadUrl))
END AS LessonDownloadUrl, 
ThumbnailUrl AS LessonThumbnailUrl,
CASE 
	WHEN CHARINDEX('?', CourseIconFileURL) = 0 THEN CourseIconFileURL
	ELSE SUBSTRING(CourseIconFileURL, 0, CHARINDEX('?', CourseIconFileURL))
END AS CourseThumbnailUrl,
CASE 
	WHEN Tags IS NULL OR TRIM(Tags) = '' THEN '[]' 
	ELSE CONCAT('["', REPLACE(STRING_ESCAPE(Tags, 'json'), ',', '","'), '"]')
END AS Tags,
CASE
	WHEN l.RowVersion >= c.RowVersion AND l.RowVersion >= o.RowVersion THEN l.RowVersion
	WHEN c.RowVersion >= l.RowVersion AND c.RowVersion >= o.RowVersion THEN c.RowVersion
	ELSE o.RowVersion
END AS RowVersion,
c.CourseId, c.CourseName, c.Description as CourseDescription,
o.OfferID as CategoryId, OfferName as CategoryName
FROM MSLCatalog.Lesson l
INNER JOIN MSLCatalog.CourseItems ci ON l.CourseItemId = ci.CourseItemId
INNER JOIN MSLCatalog.Course c on ci.CourseId = c.CourseID
INNER JOIN MSLCatalog.OfferProduct op on c.CourseID = op.CourseID
INNER JOIN MSLCatalog.Offer o on o.OfferID = op.OfferID
WHERE ci.IsPublished = 1
