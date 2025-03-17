// ***********************************************************************
// <copyright file="EnumHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Defines the <see cref="EnumHelper" />
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// Enumeration for Job Apply Status
        /// </summary>
        public enum JobApplyStatus
        {
            /// <summary>
            /// The not applied
            /// </summary>
            NotApplied,

            /// <summary>
            /// The applied
            /// </summary>
            Applied,

            /// <summary>
            /// The applying
            /// </summary>
            Applying
        }

        /// <summary>
        /// Enumeration for Status
        /// </summary>
        public enum Status
        {
            /// <summary>
            /// The success
            /// </summary>
            Success,

            /// <summary>
            /// The failure
            /// </summary>
            Failure,

            /// <summary>
            /// The refresh token failure
            /// </summary>
            RefreshTokenFailure,

            /// <summary>
            /// The internet connection failure
            /// </summary>
            InternetConnection_Failure,

            /// <summary>
            /// The input validation failure
            /// </summary>
            InputValidation_Failure
        }

        /// <summary>
        /// Enumeration for Course Item Type
        /// </summary>
        public enum CourseItemType
        {
            /// <summary>
            /// The lesson
            /// </summary>
            Lesson,

            /// <summary>
            /// The quiz
            /// </summary>
            Quiz
        }

        /// <summary>
        /// QuizType used to identify the 
        /// </summary>
        public enum QuizType
        {
            /// <summary>
            /// The practice
            /// </summary>
            Practice = 0,

            /// <summary>
            /// The exam
            /// </summary>
            Exam = 1
        }

        /// <summary>
        /// Enumeration for Comparator Type
        /// </summary>
        public enum ComparatorType
        {
            /// <summary>
            /// The course
            /// </summary>
            Course,

            /// <summary>
            /// The course item
            /// </summary>
            CourseItem
        }

        /// <summary>
        /// Enumeration for Operation Type
        /// </summary>
        public enum OperationType
        {
            /// <summary>
            /// The insert
            /// </summary>
            Insert = 1,

            /// <summary>
            /// The update
            /// </summary>
            Update = 2,

            /// <summary>
            /// The delete
            /// </summary>
            Delete = 3
        }

        /// <summary>
        /// Defines the SyncState
        /// </summary>
        public enum SyncState
        {
            /// <summary>
            /// Defines the Synced
            /// </summary>
            Synced = 0,

            /// <summary>
            /// Defines the SyncInProgress
            /// </summary>
            SyncInProgress = 1,

            /// <summary>
            /// Defines the NotSynced
            /// </summary>
            NotSynced = 2
        }

        /// <summary>
        /// Defines the LessonMode
        /// </summary>
        public enum LessonMode
        {
            /// <summary>
            /// Defines the ViewLesson
            /// </summary>
            ViewLesson,

            /// <summary>
            /// Defines the DownloadLesson
            /// </summary>
            DownloadLesson
        }

        /// <summary>
        /// Defines the IdentityProvider
        /// </summary>
        public enum IdentityProvider
        {
            /// <summary>
            /// Defines the AADHAAR
            /// </summary>
            AADHAAR = 1,

            /// <summary>
            /// Defines the EMAIL
            /// </summary>
            EMAIL = 2,

            /// <summary>
            /// Defines the PHONE
            /// </summary>
            PHONE = 3,

            /// <summary>
            /// Defines the LINKEDIN
            /// </summary>
            LINKEDIN = 4,

            /// <summary>
            /// Defines the AZUREAD
            /// </summary>
            AZUREAD = 5,

            /// <summary>
            /// Defines the KAIZALA
            /// </summary>
            KAIZALA = 6,

            /// <summary>
            /// Defines the ALL
            /// </summary>
            ALL = 7
        }

        /// <summary>
        /// Defines the LoginFlowType
        /// </summary>
        public enum LoginFlowType
        {
            /// <summary>
            /// Defines the B2C
            /// </summary>
            B2C,

            /// <summary>
            /// Defines the LinkedIn
            /// </summary>
            LinkedIn,

            /// <summary>
            /// Defines the AzureAD
            /// </summary>
            AzureAD
        }

        /// <summary>
        /// Defines the LessonStatus
        /// </summary>
        public enum LessonStatus
        {
            /// <summary>
            /// Defines the Online
            /// </summary>
            Online = 1,

            /// <summary>
            /// Defines the Downloading
            /// </summary>
            Downloading = 2,

            /// <summary>
            /// Defines the Local
            /// </summary>
            Local = 3
        }

        /// <summary>
        /// Enumeration for File Type
        /// </summary>
        public enum FileType
        {
            /// <summary>
            /// Defines the document
            /// </summary>
            doc,

            /// <summary>
            /// Defines the document extension
            /// </summary>
            docx,

            /// <summary>
            /// Defines the power point presentation
            /// </summary>
            ppt,

            /// <summary>
            /// Defines the power point presentation extension
            /// </summary>
            pptx,

            /// <summary>
            /// Defines the Excel
            /// </summary>
            xls,

            /// <summary>
            /// Defines the Excel extension
            /// </summary>
            xlsx,

            /// <summary>
            /// Defines the Portable document format
            /// </summary>
            pdf,

            /// <summary>
            /// Defines the epub
            /// </summary>
            epub,

            /// <summary>
            /// Defines the html
            /// </summary>
            html
        }

        /// <summary>
        /// Enumeration for Course Module Type
        /// </summary>
        public enum CourseModuleType
        {
            /// <summary>
            /// The lesson
            /// </summary>
            Lesson,

            /// <summary>
            /// The quiz
            /// </summary>
            Quiz
        }

        /// <summary>
        /// Enumeration for Course Registration Status
        /// </summary>
        public enum CourseRegistrationStatus
        {
            /// <summary>
            /// The un registered
            /// </summary>
            UnRegistered = 0,

            /// <summary>
            /// The registered
            /// </summary>
            Registered = 1
        }

        /// <summary>
        /// Enumeration for CertificateStatus
        /// </summary>
        public enum CertificateStatus
        {
            /// <summary>
            /// The not applicable
            /// </summary>
            NotApplicable = 0,

            /// <summary>
            /// The completion status
            /// </summary>
            CompletionStatus = 1,

            /// <summary>
            /// The certification quiz
            /// </summary>
            CertificationQuiz = 2,

            /// <summary>
            /// The completion status and certification quiz
            /// </summary>
            CompletionStatusAndCertificationQuiz = 3
        }

        /// <summary>
        /// Enumeration for RTLLocalizationLanguages
        /// </summary>
        public enum RTLLocalizationLanguages
        {
            /// <summary>
            /// arabic
            /// </summary>
            ar,

            /// <summary>
            /// Persian
            /// </summary>
            fa,

            /// <summary>
            /// Hebrew
            /// </summary>
            he,

            /// <summary>
            /// Urdu
            /// </summary>
            ur,

            /// <summary>
            /// Pashto
            /// </summary>
            ps,

            /// <summary>
            /// Defines the Aramaic
            /// </summary>
            Aramaic,

            /// <summary>
            /// Defines the Azeri
            /// </summary>
            Azeri,

            /// <summary>
            /// Defines the Dhivehi
            /// </summary>
            Dhivehi,

            /// <summary>
            /// Defines the Maldivian
            /// </summary>
            Maldivian,

            /// <summary>
            /// Defines the Farsi
            /// </summary>
            Farsi,
        }

        /// <summary>
        /// Enumeration for NotificationStatus
        /// </summary>
        public enum NotificationStatus
        {
            /// <summary>
            /// The unread
            /// </summary>
            Unread,

            /// <summary>
            /// The read
            /// </summary>
            Read,

            /// <summary>
            /// The action performed
            /// </summary>
            ActionPerformed
        }

        /// <summary>
        /// Enumeration for Action Types. A particular action will always be related to a particular entity. This list will evolve over time.
        /// </summary>
        public enum Action
        {
            /// <summary>
            /// Course Enrolled
            /// </summary>
            CourseEnrollment = 0,

            /// <summary>
            /// Course Assigned
            /// </summary>
            CourseAssignment = 1,

            /// <summary>
            /// Course Completed
            /// </summary>
            CourseCompleted = 2,

            /// <summary>
            /// Reply on Forum Post
            /// </summary>
            ForumReply = 3,

            /// <summary>
            /// Forum Post
            /// </summary>
            ForumPost = 4,

            /// <summary>
            /// Course has been added
            /// </summary>
            CourseAdded = 5,

            /// <summary>
            /// Course has been updated
            /// </summary>
            CourseUpdated = 6,

            /// <summary>
            /// Quiz unlocked for attempting
            /// </summary>
            QuizUnlocked = 7,

            /// <summary>
            /// Deadline for course is approaching
            /// </summary>
            CourseDeadlineApproaching = 8,

            /// <summary>
            /// Deadline for lesson is approaching
            /// </summary>
            LessonDeadlineApproaching = 9,

            /// <summary>
            /// Deadline for Quiz is approaching
            /// </summary>
            QuizDeadlineApproaching = 10,

            /// <summary>
            /// Course Recommendation available
            /// </summary>
            CourseRecommendation = 11,

            /// <summary>
            /// Admin for Course has been added
            /// </summary>
            CourseAdminAdded = 12,
            /// <summary>
            /// Admin for Group has been added
            /// </summary>
            GroupAdminAdded = 13,
            /// <summary>
            /// Announcement added for a course
            /// </summary>
            CourseAnnouncement = 14,
            /// <summary>
            /// Announcement added for a group
            /// </summary>
            GroupAnnouncement = 15,

            /// <summary>
            /// Course added for a group
            /// </summary>
            GroupCourseAdded = 16
        }

        /// <summary>
        /// Enumeration for entity types in the system for which notification or announcement can be generated
        /// </summary>
        public enum Entity
        {
            /// <summary>
            /// Group entity
            /// </summary>
            Group = 0,

            /// <summary>
            /// Course entity
            /// </summary>
            Course = 1,

            /// <summary>
            /// Lesson entity
            /// </summary>
            Lesson = 2,

            /// <summary>
            /// Quiz entity
            /// </summary>
            Quiz = 3,

            /// <summary>
            /// Analytics entity
            /// </summary>
            Analytics = 4,

            /// <summary>
            /// Forum entity
            /// </summary>
            Forum = 5,

            /// <summary>
            /// Jobs entity
            /// </summary>
            Jobs = 6
        }

        /// <summary>
        /// Enumeration for Notification Types. This list will evolve over time
        /// </summary>
        public enum NotificationType
        {
            /// <summary>
            /// Announcement type
            /// </summary>
            Announcement = 0,

            /// <summary>
            /// Notification type
            /// </summary>
            Notification = 1
        }

        /// <summary>
        /// Enumeration CourseModuleStatus
        /// </summary>
        public enum CourseModuleStatus
        {
            /// <summary>
            /// The not completed
            /// </summary>
            notCompleted,

            /// <summary>
            /// The completed
            /// </summary>
            completed
        }

        /// <summary>
        /// Enumeration ProfileFields Types
        /// </summary>
        public enum ProfileFields
        {
            /// <summary>
            /// The first name
            /// </summary>
            FirstName = -1,

            /// <summary>
            /// The last name
            /// </summary>
            LastName = -2,

            /// <summary>
            /// The unique identifier
            /// </summary>
            UniqueId = -3,

            /// <summary>
            /// The profile pic URL
            /// </summary>
            ProfilePicUrl = -4,

            /// <summary>
            /// The privacy terms
            /// </summary>
            PrivacyTerms = -5
        }

        /// <summary> 
        /// Enumeration PickPhotoMode Types
        /// </summary>
        public enum PickPhotoMode
        {
            /// <summary>
            /// Click using Camera
            /// </summary>
            Camera,

            /// <summary>
            /// Pick from Gallery
            /// </summary>
            Gallery
        }

        /// <summary>
        /// Enumeration DoubleActionDialogEnum Types
        /// </summary>
        public enum DoubleActionDialogEnum
        {
            /// <summary>
            /// The start course download
            /// </summary>
            StartCourseDownload = 0,

            /// <summary>
            /// The cancel course download
            /// </summary>
            CancelCourseDownload = 1
        }

        /// <summary>
        /// Enumeration CourseToolBarItemEnum Types
        /// </summary>
        public enum CourseToolBarItemEnum
        {
            /// <summary>
            /// The start course download
            /// </summary>
            HideToolbarItem = 0,

            /// <summary>
            /// The cancel course download
            /// </summary>
            DownloadCourseToolbarItem = 1,

            /// <summary>
            /// The show download complete toolbar item
            /// </summary>
            DownloadCompleteToolbarItem = 2
        }
        
        /// <summary>
        /// Enumeration Activity Request Code
        /// </summary>
        public enum ActivityRequestCode
        {
            /// <summary>
            /// Request code for fetching content uri to initiate file download
            /// </summary>
            DownloadFileRequest = 1001
        }
    }
}
