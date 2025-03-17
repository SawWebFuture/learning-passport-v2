CREATE PROCEDURE MSLCatalog.spDeleteCourseItem
	@courseId INT, 
	@courseItemId INT,
	@itemTitle NVARCHAR(1024),
	@byUserId INT
AS
BEGIN
	SET NOCOUNT ON
	BEGIN TRY
		DECLARE @isKC BIT = 0, @KCId INT, @isPublishedCourseItem BIT = 0, @BatchSize INT = 2048, @totalModules INT
		SELECT @isKC = 1 FROM MSLCatalog.KC KC WHERE KC.CourseItemId = @courseItemId
		SELECT @isPublishedCourseItem = 1 FROM MSLCatalog.CourseItems CI WITH (UPDLOCK) WHERE CI.IsPublished = 1 AND CourseItemId = @courseItemId
	
		-- Audit the attempt
		DECLARE @auditLogId INT
		DECLARE @itemIdStr VARCHAR(10) = CONVERT(VARCHAR, @courseItemId)
		DECLARE @actionType VARCHAR(50) = CONCAT('Delete ', IIF(@isKC = 1, 'KC', 'Lesson'))
		EXEC MSLCatalog.spAddAuditLog @byUserId, @actionType, 'Title', @itemTitle, 'Id', @itemIdStr, NULL, NULL, @courseId, @auditLogId OUT
	
		-- Check access
		DECLARE @canAdmin BIT
		EXEC MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin OUT
		IF @canAdmin != 1
		BEGIN
			UPDATE MSLCatalog.AuditLog SET IsAccessDenied = 1 WHERE Id = @auditLogId
			RAISERROR (60000, 16, 1) -- access denied
			RETURN
		END
	
		-- When we delete KC we do not delete questions from Question as earlier we supported same question to be part of mutiple quizzes (which is not allowed not from UI)
		-- But maintaning the legacy behavior and not deleting question with KC now as well.
		-- Can be discussed separately whether this should be one to one mapping or many to one mapping and handled according
		IF @isKC = 1
		BEGIN
			SELECT @KCId = KCId FROM MSLCatalog.KC WHERE CourseItemId = @courseItemId
			WHILE EXISTS (SELECT 1 FROM [MSLCatalog].[LearnerAssessmentResponses] WHERE ModuleId = @KCId)
			BEGIN
				DELETE TOP(@BatchSize) FROM [MSLCatalog].[LearnerAssessmentResponses]
				WHERE ModuleId = @KCId
			END
			WHILE EXISTS (SELECT 1 FROM [MSLCatalog].[LearnerKCAnswers] WHERE ModuleId = @KCId)
			BEGIN
				DELETE TOP(@BatchSize) FROM [MSLCatalog].[LearnerKCAnswers]
				WHERE ModuleId = @KCId
			END
		END
	
		CREATE TABLE #BatchUserIds (UserId INT UNIQUE CLUSTERED)
		SELECT @totalModules =  COUNT(*) FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1
		SET @totalModules = @totalModules - IIF(@isPublishedCourseItem = 1, 1, 0)
	
		WHILE EXISTS (SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE CourseId = @courseId AND CourseItemId = @courseItemId)
		BEGIN
			-- Wrapping batch operation in a single transaction
			BEGIN TRANSACTION

			DELETE TOP(@BatchSize) FROM MSLCatalog.LearnerModuleProgress
			OUTPUT deleted.UserId INTO #BatchUserIds
			WHERE CourseId = @courseId AND CourseItemId = @courseItemId
		
			UPDATE MSLCatalog.LearnerCourseActivity 
			SET	CompletionStatus = CompletionData.CompletionStatus,
			CourseEndDateTime = CompletionData.CourseEndDatetime,
			Score = CompletionData.Score,
			ExamScore = CompletionData.ExamScore
			FROM MSLCatalog.LearnerCourseActivity LCA
			INNER JOIN (
				SELECT  BU.UserId AS UserId,
				ISNULL(ROUND(SUM(CASE WHEN Q.QuizType = 0 THEN LMP.Score END), 1), 0) AS Score,
				ISNULL(ROUND(SUM(CASE WHEN Q.QuizType = 1 THEN LMP.Score END), 1), 0) AS ExamScore,
				IIF(@totalModules > 0 AND @totalModules = SUM(CAST(LMP.IsComplete AS INT)), 1, 0) AS CompletionStatus,
				CASE WHEN SUM(CAST(LMP.IsComplete AS INT)) = @totalModules THEN MAX(LMP.CompletedDate)
				END AS CourseEndDatetime
				FROM #BatchUserIds BU
					LEFT JOIN MSLCatalog.LearnerModuleProgress LMP ON BU.UserId = LMP.UserId and LMP.CourseId = @courseid
					LEFT JOIN MSLCatalog.CourseItems CI ON CI.CourseItemId = LMP.CourseItemId AND CI.CourseId = @courseId AND CI.IsPublished = 1
					LEFT JOIN MSLCatalog.KC Q ON LMP.CourseItemId = Q.CourseItemId
				GROUP BY BU.UserId
			) CompletionData
			ON CompletionData.UserId = LCA.UserId
			WHERE LCA.CourseId = @courseId
		
			TRUNCATE TABLE #BatchUserIds;

			-- Commiting batch level transaction
			COMMIT TRANSACTION
		END
	
		-- Wrapping remaining tasks in a single transaction
		BEGIN TRANSACTION

		DELETE FROM MSLCatalog.CourseItems WHERE CourseId = @CourseId AND CourseItemId = @courseItemId
	
		/*If deletion is successful, reduce counts of published lessons and KCs*/
		IF @isPublishedCourseItem = 1
		BEGIN
			IF @isKC = 1
				UPDATE [MSLCatalog].[Course]
					SET NumPublishedKCs -= 1 
				WHERE CourseId = @CourseId
			ELSE
				UPDATE [MSLCatalog].[Course]
					SET NumPublishedLessons -= 1
				WHERE CourseId = @CourseId
		END
		/* End */
	
		-- If deleting this course item results in no published course items in this course, then mark course back to unpublished
		IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CourseItems WHERE CourseId = @courseId AND IsPublished = 1)
		BEGIN
			UPDATE MSLCatalog.Course
				SET IsPublished = 0
			WHERE CourseID = @courseId
		END

		-- Commiting remaining tasks transaction
		COMMIT TRANSACTION

	    RETURN 0
	END TRY
	BEGIN CATCH
		-- Audit failure
		DECLARE @error NVARCHAR(MAX) = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		UPDATE MSLCatalog.AuditLog SET ErrorText = @error WHERE id = @auditLogId
		-- Log the error into ErrorLog table and call the procedure to raise the original error.
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		EXEC MSLCatalog.spRethrowError;
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spDeleteCourseItem] TO [MLXSQLService]
    AS [MLXOwner];