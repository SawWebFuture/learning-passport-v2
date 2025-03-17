CREATE PROCEDURE [MSLCatalog].[spAddUpdateKC]
	@ByUserId int, 
	@CourseId int,
	@DisplayOrder int,
	@TotalScore int,
	@StartDate datetime,
	@EndDate datetime,  
	@Title nvarchar(200),  
	@Description nvarchar(2000),
	@KCId int output,
	@IsCertificationKc bit,
	@IsShuffleQuestions bit = 0,
	@IsAnswerCorrectnessHidden bit = 0,
	@PassingPercent tinyint = 0,
	@QuizType tinyint = 0,
	@NumOfAttempts int,
	@Uuid nvarchar(100),
	@CourseItemUuid nvarchar(200)
AS
BEGIN
         
    SET NOCOUNT ON
    
  BEGIN TRY

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add/Update KC', 'KC Name', @Title, 'KC Start Date', @StartDate, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @courseItemId int = isnull((select CourseItemId from [MSLCatalog].[KC] where KCId = @KCId), 0)
    if not exists (select 1 from MSLCatalog.CourseItems where CourseId = @CourseId and CourseItemId = @courseItemId)
	begin
		if (@DisplayOrder = 0)
		begin
			select @DisplayOrder=isnull(max(DisplayOrder),0)+1 from MSLCatalog.CourseItems WHERE CourseId = @CourseId AND DisplayOrder < 10000 -- 10000 is the display order of Exam Quiz
		end

		insert into MSLCatalog.CourseItems (CourseId, DisplayOrder, IsPublished, Uuid)
		values (@CourseId, @DisplayOrder, 0, ISNULL(@CourseItemUuid, NEWID()))
		set @courseItemId = @@Identity
	end

	-- Filling up missing CourseItemUUIDs on offline devices
	IF @CourseItemUuid IS NOT NULL AND ((SELECT Uuid FROM MSLCatalog.CourseItems WHERE CourseItemId = @courseItemId) IS NULL)
	BEGIN
		UPDATE MSLCatalog.CourseItems
			SET
				Uuid = @CourseItemUuid
			WHERE
				courseItemId = @courseItemId
	END

	IF @QuizType <> 1
			BEGIN
	       SELECT @NumOfAttempts = 2147483647
		   SET   @PassingPercent = 0
			END

	IF EXISTS (SELECT 1 FROM MSLCatalog.KC WHERE KCId = @KCId AND CourseItemId = @courseItemId)
	BEGIN
		UPDATE MSLCatalog.KC
			SET
				AuthorId = @ByUserId,
				Title = @Title, 
				[Description] = @Description,
				StartDatetime = @StartDate,
				EndDatetime = @EndDate,
				TotalScore = @TotalScore,
				IsCertificationKc = @IsCertificationKc,
				PassingPercent = @PassingPercent,
				NumOfAttempts = @NumOfAttempts,
				IsShuffleQuestions = @IsShuffleQuestions,
				IsAnswerCorrectnessHidden = @IsAnswerCorrectnessHidden
			WHERE
				KCId = @KCId
	END
	ELSE
	BEGIN
	    DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.KC
			(AuthorId,
			 TotalScore, 
			 StartDateTime, 
			 EndDateTime, 
			 Title, 
			 [Description],
			 IscertificationKc,
			 CourseItemId,
			 IsShuffleQuestions,
			 IsAnswerCorrectnessHidden,
			 PassingPercent,
			 QuizType,
			 NumOfAttempts,
			 Uuid
			)
		VALUES
		(@ByUserId,
 		 @TotalScore,
		 @StartDate,
		 @EndDate,
		 @Title,
		 @Description,
		 @IsCertificationKc,
		 @courseItemId,
		 @IsShuffleQuestions,
		 @IsAnswerCorrectnessHidden,
		 @PassingPercent,
		 @QuizType,
		 @NumOfAttempts,
		 @UniqueId
		)
	
		SET @KCId = @@Identity

		-- Update certificate eligiblity criteria to 2 in Course if certificate is enabled for that course
		IF @QuizType = 1
		BEGIN
			UPDATE MSLCatalog.Course SET CertificateStatus = 2 WHERE CourseID = @CourseId AND CertificateStatus > 0
		END
	END	

	RETURN 0
  END TRY

  BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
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
    ON OBJECT::[MSLCatalog].[spAddUpdateKC] TO [MLXSQLService]
    AS [MLXOwner];