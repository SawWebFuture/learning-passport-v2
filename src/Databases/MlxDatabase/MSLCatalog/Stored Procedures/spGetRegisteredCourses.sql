/* This sp is to get registered courses for a user with category details and completion percentage of that user in the courses */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredCourses]
	@userId INT,
	@contentLanguage INT
AS
BEGIN
SET NOCOUNT ON
SELECT
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName], 
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [DefaultLanguageCode],
    [Offer].[OfferDesc] AS [OfferDesc], 
    [Offer].[Logo] AS [Logo], 
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description], 
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[CourseRegistrationFlow] AS [CourseRegistrationFlow],
	[Course].[ImportContentType] AS [ImportContentType],
	[Course].[ImportContentURL] AS [ImportContentURL],
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs] = COUNT([LMP].LMPId))
		THEN MAX([LMP].CompletedDate)
	END AS [CourseEndDateTime],
	[Course].[ParentCourseId] AS [ParentCourseId],
	[Course].[ContentLanguage] AS [ContentLanguage],
	-- Calculating completion percentage
	-- If count of courseItmes in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage],
	CAST(([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) AS INT) AS [ChildCount]
    FROM [MSLCatalog].[Offer] AS [Offer]
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Offer].[OfferID] = [OP].[OfferID]
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [OP].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1 AND [Course].[CourseRegistrationFlow] = 1 AND ([Course].[CourseId] = [Course].[ParentCourseId] OR [Course].[ContentLanguage] = @contentLanguage)
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = @userId AND [LMP].[IsComplete] = 1
	GROUP BY [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Offer].[OfferDesc], [Offer].[Logo], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[CourseName], [Course].[CertificateStatus], [Course].[ImportContentURL], [Course].[ImportContentType], [Course].[CourseRegistrationFlow], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ParentCourseId], [Course].[ContentLanguage]
UNION ALL
--Getting non auto-enrolled courses separately
SELECT
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName], 
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [DefaultLanguageCode],
    [Offer].[OfferDesc] AS [OfferDesc], 
    [Offer].[Logo] AS [Logo], 
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description], 
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[CourseRegistrationFlow] AS [CourseRegistrationFlow],
	[Course].[ImportContentType] AS [ImportContentType],
	[Course].[ImportContentURL] AS [ImportContentURL],
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs] = COUNT([LMP].LMPId))
		THEN MAX([LMP].CompletedDate)
	END AS [CourseEndDateTime],
	[Course].[ParentCourseId] AS [ParentCourseId],
	[Course].[ContentLanguage] AS [ContentLanguage],
	-- Calculating completion percentage
	-- If count of courseItmes in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage],
	CAST(([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) AS INT) AS [ChildCount]
    FROM [MSLCatalog].[Offer] AS [Offer]
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Offer].[OfferID] = [OP].[OfferID]
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [OP].[CourseID] = [Course].[CourseID] AND [Course].[IsPublished] = 1 AND [Course].[CourseRegistrationFlow] <> 1 AND ([Course].[CourseId] = [Course].[ParentCourseId] OR [Course].[ContentLanguage] = @contentLanguage)
		INNER JOIN [MSLCatalog].[CourseUsers] AS [CU]
			ON [CU].[UserId] = @userId AND ([Course].[ParentCourseId] = [CU].[CourseId])
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = [CU].[UserId] AND [LMP].[IsComplete] = 1
	GROUP BY [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Offer].[OfferDesc], [Offer].[Logo], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[CourseName], [Course].[CertificateStatus], [Course].[ImportContentURL], [Course].[ImportContentType], [Course].[CourseRegistrationFlow], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ParentCourseId], [Course].[ContentLanguage]
ORDER BY [Offer].[OfferName], [Course].[CourseName], [Course].[CourseID]
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO
