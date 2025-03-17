/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

DECLARE @DefaultOrgId INT
SET @DefaultOrgId = 1;

/*Script for creating default organization if there isn't any and link subscriptions to one organization*/
IF NOT EXISTS (SELECT * FROM [MSLCatalog].Organization WHERE [OrganizationName] = 'Default')
BEGIN
	INSERT INTO [MSLCatalog].[Organization]
           ([OrganizationName]
           ,[OrganizationDesc]
           ,[CreatedBy]
           ,[UpdatedBy]
           ,[Url]
           ,[Logo])
     VALUES
           ('Default'
           ,'Default Organization'
           ,'dbo'
           ,'dbo'
           ,NULL
           ,NULL);

	UPDATE [MSLCatalog].[Subscription]
		SET [OrganizationID] = @DefaultOrgId
END

/* Creating default user */
DECLARE @DEFAULTUSERID int = -1;
DECLARE @SUPERADMINROLETYPEBITMASK int = 127;
IF NOT EXISTS (SELECT 1 FROM MSLCatalog.MLXUser WHERE UserID = @DEFAULTUSERID)
BEGIN
	SET IDENTITY_INSERT MSLCatalog.MLXUser ON 
	INSERT INTO MSLCatalog.MLXUser (UserId, CreateDateTime, ChangeDateTime, CreatedBy, EmailAddress, IsActive, OrganizationID, RoleTypeBitMaskList, FirstName, LastName)
	VALUES (@DEFAULTUSERID, GETUTCDATE(), GETUTCDATE(), @DEFAULTUSERID, 'System', 1, 1, @SUPERADMINROLETYPEBITMASK, 'System', 'System')
	SET IDENTITY_INSERT MSLCatalog.MLXUser OFF
END

/* Creating default certificate template */
DECLARE @DefaultTemplateId int = 0;
IF NOT EXISTS (SELECT 1 FROM MSLCatalog.CertificateTemplates WHERE TemplateId = @DefaultTemplateId)
BEGIN
	SET IDENTITY_INSERT MSLCatalog.CertificateTemplates ON
	INSERT INTO MSLCatalog.CertificateTemplates (TemplateId, Name, TemplateUrl, Language, ChangeDatetime, CreateDatetime)
	VALUES (@DefaultTemplateId, 'Default Template', '/Content/Certificate/DefaultCertificateTemplate.pdf', 'en-US', GETUTCDATE(), GETUTCDATE())
	SET IDENTITY_INSERT MSLCatalog.CertificateTemplates OFF
END

if not exists (select * from MSLCatalog.CourseStatus)
begin
INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Approved', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Blue Sky', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Cancelled', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Locked', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('On Hold', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Planned', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Retired', null, getdate(), getdate(), '-1', '-1')

INSERT INTO [MSLCatalog].[CourseStatus] ([CourseStatusName],[CourseStatusDesc],[CreateDatetime],[ChangeDatetime],[CreatedBy],[UpdatedBy])
     VALUES ('Shipped', null, getdate(), getdate(), '-1', '-1')
end

--check if dummy admin present. If yes, change the email address
declare @oldadminId int, @dummyAdminId int
select @oldadminId = UserID from MSLCatalog.MLXUser where EmailAddress = 'msri.mec@outlook.com'
if @oldadminId is null
begin
	select @dummyAdminId = UserID from MSLCatalog.MLXUser where EmailAddress = 'SangamAdmin'
	if @dummyAdminId is null --new deployment
	begin
		insert into MSLCatalog.MLXUser(ChangeDatetime, CreatedBy, EmailAddress, OrganizationID, RoleTypeBitMaskList) values (getdate(), -1, 'SangamAdmin', 1, @SUPERADMINROLETYPEBITMASK)
		select @dummyAdminId = @@IDENTITY
	end
	else
	begin
		update MSLCatalog.MLXUser SET RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = 'SangamAdmin'
	end
end
else --old (dummy) admin id exists
begin
	update MSLCatalog.MLXUser SET EmailAddress = 'SangamAdmin', RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = 'msri.mec@outlook.com'
	update MSLCatalog.AuditLog SET UserEmail = 'SangamAdmin' where UserEmail = 'msri.mec@outlook.com'
	update MSLCatalog.CourseInstructors SET InstructorEmailId = 'SangamAdmin' where InstructorEmailId = 'msri.mec@outlook.com'

	set @dummyAdminId = (select UserID from MSLCatalog.MLXUser where EmailAddress = 'SangamAdmin')
end


--create super admin based on input parameter if not yet exists
if exists (select * from MSLCatalog.MLXUser where EmailAddress = N'$(AdminEmailAddress)')
begin
	declare @roleType int
	set @roleType = (select RoleTypeBitMaskList from MSLCatalog.MLXUser where EmailAddress = N'$(AdminEmailAddress)')
	if(@roleType != @SUPERADMINROLETYPEBITMASK)
		begin
			update MSLCatalog.MLXUser set RoleTypeBitMaskList = @SUPERADMINROLETYPEBITMASK where EmailAddress = N'$(AdminEmailAddress)'
		end
end
else
begin
	insert into MSLCatalog.MLXUser(ChangeDatetime, CreatedBy, EmailAddress, OrganizationID, RoleTypeBitMaskList) values (getdate(), -1, N'$(AdminEmailAddress)', 1, @SUPERADMINROLETYPEBITMASK)
end


--delete the Sangam Introduction Course from existing deployment
if exists (select * from mslcatalog.Course WHERE [CourseName] = 'Sangam Introduction Course')
begin
	declare @courseId INT

	select @courseId = C.CourseId
	from MSLCatalog.Course C
	where [CourseName] = 'Sangam Introduction Course'
	
	DELETE FROM MSLCatalog.CourseInstructors WHERE CourseId = @courseId
	DELETE FROM MSLCatalog.OfferProduct WHERE CourseID = @courseId
	-- TODO remove RootCourseProduct.
    DELETE FROM MSLCatalog.RootCourseProduct WHERE ProductID = @courseId
    -- TODO: Delete this once product table is removed.
    DELETE FROM MSLCatalog.Product WHERE ProductID = @courseId
end

/*Script for Adding Taxonomy elements*/
IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseEnrollment')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseEnrollment', 'Course Enrollment Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAssignment')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAssignment', 'Course Assignment Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseCompleted')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseCompleted', 'Course Completed Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'ForumReply')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'ForumReply', 'Forum Reply Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'ForumPost')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'ForumPost', 'New Forum Post Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAdded', 'New Course Added Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseUpdated')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseUpdated', 'Course Updated Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'QuizUnlocked')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'QuizUnlocked', 'Quiz Unlocked Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseDeadlineApproaching', 'Course Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'LessonDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'LessonDeadlineApproaching', 'Lesson Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'QuizDeadlineApproaching')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'QuizDeadlineApproaching', 'Quiz Deadline Approaching Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseRecommendation')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseRecommendation', 'Course Recommendation Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAdminAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAdminAdded', 'Course Administrator Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupAdminAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupAdminAdded', 'Group Administrator Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'CourseAnnouncement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'CourseAnnouncement', 'Course Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupAnnouncement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupAnnouncement', 'Group Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Action' and [EnumValue] = 'GroupCourseAdded')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Action', 'GroupCourseAdded', 'Group Course Added Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Group')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Group', 'Group Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Course')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Course', 'Course Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Lesson')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Lesson', 'Lesson Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Quiz')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Quiz', 'Quiz Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Analytics')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Analytics', 'Analytics Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Forum')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Forum', 'Forum Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Entity' and [EnumValue] = 'Jobs')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Entity', 'Jobs', 'Jobs Entity')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'NotificationType' and [EnumValue] = 'Announcement')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('NotificationType', 'Announcement', 'Announcement')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'NotificationType' and [EnumValue] = 'Notification')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('NotificationType', 'Notification', 'Notification')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'Unread')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'Unread', 'Notification Unread Status update for the user')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'Read')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'Read', 'Notification Read Status update for the user')
END

IF NOT EXISTS (SELECT * FROM [MSLCatalog].[Taxonomy] WHERE [EnumType] = 'Status' and [EnumValue] = 'ActionPerformed')
BEGIN
	INSERT INTO [MSLCatalog].[Taxonomy]([EnumType], [EnumValue], [Description]) VALUES ('Status', 'ActionPerformed', 'Notification Action Performed Status update for the user')
END
/* Taxonomy Script ends */

/* Delete unused table if exists */
DROP TABLE IF EXISTS MSLCatalog.QuestionType

/* Clean unused stored procedures */
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteKCQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionDetailForUser]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionsByIds]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetQuestionsFilter]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spImportQuestionsFromCsv]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spRemoveKCQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateQuestion]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateQuestionError]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseEnrollmentsAndCompletionsOverTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseEnrollmentsAndCompletionsOverTimeForCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseUsersMappingWithTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnerEnrollmentsOverTime]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersCountForAdmin]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersCountForCategoryReport]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetLearnersInCategoryAnalytics]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteAllDataForPilot]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spDeleteUsers]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spEnrollUser]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetIsRegistered]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateAggregateScoreForAllCourses]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateReferrerPoints]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetAllCoursesForAdminReport]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCourseReportForCourseAdmin]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetReportForModulesInCategory]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spAddOrganizationDomain]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetCertificateDetails]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spGetEnrolledCoursesForBaseCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateAggregateScore]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spCreateAuxiliaryCourse]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spCreateMasterCourses]
DROP PROCEDURE IF EXISTS [MSLCatalog].[spUpdateCourseEnrollments]
/* Clean unused stored procedures ends */

DECLARE @orgId INT = (SELECT TOP(1) OrganizationID FROM MSLCatalog.Organization)
IF EXISTS (SELECT * FROM MSLCatalog.OrganizationConfig WHERE OrganizationID = @orgId)
BEGIN
	 DECLARE @versionInfo NVARCHAR(2000) = (SELECT [Version] FROM MSLCatalog.OrganizationConfig WHERE OrganizationID = @orgId)
	 UPDATE MSLCatalog.OrganizationConfig 
	 SET Version = JSON_MODIFY(@versionInfo, '$.DatabaseVersion', CONCAT(CONVERT(NVARCHAR(50), GETUTCDATE(), 120), 'Z'))
	 WHERE OrganizationID = @orgId
END

IF OBJECT_ID('MSLCatalog.Offer') IS NOT NULL 
BEGIN
	Update MSLCatalog.Offer SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Course') IS NOT NULL 
BEGIN
	Update MSLCatalog.Course SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.CourseItems') IS NOT NULL 
BEGIN
	Update MSLCatalog.CourseItems SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.KC') IS NOT NULL
BEGIN
	Update MSLCatalog.KC SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Lesson') IS NOT NULL
BEGIN
	Update MSLCatalog.Lesson SET Uuid = NEWID() WHERE Uuid IS NULL;
END

IF OBJECT_ID('MSLCatalog.Question') IS NOT NULL
BEGIN
	Update MSLCatalog.Question SET Uuid = NEWID() WHERE Uuid IS NULL;
END

------- region: insert pending migration entries -------
IF OBJECT_ID('MSLCatalog.PendingMigrations') IS NOT NULL
BEGIN
	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 0) -- UserCourseEnrollmentMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (0, 0, 0, 0, GETUTCDATE(), GETUTCDATE());
	END

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 1) -- UserCourseCompletionDateMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (1, 0, 0, 0, GETUTCDATE(), GETUTCDATE());
	END

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 2) -- UserContactCaseMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType, JobStatus, Offset, LastProcessedBatch, CreateDateTime, ChangeDateTime)
		VALUES (2, 0, 1, 0, GETUTCDATE(), GETUTCDATE());
	End

	IF NOT EXISTS (SELECT 1 FROM MSLCatalog.PendingMigrations WHERE TaskType = 3) -- OfflineContentUuidDataMigration
	BEGIN
		INSERT INTO MSLCatalog.PendingMigrations (TaskType)
		VALUES (3);
	END
END
------- end-region: insert pending migration entries -------

GO
