
				
CREATE PROCEDURE MSLCatalog.spInsertKCRetakeAnswer
	@UserId int, -- required
	@CourseId int, -- required
	@ModuleId int, -- required
	@QuestionId int,
	@IsCorrect bit,
	@Answer nvarchar(1000),
	@AnswerExplanation nvarchar(4000),
	@CorrectAnswer nvarchar(255),
	@RetakeId int,
	@ErrorCode INT OUTPUT
AS
BEGIN
	DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int
		 
    -- Improve performance
    SET NOCOUNT ON
    
  BEGIN TRY

  declare @auditLogId int, @auditLogParamValue varchar(max)
  if exists (select * from mslcatalog.KCRetakeAnswer where userid = @userid and courseid = @courseid and ModuleId = @ModuleId and RetakeId = @RetakeId and QuestionId = @QuestionId)
  begin
		set @auditLogParamValue = convert(varchar, @RetakeId)
		exec MSLCatalog.spAddAuditLog  @UserId, 'Possible Hacking Attempt', 'Type', 'Multiple submits on same quiz question retry', 'RetakeId', @auditLogParamValue, 
			null, null, @CourseId, @auditLogId out
		SET @ErrorCode = 1
  end
      
		INSERT mslcatalog.KCRetakeAnswer(
			UserId,
			CourseId,
			ModuleId, 
			QuestionId,
			IsCorrect,
			Answer,
			AnswerExplanation,
			CorrectAnswer,
			RetakeId)
		VALUES
			(@UserId
			,@CourseId
			,@ModuleId
			,@QuestionId
			,@IsCorrect
			,@Answer
			,@AnswerExplanation
			,@CorrectAnswer
			,@RetakeId)

	declare @kcId int, @totalKCQuestions int, @maxScore float, @maxQuestions int, @score float, @courseScore float, @scoreString varchar(255),
	@correctAnswers int, @allAnswers int, @maxWeights float, @answeredWeights float

	set @kcId = @ModuleId
	select @maxWeights = sum(Weightage) from MSLCatalog.Question where QuestionId in (select questionid from MSLCatalog.KCQuestion where KCId = @kcId)
	select @answeredWeights = sum(Weightage) from MSLCatalog.Question where questionId in (select questionid from MSLCatalog.KCRetakeAnswer where ModuleId = @kcId and CourseId = @courseId and IsCorrect = 1 and userid = @userId and RetakeId = @RetakeId)
	select @maxScore = TotalScore from MSLCatalog.KC where KCId = @kcId

	set @score = round(@answeredWeights * @maxScore / @maxWeights, 1)
	set @score = iif(@score > @maxScore, @maxScore, @score)

	update MSLCatalog.KCRetake set Score = @score where RetakeId = @RetakeId and UserId = @UserId and ModuleId = @ModuleId and CourseId = @CourseId

	RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC [MSLCatalog].[spRethrowError];
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].spInsertKCRetakeAnswer TO [MLXSQLService]
    AS [MLXOwner];

