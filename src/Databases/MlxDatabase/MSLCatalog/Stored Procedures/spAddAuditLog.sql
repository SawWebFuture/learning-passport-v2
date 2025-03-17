CREATE PROCEDURE [MSLCatalog].[spAddAuditLog]
	@UserId int,
	@ActionType varchar(50),
	@ActionParam1Name varchar(50),
	@ActionParam1 nvarchar(1024),
	@ActionParam2Name varchar(50),
	@ActionParam2 nvarchar(1024),
	@OrganizationId int,
	@OfferId int,
	@CourseId int,
	@AuditLogId int out
AS
	declare @UserName nvarchar(1024), @UserEmail nvarchar(1024), @OrganizationName nvarchar(max), @OfferName nvarchar(max), @CourseName nvarchar(max),
		@ContextText nvarchar(max), @ActionText nvarchar(max)

	-- Get info for context
	if (@CourseId is not null)
	begin
		select @CourseName = ProductName from MSLCatalog.Product where ProductID = @CourseId
	end

	if (@OfferId is null and @CourseId is not null)
	begin
		select top 1 @OfferId = OfferID from MSLCatalog.OfferProduct where CourseID = @CourseId
	end

	if (@OfferId is not null)
	begin
		select @OfferName = OfferName from MSLCatalog.Offer where OfferID = @OfferId
	end

	if (@OrganizationId is null and @OfferId is not null)
	begin
		select top 1 @OrganizationId = OrganizationID from MSLCatalog.Subscription where OfferID = @OfferId
	end

	if (@OrganizationId is not null)
	begin
		select @OrganizationName = OrganizationName from MSLCatalog.Organization where OrganizationID = @OrganizationId
	end

	-- Build ContextText
	set @ContextText = ''

	if (@CourseId is not null)
	begin
		set @ContextText += FORMATMESSAGE('Course: %s (id: %d) ', @CourseName, @CourseId)
	end

	if (@OfferId is not null)
	begin
		set @ContextText += FORMATMESSAGE('College: %s (id: %d) ', @OfferName, @OfferId)
	end

	if (@OrganizationId is not null)
	begin
		set @ContextText += FORMATMESSAGE('University: %s (id: %d) ', @OrganizationName, @OrganizationId)
	end

	-- Build ActionText
	set @ActionText = @ActionType
	if (@ActionParam1Name is not null)
	begin
		set @ActionText += FORMATMESSAGE('. %s: %s', @ActionParam1Name, @ActionParam1)
	end

	if (@ActionParam2Name is not null)
	begin
		set @ActionText += FORMATMESSAGE('. %s: %s', @ActionParam2Name, @ActionParam2)
	end

	-- Get Admin User information
	select @UserName = FirstName + ' ' + LastName, @UserEmail = EmailAddress from MSLCatalog.MLXUser where UserID = @UserId

	-- Finally, insert audit log
	insert into MSLCatalog.AuditLog (UserId, UserName, UserEmail, ActionType, ActionParam1Name, ActionParam1, ActionParam2Name, ActionParam2, ActionText, 
		OrganizationId, OfferId, CourseId, ContextText)
	values(@UserId, @UserName, @UserEmail, @ActionType, @ActionParam1Name, @ActionParam1, @ActionParam2Name, @ActionParam2, @ActionText, 
		@OrganizationId, @OfferId, @CourseId, @ContextText)

	select @AuditLogId = @@IDENTITY
RETURN 0
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spAddAuditLog] TO [MLXSQLService]
    AS [MLXOwner];
