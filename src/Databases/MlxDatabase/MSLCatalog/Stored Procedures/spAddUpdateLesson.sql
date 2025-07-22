CREATE PROCEDURE [MSLCatalog].[spAddUpdateLesson]
	@ByUserId int, 
	@CourseId int,
	@DisplayOrder int,
	@Title nvarchar(200),  
	@Description nvarchar(2000),
	@Url nvarchar(1024),
	@DownloadUrl nvarchar(1024),
	@ThumbnailUrl nvarchar(1024),
	@Tags nvarchar(512),
	@Uuid nvarchar(200),
	@LessonType int,
	@FileExtension nvarchar(256),
	@Metadata nvarchar(MAX),
	@LessonId int output,
	@CourseItemUuid nvarchar(200),
	@PlaybackUrl nvarchar(1024) = NULL
AS
BEGIN       
  SET NOCOUNT ON
  BEGIN TRY

	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Add/Update Lesson', 'Lesson Name', @Title, 'Lesson Url', @Url, null, null, @CourseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @CourseId, @canAdmin out
	if @canAdmin != 1
	begin
		update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

		RAISERROR (60000, 16, 1) -- access denied
		return
	end

	declare @courseItemId int;
	IF (@Uuid is NULL)
	BEGIN
		SET @courseItemId = isnull((select CourseItemId from [MSLCatalog].[Lesson] where LessonId = @LessonId), 0)
	END
	ELSE
	BEGIN
		SET @courseItemId = isnull((select CourseItemId from [MSLCatalog].[Lesson] where Uuid= @Uuid), 0)
	END

    if not exists (select 1 from MSLCatalog.CourseItems where CourseId = @CourseId and CourseItemId = @courseItemId)
	begin
		if (@DisplayOrder = 0)
		begin
			select @DisplayOrder=isnull(max(DisplayOrder),0)+1 from MSLCatalog.CourseItems WHERE CourseId = @CourseId AND DisplayOrder < 9999 -- 9999 is the display order of Summary Lesson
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
    
	IF EXISTS (SELECT 1 FROM MSLCatalog.Lesson WHERE LessonId = @LessonId AND CourseItemId = @courseItemId)
	BEGIN

		UPDATE MSLCatalog.Lesson 
							SET
								AuthorId = @ByUserId,
								Title = @Title, 
								Description = @Description,
								Tags = @Tags,
								Url = @Url,
								DownloadUrl = @DownloadUrl,
								ThumbnailUrl = @ThumbnailUrl,
								LessonType = @LessonType,
								Metadata = @Metadata,
								FileExtension = @FileExtension,
								PlaybackUrl = @PlaybackUrl
							WHERE
								LessonId = @LessonId
		-- LessonType 8 is for video and 10 is for audio
		IF(@LessonType = 8 OR @LessonType = 10)
		BEGIN
			UPDATE MSLCatalog.ActiveMediaJobs 
						SET
							LessonId = @LessonId,
							JobType = 1
						WHERE
							AssetID = @Url
		END	
	END
	ELSE
	BEGIN
	    DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		INSERT MSLCatalog.Lesson
			(AuthorId,
			 Title, 
			 Description,
			 Url,
			 DownloadUrl,
			 ThumbnailUrl,
			 Tags,
			 CourseItemId,
			 Uuid,
			 LessonType,
			 FileExtension,
			 Metadata,
			 PlaybackUrl
			)
		VALUES
		(@ByUserId,
		 @Title,
		 @Description,
		 @Url,
		 @DownloadUrl,
		 @ThumbnailUrl,
		 @Tags,
		 @courseItemId,
		 @UniqueId,
		 @LessonType,
		 @FileExtension,
		 @Metadata,
		 @PlaybackUrl)
	set @LessonId = @@Identity
	
	-- LessonType 8 is for video and 10 is for audio
	IF(@LessonType = 8 OR @LessonType = 10)
		BEGIN
			UPDATE MSLCatalog.ActiveMediaJobs 
						SET
							LessonId = @LessonId,
							JobType = 0
						WHERE
							AssetID = @Url
		END
	END

	RETURN 0
  END TRY

  BEGIN CATCH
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
    ON OBJECT::[MSLCatalog].[spAddUpdateLesson] TO [MLXSQLService]
    AS [MLXOwner];
