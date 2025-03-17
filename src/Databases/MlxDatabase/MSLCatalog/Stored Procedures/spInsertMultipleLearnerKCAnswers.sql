CREATE PROCEDURE MSLCatalog.spInsertMultipleLearnerKCAnswers
	@UserId INT, --required
	@CourseId INT, --required
	@ModuleId INT, --required
	@UserAttemptsOverride INT, --required
	@QuestionAnswerJson NVARCHAR(MAX),
	@CorrectlyAnsweredWeights FLOAT,
	@NumberSubmittedAnswers INT,
	@ErrorCode INT OUTPUT,
	@RemainingUserAttempts INT = NULL OUTPUT,
	@BestScore FLOAT = NULL OUTPUT,
	@PrevBestScore FLOAT = NULL OUTPUT,
	@TypeQuiz TINYINT = NULL OUTPUT,
	@isComplete BIT = NULL OUTPUT
AS
BEGIN

	SET NOCOUNT ON

	BEGIN TRY
		IF EXISTS (SELECT 1 FROM MSLCatalog.CourseItems CI JOIN MSLCatalog.KC KC on CI.CourseItemId = KC.CourseItemId WHERE CI.CourseId = @CourseId AND CI.isPublished = 1 AND KC.KCId = @ModuleId)
		BEGIN
			DECLARE
				@idoc INT,
				@courseItemId INT,
				@userAttempts INT = 0,
				@allowedAttempts INT,
				@maxScore FLOAT,
				@maxQuestions INT,
				@maxWeights FLOAT,
				@prevScore FLOAT = 0,
				@score FLOAT,
				@QuizType TINYINT,
				@PassingPercent TINYINT,
				@doNotUpdate BIT = 0

			SELECT @courseItemId = CourseItemId, @allowedAttempts = KC.NumOfAttempts, @maxScore = TotalScore, @maxQuestions = TotalQuestions, @QuizType = KC.QuizType, @PassingPercent = KC.PassingPercent FROM MSLCatalog.KC WHERE KCId = @ModuleId
			SELECT @maxWeights = SUM(Weightage) FROM MSLCatalog.Question q JOIN MSLCatalog.KCQuestion kq ON q.QuestionId = kq.QuestionId AND kq.KCId = @ModuleId
			SELECT @userAttempts = ISNULL(UserAttempts, 0), @prevScore = ISNULL(Score, 0) FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId
			
			-- Set Quiz Type
			SET @TypeQuiz = @QuizType
			SET @PrevBestScore = @prevScore

			IF @userAttempts >= @allowedAttempts OR @UserAttemptsOverride > @allowedAttempts
			BEGIN
				SET @RemainingUserAttempts = 0
				SET @BestScore = @prevScore
				SET @ErrorCode = 1353
				RETURN @ErrorCode
			END

			--Check previous score for exam
			IF (EXISTS(SELECT 1 FROM MSLCatalog.LearnerModuleProgress WHERE UserID = @UserId AND CourseID = @CourseID AND CourseItemId = @CourseItemId))
			BEGIN
								
				SET @score = ROUND(@CorrectlyAnsweredWeights * @maxScore / @maxWeights, 1)
				SET @score = IIF(@score > @maxScore, @maxScore, @score)

				-- Set Best Score for exam
				SET @BestScore = IIF(@score > @prevScore, @score, @prevScore)
				
				IF (@score < @prevScore)
					SET @doNotUpdate = 1
			END

			IF @doNotUpdate = 0
			BEGIN
				DECLARE @Answer NVARCHAR(1000),
						@CorrectAnswer NVARCHAR(255),
						@QuestionId INT,
						@IsCorrect BIT

				--Update Learner progress for this user on this assessment
							
				IF EXISTS (SELECT 1 FROM MSLCatalog.LearnerAssessmentResponses WHERE UserId = @UserId AND CourseId = @CourseId AND ModuleId = @ModuleId)
				BEGIN
					UPDATE MSLCatalog.LearnerAssessmentResponses
					SET Answer = @QuestionAnswerJson
					WHERE UserId = @UserId AND CourseId = @CourseId AND ModuleId = @ModuleId
				END
				ELSE
				BEGIN
					INSERT MSLCatalog.LearnerAssessmentResponses(UserId, CourseId, ModuleId, Answer)
					VALUES (@UserId, @CourseId, @ModuleId, @QuestionAnswerJson);
				END			

				SET @score = ROUND(@CorrectlyAnsweredWeights * @maxScore / @maxWeights, 1)
				SET @score = IIF(@score > @maxScore, @maxScore, @score)

				--Best score will be same as score in case of quiz as well as in the scenario when an update happens for exam
				SET @BestScore = @score

				IF @QuizType = 1
					SET @isComplete = IIF(@score >= @PassingPercent, 1, 0)
				ELSE
					SET @isComplete = 1

				--Update learner module activity progress
				EXEC MSLCatalog.spUpdateLearnerModuleActivityProgress @userId, @courseId, @courseItemId, @score, @isComplete, @ErrorCode OUT

				--Update learner course progress
				EXEC MSLCatalog.spUpdateLearnerCourseProgress @userId, @courseId
			END
			ELSE
			BEGIN
				SET @isComplete = 0
			END

			IF @UserAttemptsOverride = -1
			BEGIN
				UPDATE MSLCatalog.LearnerModuleProgress SET UserAttempts = @userAttempts + 1 WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @courseItemId
				SET @RemainingUserAttempts = @allowedAttempts - @userAttempts - 1
			END
			ELSE
			BEGIN
				UPDATE MSLCatalog.LearnerModuleProgress SET UserAttempts = @UserAttemptsOverride WHERE UserId = @UserId AND CourseId = @CourseId AND CourseItemId = @courseItemId
				SET @RemainingUserAttempts = @allowedAttempts - @UserAttemptsOverride
			END
		END
		ELSE
		BEGIN
			SET @ErrorCode = 1315
			SET @RemainingUserAttempts = -1
			SET @BestScore = -1
		END

		RETURN @ErrorCode
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT>0
		ROLLBACK TRANSACTION

		 DROP TABLE IF EXISTS #TEMP_TABLE

		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
				
		SET @ErrorCode = 1355
		SET @RemainingUserAttempts = null
		SET @BestScore = null
		SET @TypeQuiz = null
		RETURN @ErrorCode
	END CATCH 
END;
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spInsertMultipleLearnerKCAnswers] TO [MLXSQLService]
	AS [MLXOwner];