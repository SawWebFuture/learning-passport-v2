CREATE PROCEDURE MSLCatalog.spRelativeContentUrlMigration
	@oldContentEndpointPlaceholder NVARCHAR(2048),
	@newContentEndpointPlaceholder NVARCHAR(2048)
AS
BEGIN
	UPDATE MSLCatalog.Course
	SET CourseIconFileURL = REPLACE(CourseIconFileURL, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.LearnerCourseActivity
	SET CertificateUrl = REPLACE(CertificateUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Lesson
	SET Url = REPLACE(Url, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
	    DownloadUrl = REPLACE(DownloadUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		ThumbnailUrl = REPLACE(ThumbnailUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		VideoTextTracks = REPLACE(VideoTextTracks, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.MLXUser
	SET ProfilePicUrl = REPLACE(ProfilePicUrl, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Notification
	SET DetailsJSON = REPLACE(DetailsJSON, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Offer
	SET Logo = REPLACE(Logo, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.OrganizationConfig
	SET Settings = REPLACE(Settings, @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)

	UPDATE MSLCatalog.Question
	SET QuestionContent = REPLACE(CONVERT(NVARCHAR(MAX), QuestionContent), @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder),
		AnswerOptions = REPLACE(CONVERT(NVARCHAR(MAX), AnswerOptions), @oldContentEndpointPlaceholder, @newContentEndpointPlaceholder)
END
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spRelativeContentUrlMigration TO [MLXSQLService]
    AS [MLXOwner];