
CREATE PROCEDURE MSLCatalog.spUpdateInsertCourseMetaData
	@Course xml  -- required
	 
AS
BEGIN
    DECLARE
        @CourseNumber nvarchar(50),
        @LanguageID smallint,
		@ContentLevelID smallint,
		@CourseID int,
		@CourseTrainingFormatID smallint,
		@CourseGUID uniqueidentifier,
		@CourseTitle nvarchar(200),
		@CourseDesc nvarchar(1000),
		@LanguageCode nvarchar(20),
		@CourseContentURL nvarchar(2000),
		@CourseIconFileURL nvarchar(2000),
		@ContentLevel int,
		@CourseDuration decimal(5,2),
		@CourseDurationUnit nvarchar(10),
		@TrainingFormat nvarchar(50),
		@Price decimal(8,2),
		@PriceUnit nvarchar(10),
		@Syllabus nvarchar(max),
		@CourseReleasedDate datetime,
		@AtCourseCompletion nvarchar(max),
		@AboutThisCourse nvarchar(max),
		@SystemRequirements nvarchar(max),
		@AccessibilityRequirements nvarchar(max),
		@AvailableOffline bit,
		@CurrentDatetime datetime,
        @CurrentUser nvarchar(129)

		DECLARE @TechnologiesSet table
		(
			Technology nvarchar(100)
		);

		DECLARE @AudiencesSet table
		(
			Audience nvarchar(100)
		);
	SET NOCOUNT ON

	BEGIN TRY

	SET @CurrentDatetime = GETUTCDATE()
	SET @CurrentUser = CURRENT_USER

	SELECT  
	@CourseNumber = doc.col.value('CourseNumber[1]', 'nvarchar(50)'),
    @CourseGUID	= doc.col.value('CourseGUID[1]', 'uniqueidentifier'),
	@CourseTitle = doc.col.value('CourseTitle[1]', 'nvarchar(200)'),
	@CourseDesc = doc.col.value('CourseDesc[1]', 'nvarchar(1000)'),
	@LanguageCode = doc.col.value('LanguageCode[1]', 'nvarchar(20)'),
	@CourseContentURL = doc.col.value('CourseContentURL[1]', 'nvarchar(2000)'),
	@CourseIconFileURL = doc.col.value('CourseIconFileURL[1]', 'nvarchar(2000)'),
	@ContentLevel = doc.col.value('ContentLevel[1]', 'int'),
	--@CourseDuration = doc.col.value('CourseDuration[1]', 'decimal(5,2)'),
	@CourseDuration= CASE WHEN LEN(doc.col.value('CourseDuration[1]', 'nvarchar(50)'))=0
							THEN NULL 
						ELSE doc.col.value('CourseDuration[1]', 'DECIMAL(5,2)') END ,
	@CourseDurationUnit = doc.col.value('CourseDurationUnit[1]', 'nvarchar(10)'),
	@TrainingFormat = doc.col.value('TrainingFormat[1]', 'nvarchar(50)'),
	--@Price= CAST(ISNULL(doc.col.value('Price[1]', 'nvarchar(50)'), '0.00') AS DECIMAL(8,2)),
	@Price= CASE WHEN LEN(doc.col.value('Price[1]', 'nvarchar(50)'))=0
					THEN NULL 
				ELSE doc.col.value('Price[1]', 'DECIMAL(8,2)') END ,

	@PriceUnit = doc.col.value('PriceUnit[1]', 'nvarchar(10)'),
	@Syllabus = doc.col.value('Syllabus[1]', 'nvarchar(max)'),
	@CourseReleasedDate = doc.col.value('CourseReleaseDate[1]', 'datetime'),
	@AtCourseCompletion = doc.col.value('AtCourseCompletion[1]', 'nvarchar(max)'),
	@AboutThisCourse = doc.col.value('AboutThisCourse[1]', 'nvarchar(max)'),
	@SystemRequirements = doc.col.value('SystemRequirements[1]', 'nvarchar(max)'),
	@AccessibilityRequirements = doc.col.value('AccessibilityRequirements[1]', 'nvarchar(max)'),
	@AvailableOffline = doc.col.value('AvailableOffline[1]', 'bit') 
    FROM    @Course.nodes(N'/Course') doc(col);
	

	INSERT INTO @TechnologiesSet
	SELECT  doc.col.value('(text())[1]', 'nvarchar(50)') CourseTechnology 
	FROM    @Course.nodes(N'/Course/CourseTechnologies/CourseTechnology') doc(col);
	 
	INSERT INTO @AudiencesSet
	SELECT  doc.col.value('(text())[1]', 'nvarchar(50)') Audience 
	FROM    @Course.nodes(N'/Course/CourseAudiences/CourseAudience') doc(col);

	SELECT @LanguageID = LanguageID
	FROM MSLCatalog.MLXLanguage
	WHERE LanguageCode = @LanguageCode
	IF @LanguageID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LanguageCode) is missing or not match with Language metadata at Module(MLX-Core) SP(spUpdateInsertCourse)', 16, 1)
	END

	SELECT @ContentLevelID = ContentLevelID
	FROM MSLCatalog.ContentLevel
	WHERE LevelName = @ContentLevel;
	IF @ContentLevelID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (ContentLevel) is missing or not match with ContentLevel metadata at Module(MLX-Core) SP(spUpdateInsertCourse)', 16, 1)
	END
	
	SELECT @CourseTrainingFormatID = TrainingFormatID
	FROM MSLCatalog.TrainingFormat
	WHERE TrainingFormatName =@TrainingFormat;
	IF @CourseTrainingFormatID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (TrainingFormat) is missing or not match with TrainingFormat metadata at Module(MLX-Core) SP(spUpdateInsertCourse)', 16, 1)
	END
 
	IF EXISTS(SELECT * FROM @TechnologiesSet WHERE Technology NOT IN (SELECT TechnologyName FROM MSLCatalog.Technology))
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseTechnology) is missing or not match with CourseTechnology metadata at Module(MLX-Core) SP(spUpdateInsertCourse)', 16, 1)
	END

	IF EXISTS(SELECT * FROM @AudiencesSet WHERE Audience NOT IN (SELECT AudienceName FROM MSLCatalog.Audience))
	
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseAudience) is missing or not match with CourseAudience metadata at Module(MLX-Core) SP(spUpdateInsertCourse)', 16, 1)
	END
	--if the CourseNumber exists, then update it else insert a new one
	BEGIN TRANSACTION
	IF EXISTS (SELECT * FROM MSLCatalog.Course
							WHERE CourseNumber = @CourseNumber
							)
	BEGIN
		UPDATE MSLCatalog.Course
		SET CourseGUID = @CourseGUID,
			CourseTitle = @CourseTitle,
			CourseDesc = @CourseDesc,
			LanguageID = @LanguageID,
			CourseContentURL = @CourseContentURL,
			CourseIconFileURL = @CourseIconFileURL,
			ContentLevelID = @ContentLevelID,
			CourseDuration = @CourseDuration,
			CourseDurationUnit = @CourseDurationUnit,
			TrainingFormatID = @CourseTrainingFormatID,
			Price = @Price,
			PriceUnit = @PriceUnit,
			Syllabus = @Syllabus,
			CourseReleasedDate = @CourseReleasedDate,
			AtCourseCompletion = @AtCourseCompletion,
			AboutThisCourse = @AboutThisCourse,
			SystemRequirements = @SystemRequirements,
			AccessibilityRequirements = @AccessibilityRequirements,
			AvailableOffline = @AvailableOffline,
			ChangeDatetime = @CurrentDatetime
		WHERE CourseNumber = @CourseNumber;
	END
	ELSE
	BEGIN
		INSERT INTO MSLCatalog.Course
		(	CourseNumber,
			CourseGUID,
			CourseTitle,
			CourseDesc ,
			LanguageID ,
			CourseContentURL,
			CourseIconFileURL,
			ContentLevelID,
			CourseDuration,
			CourseDurationUnit,
			TrainingFormatID,
			Price,
			PriceUnit,
			Syllabus,
			CourseReleasedDate,
			AtCourseCompletion,
			AboutThisCourse ,
			SystemRequirements,
			AccessibilityRequirements,
			AvailableOffline,
			CreateDatetime,
			ChangeDatetime,
			CreatedBy,
			UpdatedBy
		)
		VALUES
		(
			@CourseNumber,
			@CourseGUID,
			@CourseTitle,
			@CourseDesc ,
			@LanguageID ,
			@CourseContentURL,
			@CourseIconFileURL,
			@ContentLevelID,
			@CourseDuration,
			@CourseDurationUnit,
			@CourseTrainingFormatID,
			@Price,
			@PriceUnit,
			@Syllabus,
			@CourseReleasedDate,
			@AtCourseCompletion,
			@AboutThisCourse ,
			@SystemRequirements,
			@AccessibilityRequirements,
			@AvailableOffline,
			@CurrentDatetime,
			@CurrentDatetime,
			@CurrentUser,
			@CurrentUser
		)
	END
	SELECT @CourseID = CourseID
	FROM MSLCatalog.Course
	WHERE CourseNumber = @CourseNumber;

	--delete first, then insert 
	DELETE FROM MSLCatalog.CourseAudience WHERE CourseID = @CourseID;
	INSERT INTO MSLCatalog.CourseAudience
	(
		AudienceID,
		CourseID,
		CreatedBy,
		UpdatedBy,
		CreateDatetime,
		ChangeDatetime
	)
	SELECT b.AudienceID,
		@CourseID AS CourseID,
		@CurrentUser AS CreatedBy ,
		@CurrentUser AS UpdatedBy,
		@CurrentDatetime AS CreateDatetime,
		@CurrentDatetime AS ChangeDatetime
	FROM @AudiencesSet a
	INNER JOIN MSLCatalog.Audience b ON a.Audience = b.AudienceName;
	
	DELETE FROM MSLCatalog.CourseTechnology WHERE CourseID = @CourseID;
	INSERT INTO MSLCatalog.CourseTechnology
	(
		TechnologyID,
		CourseID,
		CreatedBy,
		UpdatedBy,
		CreateDatetime,
		ChangeDatetime,
		IsSoftDeleted
	) 
	SELECT b.TechnologyID,
		@CourseID AS CourseID,
		@CurrentUser AS CreatedBy ,
		@CurrentUser AS UpdatedBy,
		@CurrentDatetime AS CreateDatetime,
		@CurrentDatetime AS ChangeDatetime,
		0
	FROM @TechnologiesSet a
	INNER JOIN MSLCatalog.Technology b ON a.Technology = b.TechnologyName;
	
		
	-- Commit transaction
	IF @@TRANCOUNT > 0
	BEGIN
		COMMIT TRANSACTION;
	END
	RETURN 0
END TRY

  BEGIN CATCH
		
		IF @@TRANCOUNT <> 0 ROLLBACK TRANSACTION

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateInsertCourseMetaData] TO [MLXAdmin]
    AS [MLXOwner];

