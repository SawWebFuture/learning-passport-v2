CREATE PROCEDURE [MSLCatalog].[spCheckValidCourseItemAndUserAccess]
	@itmeId INT,
	@isKC BIT,
	@userId INT
AS
BEGIN
	DECLARE @errorCode INT, @courseItemId INT, @courseId INT

	IF @isKC = 1
	BEGIN
		SELECT @courseId = CI.CourseId, @courseItemId = CI.CourseItemId
		FROM MSLCatalog.CourseItems CI
			INNER JOIN MSLCatalog.KC KC
				ON CI.CourseItemId = KC.CourseItemId
			WHERE KC.KCId = @itmeId AND CI.IsPublished = 1
	END
	ELSE
	BEGIN
		SELECT @courseId = CI.CourseId, @courseItemId = CI.CourseItemId
		FROM MSLCatalog.CourseItems CI
			INNER JOIN MSLCatalog.Lesson L
				ON CI.CourseItemId = L.CourseItemId
			WHERE L.LessonId = @itmeId AND CI.IsPublished = 1
	END

	IF @courseItemId IS NULL
	BEGIN
		SET @errorCode = 1315		-- ErrorResourceCode.ErrorCourseModuleNotFound
	END
	ELSE
	BEGIN
		DECLARE @parentCourseId INT
		SELECT @parentCourseId = C.ParentCourseId FROM MSLCatalog.Course C where CourseID = @courseId

		EXEC MSLCatalog.spCheckValidCourseAndUserAccess @parentCourseId, @userId, @errorCode OUTPUT
	END

	SELECT @errorCode AS ErrorCode, @courseId AS CourseId, @courseItemId AS CourseItemId
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCheckValidCourseItemAndUserAccess] TO [MLXSQLService]
    AS [MLXOwner];