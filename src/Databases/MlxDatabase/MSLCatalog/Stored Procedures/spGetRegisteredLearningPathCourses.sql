/* This sp is to get registered courses for a user and a learning path with completion percentage of that user in the courses */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredLearningPathCourses]
	@userId INT,
	@learningPathId INT,
	@contentLanguage INT
AS
BEGIN
SET NOCOUNT ON
SELECT
	[LearningPath].[Name] AS [LearningPathName],
	[LearningPath].[Description] AS [LearningPathDescription],
	[LearningPath].[LocalizedNames] AS [LocalizedLearningPathNames],
	[LearningPath].[LocalizedDescriptions] AS [LocalizedLearningPathDescriptions],
	[LearningPath].[DefaultLanguageCode] AS [LearningPathDefaultLanguageCode],
	[LearningPath].[IconFileURL] AS [LearningPathLogo],
	[LearningPath].[OrderRestrictionEnabled] AS [LearningPathOrderRestricted],
	[LearningPathCourseMap].[DisplayOrder] AS [CourseDisplayOrder],
    [Offer].[OfferID] AS [OfferID], 
    [Offer].[OfferName] AS [OfferName],
	[Offer].[LocalizedOfferNames] AS [LocalizedOfferNames],
	[Offer].[DefaultLanguageCode] AS [OfferDefaultLanguageCode],
    [Course].[CourseIconFileURL] AS [CourseIconFileURL], 
    [Course].[CourseID] AS [CourseID], 
    [Course].[Description] AS [Description],
	[Course].[ImportContentType] AS ImportContentType,
	[Course].[ImportContentURL] AS ImportContentURL,
    [Course].[CourseName] AS [CourseName],
	[Course].[CertificateStatus] AS [CertificateStatus],
	[Course].[NumPublishedLessons] AS [NumPublishedLessons],
	[Course].[ContentLanguage] AS [ContentLanguage],
	[Course].[ParentCourseId] AS [ParentCourseId],
	-- Calculating completion percentage
	-- If count of courseItems in the course is greater than 0,
	-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
	-- else select 0 as completion percentage
	-- Casting as float so that percentage is computed as float and decimal points are not truncated
	CASE WHEN ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) > 0
	THEN
		CAST(COUNT([LMP].LMPId) AS FLOAT) / ([Course].[NumPublishedLessons] + [Course].[NumPublishedKCs]) * 100
	ELSE
		CAST (0 AS FLOAT) END AS [CompletionPercentage]
    FROM [MSLCatalog].[LearningPath] AS [LearningPath]
		INNER JOIN [MSLCatalog].[LearningPathCourseMap] AS [LearningPathCourseMap]
			ON [LearningPath].[LearningPathID] = @learningPathId AND [LearningPath].[LearningPathID] = [LearningPathCourseMap].[LearningPathID]			
		INNER JOIN [MSLCatalog].[Course] AS [Course]
			ON [LearningPathCourseMap].[CourseID] = [Course].[ParentCourseId] AND [Course].[IsPublished] = 1 AND ([Course].[CourseID] = [Course].[ParentCourseId] OR [Course].ContentLanguage = @contentLanguage)
		INNER JOIN [MSLCatalog].[OfferProduct] AS [OP]
			ON [Course].[CourseID] = [OP].[CourseID]
		INNER JOIN [MSLCatalog].[Offer] AS [Offer]
			ON [OP].[OfferID] = [Offer].[OfferID]
		LEFT OUTER JOIN [MSLCatalog].[LearnerModuleProgress] AS [LMP]
			ON [Course].[CourseID] = [LMP].[CourseId] AND [LMP].[UserId] = @userId AND [LMP].[IsComplete] = 1
    GROUP BY [LearningPath].[Name], [LearningPath].[Description], [LearningPath].[LocalizedNames], [LearningPath].[LocalizedDescriptions], [LearningPath].[DefaultLanguageCode], [LearningPath].[IconFileURL], [LearningPath].[OrderRestrictionEnabled], [LearningPathCourseMap].[DisplayOrder], [Offer].[OfferID], [Offer].[OfferName], [Offer].[LocalizedOfferNames], [Offer].[DefaultLanguageCode], [Course].[CourseIconFileURL], [Course].[CourseID], [Course].[Description], [Course].[ImportContentType], [Course].[ImportContentURL], [Course].[CourseName], [Course].[CertificateStatus], [Course].[NumPublishedLessons], [Course].[NumPublishedKCs], [Course].[ContentLanguage], [Course].[ParentCourseId]
ORDER BY [Course].[CourseName]
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredLearningPathCourses] TO [MLXSQLService]
    AS [MLXOwner];
GO
