/* This sp is to get registered courses for a user with category details and completion percentage of that user in the courses */
/* this is an optimized version as compared to reading from CourseUsers table */
CREATE PROCEDURE [MSLCatalog].[spGetRegisteredCoursesV2]
	@userId INT,
	@contentLanguage INT
AS
BEGIN
	SET NOCOUNT ON;

	WITH registeredCoursesIdsAndPriority AS (
		-- Get all auto-enroll course Ids
		-- auto-enroll courses do not support content localization
		-- so content language filter is not needed. however, (courseId, parentCourseId)
		-- filter so that an index scan is triggered rather than using the SQL hash set operator
		-- which is costly in terms of execution speed
		SELECT
			c.[courseId] AS [courseId],
			0 AS [priority]
		FROM mslcatalog.course AS c
		WHERE c.[courseId] = c.[parentCourseId] AND c.[isPublished] = 1 AND c.[courseRegistrationFlow] = 1

		UNION ALL

		-- Get all courses registered via groups
		-- (all courses assigned to groups will be published and self/admin enroll
		-- hence isPublished and courseRegistrationFlow check is not required)
		SELECT
			c.[courseId] AS [courseId],
			MAX(cg.[priority]) AS [priority]
		FROM mslcatalog.groupUser AS gu
		INNER JOIN mslcatalog.courseGroup AS cg
			ON cg.[groupId] = gu.[groupId] AND gu.[userId] = @userId
		INNER JOIN mslcatalog.course AS c
			ON c.[parentCourseId] = cg.[courseId]
		GROUP BY c.[courseId]

		UNION ALL

		-- Get all self registered/admin assigned courses (excluding ones enrolled via group)
		SELECT
			c.[courseId] AS [courseId],
			0 AS [priority]
		FROM mslcatalog.userCourseEnrollments AS uce
		INNER JOIN mslcatalog.course AS c
			ON c.[parentCourseId] = uce.[courseId] AND uce.[userId] = @userId		
	)

	SELECT
		o.[offerId],
		o.[offerName],
		o.[localizedOfferNames],
		o.[defaultLanguageCode],
		c.[courseId],
		c.[courseName],
		c.[Description] as [courseDescription],
		c.[courseIconFileURL],
		c.[certificateStatus],
		c.[courseRegistrationFlow],
		c.[importContentType],
		c.[importContentURL],
		c.[parentCourseId],
		c.[contentLanguage],
		lca.[courseEndDateTime],
		rci.[priority],
		
		-- Calculating completion percentage
		-- If count of courseItmes in the course is greater than 0,
		-- then count lmp entries (already filtering completed one in join condition) and divide by count of course items,
		-- else select 0 as completion percentage
		-- Casting as float so that percentage is computed as float and decimal points are not truncated
		CASE WHEN (c.[numPublishedLessons] + c.[numPublishedKCs]) > 0
			THEN CAST(COUNT(DISTINCT lmp.[lmpId]) AS FLOAT) / (c.[numPublishedLessons] + c.[numPublishedKCs]) * 100
		ELSE CAST(0 AS FLOAT) END AS [completionPercentage],

		CAST((c.[numPublishedLessons] + c.[numPublishedKCs]) AS INT) AS [childCount]

	FROM registeredCoursesIdsAndPriority AS rci

	INNER JOIN mslcatalog.course AS c
		ON c.[courseId] = rci.[courseId]
	LEFT OUTER JOIN mslcatalog.learnerModuleProgress AS lmp
		ON lmp.[courseId] = rci.[courseId] AND lmp.[userId] = @userId AND lmp.[isComplete] = 1
	LEFT OUTER JOIN mslcatalog.learnerCourseActivity AS lca
		ON lca.[userId] = @userId AND lca.[courseId] = rci.[courseId]
	INNER JOIN mslcatalog.offerProduct AS op
		ON op.[courseId] = rci.[courseId]
	INNER JOIN mslcatalog.offer AS o
		ON o.[offerId] = op.[offerId]

	WHERE c.[courseId] = c.[parentCourseId] OR c.[contentLanguage] = @contentLanguage

	GROUP BY
		o.[offerId],
		o.[offerName],
		o.[localizedOfferNames],
		o.[defaultLanguageCode],
		c.[courseId],
		c.[courseName],
		c.[Description],
		c.[courseIconFileURL],
		c.[certificateStatus],
		c.[courseRegistrationFlow],
		c.[importContentType],
		c.[importContentURL],
		c.[parentCourseId],
		c.[contentLanguage],
		c.[numPublishedLessons],
		c.[numPublishedKCs],
		lca.[courseEndDateTime],
		rci.[priority]

	ORDER BY o.[offerName], c.[courseName];

END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetRegisteredCoursesV2] TO [MLXSQLService]
    AS [MLXOwner];
GO