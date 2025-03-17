CREATE PROCEDURE MSLCatalog.spCreateCourse
	@CourseName varchar(255), -- required
	@OrgId int, -- required, should exit
	@OfferId int, 
	@OfferName varchar(1024),
	@MasterCourseId int,
	@adminUserId int,
	@iconUrl nvarchar(1024)	
AS 
BEGIN
	-- Audit first
	INSERT INTO MSLCatalog.AuditLog (UserId, ActionType, ActionParam1, ActionParam2)
	VALUES (@AdminUserId, 'Create Course', @CourseName, @OrgId + '_' + @OfferId + '_' + @OfferName)
	
	-- Check access
	declare @canAdmin bit
	exec spGetCanAdminOrganization @adminUserId, @OrgId, @canAdmin out
	if @canAdmin != 1
	begin
		if @OfferId is null
		begin
			RAISERROR (60000, 16, 1) -- access denied. Not superadmin & hence cannot create implicit offer
			return
		end
		else
		begin
			exec spGetCanAdminOffer @adminUserId, @OrgId, @OfferId, @canAdmin out
			if @canAdmin != 1
			begin
				RAISERROR (60000, 16, 1) -- access denied. No offer admin.
				return
			end
		end

	end

	declare @courseId int

	IF @OfferId IS NULL
	BEGIN
		INSERT INTO MSLCatalog.AuditLog (UserId, ActionType, ActionParam1, ActionParam2)
		VALUES (@AdminUserId, 'Create Offer By Course', @OfferName, @OrgId)

		INSERT INTO [MSLCatalog].[Offer] 
				([OfferName],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy])
		VALUES 
				(@OfferName, getdate(),  getdate(),  @AdminUserId, @AdminUserId)
		   
		SELECT @OfferId = @@IDENTITY

		INSERT INTO [MSLCatalog].[Subscription] 
				([SubscriptionName],
				[CreateDatetime],
				[ChangeDatetime],
				[CreatedBy],
				[UpdatedBy],
				[OrganizationID],
				[OfferID],
				[SubscriptionStatusID],
				[RemainingLicenseNumbers])
		VALUES 
				(@OfferName, getdate(), getdate(), @AdminUserId, @AdminUserId, @OrgID, @OfferId, 1, NULL)
	      
	END
	ELSE
	BEGIN
		SELECT @OfferName = OfferName FROM MSLCatalog.Offer WHERE OfferID = @OfferId
	END

	-- Create product
	INSERT INTO [MSLCatalog].[Product] 
			([ProductName],
			[CreateDatetime],
			[ChangeDatetime],
			[CreatedBy],
			[UpdatedBy],
			[LanguageID],
			[ProductDesc] ,
			[ProductTypeID],
			[CourseGUID],
			[Price],
			[PriceUnit],
			[CourseReleasedDate],
			[AboutThisCourse],
			[InternalProductTypeID],
			[CourseImage])
	VALUES 
			(@CourseName, getdate(), getdate(), @AdminUserId,@AdminUserId, 12, @CourseName,  3, NULL, NULL, NULL, NULL, @CourseName, 5, @iconUrl)
  
	SELECT @CourseId = @@IDENTITY 

	INSERT INTO [MSLCatalog].[OfferProduct] 
			([OfferID],
			[ProductID],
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
			@AdminUserId,
			@AdminUserId,
			NULL)

	-- Hard coded master id, seems OK for pilot but not for production
	INSERT INTO [MSLCatalog].[Course]
	([CreateDatetime],
			[ChangeDatetime],
			[CourseNumber],
			[CreatedBy],
			[AtCourseCompletion],
			[Prerequisite],
			[Syllabus],
			[UpdatedBy],
			[IsSoftDeleted],
			[CourseStatusID],
			[ContentLevelID],
			[CourseDuration],
			[CourseDurationUnit],
			[CourseContentURL],
			[CourseIconFileURL],
			[TrainingFormatID],
			[SystemRequirements],
			[AccessibilityRequirements],
			[AvailableOffline],
			[CourseID],
			[MasterCourseID])
	VALUES
			(getdate(), getdate(), cast(@CourseId as varchar), @AdminUserId, NULL, NULL, NULL, @AdminUserId, NULL, 6, 2, NULL, NULL,
			NULL, NULL, NULL, NULL, NULL, NULL, @CourseId, NULL)


	-- add creator admin to instructor list
	INSERT INTO MSLCatalog.CourseInstructors (CourseId, InstructorId)
	VALUES (@CourseId, @AdminUserId)

	if @MasterCourseId IS NOT NULL
	BEGIN
		-- create link to master course
		UPDATE MSLCatalog.Course SET MasterCourseID = @MasterCourseId WHERE CourseId = @CourseId
	END
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spCreateCourse TO [MLXSQLService]
    AS [MLXOwner];
GO