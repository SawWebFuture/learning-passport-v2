CREATE PROCEDURE [MSLCatalog].[spCreateMasterCourse]
	@MasterCourseName nvarchar(255), -- required
	@CourseDesc nvarchar(4000),
	@OfferId int, 
	@iconUrl nvarchar(1024),
	@ByUserId int,
	@CourseRegistrationFlowType int,
	@CertificateStatus tinyint,
	@LearningFlowType tinyint,
	@CertificateTemplateId int,
	@FeedbackFormURL nvarchar(2048),
	@ContentLanguage int,
	@ParentCourseId  int,
	@ImportContentType int,
	@ImportContentURL nvarchar(2048),
	@Uuid varchar(255),
	@OfflineSync bit = 0,
	@CourseId int OUTPUT,
	@errorCode int = 0 OUTPUT
AS 
BEGIN
	
  BEGIN TRY
  	-- Audit the attempt
	declare @auditLogId INT, @orgId INT;

	-- fetch parent category's orgId to set for the course
	-- this data is duplicated but in further releases, courses may be an independent entity not tied to a category
	-- hence the orgId field is kept for courses
	SELECT @orgId = OrgId FROM MSLCatalog.Offer WHERE OfferID = @OfferId;
	exec MSLCatalog.spAddAuditLog @byUserId, 'Create [Course]', '[Course] Name', @MasterCourseName, null, null, @orgId, @offerId, null, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanAdminOffer @ByUserId, @OfferId, 'AddCourse', @canAdmin out
	if @canAdmin != 1
	begin
		DECLARE @roleTypeBitMaskList INT
		SELECT @roleTypeBitMaskList = RoleTypeBitMaskList FROM MSLCatalog.MLXUser WHERE userid = @ByUserId
		IF (@roleTypeBitMaskList & 4) = 0 -- If not course admin?
		BEGIN
			update MSLCatalog.AuditLog set IsAccessDenied = 1 where Id = @auditLogId

			RAISERROR (60000, 16, 1) -- access denied
			RETURN
		END
	end
	
	-- Break if the template corresponding to provided template Id does not exist
	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @CertificateTemplateId)
	BEGIN
		SET @errorCode = 1419; -- ErrorResourceCode.ErrorCertificateTemplateNotFound
		RETURN
	END

	BEGIN TRANSACTION
		-- Create product
		-- Leaving product addition as it is for now to prevent data loss scenarios in case of deployment revert.
		INSERT INTO [MSLCatalog].[Product] 
				([ProductName],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[ProductDesc],
				[ProductTypeID],
				[CourseImage])
		VALUES 
				(@MasterCourseName, getdate(), getdate(), @ByUserId,@ByUserId, @CourseDesc, 3, @iconUrl)

		SELECT @CourseId = @@IDENTITY

		-- Hard coded master id, seems OK for pilot but not for production
		DECLARE @UniqueId UNIQUEIDENTIFIER = ISNULL(@Uuid, NEWID())
		DECLARE @InsertedCourseId table([Id] int)
		declare @LASTID int;
		INSERT INTO [MSLCatalog].[Course]
		([CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[CourseStatusID],
				[CourseIconFileURL],
				[CourseID],
				[MasterCourseID],
				[Description],
				[CourseName],
				[CourseRegistrationFlow],
				[CertificateStatus],
				[CertificateTemplateId],
				[ContentLanguage],
				[ParentCourseId],
				[OrgId],
				[LearningFlowType],
				[IsPublished],
				[NumPublishedLessons],
				[NumPublishedKCs],
				[NumCourseEnrollments],
				[NumCourseCompletions],
				[FeedbackFormURL],
				[ImportContentType],
				[ImportContentURL],
				[Uuid],
				[OfflineSync])
		OUTPUT INSERTED.CourseId INTO @InsertedCourseId
		VALUES
				(getutcdate(), getutcdate(), @ByUserId, @ByUserId, 6,
				@iconUrl, @CourseId, NULL, @CourseDesc, @MasterCourseName, @CourseRegistrationFlowType, @CertificateStatus, @CertificateTemplateId,  @ContentLanguage, @ParentCourseId, @orgId, @LearningFlowType, 0,0,0,0,0,@FeedbackFormURL, @ImportContentType, @ImportContentURL, @UniqueId, @OfflineSync)
		SELECT @LASTID = Id FROM @InsertedCourseID

		IF @ParentCourseId = 0
		BEGIN
			UPDATE [MSLCatalog].[Course] set ParentCourseId = @LASTID where CourseID = @LASTID
		END

		IF @ByUserId IS NOT NULL
		BEGIN
			INSERT INTO MSLCatalog.CourseInstructors (CourseId, InstructorEmailId)
			VALUES (@CourseId, (select EmailAddress from MSLCatalog.MLXUser where UserID = @ByUserId))
		END

		-- fetch all contacts which are org admins for the corresponding org or category admins
		DECLARE @adminContacts TABLE (Contact NVARCHAR(512));
		INSERT INTO @adminContacts
		SELECT AdminEmailId FROM MSLCatalog.OrganizationAdmins WHERE OrganizationId = @orgId
		UNION
		SELECT AdminEmailId FROM MSLCatalog.OfferAdmins WHERE OfferId = @OfferId;
		
		-- add category and org admins to course instructors table to provide manage access (if not exists)
		INSERT INTO MSLCatalog.CourseInstructors (InstructorEmailId, CourseId, CreatedDate)
		SELECT AC.Contact, @CourseId, GETUTCDATE()
		FROM @adminContacts AC
		LEFT JOIN MSLCatalog.CourseInstructors CI
		ON CI.InstructorEmailId = AC.Contact AND CI.CourseId = @CourseId
		WHERE CI.InstructorEmailId IS NULL AND CI.CourseId IS NULL;

		-- Update audit log with newly created course id
		update MSLCatalog.AuditLog set CourseId = @CourseId, OrganizationId = @orgId where Id = @auditLogId

		INSERT INTO [MSLCatalog].[OfferProduct] 
				([OfferID],
				[CourseID],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[IsRoot])
		VALUES  
				(@OfferId,
				@CourseId,
				getdate(),
				getdate(),
				@ByUserId,
				@ByUserId,
				NULL)

		SET @errorCode = 0;

	COMMIT TRANSACTION

  END TRY

  BEGIN CATCH
		ROLLBACK TRANSACTION

   		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @auditLogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;

		RETURN -1		
   END CATCH 

END



GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCreateMasterCourse] TO [MLXSQLService]
    AS [MLXOwner];
