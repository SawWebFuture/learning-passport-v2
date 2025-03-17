
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, and Azure
-- --------------------------------------------------
-- Date Created: 12/12/2013 14:17:01
-- Generated from EDMX file: D:\mlx\Dev-MSR\MiddleTier\DataAccess\Mlx.DataAccess\Mlx.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [Mlx];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_FK1_Course_LearnerCourseActivity]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearnerCourseActivities] DROP CONSTRAINT [FK_FK1_Course_LearnerCourseActivity];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_CourseStatus_Course]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Courses] DROP CONSTRAINT [FK_FK1_CourseStatus_Course];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Product_Course]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Courses] DROP CONSTRAINT [FK_FK1_Product_Course];
GO
IF OBJECT_ID(N'[dbo].[FK_FK5_Course_Course]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Courses] DROP CONSTRAINT [FK_FK5_Course_Course];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_KC_AuthorID]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[KCs] DROP CONSTRAINT [FK_FK1_KC_AuthorID];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_KCQuestion_KCId]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[KCQuestions] DROP CONSTRAINT [FK_FK1_KCQuestion_KCId];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_KCQuestion_QuestionID]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[KCQuestions] DROP CONSTRAINT [FK_FK1_KCQuestion_QuestionID];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Learner_LearnerCourseActivity]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearnerCourseActivities] DROP CONSTRAINT [FK_FK1_Learner_LearnerCourseActivity];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_LearningPlan_LPUM]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanUserMaps] DROP CONSTRAINT [FK_FK1_LearningPlan_LPUM];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_LP_LPOffer]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanOffers] DROP CONSTRAINT [FK_FK1_LP_LPOffer];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_LP_LPProduct]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanProducts] DROP CONSTRAINT [FK_FK1_LP_LPProduct];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_MLXUser_LearningPlan]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlans] DROP CONSTRAINT [FK_FK1_MLXUser_LearningPlan];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Org_LearningPlan]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlans] DROP CONSTRAINT [FK_FK1_Org_LearningPlan];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Offer_LPSubsOffer]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanOffers] DROP CONSTRAINT [FK_FK1_Offer_LPSubsOffer];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Product_LPProduct]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanProducts] DROP CONSTRAINT [FK_FK1_Product_LPProduct];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_LearningPlanStatus_LPUM]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanUserMaps] DROP CONSTRAINT [FK_FK1_LearningPlanStatus_LPUM];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_User_LPUMap]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[LearningPlanUserMaps] DROP CONSTRAINT [FK_FK1_User_LPUMap];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Lesson_AuthorID]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Lessons] DROP CONSTRAINT [FK_FK1_Lesson_AuthorID];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Question_AuthorID]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Questions] DROP CONSTRAINT [FK_FK1_Question_AuthorID];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_User_UserPurchaseHistory]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[UserPurchaseHistories] DROP CONSTRAINT [FK_FK1_User_UserPurchaseHistory];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Offer_OfferProduct]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[OfferProducts] DROP CONSTRAINT [FK_FK1_Offer_OfferProduct];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Offer_Subscription]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Subscriptions] DROP CONSTRAINT [FK_FK1_Offer_Subscription];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Product_OfferProduct]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[OfferProducts] DROP CONSTRAINT [FK_FK1_Product_OfferProduct];
GO
IF OBJECT_ID(N'[dbo].[FK_FK2_Org_Subscription]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Subscriptions] DROP CONSTRAINT [FK_FK2_Org_Subscription];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Product_ProductTree_ParentID]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[ProductTrees] DROP CONSTRAINT [FK_FK1_Product_ProductTree_ParentID];
GO
IF OBJECT_ID(N'[dbo].[FK_FK2_Product_ProductTree]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[ProductTrees] DROP CONSTRAINT [FK_FK2_Product_ProductTree];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_QuestionTags_Question]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[QuestionTags] DROP CONSTRAINT [FK_FK1_QuestionTags_Question];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_QuestionTags_Tag]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[QuestionTags] DROP CONSTRAINT [FK_FK1_QuestionTags_Tag];
GO
IF OBJECT_ID(N'[dbo].[FK_FK1_Subscription_UserPurchaseHistory]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[UserPurchaseHistories] DROP CONSTRAINT [FK_FK1_Subscription_UserPurchaseHistory];
GO
IF OBJECT_ID(N'[dbo].[FK_CourseInstructors_Course]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[CourseInstructors] DROP CONSTRAINT [FK_CourseInstructors_Course];
GO
IF OBJECT_ID(N'[dbo].[FK_CourseInstructors_MLXUser]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[CourseInstructors] DROP CONSTRAINT [FK_CourseInstructors_MLXUser];
GO

-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[Courses]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Courses];
GO
IF OBJECT_ID(N'[dbo].[CourseItems]', 'U') IS NOT NULL
    DROP TABLE [dbo].[CourseItems];
GO
IF OBJECT_ID(N'[dbo].[CourseStatus]', 'U') IS NOT NULL
    DROP TABLE [dbo].[CourseStatus];
GO
IF OBJECT_ID(N'[dbo].[KCs]', 'U') IS NOT NULL
    DROP TABLE [dbo].[KCs];
GO
IF OBJECT_ID(N'[dbo].[KCQuestions]', 'U') IS NOT NULL
    DROP TABLE [dbo].[KCQuestions];
GO
IF OBJECT_ID(N'[dbo].[LearnerCourseActivities]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearnerCourseActivities];
GO
IF OBJECT_ID(N'[dbo].[LearnerKCAnswers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearnerKCAnswers];
GO
IF OBJECT_ID(N'[dbo].[LearnerModuleProgresses]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearnerModuleProgresses];
GO
IF OBJECT_ID(N'[dbo].[LearningPlans]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearningPlans];
GO
IF OBJECT_ID(N'[dbo].[LearningPlanOffers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearningPlanOffers];
GO
IF OBJECT_ID(N'[dbo].[LearningPlanProducts]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearningPlanProducts];
GO
IF OBJECT_ID(N'[dbo].[LearningPlanStatus]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearningPlanStatus];
GO
IF OBJECT_ID(N'[dbo].[LearningPlanUserMaps]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LearningPlanUserMaps];
GO
IF OBJECT_ID(N'[dbo].[Lessons]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Lessons];
GO
IF OBJECT_ID(N'[dbo].[MLXRoles]', 'U') IS NOT NULL
    DROP TABLE [dbo].[MLXRoles];
GO
IF OBJECT_ID(N'[dbo].[MLXUsers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[MLXUsers];
GO
IF OBJECT_ID(N'[dbo].[Offers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Offers];
GO
IF OBJECT_ID(N'[dbo].[OfferProducts]', 'U') IS NOT NULL
    DROP TABLE [dbo].[OfferProducts];
GO
IF OBJECT_ID(N'[dbo].[Organizations]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Organizations];
GO
IF OBJECT_ID(N'[dbo].[Products]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Products];
GO
IF OBJECT_ID(N'[dbo].[ProductTrees]', 'U') IS NOT NULL
    DROP TABLE [dbo].[ProductTrees];
GO
IF OBJECT_ID(N'[dbo].[Questions]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Questions];
GO
IF OBJECT_ID(N'[dbo].[QuestionTags]', 'U') IS NOT NULL
    DROP TABLE [dbo].[QuestionTags];
GO
IF OBJECT_ID(N'[dbo].[QuestionTypes]', 'U') IS NOT NULL
    DROP TABLE [dbo].[QuestionTypes];
GO
IF OBJECT_ID(N'[dbo].[Subscriptions]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Subscriptions];
GO
IF OBJECT_ID(N'[dbo].[Tags]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Tags];
GO
IF OBJECT_ID(N'[dbo].[UserPurchaseHistories]', 'U') IS NOT NULL
    DROP TABLE [dbo].[UserPurchaseHistories];
GO
IF OBJECT_ID(N'[dbo].[KCsCreateds]', 'U') IS NOT NULL
    DROP TABLE [dbo].[KCsCreateds];
GO
IF OBJECT_ID(N'[dbo].[KCsCreatedStats]', 'U') IS NOT NULL
    DROP TABLE [dbo].[KCsCreatedStats];
GO
IF OBJECT_ID(N'[dbo].[LessonsCreateds]', 'U') IS NOT NULL
    DROP TABLE [dbo].[LessonsCreateds];
GO
IF OBJECT_ID(N'[dbo].[NeverLoggedInTeachers]', 'U') IS NOT NULL
    DROP TABLE [dbo].[NeverLoggedInTeachers];
GO
IF OBJECT_ID(N'[dbo].[QuestionsCreateds]', 'U') IS NOT NULL
    DROP TABLE [dbo].[QuestionsCreateds];
GO
IF OBJECT_ID(N'[dbo].[QuestionsCreatedStats]', 'U') IS NOT NULL
    DROP TABLE [dbo].[QuestionsCreatedStats];
GO
IF OBJECT_ID(N'[dbo].[TeachersWithActivities]', 'U') IS NOT NULL
    DROP TABLE [dbo].[TeachersWithActivities];
GO
IF OBJECT_ID(N'[dbo].[CourseInstructors]', 'U') IS NOT NULL
    DROP TABLE [dbo].[CourseInstructors];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Courses'
CREATE TABLE [dbo].[Courses] (
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CourseNumber] nvarchar(50)  NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [AtCourseCompletion] nvarchar(max)  NULL,
    [Prerequisite] nvarchar(max)  NULL,
    [Syllabus] nvarchar(max)  NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [IsSoftDeleted] bit  NULL,
    [CourseStatusID] smallint  NULL,
    [ContentLevelID] smallint  NULL,
    [CourseDuration] decimal(5,2)  NULL,
    [CourseDurationUnit] nvarchar(10)  NULL,
    [CourseContentURL] nvarchar(2000)  NULL,
    [CourseIconFileURL] nvarchar(2000)  NULL,
    [TrainingFormatID] smallint  NULL,
    [SystemRequirements] nvarchar(max)  NULL,
    [AccessibilityRequirements] nvarchar(max)  NULL,
    [AvailableOffline] bit  NULL,
    [CourseID] int  NOT NULL,
    [MasterCourseID] int  NULL,
    [Description] nvarchar(max)  NULL,
    [Authors] nvarchar(max)  NULL,
    [Textbook] nvarchar(max)  NULL,
    [References] nvarchar(max)  NULL,
    [Prerequisites] nvarchar(max)  NULL,
    [RatingScoreTotal] int  NULL,
    [RatingCount] int  NULL
);
GO

-- Creating table 'CourseItems'
CREATE TABLE [dbo].[CourseItems] (
    [CourseItemId] int IDENTITY(1,1) NOT NULL,
    [CourseId] int  NOT NULL,
    [ItemId] int  NOT NULL,
    [DisplayOrder] int  NOT NULL,
    [IsKC] bit  NOT NULL,
    [IsPublished] bit  NOT NULL
);
GO

-- Creating table 'CourseStatus'
CREATE TABLE [dbo].[CourseStatus] (
    [CourseStatusID] smallint IDENTITY(1,1) NOT NULL,
    [CourseStatusName] nvarchar(50)  NOT NULL,
    [CourseStatusDesc] nvarchar(100)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'KCs'
CREATE TABLE [dbo].[KCs] (
    [KCId] int IDENTITY(1,1) NOT NULL,
    [AuthorId] int  NOT NULL,
    [TotalScore] int  NOT NULL,
    [TotalQuestions] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [StartDatetime] datetime  NOT NULL,
    [EndDatetime] datetime  NOT NULL,
    [Title] nvarchar(200)  NOT NULL,
    [Description] nvarchar(2000)  NOT NULL
);
GO

-- Creating table 'KCQuestions'
CREATE TABLE [dbo].[KCQuestions] (
    [KCQuestionId] int IDENTITY(1,1) NOT NULL,
    [KCId] int  NOT NULL,
    [QuestionId] int  NOT NULL,
    [DisplayOrder] int  NOT NULL
);
GO

-- Creating table 'LearnerCourseActivities'
CREATE TABLE [dbo].[LearnerCourseActivities] (
    [UserID] int  NOT NULL,
    [LearnerCourseActivityID] bigint IDENTITY(1,1) NOT NULL,
    [NumberCompletedModules] smallint  NULL,
    [CompletionStatus] nvarchar(20)  NULL,
    [CourseStartDatetime] datetime  NULL,
    [CourseEndDatetime] datetime  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [PercentCompletedModules] smallint  NULL,
    [NumCompletedAssessments] smallint  NULL,
    [PercentCompletedAssessments] smallint  NULL,
    [Score] nvarchar(250)  NULL,
    [CourseActivityState] nvarchar(max)  NULL,
    [CourseID] int  NOT NULL,
    [CompletedTime] int  NULL
);
GO

-- Creating table 'LearnerKCAnswers'
CREATE TABLE [dbo].[LearnerKCAnswers] (
    [UserId] int  NOT NULL,
    [ModuleId] int  NOT NULL,
    [CourseId] int  NOT NULL,
    [QuestionId] int  NOT NULL,
    [IsCorrect] bit  NOT NULL,
    [Answer] nvarchar(255)  NOT NULL,
    [CorrectAnswer] nvarchar(255)  NOT NULL,
    [AddedTime] datetime  NOT NULL
);
GO

-- Creating table 'LearnerModuleProgresses'
CREATE TABLE [dbo].[LearnerModuleProgresses] (
    [UserId] int  NOT NULL,
    [ModuleId] int  NOT NULL,
    [CourseId] int  NOT NULL,
    [IsComplete] bit  NULL,
    [Score] real  NULL,
    [IsKC] bit  NOT NULL,
    [AddedDate] datetime  NULL
);
GO

-- Creating table 'LearningPlans'
CREATE TABLE [dbo].[LearningPlans] (
    [LearningPlanID] int IDENTITY(1,1) NOT NULL,
    [LearningPlanName] nvarchar(150)  NOT NULL,
    [LearningPlanDesc] nvarchar(100)  NULL,
    [LearningPlanContent] nvarchar(max)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [OrganizationID] int  NOT NULL,
    [CreatedByMLXUserID] int  NULL
);
GO

-- Creating table 'LearningPlanOffers'
CREATE TABLE [dbo].[LearningPlanOffers] (
    [LearningPlanID] int  NOT NULL,
    [OfferID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'LearningPlanProducts'
CREATE TABLE [dbo].[LearningPlanProducts] (
    [LearningPlanID] int  NOT NULL,
    [ProductID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'LearningPlanStatus'
CREATE TABLE [dbo].[LearningPlanStatus] (
    [LearningPlanStatusID] smallint IDENTITY(1,1) NOT NULL,
    [LearningPlanStatusName] nvarchar(20)  NOT NULL,
    [LearningPlanStatusDesc] nvarchar(50)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'LearningPlanUserMaps'
CREATE TABLE [dbo].[LearningPlanUserMaps] (
    [LearningPlanUserMapID] int IDENTITY(1,1) NOT NULL,
    [LearningPlanID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [UserID] int  NOT NULL,
    [LearningPlanStatus] smallint  NOT NULL,
    [IsDeleted] bit  NOT NULL
);
GO

-- Creating table 'Lessons'
CREATE TABLE [dbo].[Lessons] (
    [LessonId] int IDENTITY(1,1) NOT NULL,
    [AuthorId] int  NOT NULL,
    [Title] nvarchar(200)  NOT NULL,
    [Description] nvarchar(2000)  NOT NULL,
    [Url] nvarchar(200)  NOT NULL,
    [AuxPptUrl] nvarchar(200)  NULL,
    [AuxVideoUrl] nvarchar(200)  NULL,
    [AuxWordUrl] nvarchar(200)  NULL,
    [AuxZipUrl] nvarchar(200)  NULL,
    [AuxPdfUrl] nvarchar(200)  NULL
);
GO

-- Creating table 'MLXRoles'
CREATE TABLE [dbo].[MLXRoles] (
    [RoleID] smallint IDENTITY(1,1) NOT NULL,
    [RoleName] nvarchar(50)  NOT NULL,
    [RoleDesc] nvarchar(50)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [RoleBitMask] bigint  NOT NULL
);
GO

-- Creating table 'MLXUsers'
CREATE TABLE [dbo].[MLXUsers] (
    [UserID] int IDENTITY(1,1) NOT NULL,
    [CreatedByMLXUserID] int  NULL,
    [SignInName] nvarchar(50)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NULL,
    [UserToken] nvarchar(150)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [College] nvarchar(100)  NULL,
    [ClassDepartment] nvarchar(100)  NULL,
    [IsActive] bit  NOT NULL,
    [OrganizationID] int  NOT NULL,
    [RoleTypeBitMaskList] bigint  NOT NULL,
    [AcceptEULAVersion] smallint  NULL,
    [Points] int  NOT NULL,
    [AccessToken] nvarchar(1024)  NULL,
	[Phone] nvarchar(15) NULL,
	[IsReferrer] bit NULL,
	[MspId] nvarchar(25) NULL,
	[Custom1] nvarchar(255) NULL,
	[Custom2] nvarchar(255) NULL,
	[Custom3] nvarchar(255) NULL,
	[IsMsp] bit NULL,
	[CollegeId] NVARCHAR(255) NULL, 
    [OptOutForMails] BIT NULL DEFAULT 0,
    [IsComplete] BIT NULL DEFAULT 0
);
GO

-- Creating table 'Offers'
CREATE TABLE [dbo].[Offers] (
    [OfferID] int IDENTITY(1,1) NOT NULL,
    [OfferName] nvarchar(100)  NOT NULL,
    [OfferDesc] nvarchar(200)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [Logo] nvarchar(1024)  NULL,
    [Url] nvarchar(1024)  NULL
);
GO

-- Creating table 'OfferProducts'
CREATE TABLE [dbo].[OfferProducts] (
    [OfferID] int  NOT NULL,
    [ProductID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [IsRoot] bit  NULL
);
GO

-- Creating table 'Organizations'
CREATE TABLE [dbo].[Organizations] (
    [OrganizationID] int IDENTITY(1,1) NOT NULL,
    [OrganizationName] nvarchar(200)  NOT NULL,
    [OrganizationDesc] nvarchar(200)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [Url] nvarchar(1024)  NULL,
    [Logo] nvarchar(1024)  NULL
);
GO

-- Creating table 'Products'
CREATE TABLE [dbo].[Products] (
    [ProductID] int IDENTITY(1,1) NOT NULL,
    [ProductName] nvarchar(500)  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [LanguageID] smallint  NULL,
    [ProductDesc] nvarchar(4000)  NULL,
    [ProductTypeID] smallint  NOT NULL,
    [CourseGUID] uniqueidentifier  NULL,
    [Price] decimal(8,2)  NULL,
    [PriceUnit] nvarchar(10)  NULL,
    [CourseReleasedDate] datetime  NULL,
    [AboutThisCourse] nvarchar(4000)  NULL,
    [InternalProductTypeID] smallint  NULL,
    [CourseLength] int  NULL,
    [CourseImage] nvarchar(1024)  NULL,
	[RegistrationCode] nvarchar(50) NULL
);
GO

-- Creating table 'ProductTrees'
CREATE TABLE [dbo].[ProductTrees] (
    [ProductID] int  NOT NULL,
    [ParentProductID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'Questions'
CREATE TABLE [dbo].[Questions] (
    [QuestionId] int IDENTITY(1,1) NOT NULL,
    [AuthorId] int  NOT NULL,
    [QuestionTypeId] int  NOT NULL,
    [IsActive] bit  NOT NULL,
    [IsPrivate] bit  NOT NULL,
    [CategoryId] int  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [QuestionContent] nvarchar(max)  NOT NULL,
    [Answer] nvarchar(max)  NOT NULL,
    [AnswerOptions] nvarchar(max)  NOT NULL,
    [AnswerComments] nvarchar(max)  NOT NULL,
    [ErrorReported] bit  NULL,
    [ErrorReportExplanation] nvarchar(max)  NULL,
    [UsageCount] int  NOT NULL
);
GO

-- Creating table 'QuestionTags'
CREATE TABLE [dbo].[QuestionTags] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [QuestionId] int  NOT NULL,
    [TagId] int  NOT NULL
);
GO

-- Creating table 'QuestionTypes'
CREATE TABLE [dbo].[QuestionTypes] (
    [QuestionTypeId] int IDENTITY(1,1) NOT NULL,
    [QuestionTypeName] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'Subscriptions'
CREATE TABLE [dbo].[Subscriptions] (
    [SubscriptionID] int IDENTITY(1,1) NOT NULL,
    [SubscriptionName] nvarchar(220)  NOT NULL,
    [SubscriptionDesc] nvarchar(200)  NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL,
    [OrganizationID] int  NOT NULL,
    [OfferID] int  NOT NULL,
    [TotalLicenseNumbersPurchased] int  NULL,
    [EffectiveStartDatetime] datetime  NULL,
    [EffectiveEndDatetime] datetime  NULL,
    [RemainingLicenseNumbers] int  NULL,
    [SubscriptionStatusID] smallint  NULL,
    [SubscriptionNumber] nvarchar(50)  NULL,
    [SubscriptionContactEmail] nvarchar(255)  NULL
);
GO

-- Creating table 'Tags'
CREATE TABLE [dbo].[Tags] (
    [TagId] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(50)  NOT NULL
);
GO

-- Creating table 'UserPurchaseHistories'
CREATE TABLE [dbo].[UserPurchaseHistories] (
    [UserID] int  NOT NULL,
    [SubscriptionID] int  NOT NULL,
    [CreateDatetime] datetime  NOT NULL,
    [ChangeDatetime] datetime  NOT NULL,
    [CreatedBy] nvarchar(40)  NOT NULL,
    [UpdatedBy] nvarchar(40)  NOT NULL
);
GO

-- Creating table 'KCsCreateds'
CREATE TABLE [dbo].[KCsCreateds] (
    [Author_Id] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [Title] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL,
    [IsPublished] int  NOT NULL
);
GO

-- Creating table 'KCsCreatedStats'
CREATE TABLE [dbo].[KCsCreatedStats] (
    [AuthorId] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL,
    [KCsCreated] int  NULL,
    [published] int  NULL
);
GO

-- Creating table 'LessonsCreateds'
CREATE TABLE [dbo].[LessonsCreateds] (
    [Author_Id] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [Title] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL,
    [url] nvarchar(200)  NOT NULL,
    [IsPublished] int  NOT NULL
);
GO

-- Creating table 'NeverLoggedInTeachers'
CREATE TABLE [dbo].[NeverLoggedInTeachers] (
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL
);
GO

-- Creating table 'QuestionsCreateds'
CREATE TABLE [dbo].[QuestionsCreateds] (
    [Author_Id] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [QuestionContent] nvarchar(max)  NOT NULL,
    [UsageCount] int  NOT NULL,
    [College] nvarchar(150)  NOT NULL
);
GO

-- Creating table 'QuestionsCreatedStats'
CREATE TABLE [dbo].[QuestionsCreatedStats] (
    [AuthorId] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL,
    [QuestionsCreated] int  NULL
);
GO

-- Creating table 'TeachersWithActivities'
CREATE TABLE [dbo].[TeachersWithActivities] (
    [userid] int  NOT NULL,
    [FirstName] nvarchar(100)  NULL,
    [LastName] nvarchar(100)  NULL,
    [EmailAddress] nvarchar(200)  NOT NULL,
    [College] nvarchar(150)  NOT NULL,
    [Lessons_Watched] int  NULL,
    [KCs_Attempted] int  NULL,
    [Sum_KC_Score] float  NULL
);
GO

-- Creating table 'CourseInstructors'
CREATE TABLE [dbo].[CourseInstructors] (
    [Courses_CourseID] int  NOT NULL,
    [MLXUsers_UserID] int  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [CourseID] in table 'Courses'
ALTER TABLE [dbo].[Courses]
ADD CONSTRAINT [PK_Courses]
    PRIMARY KEY CLUSTERED ([CourseID] ASC);
GO

-- Creating primary key on [CourseItemId] in table 'CourseItems'
ALTER TABLE [dbo].[CourseItems]
ADD CONSTRAINT [PK_CourseItems]
    PRIMARY KEY CLUSTERED ([CourseItemId] ASC);
GO

-- Creating primary key on [CourseStatusID] in table 'CourseStatus'
ALTER TABLE [dbo].[CourseStatus]
ADD CONSTRAINT [PK_CourseStatus]
    PRIMARY KEY CLUSTERED ([CourseStatusID] ASC);
GO

-- Creating primary key on [KCId] in table 'KCs'
ALTER TABLE [dbo].[KCs]
ADD CONSTRAINT [PK_KCs]
    PRIMARY KEY CLUSTERED ([KCId] ASC);
GO

-- Creating primary key on [KCQuestionId] in table 'KCQuestions'
ALTER TABLE [dbo].[KCQuestions]
ADD CONSTRAINT [PK_KCQuestions]
    PRIMARY KEY CLUSTERED ([KCQuestionId] ASC);
GO

-- Creating primary key on [LearnerCourseActivityID] in table 'LearnerCourseActivities'
ALTER TABLE [dbo].[LearnerCourseActivities]
ADD CONSTRAINT [PK_LearnerCourseActivities]
    PRIMARY KEY CLUSTERED ([LearnerCourseActivityID] ASC);
GO

-- Creating primary key on [UserId], [ModuleId], [CourseId], [QuestionId] in table 'LearnerKCAnswers'
ALTER TABLE [dbo].[LearnerKCAnswers]
ADD CONSTRAINT [PK_LearnerKCAnswers]
    PRIMARY KEY CLUSTERED ([UserId], [ModuleId], [CourseId], [QuestionId] ASC);
GO

-- Creating primary key on [UserId], [ModuleId], [CourseId], [IsKC] in table 'LearnerModuleProgresses'
ALTER TABLE [dbo].[LearnerModuleProgresses]
ADD CONSTRAINT [PK_LearnerModuleProgresses]
    PRIMARY KEY CLUSTERED ([UserId], [ModuleId], [CourseId], [IsKC] ASC);
GO

-- Creating primary key on [LearningPlanID] in table 'LearningPlans'
ALTER TABLE [dbo].[LearningPlans]
ADD CONSTRAINT [PK_LearningPlans]
    PRIMARY KEY CLUSTERED ([LearningPlanID] ASC);
GO

-- Creating primary key on [LearningPlanID], [OfferID] in table 'LearningPlanOffers'
ALTER TABLE [dbo].[LearningPlanOffers]
ADD CONSTRAINT [PK_LearningPlanOffers]
    PRIMARY KEY CLUSTERED ([LearningPlanID], [OfferID] ASC);
GO

-- Creating primary key on [LearningPlanID], [ProductID] in table 'LearningPlanProducts'
ALTER TABLE [dbo].[LearningPlanProducts]
ADD CONSTRAINT [PK_LearningPlanProducts]
    PRIMARY KEY CLUSTERED ([LearningPlanID], [ProductID] ASC);
GO

-- Creating primary key on [LearningPlanStatusID] in table 'LearningPlanStatus'
ALTER TABLE [dbo].[LearningPlanStatus]
ADD CONSTRAINT [PK_LearningPlanStatus]
    PRIMARY KEY CLUSTERED ([LearningPlanStatusID] ASC);
GO

-- Creating primary key on [LearningPlanUserMapID] in table 'LearningPlanUserMaps'
ALTER TABLE [dbo].[LearningPlanUserMaps]
ADD CONSTRAINT [PK_LearningPlanUserMaps]
    PRIMARY KEY CLUSTERED ([LearningPlanUserMapID] ASC);
GO

-- Creating primary key on [LessonId] in table 'Lessons'
ALTER TABLE [dbo].[Lessons]
ADD CONSTRAINT [PK_Lessons]
    PRIMARY KEY CLUSTERED ([LessonId] ASC);
GO

-- Creating primary key on [RoleID] in table 'MLXRoles'
ALTER TABLE [dbo].[MLXRoles]
ADD CONSTRAINT [PK_MLXRoles]
    PRIMARY KEY CLUSTERED ([RoleID] ASC);
GO

-- Creating primary key on [UserID] in table 'MLXUsers'
ALTER TABLE [dbo].[MLXUsers]
ADD CONSTRAINT [PK_MLXUsers]
    PRIMARY KEY CLUSTERED ([UserID] ASC);
GO

-- Creating primary key on [OfferID] in table 'Offers'
ALTER TABLE [dbo].[Offers]
ADD CONSTRAINT [PK_Offers]
    PRIMARY KEY CLUSTERED ([OfferID] ASC);
GO

-- Creating primary key on [OfferID], [ProductID] in table 'OfferProducts'
ALTER TABLE [dbo].[OfferProducts]
ADD CONSTRAINT [PK_OfferProducts]
    PRIMARY KEY CLUSTERED ([OfferID], [ProductID] ASC);
GO

-- Creating primary key on [OrganizationID] in table 'Organizations'
ALTER TABLE [dbo].[Organizations]
ADD CONSTRAINT [PK_Organizations]
    PRIMARY KEY CLUSTERED ([OrganizationID] ASC);
GO

-- Creating primary key on [ProductID] in table 'Products'
ALTER TABLE [dbo].[Products]
ADD CONSTRAINT [PK_Products]
    PRIMARY KEY CLUSTERED ([ProductID] ASC);
GO

-- Creating primary key on [ProductID], [ParentProductID] in table 'ProductTrees'
ALTER TABLE [dbo].[ProductTrees]
ADD CONSTRAINT [PK_ProductTrees]
    PRIMARY KEY CLUSTERED ([ProductID], [ParentProductID] ASC);
GO

-- Creating primary key on [QuestionId] in table 'Questions'
ALTER TABLE [dbo].[Questions]
ADD CONSTRAINT [PK_Questions]
    PRIMARY KEY CLUSTERED ([QuestionId] ASC);
GO

-- Creating primary key on [Id] in table 'QuestionTags'
ALTER TABLE [dbo].[QuestionTags]
ADD CONSTRAINT [PK_QuestionTags]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [QuestionTypeId] in table 'QuestionTypes'
ALTER TABLE [dbo].[QuestionTypes]
ADD CONSTRAINT [PK_QuestionTypes]
    PRIMARY KEY CLUSTERED ([QuestionTypeId] ASC);
GO

-- Creating primary key on [SubscriptionID] in table 'Subscriptions'
ALTER TABLE [dbo].[Subscriptions]
ADD CONSTRAINT [PK_Subscriptions]
    PRIMARY KEY CLUSTERED ([SubscriptionID] ASC);
GO

-- Creating primary key on [TagId] in table 'Tags'
ALTER TABLE [dbo].[Tags]
ADD CONSTRAINT [PK_Tags]
    PRIMARY KEY CLUSTERED ([TagId] ASC);
GO

-- Creating primary key on [UserID], [SubscriptionID] in table 'UserPurchaseHistories'
ALTER TABLE [dbo].[UserPurchaseHistories]
ADD CONSTRAINT [PK_UserPurchaseHistories]
    PRIMARY KEY CLUSTERED ([UserID], [SubscriptionID] ASC);
GO

-- Creating primary key on [Author_Id], [EmailAddress], [Title], [College], [IsPublished] in table 'KCsCreateds'
ALTER TABLE [dbo].[KCsCreateds]
ADD CONSTRAINT [PK_KCsCreateds]
    PRIMARY KEY CLUSTERED ([Author_Id], [EmailAddress], [Title], [College], [IsPublished] ASC);
GO

-- Creating primary key on [AuthorId], [EmailAddress], [College] in table 'KCsCreatedStats'
ALTER TABLE [dbo].[KCsCreatedStats]
ADD CONSTRAINT [PK_KCsCreatedStats]
    PRIMARY KEY CLUSTERED ([AuthorId], [EmailAddress], [College] ASC);
GO

-- Creating primary key on [Author_Id], [EmailAddress], [Title], [College], [url], [IsPublished] in table 'LessonsCreateds'
ALTER TABLE [dbo].[LessonsCreateds]
ADD CONSTRAINT [PK_LessonsCreateds]
    PRIMARY KEY CLUSTERED ([Author_Id], [EmailAddress], [Title], [College], [url], [IsPublished] ASC);
GO

-- Creating primary key on [EmailAddress], [College] in table 'NeverLoggedInTeachers'
ALTER TABLE [dbo].[NeverLoggedInTeachers]
ADD CONSTRAINT [PK_NeverLoggedInTeachers]
    PRIMARY KEY CLUSTERED ([EmailAddress], [College] ASC);
GO

-- Creating primary key on [Author_Id], [EmailAddress], [QuestionContent], [UsageCount], [College] in table 'QuestionsCreateds'
ALTER TABLE [dbo].[QuestionsCreateds]
ADD CONSTRAINT [PK_QuestionsCreateds]
    PRIMARY KEY CLUSTERED ([Author_Id], [EmailAddress], [QuestionContent], [UsageCount], [College] ASC);
GO

-- Creating primary key on [AuthorId], [EmailAddress], [College] in table 'QuestionsCreatedStats'
ALTER TABLE [dbo].[QuestionsCreatedStats]
ADD CONSTRAINT [PK_QuestionsCreatedStats]
    PRIMARY KEY CLUSTERED ([AuthorId], [EmailAddress], [College] ASC);
GO

-- Creating primary key on [userid], [EmailAddress], [College] in table 'TeachersWithActivities'
ALTER TABLE [dbo].[TeachersWithActivities]
ADD CONSTRAINT [PK_TeachersWithActivities]
    PRIMARY KEY CLUSTERED ([userid], [EmailAddress], [College] ASC);
GO

-- Creating primary key on [Courses_CourseID], [MLXUsers_UserID] in table 'CourseInstructors'
ALTER TABLE [dbo].[CourseInstructors]
ADD CONSTRAINT [PK_CourseInstructors]
    PRIMARY KEY NONCLUSTERED ([Courses_CourseID], [MLXUsers_UserID] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [CourseID] in table 'LearnerCourseActivities'
ALTER TABLE [dbo].[LearnerCourseActivities]
ADD CONSTRAINT [FK_FK1_Course_LearnerCourseActivity]
    FOREIGN KEY ([CourseID])
    REFERENCES [dbo].[Courses]
        ([CourseID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Course_LearnerCourseActivity'
CREATE INDEX [IX_FK_FK1_Course_LearnerCourseActivity]
ON [dbo].[LearnerCourseActivities]
    ([CourseID]);
GO

-- Creating foreign key on [CourseStatusID] in table 'Courses'
ALTER TABLE [dbo].[Courses]
ADD CONSTRAINT [FK_FK1_CourseStatus_Course]
    FOREIGN KEY ([CourseStatusID])
    REFERENCES [dbo].[CourseStatus]
        ([CourseStatusID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_CourseStatus_Course'
CREATE INDEX [IX_FK_FK1_CourseStatus_Course]
ON [dbo].[Courses]
    ([CourseStatusID]);
GO

-- Creating foreign key on [CourseID] in table 'Courses'
ALTER TABLE [dbo].[Courses]
ADD CONSTRAINT [FK_FK1_Product_Course]
    FOREIGN KEY ([CourseID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [MasterCourseID] in table 'Courses'
ALTER TABLE [dbo].[Courses]
ADD CONSTRAINT [FK_FK5_Course_Course]
    FOREIGN KEY ([MasterCourseID])
    REFERENCES [dbo].[Courses]
        ([CourseID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK5_Course_Course'
CREATE INDEX [IX_FK_FK5_Course_Course]
ON [dbo].[Courses]
    ([MasterCourseID]);
GO

-- Creating foreign key on [AuthorId] in table 'KCs'
ALTER TABLE [dbo].[KCs]
ADD CONSTRAINT [FK_FK1_KC_AuthorID]
    FOREIGN KEY ([AuthorId])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_KC_AuthorID'
CREATE INDEX [IX_FK_FK1_KC_AuthorID]
ON [dbo].[KCs]
    ([AuthorId]);
GO

-- Creating foreign key on [KCId] in table 'KCQuestions'
ALTER TABLE [dbo].[KCQuestions]
ADD CONSTRAINT [FK_FK1_KCQuestion_KCId]
    FOREIGN KEY ([KCId])
    REFERENCES [dbo].[KCs]
        ([KCId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_KCQuestion_KCId'
CREATE INDEX [IX_FK_FK1_KCQuestion_KCId]
ON [dbo].[KCQuestions]
    ([KCId]);
GO

-- Creating foreign key on [QuestionId] in table 'KCQuestions'
ALTER TABLE [dbo].[KCQuestions]
ADD CONSTRAINT [FK_FK1_KCQuestion_QuestionID]
    FOREIGN KEY ([QuestionId])
    REFERENCES [dbo].[Questions]
        ([QuestionId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_KCQuestion_QuestionID'
CREATE INDEX [IX_FK_FK1_KCQuestion_QuestionID]
ON [dbo].[KCQuestions]
    ([QuestionId]);
GO

-- Creating foreign key on [UserID] in table 'LearnerCourseActivities'
ALTER TABLE [dbo].[LearnerCourseActivities]
ADD CONSTRAINT [FK_FK1_Learner_LearnerCourseActivity]
    FOREIGN KEY ([UserID])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE CASCADE ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Learner_LearnerCourseActivity'
CREATE INDEX [IX_FK_FK1_Learner_LearnerCourseActivity]
ON [dbo].[LearnerCourseActivities]
    ([UserID]);
GO

-- Creating foreign key on [LearningPlanID] in table 'LearningPlanUserMaps'
ALTER TABLE [dbo].[LearningPlanUserMaps]
ADD CONSTRAINT [FK_FK1_LearningPlan_LPUM]
    FOREIGN KEY ([LearningPlanID])
    REFERENCES [dbo].[LearningPlans]
        ([LearningPlanID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_LearningPlan_LPUM'
CREATE INDEX [IX_FK_FK1_LearningPlan_LPUM]
ON [dbo].[LearningPlanUserMaps]
    ([LearningPlanID]);
GO

-- Creating foreign key on [LearningPlanID] in table 'LearningPlanOffers'
ALTER TABLE [dbo].[LearningPlanOffers]
ADD CONSTRAINT [FK_FK1_LP_LPOffer]
    FOREIGN KEY ([LearningPlanID])
    REFERENCES [dbo].[LearningPlans]
        ([LearningPlanID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [LearningPlanID] in table 'LearningPlanProducts'
ALTER TABLE [dbo].[LearningPlanProducts]
ADD CONSTRAINT [FK_FK1_LP_LPProduct]
    FOREIGN KEY ([LearningPlanID])
    REFERENCES [dbo].[LearningPlans]
        ([LearningPlanID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [CreatedByMLXUserID] in table 'LearningPlans'
ALTER TABLE [dbo].[LearningPlans]
ADD CONSTRAINT [FK_FK1_MLXUser_LearningPlan]
    FOREIGN KEY ([CreatedByMLXUserID])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_MLXUser_LearningPlan'
CREATE INDEX [IX_FK_FK1_MLXUser_LearningPlan]
ON [dbo].[LearningPlans]
    ([CreatedByMLXUserID]);
GO

-- Creating foreign key on [OrganizationID] in table 'LearningPlans'
ALTER TABLE [dbo].[LearningPlans]
ADD CONSTRAINT [FK_FK1_Org_LearningPlan]
    FOREIGN KEY ([OrganizationID])
    REFERENCES [dbo].[Organizations]
        ([OrganizationID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Org_LearningPlan'
CREATE INDEX [IX_FK_FK1_Org_LearningPlan]
ON [dbo].[LearningPlans]
    ([OrganizationID]);
GO

-- Creating foreign key on [OfferID] in table 'LearningPlanOffers'
ALTER TABLE [dbo].[LearningPlanOffers]
ADD CONSTRAINT [FK_FK1_Offer_LPSubsOffer]
    FOREIGN KEY ([OfferID])
    REFERENCES [dbo].[Offers]
        ([OfferID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Offer_LPSubsOffer'
CREATE INDEX [IX_FK_FK1_Offer_LPSubsOffer]
ON [dbo].[LearningPlanOffers]
    ([OfferID]);
GO

-- Creating foreign key on [ProductID] in table 'LearningPlanProducts'
ALTER TABLE [dbo].[LearningPlanProducts]
ADD CONSTRAINT [FK_FK1_Product_LPProduct]
    FOREIGN KEY ([ProductID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Product_LPProduct'
CREATE INDEX [IX_FK_FK1_Product_LPProduct]
ON [dbo].[LearningPlanProducts]
    ([ProductID]);
GO

-- Creating foreign key on [LearningPlanStatus] in table 'LearningPlanUserMaps'
ALTER TABLE [dbo].[LearningPlanUserMaps]
ADD CONSTRAINT [FK_FK1_LearningPlanStatus_LPUM]
    FOREIGN KEY ([LearningPlanStatus])
    REFERENCES [dbo].[LearningPlanStatus]
        ([LearningPlanStatusID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_LearningPlanStatus_LPUM'
CREATE INDEX [IX_FK_FK1_LearningPlanStatus_LPUM]
ON [dbo].[LearningPlanUserMaps]
    ([LearningPlanStatus]);
GO

-- Creating foreign key on [UserID] in table 'LearningPlanUserMaps'
ALTER TABLE [dbo].[LearningPlanUserMaps]
ADD CONSTRAINT [FK_FK1_User_LPUMap]
    FOREIGN KEY ([UserID])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_User_LPUMap'
CREATE INDEX [IX_FK_FK1_User_LPUMap]
ON [dbo].[LearningPlanUserMaps]
    ([UserID]);
GO

-- Creating foreign key on [AuthorId] in table 'Lessons'
ALTER TABLE [dbo].[Lessons]
ADD CONSTRAINT [FK_FK1_Lesson_AuthorID]
    FOREIGN KEY ([AuthorId])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Lesson_AuthorID'
CREATE INDEX [IX_FK_FK1_Lesson_AuthorID]
ON [dbo].[Lessons]
    ([AuthorId]);
GO

-- Creating foreign key on [AuthorId] in table 'Questions'
ALTER TABLE [dbo].[Questions]
ADD CONSTRAINT [FK_FK1_Question_AuthorID]
    FOREIGN KEY ([AuthorId])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Question_AuthorID'
CREATE INDEX [IX_FK_FK1_Question_AuthorID]
ON [dbo].[Questions]
    ([AuthorId]);
GO

-- Creating foreign key on [UserID] in table 'UserPurchaseHistories'
ALTER TABLE [dbo].[UserPurchaseHistories]
ADD CONSTRAINT [FK_FK1_User_UserPurchaseHistory]
    FOREIGN KEY ([UserID])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [OfferID] in table 'OfferProducts'
ALTER TABLE [dbo].[OfferProducts]
ADD CONSTRAINT [FK_FK1_Offer_OfferProduct]
    FOREIGN KEY ([OfferID])
    REFERENCES [dbo].[Offers]
        ([OfferID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [OfferID] in table 'Subscriptions'
ALTER TABLE [dbo].[Subscriptions]
ADD CONSTRAINT [FK_FK1_Offer_Subscription]
    FOREIGN KEY ([OfferID])
    REFERENCES [dbo].[Offers]
        ([OfferID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Offer_Subscription'
CREATE INDEX [IX_FK_FK1_Offer_Subscription]
ON [dbo].[Subscriptions]
    ([OfferID]);
GO

-- Creating foreign key on [ProductID] in table 'OfferProducts'
ALTER TABLE [dbo].[OfferProducts]
ADD CONSTRAINT [FK_FK1_Product_OfferProduct]
    FOREIGN KEY ([ProductID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Product_OfferProduct'
CREATE INDEX [IX_FK_FK1_Product_OfferProduct]
ON [dbo].[OfferProducts]
    ([ProductID]);
GO

-- Creating foreign key on [OrganizationID] in table 'Subscriptions'
ALTER TABLE [dbo].[Subscriptions]
ADD CONSTRAINT [FK_FK2_Org_Subscription]
    FOREIGN KEY ([OrganizationID])
    REFERENCES [dbo].[Organizations]
        ([OrganizationID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK2_Org_Subscription'
CREATE INDEX [IX_FK_FK2_Org_Subscription]
ON [dbo].[Subscriptions]
    ([OrganizationID]);
GO

-- Creating foreign key on [ParentProductID] in table 'ProductTrees'
ALTER TABLE [dbo].[ProductTrees]
ADD CONSTRAINT [FK_FK1_Product_ProductTree_ParentID]
    FOREIGN KEY ([ParentProductID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Product_ProductTree_ParentID'
CREATE INDEX [IX_FK_FK1_Product_ProductTree_ParentID]
ON [dbo].[ProductTrees]
    ([ParentProductID]);
GO

-- Creating foreign key on [ProductID] in table 'ProductTrees'
ALTER TABLE [dbo].[ProductTrees]
ADD CONSTRAINT [FK_FK2_Product_ProductTree]
    FOREIGN KEY ([ProductID])
    REFERENCES [dbo].[Products]
        ([ProductID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [QuestionId] in table 'QuestionTags'
ALTER TABLE [dbo].[QuestionTags]
ADD CONSTRAINT [FK_FK1_QuestionTags_Question]
    FOREIGN KEY ([QuestionId])
    REFERENCES [dbo].[Questions]
        ([QuestionId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_QuestionTags_Question'
CREATE INDEX [IX_FK_FK1_QuestionTags_Question]
ON [dbo].[QuestionTags]
    ([QuestionId]);
GO

-- Creating foreign key on [TagId] in table 'QuestionTags'
ALTER TABLE [dbo].[QuestionTags]
ADD CONSTRAINT [FK_FK1_QuestionTags_Tag]
    FOREIGN KEY ([TagId])
    REFERENCES [dbo].[Tags]
        ([TagId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_QuestionTags_Tag'
CREATE INDEX [IX_FK_FK1_QuestionTags_Tag]
ON [dbo].[QuestionTags]
    ([TagId]);
GO

-- Creating foreign key on [SubscriptionID] in table 'UserPurchaseHistories'
ALTER TABLE [dbo].[UserPurchaseHistories]
ADD CONSTRAINT [FK_FK1_Subscription_UserPurchaseHistory]
    FOREIGN KEY ([SubscriptionID])
    REFERENCES [dbo].[Subscriptions]
        ([SubscriptionID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_FK1_Subscription_UserPurchaseHistory'
CREATE INDEX [IX_FK_FK1_Subscription_UserPurchaseHistory]
ON [dbo].[UserPurchaseHistories]
    ([SubscriptionID]);
GO

-- Creating foreign key on [Courses_CourseID] in table 'CourseInstructors'
ALTER TABLE [dbo].[CourseInstructors]
ADD CONSTRAINT [FK_CourseInstructors_Course]
    FOREIGN KEY ([Courses_CourseID])
    REFERENCES [dbo].[Courses]
        ([CourseID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating foreign key on [MLXUsers_UserID] in table 'CourseInstructors'
ALTER TABLE [dbo].[CourseInstructors]
ADD CONSTRAINT [FK_CourseInstructors_MLXUser]
    FOREIGN KEY ([MLXUsers_UserID])
    REFERENCES [dbo].[MLXUsers]
        ([UserID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_CourseInstructors_MLXUser'
CREATE INDEX [IX_FK_CourseInstructors_MLXUser]
ON [dbo].[CourseInstructors]
    ([MLXUsers_UserID]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------