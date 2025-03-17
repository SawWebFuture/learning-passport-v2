// ***********************************************************************
// <copyright file="LoggingConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Diagnostics
{
    using System.Collections.Generic;

    /// <summary>
    /// Constants for logging.
    /// </summary>
    public static class LoggingConstants
    {
        /// <summary>
        /// Private dictionary mapping defined scenarios to their severity levels.
        /// </summary>
        internal static readonly Dictionary<ScenarioTags, Severity> ScenarioSeverity = new Dictionary<ScenarioTags, Severity>
        {
            // Catastrophic
            { ScenarioTags.RefreshToken, Severity.Catastrophic },
            { ScenarioTags.GetQuiz, Severity.Catastrophic },
            { ScenarioTags.GetLessonUrls, Severity.Catastrophic },
            { ScenarioTags.GetCourseContent, Severity.Catastrophic },
            { ScenarioTags.GetProfileFields, Severity.Catastrophic },
            { ScenarioTags.GetCertificate, Severity.Catastrophic },
            { ScenarioTags.RegisterCourse, Severity.Catastrophic },
            { ScenarioTags.GetMyCourses, Severity.Catastrophic },
            { ScenarioTags.GetAllCourses, Severity.Catastrophic },
            { ScenarioTags.VideoPlayback, Severity.Catastrophic },
            { ScenarioTags.AuthConfiguration, Severity.Catastrophic },
            { ScenarioTags.Authentication, Severity.Catastrophic },
            { ScenarioTags.TokenVerification, Severity.Catastrophic },
            { ScenarioTags.CacheOperation, Severity.Catastrophic },
            { ScenarioTags.BlobDeletion, Severity.Catastrophic },
            { ScenarioTags.BlobUpload, Severity.Catastrophic },
            { ScenarioTags.DBQueryExecution, Severity.Catastrophic },
            { ScenarioTags.GetUserProfile, Severity.Catastrophic },
            { ScenarioTags.CreateOrganization, Severity.Catastrophic },
            { ScenarioTags.FetchKeyVaultSecrets, Severity.Catastrophic },
            { ScenarioTags.StartupOperation, Severity.Catastrophic },
            { ScenarioTags.InitializeHubDevice, Severity.Catastrophic },

            // Critical
            { ScenarioTags.StatusUpdate, Severity.Critical },
            { ScenarioTags.FileOperation, Severity.Critical },
            { ScenarioTags.SubmitQuiz, Severity.Critical },
            { ScenarioTags.UpdateUserProfile, Severity.Critical },
            { ScenarioTags.GetForums, Severity.Critical },
            { ScenarioTags.RefreshBlobUrl, Severity.Critical },
            { ScenarioTags.TeamsSync, Severity.Critical },
            { ScenarioTags.AddUpdateLesson, Severity.Critical },
            { ScenarioTags.UploadMediaFile, Severity.Critical },
            { ScenarioTags.PopulateMediaAsset, Severity.Critical },
            { ScenarioTags.AddCategory, Severity.Critical },
            { ScenarioTags.GetAdminGroups, Severity.Critical },
            { ScenarioTags.GetGroupLearners, Severity.Critical },
            { ScenarioTags.AddGroup, Severity.Critical },
            { ScenarioTags.AddUsersToGroup, Severity.Critical },
            { ScenarioTags.GetCoursesForGroup, Severity.Critical },
            { ScenarioTags.AddCoursesToGroup, Severity.Critical },
            { ScenarioTags.UpdateGroupRules, Severity.Critical },
            { ScenarioTags.GetGroupsSyncStatus, Severity.Critical },
            { ScenarioTags.SyncGroupsForAdmin, Severity.Critical },
            { ScenarioTags.GetGroupUsersSyncStatus, Severity.Critical },
            { ScenarioTags.SyncUsersForGroup, Severity.Critical },
            { ScenarioTags.AddSuperAdmins, Severity.Critical },
            { ScenarioTags.AddUsersToCourse, Severity.Critical },
            { ScenarioTags.AddCourseAdmins, Severity.Critical },
            { ScenarioTags.WhitelistUserLogin, Severity.Critical },
            { ScenarioTags.GetLockInMediaWebJob, Severity.Critical },
            { ScenarioTags.MediaServiceWebJob, Severity.Critical },
            { ScenarioTags.SignOut, Severity.Critical },
            { ScenarioTags.Authorization, Severity.Critical },
            { ScenarioTags.Storage, Severity.Critical },
            { ScenarioTags.VideoAssetProtection, Severity.Critical },
            { ScenarioTags.VideoAuthPolicy, Severity.Critical },
            { ScenarioTags.IdentityValidation, Severity.Critical },
            { ScenarioTags.OrgSettings, Severity.Critical },
            { ScenarioTags.BlobOperation, Severity.Critical },
            { ScenarioTags.CKBIndexCreateUpdate, Severity.Critical },
            { ScenarioTags.CKBIndexSearch, Severity.Critical },
            { ScenarioTags.CKBIndexSync, Severity.Critical },
            { ScenarioTags.VideoCertificateUpdaterJob, Severity.Critical },
            { ScenarioTags.AsyncTaskExecutorJob, Severity.Critical },
            { ScenarioTags.CacheKeyRemoval, Severity.Critical },
            { ScenarioTags.PublishCourse, Severity.Critical },
            { ScenarioTags.GetOrganization, Severity.Critical },
            { ScenarioTags.UpdateOrganization, Severity.Critical },
            { ScenarioTags.DeleteOrganization, Severity.Critical },
            { ScenarioTags.GetAllOrganizations, Severity.Critical },
            { ScenarioTags.UpdateOrganizationConfig, Severity.Critical },
            { ScenarioTags.GetOrganizationConfig, Severity.Critical },
            { ScenarioTags.Versioning, Severity.Critical },
            { ScenarioTags.GetPreviewCertificate, Severity.Critical },
            { ScenarioTags.ErrorPublish, Severity.Critical },
            { ScenarioTags.TelemetryPublish, Severity.Critical },
            { ScenarioTags.GetAllCertificateTemplates, Severity.Critical },
            { ScenarioTags.GetCertificateTemplate, Severity.Critical },
            { ScenarioTags.AddCertificateTemplate, Severity.Critical },
            { ScenarioTags.UpdateCertificateTemplate, Severity.Critical },
            { ScenarioTags.UpdateCertificateTemplateForAllCourses, Severity.Critical },
            { ScenarioTags.MediaContentKeyPolicyUpdate, Severity.Critical },
            { ScenarioTags.ResetPassword, Severity.Critical },
            { ScenarioTags.ErrorUpdatingUserOrganization, Severity.Critical },
            { ScenarioTags.DeassignCoursesUsersRemovedFromGroup, Severity.Critical },
            { ScenarioTags.UpdateUserGroupsOnProfileUpdate, Severity.Critical },
            { ScenarioTags.UpdateLanguageCode, Severity.Critical },
            { ScenarioTags.UpdateParentCourseIds, Severity.Critical },
            { ScenarioTags.UpdateCertificateTemplates, Severity.Critical },
            { ScenarioTags.GraphAPI, Severity.Critical },
            { ScenarioTags.PopulateLessonTypeAndExtension, Severity.Critical },
            { ScenarioTags.EdgeDeviceStartupOperations, Severity.Critical },
            { ScenarioTags.UpdateVideoManifest, Severity.Critical },

            // Significant
            { ScenarioTags.SubmitUserQuizImage, Severity.Significant },
            { ScenarioTags.SubmitForumPost, Severity.Significant },
            { ScenarioTags.SearchGetCoursesAndLessons, Severity.Significant },
            { ScenarioTags.SmartGroupUserImport, Severity.Significant },
            { ScenarioTags.SmartGroupInvalidRules, Severity.Significant },
            { ScenarioTags.UpdateCategory, Severity.Significant },
            { ScenarioTags.AddUpdateKC, Severity.Significant },
            { ScenarioTags.RemoveCourseItem, Severity.Significant },
            { ScenarioTags.GetUnpublishedCourseContent, Severity.Significant },
            { ScenarioTags.ChangeCourseItemsOrder, Severity.Significant },
            { ScenarioTags.UploadCourse, Severity.Significant },
            { ScenarioTags.DeleteCourse, Severity.Significant },
            { ScenarioTags.DeleteCategory, Severity.Significant },
            { ScenarioTags.CustomProfileAdminUpdate, Severity.Significant },
            { ScenarioTags.SearchUsers, Severity.Significant },
            { ScenarioTags.DeleteUsers, Severity.Significant },
            { ScenarioTags.GetUserNotifications, Severity.Significant },
            { ScenarioTags.UpdateNotificationStatus, Severity.Significant },
            { ScenarioTags.ValidateCSRF, Severity.Significant },
            { ScenarioTags.UpdateGroup, Severity.Significant },
            { ScenarioTags.DeleteGroup, Severity.Significant },
            { ScenarioTags.RemoveUsersFromGroup, Severity.Significant },
            { ScenarioTags.GetGroupAdmins, Severity.Significant },
            { ScenarioTags.AddGroupAdmins, Severity.Significant },
            { ScenarioTags.RemoveAdminsFromGroup, Severity.Significant },
            { ScenarioTags.RemoveCoursesFromGroup, Severity.Significant },
            { ScenarioTags.GetGroupRules, Severity.Significant },
            { ScenarioTags.DeleteSuperAdmins, Severity.Significant },
            { ScenarioTags.AddCategoryAdmins, Severity.Significant },
            { ScenarioTags.RemoveCategoryAdmins, Severity.Significant },
            { ScenarioTags.RemoveUsersFromCourse, Severity.Significant },
            { ScenarioTags.RemoveCourseAdmins, Severity.Significant },
            { ScenarioTags.DownloadReports, Severity.Significant },
            { ScenarioTags.GetAnalytics, Severity.Significant },
            { ScenarioTags.GetGroupAnnouncements, Severity.Significant },
            { ScenarioTags.SendGroupAnnouncement, Severity.Significant },
            { ScenarioTags.BulkUploadContent, Severity.Significant },
            { ScenarioTags.ExportCourses, Severity.Significant },
            { ScenarioTags.BulkUploadUsersToGroup, Severity.Significant },
            { ScenarioTags.XMLConversionBulkImport, Severity.Significant },
            { ScenarioTags.BulkUploadUsers, Severity.Significant },
            { ScenarioTags.SetWhitelistAppRestart, Severity.Significant },
            { ScenarioTags.CacheKeyAddition, Severity.Significant },
            { ScenarioTags.CacheValueRetrieval, Severity.Significant },
            { ScenarioTags.AddTextTracksToLesson, Severity.Significant },
            { ScenarioTags.RemoveTextTracksFromLesson, Severity.Significant },
            { ScenarioTags.RevokePermissions, Severity.Significant },
            { ScenarioTags.GroupAnnouncement, Severity.Significant },
            { ScenarioTags.BootstrapLesson, Severity.Significant },
            { ScenarioTags.BootstrapKCs, Severity.Significant },
            { ScenarioTags.BootstrapUsersLessonProgress, Severity.Significant },
            { ScenarioTags.BootstrapUserAnswersToKC, Severity.Significant },
            { ScenarioTags.CSVParsing, Severity.Significant },
            { ScenarioTags.TenantConfiguration, Severity.Significant },
            { ScenarioTags.NotificationDeletion, Severity.Significant },
            { ScenarioTags.UpdateNotification, Severity.Significant },
            { ScenarioTags.GroupLearnerPerformance, Severity.Significant },
            { ScenarioTags.GetBulkUsers, Severity.Significant },
            { ScenarioTags.CourseAnalytics, Severity.Significant },
            { ScenarioTags.ImageCompression, Severity.Significant },
            { ScenarioTags.TelemetryAndErrorTrace, Severity.Significant },
            { ScenarioTags.Offline, Severity.Significant },
            { ScenarioTags.ExportProgress, Severity.Significant },
            { ScenarioTags.ImportProgress, Severity.Significant },
            { ScenarioTags.CompleteUserProgress, Severity.Significant },
            { ScenarioTags.CKBIndexDocumentDelete, Severity.Significant },
            { ScenarioTags.CKBIndexSuggest, Severity.Significant },
            { ScenarioTags.RestrictedGroupCourseStatus, Severity.Significant },
            { ScenarioTags.AddCoursesToRestrictedCourseGroup, Severity.Significant },
            { ScenarioTags.RemoveCoursesFromRestrictedCourseGroup, Severity.Significant },
            { ScenarioTags.DeleteCertificateTemplate, Severity.Significant },
            { ScenarioTags.ServiceAuth, Severity.Significant },
            { ScenarioTags.Events, Severity.Significant },
            { ScenarioTags.GetLearningPaths, Severity.Significant },
            { ScenarioTags.AddUpdateLearningPath, Severity.Significant },
            { ScenarioTags.GetLearningPathAdmin, Severity.Significant },
            { ScenarioTags.AddLearningPathAdmin, Severity.Significant },
            { ScenarioTags.RemoveLearningPathAdmin, Severity.Significant },
            { ScenarioTags.RemoveLearningPath, Severity.Significant },
            { ScenarioTags.GetLearningPathCourse, Severity.Significant },
            { ScenarioTags.AddUpdateLearningPathCourse, Severity.Significant },
            { ScenarioTags.AddGetLearningPathUser, Severity.Significant },
            { ScenarioTags.RemoveLearningPathUser, Severity.Significant },
            { ScenarioTags.GetAllOrganizationAdmins, Severity.Significant },
            { ScenarioTags.GetAllOrganizationsForUser, Severity.Significant },
            { ScenarioTags.AddOrganizationAdmin, Severity.Significant },
            { ScenarioTags.UpdateOrganizationAdmin, Severity.Significant },
            { ScenarioTags.DeleteOrganizationAdmin, Severity.Significant },
            { ScenarioTags.AddUpdateLearningPathCoursesToGroup, Severity.Significant },
            { ScenarioTags.UpdateUserContact, Severity.Significant },
            { ScenarioTags.GroupCourseRemoval, Severity.Significant },
            { ScenarioTags.LearningPathCourseRemoval, Severity.Significant },
            { ScenarioTags.DeleteProgress, Severity.Significant },
            { ScenarioTags.DeleteCourseUserProgress, Severity.Significant },
            { ScenarioTags.DeleteLearningPathUserProgress, Severity.Significant },
            { ScenarioTags.GetAllCertificates, Severity.Significant },
            { ScenarioTags.CourseCertificateGeneration, Severity.Significant },
            { ScenarioTags.LearningPathCertificateGeneration, Severity.Significant },
            { ScenarioTags.LearnerAssessmentResponseMigration, Severity.Significant },
            { ScenarioTags.MinNumberOfThreads, Severity.Significant },
            { ScenarioTags.AddUserOffline, Severity.Significant },
            { ScenarioTags.UpdateUserOffline, Severity.Significant },
            { ScenarioTags.GetEdgeDevices, Severity.Significant },
            { ScenarioTags.ScormContentParsing, Severity.Significant },
            { ScenarioTags.ContentSyncCourseDelete, Severity.Significant },
            { ScenarioTags.CourseCompletionUpdateOnPublish, Severity.Significant },
            { ScenarioTags.LearningPathCompletionUpdate, Severity.Significant },
            { ScenarioTags.AllLearnerCertificateReset, Severity.Significant },
            { ScenarioTags.RestrictedCourseGroupCopy, Severity.Significant },
            { ScenarioTags.LearningPathCourseUserAddition, Severity.Significant },
            { ScenarioTags.LearnerSmartGroupMembershipUpdate, Severity.Significant },
            { ScenarioTags.CourseNotificationGeneration, Severity.Significant },
            { ScenarioTags.EdgeDeviceIdentityRegistration, Severity.Significant },
            { ScenarioTags.EdgeDeviceIdentityVerification, Severity.Significant },
            { ScenarioTags.MigrateLearningPathNamesAndDescriptions, Severity.Significant },
            { ScenarioTags.MigrateCategoryNames, Severity.Significant },
            { ScenarioTags.OrganizationMismatchInfoRetrieval, Severity.Significant },
            { ScenarioTags.OrganizationSanitization, Severity.Significant },
            { ScenarioTags.MigrateCustomProfileFieldOptionsOrValidationLogic, Severity.Significant },
            { ScenarioTags.MigrateMSLearnURLFormat, Severity.Significant },
            { ScenarioTags.EdgeDeviceCreateCPFMappingIDSequence, Severity.Significant },
            { ScenarioTags.OpenIdConnectFailure, Severity.Significant },
            { ScenarioTags.GenerateOfflineLogsZip, Severity.Significant },

            // Ordinary
            { ScenarioTags.MediaAssetDeletion, Severity.Ordinary },
            { ScenarioTags.DeploymentVersionInfo, Severity.Ordinary },
            { ScenarioTags.UpdateCacheControl, Severity.Ordinary },
            { ScenarioTags.FetchContentKeyPolicyCerts, Severity.Ordinary },
            { ScenarioTags.GetLearningPathGroups, Severity.Ordinary },
            { ScenarioTags.GetCourseGroups, Severity.Ordinary },
            { ScenarioTags.GetUserGroups, Severity.Ordinary },
            { ScenarioTags.GetUserLearningPaths, Severity.Ordinary },
            { ScenarioTags.ExternalContentProviderDataFetch, Severity.Ordinary },
            { ScenarioTags.EdgeDeviceDataSync, Severity.Ordinary },
            { ScenarioTags.EdgeDeviceContentSync, Severity.Ordinary },
            { ScenarioTags.DownloadUserAnalytics, Severity.Ordinary },
            { ScenarioTags.AsyncJobProgressRetrieval, Severity.Ordinary },
            { ScenarioTags.IotEdgeDeviceConnectionHelper, Severity.Ordinary },
            { ScenarioTags.GetSuperAdmins, Severity.Ordinary },
            { ScenarioTags.GetAllUsers, Severity.Ordinary },
            { ScenarioTags.GetAsyncJobStatus, Severity.Ordinary },
            { ScenarioTags.GetMediaContentKey, Severity.Ordinary },
            { ScenarioTags.QuizProgressImport, Severity.Ordinary },
            { ScenarioTags.GetCategoryAdmin, Severity.Ordinary },
            { ScenarioTags.SummarizeContent, Severity.Ordinary },
            { ScenarioTags.GetSummary, Severity.Ordinary },
            { ScenarioTags.IndexMediaFiles, Severity.Ordinary },

            // Minor
            { ScenarioTags.MultiTenant, Severity.Minor },
            { ScenarioTags.InternalException, Severity.Minor },

            // Missing
            { ScenarioTags.Missing, Severity.Missing },
        };

        /// <summary>
        /// Severity levels.
        /// </summary>
        public enum Severity
        {
            /// <summary>
            /// Catastrophic failure
            /// </summary>
            Catastrophic = 1,

            /// <summary>
            /// Critical failure
            /// </summary>
            Critical = 2,

            /// <summary>
            /// Significant failure
            /// </summary>
            Significant = 3,

            /// <summary>
            /// Ordinary Failure
            /// </summary>
            Ordinary = 4,

            /// <summary>
            /// Minor failure
            /// </summary>
            Minor = 5,

            /// <summary>
            /// Default severity value
            /// </summary>
            Missing = 6,
        }

        /// <summary>
        /// Enum of scenarios.
        /// </summary>
        public enum ScenarioTags
        {
            /// <summary>
            /// Default value set to missing. Can be used as a marker to find missing tags in the future
            /// </summary>
            Missing,

            /// <summary>
            /// Unknow issues or exception while fetching external content providers or their data
            /// </summary>
            ExternalContentProviderDataFetch,

            /// <summary>
            /// Unknown Exception while submitting user images for exam quiz
            /// </summary>
            SubmitUserQuizImage,

            /// <summary>
            /// Unknown Exception while submitting forum post
            /// </summary>
            SubmitForumPost,

            /// <summary>
            /// Unknown Exception while updating course module status
            /// </summary>
            StatusUpdate,

            /// <summary>
            /// Unknown Exception while submitting quiz answers
            /// </summary>
            SubmitQuiz,

            /// <summary>
            /// Unknown Exception while getting course lesson $urls$
            /// </summary>
            GetLessonUrls,

            /// <summary>
            /// Unknown Exception while getting course content
            /// </summary>
            GetCourseContent,

            /// <summary>
            /// Unknown Exception while getting profile fields
            /// </summary>
            GetProfileFields,

            /// <summary>
            /// Unknown Exception while getting user profile
            /// </summary>
            GetUserProfile,

            /// <summary>
            /// Unknown Exception while updating user profile
            /// </summary>
            UpdateUserProfile,

            /// <summary>
            /// Unknown Exception while getting forums
            /// </summary>
            GetForums,

            /// <summary>
            /// Unknown Exception while refreshing blob URL
            /// </summary>
            RefreshBlobUrl,

            /// <summary>
            /// Unknown Exception while refreshing token
            /// </summary>
            RefreshToken,

            /// <summary>
            /// Unknown Exception while getting quizzes
            /// </summary>
            GetQuiz,

            /// <summary>
            /// Unknown Exception while getting certificate
            /// </summary>
            GetCertificate,

            /// <summary>
            /// Unknown Exception while registering for a course
            /// </summary>
            RegisterCourse,

            /// <summary>
            /// Unknown Exception while getting courses and lessons
            /// </summary>
            SearchGetCoursesAndLessons,

            /// <summary>
            /// Unknown Exception while getting user courses
            /// </summary>
            GetMyCourses,

            /// <summary>
            /// Unknown Exception while getting all courses
            /// </summary>
            GetAllCourses,

            /// <summary>
            /// Unknown Exception while playing videos
            /// </summary>
            VideoPlayback,

            /// <summary>
            /// Unknown Exception while syncing data from microsoft teams
            /// </summary>
            TeamsSync,

            /// <summary>
            /// Unknown Exception while importing batch of users to smart group
            /// </summary>
            SmartGroupUserImport,

            /// <summary>
            /// Unknown Exception while validating Rules json format
            /// </summary>
            SmartGroupInvalidRules,

            /// <summary>
            /// Exception while adding a new category
            /// </summary>
            AddCategory,

            /// <summary>
            /// Exception while updating a category
            /// </summary>
            UpdateCategory,

            /// <summary>
            /// Exception while adding or updating lesson
            /// </summary>
            AddUpdateLesson,

            /// <summary>
            /// Exception while adding or updating KC
            /// </summary>
            AddUpdateKC,

            /// <summary>
            /// Exception while removing course item
            /// </summary>
            RemoveCourseItem,

            /// <summary>
            /// Exception while publishing course
            /// </summary>
            PublishCourse,

            /// <summary>
            /// Exception while getting unpublished course content
            /// </summary>
            GetUnpublishedCourseContent,

            /// <summary>
            /// Exception while changing course items order
            /// </summary>
            ChangeCourseItemsOrder,

            /// <summary>
            /// Exception while uploading course
            /// </summary>
            UploadCourse,

            /// <summary>
            /// Exception while deleting course
            /// </summary>
            DeleteCourse,

            /// <summary>
            /// Exception while deleting category
            /// </summary>
            DeleteCategory,

            /// <summary>
            /// Exception while uploading a media file
            /// </summary>
            UploadMediaFile,

            /// <summary>
            /// Exception while admin modifying custom profile fields
            /// </summary>
            CustomProfileAdminUpdate,

            /// <summary>
            /// Exception while searching users
            /// </summary>
            SearchUsers,

            /// <summary>
            /// Exception while deleting users
            /// </summary>
            DeleteUsers,

            /// <summary>
            /// Exception while getting user notifications
            /// </summary>
            GetUserNotifications,

            /// <summary>
            /// Exception while updating notification status
            /// </summary>
            UpdateNotificationStatus,

            /// <summary>
            /// Exception while getting organization
            /// </summary>
            GetOrganization,

            /// <summary>
            /// Exception while getting all organizations
            /// </summary>
            GetAllOrganizations,

            /// <summary>
            /// Exception while getting organization config
            /// </summary>
            GetOrganizationConfig,

            /// <summary>
            /// Exception while getting all organization admins
            /// </summary>
            GetAllOrganizationAdmins,

            /// <summary>
            /// Exception while adding organization admin
            /// </summary>
            AddOrganizationAdmin,

            /// <summary>
            /// Exception while updating organization admin
            /// </summary>
            UpdateOrganizationAdmin,

            /// <summary>
            /// Exception while deleting organization admin
            /// </summary>
            DeleteOrganizationAdmin,

            /// <summary>
            /// Exception while generating preview certificate
            /// </summary>
            GetPreviewCertificate,

            /// <summary>
            /// Exception while deleting certificate template
            /// </summary>
            DeleteCertificateTemplate,

            /// <summary>
            /// Exception while adding certificate template
            /// </summary>
            AddCertificateTemplate,

            /// <summary>
            /// Exception while updating certificate template
            /// </summary>
            UpdateCertificateTemplate,

            /// <summary>
            /// Exception while getting all certificate templates
            /// </summary>
            GetAllCertificateTemplates,

            /// <summary>
            /// Exception while gettig certificate template metadata
            /// </summary>
            GetCertificateTemplate,

            /// <summary>
            /// Exception while setting certificate template id for all courses during migration
            /// </summary>
            UpdateCertificateTemplateForAllCourses,

            /// <summary>
            /// Exception while creating organization
            /// </summary>
            CreateOrganization,

            /// <summary>
            /// Exception while updating organization
            /// </summary>
            UpdateOrganization,

            /// <summary>
            /// Exception while updating organization config
            /// </summary>
            UpdateOrganizationConfig,

            /// <summary>
            /// Exception while deleting organization
            /// </summary>
            DeleteOrganization,

            /// <summary>
            /// Exception while validating CSRF
            /// </summary>
            ValidateCSRF,

            /// <summary>
            /// Exception while getting admin groups
            /// </summary>
            GetAdminGroups,

            /// <summary>
            /// Exception while getting group learners
            /// </summary>
            GetGroupLearners,

            /// <summary>
            /// Exception while adding group
            /// </summary>
            AddGroup,

            /// <summary>
            /// Exception while updating group
            /// </summary>
            UpdateGroup,

            /// <summary>
            /// Exception while deleting group
            /// </summary>
            DeleteGroup,

            /// <summary>
            /// Exception while adding users to group
            /// </summary>
            AddUsersToGroup,

            /// <summary>
            /// Exception while removing users from group
            /// </summary>
            RemoveUsersFromGroup,

            /// <summary>
            /// Exception while getting group admins
            /// </summary>
            GetGroupAdmins,

            /// <summary>
            /// Exception while adding group admins
            /// </summary>
            AddGroupAdmins,

            /// <summary>
            /// Exception while removing admins from group
            /// </summary>
            RemoveAdminsFromGroup,

            /// <summary>
            /// Exception while getting courses for group
            /// </summary>
            GetCoursesForGroup,

            /// <summary>
            /// Exception while adding courses to group
            /// </summary>
            AddCoursesToGroup,

            /// <summary>
            /// Exception while removing courses from group
            /// </summary>
            RemoveCoursesFromGroup,

            /// <summary>
            /// Exception while getting group rules
            /// </summary>
            GetGroupRules,

            /// <summary>
            /// Exception while updating group rules
            /// </summary>
            UpdateGroupRules,

            /// <summary>
            /// Exception while getting groups synchronize status
            /// </summary>
            GetGroupsSyncStatus,

            /// <summary>
            /// Exception while synchronizing groups for admin
            /// </summary>
            SyncGroupsForAdmin,

            /// <summary>
            /// Exception while getting group users synchronize status
            /// </summary>
            GetGroupUsersSyncStatus,

            /// <summary>
            /// Exception while synchronizing users for group
            /// </summary>
            SyncUsersForGroup,

            /// <summary>
            /// Exception while adding super admins
            /// </summary>
            AddSuperAdmins,

            /// <summary>
            /// Exception while deleting super admins
            /// </summary>
            DeleteSuperAdmins,

            /// <summary>
            /// Exception while adding category admins
            /// </summary>
            AddCategoryAdmins,

            /// <summary>
            /// Exception while removing category admins
            /// </summary>
            RemoveCategoryAdmins,

            /// <summary>
            /// Exception while adding users to course
            /// </summary>
            AddUsersToCourse,

            /// <summary>
            /// Exception while removing users from course
            /// </summary>
            RemoveUsersFromCourse,

            /// <summary>
            /// Exception while adding course admins
            /// </summary>
            AddCourseAdmins,

            /// <summary>
            /// Exception while removing course admins
            /// </summary>
            RemoveCourseAdmins,

            /// <summary>
            /// Exception while downloading reports
            /// </summary>
            DownloadReports,

            /// <summary>
            /// Exception while getting analytics
            /// </summary>
            GetAnalytics,

            /// <summary>
            /// Exception while getting group announcements
            /// </summary>
            GetGroupAnnouncements,

            /// <summary>
            /// Exception while sending group announcement
            /// </summary>
            SendGroupAnnouncement,

            /// <summary>
            /// Exception while bulk uploading content
            /// </summary>
            BulkUploadContent,

            /// <summary>
            /// Exception while exporting courses
            /// </summary>
            ExportCourses,

            /// <summary>
            /// Exception while bulk uploading users to group
            /// </summary>
            BulkUploadUsersToGroup,

            /// <summary>
            /// Exception in XML conversion while bulk uploading users to group
            /// </summary>
            XMLConversionBulkImport,

            /// <summary>
            /// Exception while bulk uploading users
            /// </summary>
            BulkUploadUsers,

            /// <summary>
            /// Exception while whitelisting user on login
            /// </summary>
            WhitelistUserLogin,

            /// <summary>
            /// Exception while setting whitelist during App Restart.
            /// </summary>
            SetWhitelistAppRestart,

            /// <summary>
            /// Exception while populating the media asset for lessons
            /// </summary>
            PopulateMediaAsset,

            /// <summary>
            /// Exception while Adding key to cache
            /// </summary>
            CacheKeyAddition,

            /// <summary>
            /// Exception while getting value from cache
            /// </summary>
            CacheValueRetrieval,

            /// <summary>
            /// Exception while removing key from cache
            /// </summary>
            CacheKeyRemoval,

            /// <summary>
            /// Exception while adding text tracks to lesson
            /// </summary>
            AddTextTracksToLesson,

            /// <summary>
            /// Exception while removing text tracks to lesson
            /// </summary>
            RemoveTextTracksFromLesson,

            /// <summary>
            /// Exception while getting lease after multiple tries in media Service webJob
            /// </summary>
            GetLockInMediaWebJob,

            /// <summary>
            /// Exception in media Service web job
            /// </summary>
            MediaServiceWebJob,

            /// <summary>
            /// Exception in configuring OWIN authentication
            /// </summary>
            AuthConfiguration,

            /// <summary>
            /// Exception in authentication
            /// </summary>
            Authentication,

            /// <summary>
            /// Exception in signing out
            /// </summary>
            SignOut,

            /// <summary>
            /// Exception in compressing image
            /// </summary>
            ImageCompression,

            /// <summary>
            /// Exception in token verification
            /// </summary>
            TokenVerification,

            /// <summary>
            /// Exception in versioning
            /// </summary>
            Versioning,

            /// <summary>
            /// Exception in group announcement
            /// </summary>
            GroupAnnouncement,

            /// <summary>
            /// Exception in bootstrapping lesson
            /// </summary>
            BootstrapLesson,

            /// <summary>
            /// Exception in bootstrapping quizzes
            /// </summary>
            BootstrapKCs,

            /// <summary>
            /// Exception in bootstrapping lesson progress during sync
            /// </summary>
            BootstrapUsersLessonProgress,

            /// <summary>
            /// Exception in bootstrapping user answers to quiz during sync
            /// </summary>
            BootstrapUserAnswersToKC,

            /// <summary>
            /// Exception in MlxAuthorization module
            /// </summary>
            Authorization,

            /// <summary>
            /// Exception in parsing CSV
            /// </summary>
            CSVParsing,

            /// <summary>
            /// Exception in storage
            /// </summary>
            Storage,

            /// <summary>
            /// Exception in deleting assets related to media service
            /// </summary>
            MediaAssetDeletion,

            /// <summary>
            /// Internal helper method's exception
            /// </summary>
            InternalException,

            /// <summary>
            /// Exception while protecting/unprotecting video assets
            /// </summary>
            VideoAssetProtection,

            /// <summary>
            /// Exception in updating video authentication policy
            /// </summary>
            VideoAuthPolicy,

            /// <summary>
            /// Exception in validating identity
            /// </summary>
            IdentityValidation,

            /// <summary>
            /// Exception in handling Multi-tenant scenarios
            /// </summary>
            MultiTenant,

            /// <summary>
            /// Exception in configuring tenants
            /// </summary>
            TenantConfiguration,

            /// <summary>
            /// Exception in organization settings
            /// </summary>
            OrgSettings,

            /// <summary>
            /// Exception in blob operation
            /// </summary>
            BlobOperation,

            /// <summary>
            /// Exception related to telemetry
            /// </summary>
            TelemetryAndErrorTrace,

            /// <summary>
            /// Exception related to course analytics
            /// </summary>
            CourseAnalytics,

            /// <summary>
            /// Exception related to group learner performance
            /// </summary>
            GroupLearnerPerformance,

            /// <summary>
            /// Exception in notification deletion
            /// </summary>
            NotificationDeletion,

            /// <summary>
            /// Exception in updating notification
            /// </summary>
            UpdateNotification,

            /// <summary>
            /// Exception in getting bulk users
            /// </summary>
            GetBulkUsers,

            /// <summary>
            /// Exception in revoking role permissions
            /// </summary>
            RevokePermissions,

            /// <summary>
            /// All offline scenarios will fall under this
            /// </summary>
            Offline,

            /// <summary>
            /// Exception in executing DB Query
            /// </summary>
            DBQueryExecution,

            /// <summary>
            /// Exception in blob upload
            /// </summary>
            BlobUpload,

            /// <summary>
            /// Exception in blob deletion
            /// </summary>
            BlobDeletion,

            /// <summary>
            /// Exception in file operation
            /// </summary>
            FileOperation,

            /// <summary>
            /// Exception in cache operation
            /// </summary>
            CacheOperation,

            /// <summary>
            /// Exception while exporting progress of users
            /// </summary>
            ExportProgress,

            /// <summary>
            /// Exception while importing progress of users
            /// </summary>
            ImportProgress,

            /// <summary>
            /// Exception while completing the course for user.
            /// </summary>
            CompleteUserProgress,

            /// <summary>
            /// Exception while creating content knowledge base search index
            /// </summary>
            CKBIndexCreateUpdate,

            /// <summary>
            /// Exception while syncing data into the content knowledge base search index
            /// </summary>
            CKBIndexSync,

            /// <summary>
            /// Exception while deleting documents from the content knowlege base search index
            /// </summary>
            CKBIndexDocumentDelete,

            /// <summary>
            /// Exception while searching across the content knowledge base index
            /// </summary>
            CKBIndexSearch,

            /// <summary>
            /// Exception while suggesting content items from the content knowledge base for the provided term
            /// </summary>
            CKBIndexSuggest,

            /// <summary>
            /// Exception in video certificate updater web job
            /// </summary>
            VideoCertificateUpdaterJob,

            /// <summary>
            /// Exception in async task executor job
            /// </summary>
            AsyncTaskExecutorJob,

            /// <summary>
            /// Exception in deployment version info retrieval
            /// </summary>
            DeploymentVersionInfo,

            /// <summary>
            /// Exception while updating a content key policy in video certificate updater web job
            /// </summary>
            MediaContentKeyPolicyUpdate,

            /// <summary>
            /// Error while publishing error details
            /// </summary>
            ErrorPublish,

            /// <summary>
            /// Error while publishing telemetry
            /// </summary>
            TelemetryPublish,

            /// <summary>
            /// Error occurred while fetching Key Vault secrets
            /// </summary>
            FetchKeyVaultSecrets,

            /// <summary>
            /// Error occurred while updating cache control header
            /// </summary>
            UpdateCacheControl,

            /// <summary>
            /// Error occurred while fetching status of restricted group
            /// </summary>
            RestrictedGroupCourseStatus,

            /// <summary>
            /// Exception while adding courses to restricted group
            /// </summary>
            AddCoursesToRestrictedCourseGroup,

            /// <summary>
            /// Exception while removing courses from restricted group
            /// </summary>
            RemoveCoursesFromRestrictedCourseGroup,

            /// <summary>
            /// Exception while retrieving access policy certificate details for course items.
            /// </summary>
            FetchContentKeyPolicyCerts,

            /// <summary>
            /// Exception while validating service auth token
            /// </summary>
            ServiceAuth,

            /// <summary>
            /// Exception while sending events
            /// </summary>
            Events,

            /// <summary>
            /// Exception while retrieving learning paths
            /// </summary>
            GetLearningPaths,

            /// <summary>
            /// Exception while adding or updating learning path
            /// </summary>
            AddUpdateLearningPath,

            /// <summary>
            /// Exception while retrieving learning path Administrator
            /// </summary>
            GetLearningPathAdmin,

            /// <summary>
            /// Exception while adding learning path Administrator
            /// </summary>
            AddLearningPathAdmin,

            /// <summary>
            /// Exception while removing learning path Administrator
            /// </summary>
            RemoveLearningPathAdmin,

            /// <summary>
            /// Exception while removing learning paths
            /// </summary>
            RemoveLearningPath,

            /// <summary>
            /// Exception while retrieving learning path's courses
            /// </summary>
            GetLearningPathCourse,

            /// <summary>
            /// Exception while adding or updating learning path's courses
            /// </summary>
            AddUpdateLearningPathCourse,

            /// <summary>
            /// Exception while adding or retrieving users to learning paths
            /// </summary>
            AddGetLearningPathUser,

            /// <summary>
            /// Exception while removing users from learning paths
            /// </summary>
            RemoveLearningPathUser,

            /// <summary>
            /// Exception while adding/updating learning path courses to group
            /// </summary>
            AddUpdateLearningPathCoursesToGroup,

            /// <summary>
            /// Exception while updating user's contact.
            /// </summary>
            UpdateUserContact,

            /// <summary>
            /// Exception in ResetPassword
            /// </summary>
            ResetPassword,

            /// <summary>
            /// Exception in updating organization for an user
            /// </summary>
            ErrorUpdatingUserOrganization,

            /// <summary>
            /// Exception while getting all organizations for current logged in user
            /// </summary>
            GetAllOrganizationsForUser,

            /// <summary>
            /// Exceptions occuring during an application startup operation
            /// </summary>
            StartupOperation,

            /// <summary>
            /// Exception while initializing hub device
            /// </summary>
            InitializeHubDevice,

            /// <summary>
            /// Exception while deassigning courses from users removed from group.
            /// </summary>
            DeassignCoursesUsersRemovedFromGroup,

            /// <summary>
            /// Exception while removing the user from irrelevant smart groups and enrolling in relevant ones,
            /// upon profile update by user.
            /// </summary>
            UpdateUserGroupsOnProfileUpdate,

            /// <summary>
            /// Exception while courses from group.
            /// </summary>
            GroupCourseRemoval,

            /// <summary>
            /// Exception occured while updating language code
            /// </summary>
            UpdateLanguageCode,

            /// <summary>
            /// Exception occured while updating parent course ids during migration.
            /// </summary>
            UpdateParentCourseIds,

            /// <summary>
            /// Exception occured while updating certificate templates during migration.
            /// </summary>
            UpdateCertificateTemplates,

            /// <summary>
            /// Exception occured while removing courses from learning path
            /// </summary>
            LearningPathCourseRemoval,

            /// <summary>
            /// Exception occured while fetching groups for the user.
            /// </summary>
            GetUserGroups,

            /// <summary>
            /// Exception occured while fetching learning paths for the user.
            /// </summary>
            GetUserLearningPaths,

            /// <summary>
            /// Exception occured while getting groups for course
            /// </summary>
            GetCourseGroups,

            /// <summary>
            /// Exception occured while getting groups for learning path
            /// </summary>
            GetLearningPathGroups,

            /// <summary>
            /// Exception occured while fetching user details by contact.
            /// </summary>
            GetUserByContact,

            /// <summary>
            /// Exception occured while deleting progress for a user
            /// </summary>
            DeleteProgress,

            /// <summary>
            /// Exception occured while deleting course progress for a user
            /// </summary>
            DeleteCourseUserProgress,

            /// <summary>
            /// Exception occured while deleting learning path progress for a user
            /// </summary>
            DeleteLearningPathUserProgress,

            /// <summary>
            /// Exception occured while processing graph API
            /// </summary>
            GraphAPI,

            /// <summary>
            /// Exception occured while trying to sync data with edge device.
            /// </summary>
            EdgeDeviceDataSync,

            /// <summary>
            /// Exception occured while trying to get data from Online to edge device.
            /// </summary>
            IotEdgeDeviceConnectionHelper,

            /// <summary>
            /// Exception occured while trying to fetch all certificates for a user.
            /// </summary>
            GetAllCertificates,

            /// <summary>
            /// Exception occured while trying to generating certificate of a course for a user.
            /// </summary>
            CourseCertificateGeneration,

            /// <summary>
            /// Exception occured while trying to generating certificate of a learning path for a user.
            /// </summary>
            LearningPathCertificateGeneration,

            /// <summary>
            /// Exception occured while trying to migrate learner assessment responses.
            /// </summary>
            LearnerAssessmentResponseMigration,

            /// <summary>
            /// Exception occurred while trying to sync edge device content
            /// </summary>
            EdgeDeviceContentSync,

            /// <summary>
            /// Exception occured while trying to set minimum number of threads for scaled out instances
            /// </summary>
            MinNumberOfThreads,

            /// <summary>
            /// Exception occured while populating lesson type and file extensions during migration.
            /// </summary>
            PopulateLessonTypeAndExtension,

            /// <summary>
            /// Exception occured while adding user in offlince instance.
            /// </summary>
            AddUserOffline,

            /// <summary>
            /// Exception occured while updating user on offline instance.
            /// </summary>
            UpdateUserOffline,

            /// <summary>
            /// Exception occured while trying to fetch list of edge devices
            /// </summary>
            GetEdgeDevices,

            /// <summary>
            /// Exception occured while parsing SCORM content during import.
            /// </summary>
            ScormContentParsing,

            /// <summary>
            /// Exception occurred during Course delete content sync oepration.
            /// </summary>
            ContentSyncCourseDelete,

            /// <summary>
            /// Exception while downloading users
            /// </summary>
            DownloadUserAnalytics,

            /// <summary>
            /// Exception occured while trying to update course completion while publishing a course.
            /// </summary>
            CourseCompletionUpdateOnPublish,

            /// <summary>
            /// Exception occured while trying to update learning path completion after completion of a course by a user.
            /// </summary>
            LearningPathCompletionUpdate,

            /// <summary>
            /// Exception occured while trying to reset all learner's certificate after org update.
            /// </summary>
            AllLearnerCertificateReset,

            /// <summary>
            /// Exception occured while trying to copying courses when restrict course configuration is enabled.
            /// </summary>
            RestrictedCourseGroupCopy,

            /// <summary>
            /// Exception occured while trying to add users to courses of learning path.
            /// </summary>
            LearningPathCourseUserAddition,

            /// <summary>
            /// Exception occured while trying to update a user's smart group membership based on profile field update.
            /// </summary>
            LearnerSmartGroupMembershipUpdate,

            /// <summary>
            /// Exception occured while trying to generatw course notification.
            /// </summary>
            CourseNotificationGeneration,

            /// <summary>
            /// Exception occured while retrieving async Job's progress.
            /// </summary>
            AsyncJobProgressRetrieval,

            /// <summary>
            /// Exception while registering edge device identity with cloud instance
            /// </summary>
            EdgeDeviceIdentityRegistration,

            /// <summary>
            /// Exception while identity verification edge device identity on cloud instance
            /// </summary>
            EdgeDeviceIdentityVerification,

            /// <summary>
            /// Exception occured while migrating learning path names and descriptions.
            /// </summary>
            MigrateLearningPathNamesAndDescriptions,

            /// <summary>
            /// Exception occured while updating global settings.
            /// </summary>
            UpdateGlobalSettings,

            /// <summary>
            /// Exception occured while trying to fetch global settings
            /// </summary>
            GetGlobalSettings,

            /// <summary>
            /// Exception occured while migrating category names and description
            /// </summary>
            MigrateCategoryNames,

            /// <summary>
            /// Exception in Organization mismatch information retrieval
            /// </summary>
            OrganizationMismatchInfoRetrieval,

            /// <summary>
            /// Exception in Organization sanitization
            /// </summary>
            OrganizationSanitization,

            /// <summary>
            /// Exception scenario when custom profile field migration to support nested fields fails
            /// </summary>
            MigrateCustomProfileFieldOptionsOrValidationLogic,

            /// <summary>
            /// Exception during an edge device startup operation
            /// </summary>
            EdgeDeviceStartupOperations,

            /// <summary>
            /// Exception scenario when course urls are migrated to new format of MS Learn
            /// </summary>
            MigrateMSLearnURLFormat,

            /// <summary>
            /// Exception scenario when CustomProfileFieldMappingID creation on edge device fails
            /// </summary>
            EdgeDeviceCreateCPFMappingIDSequence,

            /// <summary>
            /// Exception scenario when OpenIDConnect protocol faces remote failure (AzureAD, AzureADB2C)
            /// </summary>
            OpenIdConnectFailure,

            /// <summary>
            /// Exception scenario when retrieving super administrator list
            /// </summary>
            GetSuperAdmins,

            /// <summary>
            /// Exception scenario when retrieving all users as per the administrator's access
            /// </summary>
            GetAllUsers,

            /// <summary>
            /// Exception scenario when retrieving asynchronous job status
            /// </summary>
            GetAsyncJobStatus,

            /// <summary>
            /// Exception scenario when retrieving Media Content Key
            /// </summary>
            GetMediaContentKey,

            /// <summary>
            /// Exception scenario when importing quiz progress
            /// </summary>
            QuizProgressImport,

            /// <summary>
            /// Exception scenario when generating logs zip in Offline
            /// </summary>
            GenerateOfflineLogsZip,

            /// <summary>
            /// Exception scenario when retrieving category admins
            /// </summary>
            GetCategoryAdmin,

            /// <summary>
            /// Exception scenario when Summarizing Content
            /// </summary>
            SummarizeContent,

            /// <summary>
            /// Exception scenario when retrieving content summary
            /// </summary>
            GetSummary,

            /// <summary>
            /// Exception scenario while indexing media files
            /// </summary>
            IndexMediaFiles,

            /// <summary>
            /// Exception scenario while updating video Manifest
            /// </summary>
            UpdateVideoManifest
        }
    }
}
