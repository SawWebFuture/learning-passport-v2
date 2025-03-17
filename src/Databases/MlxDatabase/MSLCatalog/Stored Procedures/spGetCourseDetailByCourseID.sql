
CREATE PROCEDURE MSLCatalog.spGetCourseDetailByCourseID
	@CourseID int  -- required
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129)
		-- specific
		 
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
        
    -- check for required parameter
	IF @CourseID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CourseID) is missing at Module(MLX-Core) SP(spGetCourseDetailByCourseID)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	DECLARE @Technology TABLE
	(
		TechnologyName nvarchar(400)
	)
	
	INSERT INTO @Technology (TechnologyName)
	SELECT  t.TechnologyName
	FROM MSLCatalog.CourseTechnology ct
	INNER JOIN MSLCatalog.Technology t
	ON ct.TechnologyID = t.TechnologyID
	WHERE ct.CourseID = @CourseID
	
	DECLARE @TechnologyName nvarchar(400),
			@TechnologyNameAll nvarchar(3000)
	SET @TechnologyNameAll = N' '
	DECLARE TechCursor CURSOR FOR
		SELECT TechnologyName FROM @Technology 
    OPEN TechCursor
    FETCH NEXT FROM TechCursor INTO @TechnologyName
    WHILE (@@FETCH_STATUS <> -1)
    BEGIN /*{*/
        IF (@@FETCH_STATUS<> -2)
        BEGIN /*{*/
				SET @TechnologyNameAll = @TechnologyName + ', ' + @TechnologyNameAll 
        END
		FETCH NEXT FROM TechCursor INTO @TechnologyName
    END /*}*/
    CLOSE TechCursor
    DEALLOCATE TechCursor
    IF @TechnologyNameAll <> N' '
		SET @TechnologyNameAll = LEFT(@TechnologyNameAll, LEN(@TechnologyNameAll) - 1) -- remove the last ','
	
	DECLARE @Audience TABLE
	(
		AudienceName nvarchar(400)
	)
	
	INSERT INTO @Audience (AudienceName)
	SELECT  a.AudienceName
	FROM MSLCatalog.CourseAudience ca
	INNER JOIN MSLCatalog.Audience a
	ON ca.AudienceID = a.AudienceID
	WHERE ca.CourseID = @CourseID
	
	DECLARE @AudienceName nvarchar(100),
			@AudienceNameAll nvarchar(1000)
	SET @AudienceNameAll = N' '
	DECLARE AudienceCursor CURSOR FOR
		SELECT AudienceName FROM @Audience 
    OPEN AudienceCursor
    FETCH NEXT FROM AudienceCursor INTO @AudienceName
    WHILE (@@FETCH_STATUS <> -1)
    BEGIN /*{*/
        IF (@@FETCH_STATUS<> -2)
        BEGIN /*{*/
				SET @AudienceNameAll = @AudienceName + ', ' + @AudienceNameAll 
        END
		FETCH NEXT FROM AudienceCursor INTO @AudienceName
    END /*}*/
    CLOSE AudienceCursor
    DEALLOCATE AudienceCursor
    IF @AudienceNameAll <> N' '
		SET @AudienceNameAll = LEFT(@AudienceNameAll, LEN(@AudienceNameAll) - 1) -- remove the last ','

    -- query data 
    SELECT  c.CourseNumber,
			c.CourseTitle,
			c.CourseDesc,
			L.LanguageName,
			CL.LevelName,
			c.CourseDuration,
			c.CourseDurationUnit,
			F.TrainingFormatName,
			c.CourseReleasedDate,
			c.Price,
			c.PriceUnit,
			c.Syllabus AS N'TableOfContent',
			c.AtCourseCompletion AS N'Objectives' ,
			c.AboutThisCourse,
			c.Prerequisite,
			c.SystemRequirements,
			c.AccessibilityRequirements,
			c.AvailableOffline,
			@TechnologyNameAll AS 'Technologies',
			@AudienceNameAll AS 'Audiences'
			--@CourseCollectionNameAll
	FROM MSLCatalog.Course c
	LEFT OUTER JOIN MSLCatalog.MLXLanguage L
	ON c.LanguageID = L.LanguageID
	LEFT OUTER JOIN MSLCatalog.ContentLevel CL
	ON CL.ContentLevelID = c.ContentLevelID
	LEFT OUTER JOIN MSLCatalog.TrainingFormat F
	ON F.TrainingFormatID = c.TrainingFormatID
	WHERE c.CourseID = @CourseID
	
	
	RETURN 0
  END TRY

  BEGIN CATCH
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
    ON OBJECT::[MSLCatalog].[spGetCourseDetailByCourseID] TO [MLXLearner]
    AS [MLXOwner];

