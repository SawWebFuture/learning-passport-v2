CREATE PROCEDURE MSLCatalog.spAddKCQuestions
	@KCID int, 
	@QuestionIDsString varchar(max),
	@RemoveOldQuestions bit,
	@CourseId int,
	@byUserId int
AS
BEGIN
         
    SET NOCOUNT ON
    
  BEGIN TRY
	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		RAISERROR (60000, 16, 1) -- access denied
		return
	end
       
	DECLARE @StartDisplayOrder int
	IF @RemoveOldQuestions = 1
	BEGIN
		DELETE MSLCatalog.KCQuestion WHERE KCId = @KCID
		SET @StartDisplayOrder = 0
	END
	ELSE
	BEGIN
		SET @StartDisplayOrder = (select count(*) from MSLCatalog.KCQuestion where KCId = @KCID)
	END


	INSERT MSLCatalog.KCQuestion
		(KCId,
		 QuestionId, 
		 DisplayOrder 
		)
	SELECT @KCId, Value, (Id + @StartDisplayOrder) FROM MSLCatalog.FnSplit(@QuestionIDsString, ',')

	UPDATE MSLCatalog.KC
	SET TotalQuestions = (SELECT COUNT(KCQuestionId) FROM MSLCatalog.KCQuestion WHERE KCID = @KCID)
	WHERE KCID = @KCID

	UPDATE MSLCatalog.Question
	SET UsageCount = (SELECT COUNT(distinct KCId) FROM MSLCatalog.KCQuestion KCQ where KCQ.QuestionId = MSLCatalog.Question.QuestionId)
	WHERE QuestionId in (SELECT QuestionID FROM MSLCatalog.KCQuestion where KCId = @KCID)

    RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH 
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddKCQuestions] TO [MLXSQLService]
    AS [MLXOwner];

