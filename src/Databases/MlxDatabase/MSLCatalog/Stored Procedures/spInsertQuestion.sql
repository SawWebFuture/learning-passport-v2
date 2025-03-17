CREATE PROCEDURE MSLCatalog.spInsertQuestion
	@AuthorID int, 
	@IsPrivate bit,
	@IsActive bit,
	@CategoryId int,
	@QuestionTypeId int,
	@QuestionContent ntext,  
	@AnswerOptions ntext,  
	@AnswerComments ntext,  
	@Answer ntext,
	@IsShuffleAnswers bit,
	@Weightage float,
	@Uuid NVARCHAR(100),
	@AdditionalInfo NVARCHAR(max),
	@QuestionId int output
AS
BEGIN
    DECLARE
        -- Generic 
         @CurrentDatetime datetime
         
    SET NOCOUNT ON
    
  BEGIN TRY
    -- check for required parameters
	IF @AuthorID IS NULL OR @QuestionContent IS NULL OR @AnswerOptions IS NULL OR @Answer IS NULL OR @QuestionTypeId IS NULL OR @IsActive IS NULL
	BEGIN
		RAISERROR (N'ERROR: Required input parameter is missing at Module(MLX-Core) SP(spInsertQuestion)', 22, 1)
	END

	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @AuthorID 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0 and (@roleTypeBitMaskList & 32) = 0-- must be instructor, or admin or site admin
	begin
		RAISERROR (60000, 16, 1)
		return
	end
    
    SET @CurrentDatetime = getutcdate()
    
	IF EXISTS (SELECT * FROM MSLCatalog.Question WHERE QuestionId = @QuestionId)
	BEGIN
		UPDATE MSLCatalog.Question SET			
			IsPrivate = @IsPrivate, 
			IsActive = @IsActive,
			CategoryId = @CategoryId, 			 
			QuestionTypeId = @QuestionTypeId, 
			QuestionContent = @QuestionContent, 
			AnswerOptions = @AnswerOptions, 
			Answer = @Answer,
			IsShuffleAnswers = @IsShuffleAnswers,
			AnswerComments = @AnswerComments,
			Weightage = @Weightage,
			AdditionalInfo = @AdditionalInfo
		WHERE 
			QuestionId = @QuestionId

		RETURN 0
	END
	ELSE
	BEGIN
		DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.Question
			(AuthorId,
			 IsPrivate, 
			 CategoryId, 
			 CreateDatetime, 
			 IsActive, 
			 QuestionTypeId, 
			 QuestionContent, 
			 AnswerOptions, 
			 Answer,
			 AnswerComments,
			 IsShuffleAnswers,
			 Weightage,
			 Uuid,
			 AdditionalInfo
			)
		VALUES
		(@AuthorID,
 		 @IsPrivate,
		 @CategoryId,
		 @CurrentDatetime,
		 1,
		 @QuestionTypeId,
		 @QuestionContent,  
		 @AnswerOptions,  
		 @Answer,  
		 @AnswerComments,
		 @IsShuffleAnswers,
		 @Weightage,
		 @UniqueId,
		 @AdditionalInfo
		)

		SET @QuestionId = @@IDENTITY
	END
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
    ON OBJECT::[MSLCatalog].[spInsertQuestion] TO [MLXSQLService]
    AS [MLXOwner];

