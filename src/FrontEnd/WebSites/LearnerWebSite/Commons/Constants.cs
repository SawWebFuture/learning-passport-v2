// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Constants file
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// The default organization identifier.
        /// </summary>
        public const int DefaultOrganizationId = 1;

        /// <summary>
        /// The default organization name.
        /// </summary>
        public const string DefaultOrganizationName = "Default";

        /// <summary>
        /// The constant string for phone auth
        /// </summary>
        public const string Phone = "Phone Number";

        /// <summary>
        /// The constant string for email address
        /// </summary>
        public const string Email = "Email Address";

        /// <summary>
        /// The contact
        /// </summary>
        public const string Contact = "Contact";

        /// <summary>
        /// The constant string for country code
        /// </summary>
        public const string Country = "Country Code";

        /// <summary>
        /// The constant string for new contact
        /// </summary>
        public const string NewContact = "New Contact";

        /// <summary>
        /// The constant int for otp length
        /// </summary>
        public const int OTPLength = 6;

        /// <summary>
        /// Constant string for username for offline identity.
        /// </summary>
        public const string Username = "User Name";

        /// <summary>
        /// Constant string for password for offline identity.
        /// </summary>
        public const string Password = "Password";

        /// <summary>
        /// The constant string for first name
        /// </summary>
        public const string FirstName = "First Name";

        /// <summary>
        /// The constant string for last name
        /// </summary>
        public const string LastName = "Last Name";

        /// <summary>
        /// Comma separated list of institution type names
        /// </summary>
        public const string InstitutionTypeNames = "Organization,Organization,Categories,Category,Courses,Course";

        /// <summary>
        /// Default primary color theme for the application
        /// </summary>
        public const string DefaultPrimaryColourTheme = "#49366c";

        /// <summary>
        /// Default name of the deployment
        /// </summary>
        public const string DefaultDeploymentName = "MCTDeployment";

        /// <summary>
        /// Default name for the background job scheduler.
        /// </summary>
        public const string BackgroundJobsSchedulerName = "MCTBackgroundJobsScheduler";

        /// <summary>
        /// Default title of the application
        /// </summary>
        public const string DefaultAppTitle = "Microsoft Community Training";

        /// <summary>
        /// Default banner title
        /// </summary>
        public const string DefaultBannerTitle = "Microsoft Community Training";

        /// <summary>
        /// URL for the default logo
        /// </summary>
        public const string DefaultAppLogoUrl = "/Content/images/default_logo.png";

        /// <summary>
        /// URL for the default banner image
        /// </summary>
        public const string DefaultBannerImageUrl = "/Content/images/default_bannerimage.png";

        /// <summary>
        /// API path for blob storage API
        /// </summary>
        public const string ManifestBlobStorageApiPath = "{0}/api/v1/manifest/storage";

        /// <summary>
        /// URL for blob storage API
        /// </summary>
        public const string ManifestBlobStorageApiUrl = "/api/v1/manifest/storage";

        /// <summary>
        /// dummy value for FFMpegEncodingServiceBusNamespace as in offline ffmpeg encoding is not supported
        /// </summary>
        public const string FFMpegEncodingDummyServiceBusNamespace = "dummy-ffmpeg-namespace";

        /// <summary>
        /// Maximum file size for offline download in 200MB
        /// </summary>
        public const int MaxFileSizeForOfflineDownloads = 210 * 1000 * 1000;

        /// <summary>
        /// Assesment Images Container Path Name
        /// </summary>
        public const string AssessmentImageContainerPath = "/images";

        /// <summary>
        /// Blob Container name of HTML Lessons
        /// </summary>
        public const string HtmlLessonBlobContainerName = "htmllessoncontent";

        /// <summary>
        /// Css file extension
        /// </summary>
        public const string CssExtension = ".css";

        /// <summary>
        /// The default value of the version value used for migration workflow
        /// </summary>
        public const string DefaultVersion = "1.3.0";

        /// <summary>
        /// Gets or sets the timeout span for regex match.
        /// </summary>
        public const int RegexMatchTimeoutSpan = 2;

        /// <summary>
        /// Gets or sets the mapping Id for First Name
        /// </summary>
        public const int FirstNameMappingId = -1;

        /// <summary>
        /// Gets or sets the mapping Id for Last Name
        /// </summary>
        public const int LastNameMappingId = -2;

        /// <summary>
        /// Gets or sets the mapping Id for Email Address
        /// </summary>
        public const int EmailAddressMappingId = -3;

        /// <summary>
        /// Gets or sets the mapping Id for Profile Pic Url
        /// </summary>
        public const int ProfilePicUrlMappingId = -4;

        /// <summary>
        /// Gets or sets the mapping Id for Privacy Terms
        /// </summary>
        public const int PrivacyTermsMappingId = -5;

        /// <summary>
        /// Gets or sets the maximum retry count while bulk uploading content
        /// </summary>
        public const int BulkUploadMaxRetryCount = 10;

        /// <summary>
        /// Gets or sets the maximum retry count for concurrently setting cache control header values of all container blobs
        /// </summary>
        public const int CacheControlContainerMaxRetryCount = 5;

        /// <summary>
        /// Gets or sets the number of seconds in an hour
        /// </summary>
        public const int OneHourSeconds = 3600;

        /// <summary>
        /// Gets or sets the number of seconds in a day
        /// </summary>
        public const int OneDaySeconds = 24 * OneHourSeconds;

        /// <summary>
        /// The BLOB name for user exam quiz images
        /// </summary>
        public const string BlobNameForUserExamQuizImages = "examquizuserimages";

        /// <summary>
        /// Http prefix
        /// </summary>
        public const string HttpPrefix = "http://";

        /// <summary>
        /// CSV Multivalues Delimeter
        /// </summary>
        public const char CSVMultivalueDelimeter = ';';

        /// <summary>
        /// CSV Fill Blank Delimeter
        /// </summary>
        public const char CSVFillBlankDelimeter = '|';

        /// <summary>
        /// Zip file Extension
        /// </summary>
        /// <value>Zip Extension.</value>
        public const string ZipExtension = ".zip";

        /// <summary>
        /// Json file extenstion.
        /// </summary>
        public const string JsonFileExtension = ".json";

        /// <summary>
        /// Content type text or html.
        /// </summary>
        public const string ContentTypeTextHTML = "text/html";

        /// <summary>
        /// Content type text or css.
        /// </summary>
        public const string ContentTypeTextCSS = "text/css";

        /// <summary>
        /// Https prefix
        /// </summary>
        public const string HttpsPrefix = "https://";

        /// <summary>
        /// Gets or sets the Completion Status of Profile.
        /// </summary>
        /// <value>The Completion Status of Profile.</value>
        public const string IsComplete = "IsComplete";

        /// <summary>
        /// Gets or sets the privacy terms.
        /// </summary>
        /// <value>The privacy terms.</value>
        public const string PrivacyTerms = "PrivacyTerms";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string LearnersReport = "Learners.csv";

        /// <summary>
        /// File name for the course metadata
        /// </summary>
        public const string BulkDownloadMetadataFile = "content-metadata.json";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string CoursesReport = "Courses.csv";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string CategoriesReport = "Categories.csv";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string LessonsReport = "Lessons.csv";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string QuizzesReport = "Quizzes.csv";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string LearnerReportCard = "ReportCard.csv";

        /// <summary>
        /// Gets or sets the App service root path with respect to webjob.
        /// </summary>
        /// <value>The relative path.</value>
        public const string RelativePathAppServiceRoot = "../../../../../../home/site/wwwroot/";

        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        /// <value>The report name.</value>
        public const string UsersReport = "UserDetails";

        /// <summary>
        /// Gets or sets the Average Quiz Score Percentage in Analytics.
        /// </summary>
        /// <value>The Average Quiz Score Percentage.</value>
        public const string AverageQuizScorePercentage = "AverageQuizScorePercentage";

        /// <summary>
        /// Gets or sets the Module Completion Percentage in Analytics.
        /// </summary>
        /// <value>The Module Completion Percentage.</value>
        public const string ModuleCompletionPercentage = "ModuleCompletionPercentage";

        /// <summary>
        /// Gets or sets the Number Of Quizzes Taken in Analytics.
        /// </summary>
        /// <value>The Number Of Quizzes Taken.</value>
        public const string NumberOfQuizzesTaken = "NumberOfQuizzesTaken";

        /// <summary>
        /// Gets or sets the Enrollment Date in Analytics.
        /// </summary>
        /// <value>The Enrollment Date.</value>
        public const string EnrolledOn = "EnrolledOn";

        /// <summary>
        /// Gets or sets the type of the lesson item.
        /// </summary>
        /// <value>The type of the lesson item.</value>
        public const string LessonItemType = "Lesson";

        /// <summary>
        /// Gets or sets the type of the quiz item.
        /// </summary>
        /// <value>The type of the quiz item.</value>
        public const string QuizItemType = "Quiz";

        /// <summary>
        /// Country code for the client IP.
        /// </summary>
        public const string CountryCode = "country_code";

        /// <summary>
        /// Language selected by the user, default language otherwise.
        /// </summary>
        public const string Language = "language";

        /// <summary>
        /// URL parameter for enabling/disabling navigation bar.
        /// </summary>
        public const string NavbarParam = "navbar";

        /// <summary>
        /// URL parameter for finding out the source, whether its PWA(native) or webapp.
        /// </summary>
        public const string SourceParam = "source";

        /// <summary>
        /// Delimeter for query parameters in URL.
        /// </summary>
        public const string QueryParamDelimeter = "&";

        /// <summary>
        /// Gets or sets the type of the Certificate item.
        /// </summary>
        public const string CertificateItemType = "Certificate";

        /// <summary>
        /// The certificate template file path
        /// </summary>
        public const string CertificateTemplateFilePath = "Content/Certificate";

        /// <summary>
        /// The sample CSV file path for phone authentication identity
        /// </summary>
        public const string SamplePhoneCSVPath = "/Content/SampleFiles/Sample CSV - Phone.csv";

        /// <summary>
        /// The sample CSV file path for AAD identity
        /// </summary>
        public const string SampleEmailCSVPath = "/Content/SampleFiles/Sample CSV - Email.csv";

        /// <summary>
        /// The sample CSV file path for email identity
        /// </summary>
        public const string SampleContactCSVPath = "/Content/SampleFiles/Sample CSV - Contact.csv";

        /// <summary>
        /// The sample CSV file path for offline identiy.
        /// </summary>
        public const string SampleOfflineCSVPath = "/Content/SampleFiles/Sample CSV - Offline.csv";

        /// <summary>
        /// The sample CSV file path for bulk uploading quizzes
        /// </summary>
        public const string SampleQuizCSVPath = "/Content/SampleFiles/Sample CSV - Quiz.csv";

        /// <summary>
        /// The sample CSV file path for auth migration
        /// </summary>
        public const string SampleAuthMigrationCSVpath = "/Content/SampleFiles/IdentityMigration.csv";

        /// <summary>
        /// The date format to display in certificate
        /// </summary>
        public const string CertificateDataFormat = "MMMM dd, yyyy";

        /// <summary>
        /// The certificate preview string
        /// </summary>
        public const string CertificatePreviewString = "certificatePreview_{0}";

        /// <summary>
        /// The certificate template url string
        /// </summary>
        public const string CertificateTemplateURLString = "CertificateTemplateURL";

        /// <summary>
        /// The template url string
        /// </summary>
        public const string TemplateURLString = "templateUrl";

        /// <summary>
        ///  The certificate template container name string
        /// </summary>
        public const string CertificateTemplateContainerName = "certificatetemplates";

        /// <summary>
        /// The default certificate template id
        /// </summary>
        public const int DefaultCertificateTemplateId = 0;

        /// <summary>
        /// The default certificate template name
        /// </summary>
        public const string DefaultCertificateTemplateName = "Default Template";

        /// <summary>
        ///  The certificate template user name string
        /// </summary>
        public const string CertificateTemplateUserName = "Learner Name";

        /// <summary>
        ///  The certificate template course name string
        /// </summary>
        public const string CertificateTemplateCourseName = "Course Name";

        /// <summary>
        ///  The certificate template exam score
        /// </summary>
        public const int CertificateTemplateExamScore = 90;

        /// <summary>
        /// The extension for pdf file format
        /// </summary>
        public const string PdfExtension = ".pdf";

        /// <summary>
        /// Key name for tracking certificate generation time
        /// </summary>
        public const string CertificateGenerationTimeTracker = "CERTIFICATE_GENERATION";

        /// <summary>
        /// Category name for bulk download of courses
        /// </summary>
        public const string BulkDownloadCategoryName = "courses-content";

        #region Custom Certificate Text

        /// <summary>
        /// Placeholder for first name
        /// </summary>
        public const string FirstNamePlaceholder = "FIRST NAME";

        /// <summary>
        /// Placeholder for last name
        /// </summary>
        public const string LastNamePlaceholder = "LAST NAME";

        /// <summary>
        /// Placeholder for unique identity
        /// </summary>
        public const string UniqueIdentityPlaceholder = "UNIQUE IDENTITY";

        /// <summary>
        /// Placeholder for course name
        /// </summary>
        public const string CourseNamePlaceholder = "COURSE NAME";

        /// <summary>
        /// Placeholder for course completion date
        /// </summary>
        public const string CourseCompletionDatePlaceholder = "COURSE COMPLETION DATE";

        /// <summary>
        /// Placeholder for course name
        /// </summary>
        public const string LearningPathNamePlaceholder = "LEARNING PATH NAME";

        /// <summary>
        /// Placeholder for course completion date
        /// </summary>
        public const string LearningPathCompletionDatePlaceholder = "LEARNING PATH COMPLETION DATE";

        /// <summary>
        /// Placeholder for maximum of all exam scores
        /// </summary>
        public const string MaximumExamScorePlaceholder = "MAXIMUM EXAM SCORE";

        /// <summary>
        /// Placeholder for average of all exam scores
        /// </summary>
        public const string AverageExamScorePlaceholder = "AVERAGE EXAM SCORE";

        /// <summary>
        /// Placeholder for instance name
        /// </summary>
        public const string InstanceNamePlaceholder = "INSTANCE NAME";

        /// <summary>
        /// Value of field type for multiple choice custom profile fields
        /// </summary>
        public const int MultipleChoiceProfileFieldType = 2;

        /// <summary>
        /// Sample text for First Name placeholder
        /// </summary>
        public const string FirstNamePlaceholderSampleText = "First Name";

        /// <summary>
        /// Sample text for Last Name placeholder
        /// </summary>
        public const string LastNamePlaceholderSampleText = "Last Name";

        /// <summary>
        /// Sample text for Unique Identity placeholder
        /// </summary>
        public const string UniqueIdentityPlaceholderSampleText = "Identity";

        /// <summary>
        /// Sample text for Course Name placeholder
        /// </summary>
        public const string CourseNamePlaceholderSampleText = "Introduction to Contoso";

        /// <summary>
        /// Sample text for Exam Score placeholder
        /// </summary>
        public const string ExamScorePlaceholderSampleText = "100";

        /// <summary>
        /// Sample text for Learning Path Name placeholder
        /// </summary>
        public const string LearningPathNamePlaceholderSampleText = "Contoso Series";

        #endregion Custom Certificate Text

        /// <summary>
        /// KeyVault API Version
        /// </summary>
        public const string KeyVaultApiVersion = "7.0";

        /// <summary>
        /// Gets or sets the resource name for Key Vault.
        /// </summary>
        public const string KeyVaultResource = "https://vault.azure.net/.default";

        /// <summary>
        /// Certificate list URL Param
        /// </summary>
        public const string GetCertificateVersionListURL = "{0}/certificates/{1}/versions?api-version={2}";

        /// <summary>
        /// Certificate list URL Param
        /// </summary>
        public const string GetCertificateVersionURL = "{0}?api-version={1}";

        /// <summary>
        /// Gets or sets the resource name for Management Resource End Point.
        /// </summary>
        public const string ManagementResourceEndPoint = "https://management.azure.com/.default";

        /// <summary>
        /// Gets or sets the Multipart/ Form-Data Content Type
        /// </summary>
        public const string MultipartFormData = "multipart/form-data";

        /// <summary>
        /// Gets or sets the endpoint for get a string signed by Key Vault.
        /// </summary>
        /// <value>The signature endpoint for Key Vault.</value>
        public const string KeyVaultSigningEndpoint = "{0}/sign?api-version=2016-10-01";

        /// <summary>
        /// Gets or sets the RSA256 algorithm.
        /// </summary>
        /// <value>RS256 string.</value>
        public const string RSA256Algorithm = "RS256";

        /// <summary>
        /// Gets or sets the endpoint for obtaining Key Vault's secrets
        /// </summary>
        /// <value>The secret's endpoint for Key Vault.</value>
        public const string KeyVaultSecretsEndpoint = "{0}?api-version=2016-10-01";

        /// <summary>
        /// The token header
        /// </summary>
        public const string TokenHeader = "{{\"typ\":\"JWT\",\"alg\":\"RS256\",\"x5t\":\"{0}\"}}";

        /// <summary>
        /// The token payload
        /// </summary>
        public const string TokenPayload = "{{\"iss\":\"{0}\",\"aud\":\"{1}\",\"nbf\":\"{2}\",\"exp\":\"{3}\",\"iat\":\"{4}\",\"courseId\":\"{5}\"}}";

        /// <summary>
        /// Gets or sets the type of the LessonName.
        /// </summary>
        /// <value>The type of the LessonName.</value>
        public const string LessonName = "LessonName";

        /// <summary>
        /// Gets or sets the type of the NumberOfLearnersWhoCompletedLesson.
        /// </summary>
        /// <value>The type of the NumberOfLearnersWhoCompletedLesson.</value>
        public const string NumberOfLearnersWhoCompletedLesson = "NumberOfLearnersWhoCompletedLesson";

        /// <summary>
        /// Gets or sets the type of the UserEmail
        /// </summary>
        /// <value>The type of the UserEmail.</value>
        public const string UserEmail = "UserEmail";

        /// <summary>
        /// Gets or sets the type of the CourseCompletionPercentage.
        /// </summary>
        /// <value>The type of the CourseCompletionPercentage.</value>
        public const string CourseCompletionPercentage = "CourseCompletionPercentage";

        /// <summary>
        /// Gets or sets the type of the AverageScore.
        /// </summary>
        /// <value>The type of the AverageScore.</value>
        public const string AverageScore = "AverageScore";

        /// <summary>
        /// Gets or sets the type of the Score.
        /// </summary>
        /// <value>The type of the Score.</value>
        public const string Score = "Score";

        /// <summary>
        /// Gets or sets the type of the Title.
        /// </summary>
        /// <value>The type of the Title.</value>
        public const string Title = "Title";

        /// <summary>
        /// Gets or sets the type of the IsCompleted.
        /// </summary>
        /// <value>The type of the IsCompleted.</value>
        public const string IsCompleted = "IsCompleted";

        /// <summary>
        /// Gets or sets the type of the QuizName.
        /// </summary>
        /// <value>The type of the QuizName.</value>
        public const string QuizName = "QuizName";

        /// <summary>
        /// Gets or sets the type of the TotalQuestions.
        /// </summary>
        /// <value>The type of the TotalQuestions.</value>
        public const string TotalQuestions = "TotalQuestions";

        /// <summary>
        /// Gets or sets the type of the QuestionId.
        /// </summary>
        /// <value>The type of the QuestionId.</value>
        public const string QuestionId = "QuestionId";

        /// <summary>
        /// Gets or sets the type of the QuestionText.
        /// </summary>
        /// <value>The type of the QuestionText.</value>
        public const string QuestionText = "QuestionText";

        /// <summary>
        /// Gets or sets the type of the IsCorrect.
        /// </summary>
        /// <value>The type of the IsCorrect.</value>
        public const string IsCorrect = "IsCorrect";

        /// <summary>
        /// Gets or sets the type of the QuestionWeightage.
        /// </summary>
        /// <value>The type of the QuestionWeightage.</value>
        public const string QuestionWeightage = "QuestionWeightage";

        /// <summary>
        /// Gets or sets the type of the QuizDifficulty.
        /// </summary>
        /// <value>The type of the QuizDifficulty.</value>
        public const string QuizDifficulty = "QuizDifficulty";

        /// <summary>
        /// Gets or sets the type of the KCId.
        /// </summary>
        /// <value>The type of the KCId.</value>
        public const string KCId = "KCId";

        /// <summary>
        /// Gets or sets the type of the Attempts.
        /// </summary>
        /// <value>The type of the Attempts.</value>
        public const string Attempts = "Attempts";

        /// <summary>
        /// Gets or sets the type of the Attempts.
        /// </summary>
        /// <value>The type of the Attempts.</value>
        public const string UserID = "UserID";

        /// <summary>
        /// Gets or sets the name of the blob container.
        /// </summary>
        /// <value>The name of the blob container</value>
        public const string BlobUploadContainerName = "videos";

        /// <summary>
        /// Container name for uploading the content.
        /// </summary>
        /// <value>Name of the container for uploading content from client</value>
        public const string ClientContentUploadContainer = "clientcontentuploadcontainer";

        /// <summary>
        /// Gets or sets the name of the blob container.
        /// </summary>
        /// <value>The name of the blob container</value>
        public const string ImageBlobUploadContainerName = "images";

        /// <summary>
        /// Gets or sets the default template to use for cache control headers
        /// </summary>
        /// <value>The name of the blob container</value>
        public const string DefaultCacheControlTemplate = "max-age={0}";

        /// <summary>
        /// Cache duration for deployment version info in seconds.
        /// </summary>
        public const int VersionInfoCacheDuration = 8;

        /// <summary>
        /// Gets or sets the default cache control header value for static content files
        /// </summary>
        /// <value>The default timeout for blob security</value>
        public const int DefaultCacheControlDuration = 24 * 7 * OneHourSeconds;

        /// <summary>
        /// Gets or sets the default expiry time for secure content SAS tokens
        /// </summary>
        /// <value>The default timeout for blob security</value>
        public const int SASTokenExpiryDuration = OneHourSeconds * 24;

        /// <summary>
        /// Gets or sets the default expiry time for secure content SAS tokens for offline content sync
        /// </summary>
        /// <value>The default timeout for blob security</value>
        public const int OfflineContentSyncSASTokenExpiryDuration = 7 * 24 * OneHourSeconds;

        /// <summary>
        /// Gets or sets the minimum security timeout for a offline content sync
        /// </summary>
        /// <value>The default timeout for blob security</value>
        public const int OfflineContentSyncMinimumContentSecurityTimeout = 2 * 24 * OneHourSeconds;

        /// <summary>
        /// Constant value representing the buffer time before the SASToken expiry when the token for the course will be regenerated.
        /// This is done because the token api is called only once during a course consumption and the token might expire for a course that has multiple video lessons.
        /// </summary>
        public const int MediaTokenExpiryBuffer = 4 * OneHourSeconds;

        /// <summary>
        /// Gets or sets the minimum security timeout that a learner experiences
        /// </summary>
        /// <value>The default timeout for blob security</value>
        public const int MinimumContentSecurityTimeout = OneHourSeconds;

        /// <summary>
        /// Gets the prefix used to identify output container name in the lesson download url in offline
        /// </summary>
        /// <value>The constant string</value>
        public const string OfflineMediaFileNamePrefix = "output-";

        /// <summary>
        /// Media SAS token expiration in seconds.
        /// </summary>
        public const int MediaSASTokenExpiryDuration = OneHourSeconds * 6;

        /// <summary>
        /// Media content SAS token expiration buffer in seconds.
        /// </summary>
        public const int MediaContentSecurityTimeout = OneHourSeconds / 4;

        /// <summary>
        /// Gets or sets the ModuleId
        /// </summary>
        /// <value>The constant string for ModuleId</value>
        public const string ModuleId = "ModuleId";

        /// <summary>
        /// Gets or sets the ModuleName
        /// </summary>
        /// <value>The constant string for ModuleName</value>
        public const string ModuleName = "ModuleName";

        /// <summary>
        /// Gets or sets the Lessons
        /// </summary>
        /// <value>The constant string for Lessons</value>
        public const string Lessons = "Lessons";

        /// <summary>
        /// Gets or sets the Quizzes
        /// </summary>
        /// <value>The constant string for Quizzes</value>
        public const string Quizzes = "Quizzes";

        /// <summary>
        /// Gets or sets the LearnersEnrolled
        /// </summary>
        /// <value>The constant string for LearnersEnrolled</value>
        public const string LearnersEnrolled = "LearnersEnrolled";

        /// <summary>
        /// Gets or sets the CourseEnrollments
        /// </summary>
        /// <value>The constant string for CourseEnrollments</value>
        public const string CourseEnrollments = "CourseEnrollments";

        /// <summary>
        /// Gets or sets the ModuleCompletion
        /// </summary>
        /// <value>The constant string for ModuleCompletion</value>
        public const string ModuleCompletion = "ModuleCompletion";

        /// <summary>
        /// Gets or sets the CourseCompletion
        /// </summary>
        /// <value>The constant string for CourseCompletion</value>
        public const string CourseCompletion = "CourseCompletion";

        /// <summary>
        /// Gets or sets the NumberOfTopModules
        /// </summary>
        /// <value>The constant number for NumberOfTopModules</value>
        public const int NumberOfTopModules = 4;

        /// <summary>
        /// Gets or sets the NumberOfRowsInReportsGrid
        /// </summary>
        /// <value>The constant number for NumberOfRowsInReportsGrid</value>
        public const int NumberOfRowsInReportsGrid = 5;

        /// <summary>
        /// Time in milliseconds before redirection before login.
        /// </summary>
        /// <value>Time in milliseconds before redirection.</value>
        public const int TimeInMillisecondsBeforeRedirection = 5000;

        /// <summary>
        /// Gets or sets the MaxCoursesToShowByDefault
        /// </summary>
        /// <value>The constant number for MaxCoursesToShowByDefault</value>
        public const int MaxCoursesToShowByDefault = 5;

        /// <summary>
        /// Gets or sets the Lessons
        /// </summary>
        /// <value>The constant string for Lessons</value>
        public const string TotalLessons = "TotalLessons";

        /// <summary>
        /// Gets or sets the Quizzes
        /// </summary>
        /// <value>The constant string for Quizzes</value>
        public const string TotalQuizCount = "TotalQuizCount";

        /// <summary>
        /// Gets or sets the lessons completed
        /// </summary>
        /// <value>The constant string for LessonsCompleted</value>
        public const string LessonsCompleted = "LessonsCompleted";

        /// <summary>
        /// Gets or sets the quizzes completed
        /// </summary>
        /// <value>The constant string for QuizzesCompleted</value>
        public const string QuizzesCompleted = "QuizzesCompleted";

        /// <summary>
        /// Gets or sets the TotalLearners
        /// </summary>
        /// <value>The constant string for TotalLearners</value>
        public const string TotalLearners = "TotalLearners";

        /// <summary>
        /// Gets or sets the TotalModules
        /// </summary>
        /// <value>The constant string for TotalModules</value>
        public const string TotalModules = "TotalModules";

        /// <summary>
        /// Gets or sets the NoOfLearnersEnrolled
        /// </summary>
        /// <value>The constant string for NoOfLearnersEnrolled</value>
        public const string NoOfLearnersEnrolled = "NoOfLearnersEnrolled";

        /// <summary>
        /// Gets or sets the EnrollmentDate
        /// </summary>
        /// <value>The constant string for EnrollmentDate</value>
        public const string EnrollmentDate = "EnrollmentDate";

        /// <summary>
        /// Gets or sets the NoOfCourseEnrollments
        /// </summary>
        /// <value>The constant string for NoOfCourseEnrollments</value>
        public const string NoOfCourseEnrollments = "NoOfCourseEnrollments";

        /// <summary>
        /// Gets or sets the NoOfLearnersCompleted
        /// </summary>
        /// <value>The constant string for NoOfLearnersCompleted</value>
        public const string NoOfLearnersCompleted = "NoOfLearnersCompleted";

        /// <summary>
        /// Gets or sets the DateValue
        /// </summary>
        /// <value>The constant string for DateValue</value>
        public const string DateValue = "DateValue";

        /// <summary>
        /// Gets or sets the OfferName
        /// </summary>
        /// <value>The constant string for OfferName</value>
        public const string OfferName = "OfferName";

        /// <summary>
        /// Gets or sets the OfferId
        /// </summary>
        /// <value>The constant string for OfferId</value>
        public const string OfferId = "OfferId";

        /// <summary>
        /// Gets or sets the maximum number of attempts for database update
        /// </summary>
        public const int MaxDatabaseUpdateAttempts = 3;

        /// <summary>
        /// Gets or sets the Usage base table name (Azure Table)
        /// </summary>
        public const string UsageBaseTable = "ActivityAndUsageTable";

        /// <summary>
        /// Gets or sets the date formatter string
        /// </summary>
        public const string DateFormatterString = "dd-MM-yyyy";

        /// <summary>
        /// Gets or sets the Azure table date format
        /// </summary>
        public const string AzureTableDateFormatter = "dd-MM-yyyy";

        /// <summary>
        /// Authorization header key
        /// </summary>
        public const string AuthorizationHeader = "Authorization";

        /// <summary>
        /// Post method
        /// </summary>
        public const string PostMethod = "POST";

        /// <summary>
        /// Content type header value for application JSON
        /// </summary>
        public const string ApplicationJson = "application/json";

        /// <summary>
        /// Api key header key
        /// </summary>
        public const string ApiKey = "api-key";

        /// <summary>
        /// Bearer prefix
        /// </summary>
        public const string Bearer = "Bearer ";

        /// <summary>
        /// Placeholder text representing final content endpoint to be replaced
        /// </summary>
        public const string ContentEndpointPlaceholder = "{ContentEndpoint}";

        #region Basic Profile fields

        /// <summary>
        /// Gets or sets the Profile Pic Url profile field
        /// </summary>
        public const string ProfilePicUrlProfileField = "ProfilePicUrl";

        /// <summary>
        /// Gets or sets the Is Complete profile field
        /// </summary>
        public const string IsCompleteProfileField = "IsComplete";

        #endregion Basic Profile fields

        /// <summary>
        /// Gets or sets the CSV date formatter
        /// </summary>
        public const string CSVDateFormatter = "dd/MM/yyyy";

        /// <summary>
        /// Gets or sets the CSV date time formatter
        /// </summary>
        public const string CSVDateTimeFormatter = "dd/MM/yyyy hh:mm tt";

        /// <summary>
        /// Gets or sets the Update Profile Audit Log Action Type
        /// </summary>
        public const string UpdateProfileAuditLogActionType = "Update profile";

        /// <summary>
        /// Gets or sets the Update Profile Audit Log Action Information
        /// </summary>
        public const string UpdateProfileAuditLogActionInformation = "Updated fields";

        /// <summary>
        /// The Default User Id
        /// </summary>
        public const int DefaultUserId = -1;

        /// <summary>
        /// The <!--Webjob--> frequency every 30 seconds
        /// </summary>
        public const string WebjobFrequencyEvery30Seconds = "0/30 * * * * *";

        /// <summary>
        /// The <!--Webjob--> frequency once every year
        /// </summary>
        public const string WebjobFrequencyOnceAnYear = "0 0 0 0 1 *";

        /// <summary>
        /// The Media <!--Webjob--> API endpoint
        /// </summary>
        public const string MediaWebjobEndpoint = "https://{0}.scm.azurewebsites.net/api/triggeredwebjobs/MediaServicesWebjob/settings";

        /// <summary>
        /// The Teams Group synchronize <!--Webjob--> API endpoint
        /// </summary>
        public const string GroupSyncWebjobEndpoint = "https://{0}.scm.azurewebsites.net/api/triggeredwebjobs/TeamsGroupsSyncJob/settings";

        /// <summary>
        /// The Data Publisher <!--Webjob--> API endpoint
        /// </summary>
        public const string DataPublisherJobEndpoint = "https://{0}.scm.azurewebsites.net/api/triggeredwebjobs/DataPublisherJob/settings";

        /// <summary>
        /// The endpoint for Microsoft Teams
        /// </summary>
        public const string MicrosoftTeamsEndpoint = "https://teams.microsoft.com";

        /// <summary>
        /// The Lock Blob container name
        /// </summary>
        public const string LockContainerName = "leaseblobs";

        /// <summary>
        /// The Web Job Frequency Lock Blob name
        /// </summary>
        public const string WebjobFrequencyLockBlobName = "webjoblock.txt";

        /// <summary>
        /// The media service lock Blob name
        /// </summary>
        public const string MediaServiceLockBlobName = "mediaservicelock.txt";

        /// <summary>
        /// Gets or sets the <!--Webjob--> schedule
        /// </summary>
        public const string ScheduleJson = "{{ \"schedule\" : \"{0}\" }}";

        /// <summary>
        /// Gets or sets the Characters to Remove From Filename
        /// </summary>
        public const string CharactersToRemoveFromFilename = "[!*'();:@&=+$,/?%#\\[\\]\\\\\" ]";

        /// <summary>
        /// Gets or sets the authorization header
        /// </summary>
        public const string AuthorizationBasicHeader = "Basic {0}";

        /// <summary>
        ///  Gets or sets the manifest proxy URL
        /// </summary>
        public const string ManifestProxyUrl = "{0}/api/v1/Manifest/SecondLevel";

        #region Graph Constants

        /// <summary>
        /// The graph URI
        /// </summary>
        public const string GraphUri = "https://graph.microsoft.com";

        /// <summary>
        /// The access token request URI
        /// </summary>
        public const string AccessTokenRequestUri = "https://login.microsoftonline.com/{0}/oauth2/token";

        /// <summary>
        /// Logout URL for the azure AD
        /// </summary>
        public const string LogoutURLForAzureAD = "https://login.microsoftonline.com/{0}/oauth2/v2.0/logout?post_logout_redirect_uri={1}";

        /// <summary>
        /// The get owned objects graph API
        /// </summary>
        public const string GetOwnedObjectsGraphAPI = "https://graph.microsoft.com/v1.0/users/{0}/ownedObjects?$select=id,displayName,description,resourceProvisioningOptions";

        /// <summary>
        /// The get group members graph API
        /// </summary>
        public const string GetGroupMembersGraphAPI = "https://graph.microsoft.com/v1.0/groups/{0}/members?$select=id,givenName,surname,mail,userPrincipalName";

        /// <summary>
        /// The HTTP throttling status code
        /// </summary>
        public const int HttpThrottlingStatusCode = 429;

        /// <summary>
        /// Key name for App Settings
        /// </summary>
        public const string AppSettingsKeyName = "appSettings";

        #endregion Graph Constants

        /// <summary>
        /// The maximum forum post length
        /// </summary>
        public const int MaxForumPostLength = 2000;

        /// <summary>
        /// The maximum file upload size 100 MB
        /// </summary>
        public const int MaxFileSizeBytes = 100 * 1024 * 1024;

        /// <summary>
        /// The maximum file upload size 1 mb for certificate template
        /// </summary>
        public const int MaxCertificateTemplateFileSizeBytes = 1 * 1024 * 1024;

        /// <summary>
        /// The maximum file upload size 5 mb for excel documents
        /// </summary>
        public const int MaxFileSizeExcelBytes = 5 * 1024 * 1024;

        /// <summary>
        /// The maximum profile image size in KBs
        /// </summary>
        public const int MaxCourseSearchLength = 200;

        /// <summary>
        /// The notifications queue name
        /// </summary>
        public const string NotificationsQueueName = "taskamsencodingnotifications";

        /// <summary>
        /// Queue name for user processing for Microsoft Teams
        /// </summary>
        public const string UserLoginQueueName = "userprocessing";

        /// <summary>
        /// Queue name for group processing for Microsoft Teams
        /// </summary>
        public const string GroupActionQueueName = "groupprocessing";

        /// <summary>
        /// Queue name for open-ai chatbot processing for New Lesson Upload
        /// </summary>
        public const string OpenAIQueueName = "openai-features-queue";

        /// <summary>
        /// default Image size to upload for course ("medium","small","default")
        /// </summary>
        public const string DefaultImageSize = "medium";

        /// <summary>
        /// The notifications endpoint name
        /// </summary>
        public const string NotificationsEndpointName = "TaskAMSEncodingNotificationsEndpoint";

        /// <summary>
        /// The Blob Content Container Name
        /// </summary>
        public const string BlobContentContainerName = "videos";

        /// <summary>
        /// Container which contains the summaries
        /// </summary>
        public const string SummariesContainerName = "summaries";

        #region Course Player or Editor Constants

        /// <summary>
        /// The Quiz Id Prefix
        /// </summary>
        public const string QuizIdPrefix = "1000";

        /// <summary>
        /// The Lesson Id Prefix
        /// </summary>
        public const string LessonIdPrefix = "0000";

        /// <summary>
        /// The Lesson Item
        /// </summary>
        public const string LessonItem = "Lesson";

        /// <summary>
        /// The Quiz Item
        /// </summary>
        public const string QuizItem = "Quiz";

        /// <summary>
        /// The Video
        /// </summary>
        public const string Video = "Video";

        /// <summary>
        /// The Exam
        /// </summary>
        public const string Exam = "Exam";

        /// <summary>
        /// The Lesson Content Url
        /// </summary>
        public const string LessonContentUrl = "viewer.html?settingsUrl=";

        /// <summary>
        /// The Assessment Url
        /// </summary>
        public const string AssessmentUrl = "assessment.html?assessmentUrl=Content/content";

        #endregion Course Player or Editor Constants

        /// <summary>
        /// ThreadSortMethod string sent from ForumController for recent
        /// </summary>
        public const string ForumThreadSortRecent = "recent";

        /// <summary>
        /// ThreadSortMethod string sent from ForumController for likes
        /// </summary>
        public const string ForumThreadSortLikes = "likes";

        /// <summary>
        /// ThreadSortMethod string sent from ForumController for posts
        /// </summary>
        public const string ForumThreadSortPosts = "posts";

        /// <summary>
        /// ReplySortMethod string used in Forum
        /// </summary>
        public const string ForumReplySortPosts = "posts";

        /// <summary>
        /// Certificate string used for checks in CoursePlayer page
        /// </summary>
        public const string Certificate = "Certificate";

        /// <summary>
        /// Redirect Url after mobile authentication
        /// </summary>
        public const string RedirectUrl = "/ExternalAuthentication/Redirect#access_token={0}&refresh_token={1}";

        /// <summary>
        /// Error redirect url
        /// </summary>
        public const string ErrorRedirectUrl = "/ExternalAuthentication/Redirect?error=ErrorGettingToken";

        /// <summary>
        /// Invalid Header string.
        /// </summary>
        public const string InvalidHeader = "Invalid Header";

        /// <summary>
        /// Invalid Header string.
        /// </summary>
        public const string ProgressSyncMetadataDelimiter = " : ";

        /// <summary>
        /// Request verification token header.
        /// </summary>
        public const string RequestVerificationTokenHeader = "RequestVerificationToken";

        /// <summary>
        /// Referrer value for base domain
        /// </summary>
        public const string BaseDomainReferrerValue = "basedomain";

        /// <summary>
        /// The maximum size supported for office file upload
        /// </summary>
        public const long MaxSupportedOfficeExcelFileSize = 5 * 1024 * 1024;

        /// <summary>
        /// The maximum size supported for office file upload
        /// </summary>
        public const long MaxSupportedOfficeDocPptFileSize = 100 * 1024 * 1024;

        /// <summary>
        /// The constant string for  userimages
        /// </summary>
        public const string Userimages = "userimages";

        /// <summary>
        /// String for "Not Applicable"
        /// </summary>
        public const string NotApplicable = "Not Applicable";

        /// <summary>
        /// Hundred
        /// </summary>
        public const double Hundred = 100.0;

        /// <summary>
        /// Zero
        /// </summary>
        public const double Zero = 0.0;

        /// <summary>
        /// The cache control header string
        /// </summary>
        public const string CacheControlHeaderString = "Cache-Control";

        /// <summary>
        /// The cache control header value
        /// </summary>
        public const string CacheControlHeaderValue = "no-cache, no-store";

        /// <summary>
        /// The number of characters after which file name's characters will be trimmed
        /// </summary>
        public const int BlobFileNameCharacterLimit = 30;

        /// <summary>
        /// The course item identifier
        /// </summary>
        public const string CourseItemId = "CourseItemId";

        /// <summary>
        /// The module type
        /// </summary>
        public const string ModuleType = "ModuleType";

        /// <summary>
        /// The practice quiz
        /// </summary>
        public const string PracticeQuiz = "PracticeQuiz";

        /// <summary>
        /// The default user attempts override
        /// </summary>
        public const int DefaultUserAttemptsOverride = -1;

        /// <summary>
        /// Queue name for the async task executor queue triggered webjob.
        /// </summary>
        public const string AsyncTaskExecutorQueue = "asynctaskexecutorqueue";

        /// <summary>
        /// Queue name for the certificate generation queue triggered webjob.
        /// </summary>
        public const string CertificateGenerationQueue = "certificate-generation-queue";

        /// <summary>
        /// Queue name for the Edge Device update queue triggered webjob.
        /// </summary>
        public const string EdgeDeviceUpdateQueue = "edgedevice-update-queue";

        /// <summary>
        /// Queue name for the smart group membership rectification queue triggered webjob.
        /// </summary>
        public const string SmartGroupRectifierQueue = "sg-rectification";

        /// <summary>
        /// The key for first name in feedback form
        /// </summary>
        public const string PrefillFirstNameKey = "[FIRSTNAME]";

        /// <summary>
        /// The key for last name in feedback form
        /// </summary>
        public const string PrefillLastNameKey = "[LASTNAME]";

        /// <summary>
        /// The key for unique identity in feedback form
        /// </summary>
        public const string PrefillContactKey = "[UNIQUEIDENTITY]";

        /// <summary>
        /// The key for course name in feedback form
        /// </summary>
        public const string PrefillCourseNameKey = "[COURSENAME]";

        /// <summary>
        /// The key name for monile logo dimension 512X512
        /// </summary>
        public const string MobileLogoDimension512Key = "512X512";

        /// <summary>
        /// The key name for monile logo dimension 192X192
        /// </summary>
        public const string MobileLogoDimension192Key = "192X192";

        /// <summary>
        /// The key name for monile logo dimension 180X180
        /// </summary>
        public const string MobileLogoDimension180Key = "180X180";

        /// <summary>
        /// The key name for monile logo dimension 144X144
        /// </summary>
        public const string MobileLogoDimension144Key = "144X144";

        /// <summary>
        /// The key name for monile logo dimension 96X96
        /// </summary>
        public const string MobileLogoDimension96Key = "96X96";

        /// <summary>
        /// The key name for monile logo dimension 72X72
        /// </summary>
        public const string MobileLogoDimension72Key = "72X72";

        /// <summary>
        /// The timeout for database connection for Async operation
        /// </summary>
        public const int DbConnectionTimeoutForAsync = 4500;

        /// <summary>
        /// The timeout for database connection for Course Item delete operation.
        /// We are not moving this to async as this operation is performed in rare scenario.
        /// </summary>
        public const int DbTimeoutForCourseItemDeletion = 1800;

        /// <summary>
        /// Blob container name for uploading data sync related files.
        /// </summary>
        public const string DataSyncBlobUploadContainer = "datasyncupload";

        /// <summary>
        /// Container name for content sync storage container.
        /// </summary>
        public const string ContentSyncStorageContainer = "contentsync";

        /// <summary>
        /// Container name for already synced user progress.
        /// </summary>
        public const string SyncedUserProgressStorageContainer = "datasynccompleted";

        /// <summary>
        /// Web job storage connection string key.
        /// </summary>
        public const string WebJobConnectionString = "ConnectionStrings:AzureWebJobsStorage";

        /// <summary>
        /// Database connection string key.
        /// </summary>
        public const string DatabaseConnectionString = "ConnectionStrings:MlxContainer";

        /// <summary>
        /// Web job dashboard storage connection string key.
        /// </summary>
        public const string WebJobDashboardConnectionString = "ConnectionStrings:AzureWebJobsDashboard";

        /// <summary>
        /// The default service bus topic name
        /// </summary>
        public const string DefaultServiceBusTopicName = "MCTEvents";

        /// <summary>
        /// Configuration file name for the webjob.
        /// </summary>
        public const string ConfigurationFilename = "appsettings.json";

        /// <summary>
        /// Manifest file name for SCORM.
        /// </summary>
        public const string ScormManifestFilename = "imsmanifest.xml";

        /// <summary>
        /// Supported version for SCORM.
        /// </summary>
        public const string SupportedScormVersion = "1.2";

        /// <summary>
        /// Generic html wrapper for all generated PDFs.
        /// </summary>
        public const string PdfHtmlWrapper = @"<html>
                                                    <head><meta charset='UTF-16'/></head>
                                                    <div style='font-size:24px;text-align:center;width:100%;padding:10px;font-family:{0};' dir='auto'>
                                                        {1}
                                                    </div>
                                                </html>";

        /// <summary>
        /// The default org name
        /// </summary>
        public const string DefaultOrgName = "Default";

        #region Offline Logging Constants

        /// <summary>
        /// The directory (inside the Docker container) where logs will be stored in Offline.
        /// </summary>
        public const string OfflineLogFilesLocation = "/usr/share/mctlogs/";

        /// <summary>
        /// File name format of log files in Offline. Serilog will create logYYYYMMDD.json files using the below format.
        /// </summary>
        public const string OfflineLogFilenameFormat = "log.json";

        /// <summary>
        /// File name format of logs zipfile
        /// </summary>
        public const string OfflineLogsZipFilenameFormat = "logs_{0}.zip";
        #endregion

        #region Blob container names

        /// <summary>
        /// The Lock Blob container name
        /// </summary>
        public const string UsersBulkOperationsContainerName = "usersbulkoperations";

        /// <summary>
        /// The user's contact migration Blob container name
        /// </summary>
        public const string ContactMigrationOperationsContainerName = "contactmigrationoperations";

        /// <summary>
        /// Default HubDeviceContentDownloadEndpoint
        /// </summary>
        public const string HubDeviceContentDownloadEndpoint = "https://server:443/storage";

        #endregion Blob container names

        /// <summary>
        /// The maximum number of custom profile fields supported by the platform
        /// </summary>
        public const int MaxCustomProfilefieldCount = 15;

        /// <summary>
        /// The environment variable for determining Application runtime context.
        /// </summary>
        public const string ApplicationRuntimeContext = "MCT_Application_Runtime_Context";

        /// <summary>
        /// The environment variable value when the Application environment is App Service.
        /// </summary>
        public const string AppServiceApplicationEnvironment = "MCT_AppService";

        /// <summary>
        /// The environment variable value when the Application environment is Webjob.
        /// </summary>
        public const string WebJobApplicationEnvironment = "MCT_WebJob";

        /// <summary>
        ///  The Header name for showing deprecation header for APIs
        /// </summary>
        public const string APIDeprecationHeader = "ct-deprecating";

        /// <summary>
        ///  The the expiry date for old APIs for release in March'2023
        /// </summary>
        public const string March23ReleaseAPIExpiryDate = "2024-05-01";

        /// <summary>
        ///  The the expiry date for old APIs for release in June'2023
        /// </summary>
        public const string June23ReleaseAPIExpiryDate = "2024-09-01";

        /// <summary>
        ///  The the template for API Deprecation Text
        /// </summary>
        public const string APIDeprecationNoticeTemplate = "API version {0} for {1} will retire on {2}";

        /// <summary>
        /// The environment variable key for ASP.NET Core environment
        /// </summary>
        public const string ASPNETCoreEnvironmentKey = "ASPNETCORE_ENVIRONMENT";

        /// <summary>
        /// Home directory path as on Azure App Service File System
        /// </summary>
        public static readonly string HomeDirectory = Environment.GetEnvironmentVariable("HOME");

        /// <summary>
        /// Temp directory path as on Azure App Service File System.
        /// TMPDIR is the default environment variable for storing path to temporary directory on Linux systems
        /// </summary>
        public static readonly string TempDirectory =
            !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("APPDATA")) ? Environment.GetEnvironmentVariable("APPDATA") :
            (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TMPDIR")) ? Environment.GetEnvironmentVariable("TMPDIR") : "/TempDirectory");

        /// <summary>
        /// The maximum degree of parallelism for bulk content upload scenarios
        /// </summary>
        public static readonly int BulkUploadMaxDegreeOfParallelism = ConfigHelper.HubDevice ? 1 : 5;

        /// <summary>
        /// The sizes and Dimensions for course image upload
        /// </summary>
        public static readonly Dictionary<string, int> CourseImageSizes = new Dictionary<string, int> { { "default", 0 }, { "compressed", 640 }, { "webp", 640 } };

        /// <summary>
        /// The sizes and Dimensions for profile picture image upload
        /// </summary>
        public static readonly Dictionary<string, int> ProfilePictureImageSizes = new Dictionary<string, int> { { "default", 100 }, { "webp", 100 } };

        /// <summary>
        /// The sizes and Dimensions for logo image upload
        /// </summary>
        public static readonly Dictionary<string, int> LogoImageSizes = new Dictionary<string, int> { { "default", 300 }, { "compressed", 300 }, { "webp", 300 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 512 X 512
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogoImageSizes = new Dictionary<string, int> { { "default", 512 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 180 X 180
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogo180ImageSizes = new Dictionary<string, int> { { "default", 180 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 192 X 192
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogo192ImageSizes = new Dictionary<string, int> { { "default", 192 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 144 X 144
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogo144ImageSizes = new Dictionary<string, int> { { "default", 144 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 96 X 96
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogo96ImageSizes = new Dictionary<string, int> { { "default", 96 } };

        /// <summary>
        /// The sizes and Dimensions for mobile logo image upload of dimension 72 X 72
        /// </summary>
        public static readonly Dictionary<string, int> MobileLogo72ImageSizes = new Dictionary<string, int> { { "default", 72 } };

        /// <summary>
        /// The sizes and Dimensions for banner image upload
        /// </summary>
        public static readonly Dictionary<string, int> BannerImageSizes = new Dictionary<string, int> { { "default", 1920 }, { "compressed", 1920 }, { "webp", 1920 } };

        /// <summary>
        /// The supported thumbnail file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedThumbnailFileExtensions = new HashSet<string> { ".jpeg", ".jpg", ".jpe", ".png", ".ico", ".bmp" };

        /// <summary>
        /// The supported upload content document file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedUploadContentDocumentFileExtensions = new HashSet<string> { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".epub", ".csv" };

        /// <summary>
        /// The supported upload content office file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedUploadContentOfficeExcelFileExtensions = new HashSet<string> { ".xls", ".xlsx" };

        /// <summary>
        /// Supported default welcome HTML files for zip.
        /// </summary>
        public static readonly HashSet<string> SupportedDefaultHTMLFiles = new HashSet<string> { "index.html", "index.htm", "home.html", "home.htm" };

        /// <summary>
        /// The supported upload content office file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedUploadContentOfficeDocPptFileExtensions = new HashSet<string> { ".doc", ".docx", ".ppt", ".pptx" };

        /// <summary>
        /// The supported upload content video file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedUploadContentVideoFileExtensions = new HashSet<string> { ".mp4", ".3gp", ".3g2", ".3gp2", ".avi", ".mpeg", ".mpg", ".wmv", ".vob", ".mkv", ".flv", ".dv", ".ts", ".asf", ".m4v", ".mov" };

        /// <summary>
        /// The supported upload content in HTML Lesson zip.
        /// </summary>
        public static readonly HashSet<string> SupportedHTMLLessonContentExtensions = new HashSet<string> { ".html", ".gz", ".htm", ".css", ".js", ".txt", ".otf", ".eot", ".svg", ".woff", ".woff2" };

        /// <summary>
        /// The supported upload packages for HTML Lesson.
        /// </summary>
        public static readonly HashSet<string> SupportedHTMLLessonPackageExtensions = new HashSet<string> { ".html", ".htm", ".zip" };

        /// <summary>
        /// The supported upload content audio file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedUploadContentAudioFileExtensions = new HashSet<string> { ".mp3", ".ogg" };

        /// <summary>
        /// The supported video text tracks file extensions
        /// </summary>
        public static readonly HashSet<string> SupportedVideoTextTracksFileExtensions = new HashSet<string> { ".vtt" };

        /// <summary>
        /// The supported file extension for getting the blob content using API
        /// </summary>
        public static readonly HashSet<string> SupportedManifestBlobContentExtension = new HashSet<string> { ".html", ".htm", ".css" };

        /// <summary>
        /// The images blob container set. Getting use to generate the token at container level
        /// Client automatially create the blob URL for webp format
        /// </summary>
        public static readonly HashSet<string> ImagesBlobContainerSet = new HashSet<string> { "images", "userimages" };

        /// <summary>
        /// The extension of the manifests in the media storage account. Getting used to generate the token at container level
        /// </summary>
        public static readonly HashSet<string> ManifestExtensionsMediaStorageSet = new HashSet<string> { ".mpd", ".m3u8" };

        /// <summary>
        /// The supported upload content video file extensions
        /// </summary>
        public static readonly HashSet<string> RestrictedContentType = new HashSet<string> { "application/octet-stream", "application/zip" };

        /// <summary>
        /// The map for file extension to lesson type
        /// </summary>
        public static readonly Dictionary<string, LessonType> ExtensionToLessonTypeMap = new Dictionary<string, LessonType>()
        {
            { ".mp4", LessonType.Video }, { ".3gp", LessonType.Video }, { ".3g2", LessonType.Video }, { ".3gp2", LessonType.Video },
            { ".avi", LessonType.Video }, { ".mpeg", LessonType.Video }, { ".mpg", LessonType.Video }, { ".wmv", LessonType.Video },
            { ".vob", LessonType.Video }, { ".mkv", LessonType.Video }, { ".flv", LessonType.Video }, { ".dv", LessonType.Video },
            { ".ts", LessonType.Video }, { ".asf", LessonType.Video }, { ".m4v", LessonType.Video }, { ".mov", LessonType.Video },
            { ".mp3", LessonType.Audio }, { ".ogg", LessonType.Audio },
            { ".html", LessonType.HTML }, { ".htm", LessonType.HTML }, { ".zip", LessonType.HTML },
            { ".pdf", LessonType.Pdf },
            { ".doc", LessonType.Doc },
            { ".docx", LessonType.Docx },
            { ".xls", LessonType.Xls },
            { ".xlsx", LessonType.Xlsx },
            { ".ppt", LessonType.Ppt },
            { ".pptx", LessonType.Pptx },
            { ".epub", LessonType.Epub },
        };

        /// <summary>
        /// The english language
        /// </summary>
        public static readonly string DefaultLanguage = "en-US";

        /// <summary>
        /// The Languages Supported string
        /// </summary>
        public static readonly string LanguagesSupportedString = "LanguagesSupported";

        /// <summary>
        /// The maximum profile image size in KBs
        /// </summary>
        public static readonly int MaxProfileImageSizeInMBs = 5;

        /// <summary>
        /// The languages supported
        /// </summary>
        public static readonly Dictionary<string, string> LanguagesSupported = new Dictionary<string, string>
        {
            { "en-US", "English (United States)" }, { "ar-SA", "العربية (المملكة العربية السعودية)" }, { "fr-FR", "Français (France)" }, { "hi-IN", "हिन्दी (भारत)" }, { "lt-LT", "Lietuvių (Lietuva)" }, { "ms-MY", "Melayu (Malaysia)" }, { "es-ES", "Español (España, alfabetización internacional)" }, { "te-IN", "తెలుగు (భారతదేశం)" },
            { "tt-TT", "Tetum" }, { "vi-VN", "Tiếng Việt (Việt Nam)" }, { "sr-Cyrl-CS", "српски (Србија)" }, { "uk-UA", "У​країнська (Україна)" }, { "sq-AL", "Shqip (Shqipëri)" }, { "so-SO", "Soomaali (Soomaaliya)" }, { "tg-Cyrl-TJ", "Т​оҷикӣ (Тоҷикистон)" },
            { "pt-BR", "Português (Brasil)" }, { "lo-LA", "ລາວ (ລາວ)" }, { "ku-Arab-IQ", "کوردیی ناوەڕاست (عێراق)" }, { "or-IN", "ଓଡ଼ିଆ (ଭାରତ)" }, { "th-TH", "ไทย (ไทย)" }, { "bn-IN", "বাংলা (ভারত)" }, { "fi-FI", "Suomi (Suomi)" }, { "sv-SE", "Svenska (Sverige)" },
            { "zh-CN", "中文(中国)" }, { "zh-TW", "中文(台灣)" }, { "nl-NL", "Nederlands (Nederland)" }, { "rw-RW", "Kinyarwanda (U Rwanda)" }, { "id-ID", "Indonesia (Indonesia)" }, { "fil-PH", "Filipino (Pilipinas)" }, { "km-KH", "ខ្មែរ (កម្ពុជា)" },
            { "ru-RU", "​русский (Россия)" }, { "ja-JP", "日本語 (日本)" }, { "uz-Latn-UZ", "​o‘zbek (Oʻzbekiston)" }, { "sr-Latn-ME", "Crnogorski" }, { "sr-Latn-BA", "srpski (Srbija)" }, { "sr-Cyrl-ME", "Црнoгорски" },
            { "my-MM", "မြန်မာ (မြန်မာ)" }, { "it-IT", "Italiano (Italia)" }, { "af-ZA", "Afrikaans (Suid-Afrika)" }, { "am-ET", "አማርኛ (ኢትዮጵያ)" }, { "he-IL", "עברית (ישראל)" }, { "de-DE", "Deutsch (Deutschland)" },
            { "ta-IN", "தமிழ் (இந்தியா)" }, { "pl-PL", "Polski (Polska)" }, { "kk-KZ", "​қазақ тілі (Қазақстан)" }, { "hu-HU", "​magyar (Magyarország)" }, { "ky-KG", "​кыргызча (Кыргызстан)" }, { "bg-BG", "​български (България)" },
            { "ur-PK", "اُردو (پاکستان)" }, { "rm-CH", "​rumantsch (Svizra)" }, { "bs-Latn-BA", "​bosanski (Bosna i Hercegovina)" }, { "ro-RO", "​română (România)" }, { "fo-FO", "​føroyskt (Føroyar)" }, { "sk-SK", "​slovenčina (Slovensko)" },
            { "hr-HR", "​hrvatski (Hrvatska)" }, { "pa-IN", "ਪੰਜਾਬੀ (ਭਾਰਤ)" }, { "gu-IN", "ગુજરાતી (ભારત)" }, { "mr-IN", "मराठी (भारत)" }, { "kn-IN", "ಕನ್ನಡ (ಭಾರತ)" }, { "ml-IN", "മലയാളം (ഇന്ത്യ)" }, { "as-IN", "অসমীয়া (ভাৰত)" }, { "cy-GB", "Cymraeg" },
            { "sr-latn-rs", "srpski (Srbija)" }, { "sr-cyrl-rs", "српски (Србија)" }, { "sr-Cyrl-BA", "српски (Босна и Херцеговина)" }, { "pt-PT", "português (Portugal)" }, { "bn-BD", "বাংলা (বাংলাদেশ)" }, { "prs-AF", "درى (افغانستان)" }, { "ps-AF", "پښتو (افغانستان)" },
            { "sw-CD", "Kiswahili" }, { "ne-NP", "नेपाली (नेपाल)" }
        };

        /// <summary>
        /// Aria labels in English for supported Languages
        /// </summary>
        public static readonly Dictionary<string, string> LanguageEnglishNames = new Dictionary<string, string>
        {
            { "en-US", "English" }, { "ar-SA", "Arabic" }, { "fr-FR", "French" }, { "hi-IN", "Hindi" }, { "lt-LT", "Lithuanian" }, { "ms-MY", "Malay (Latin)" }, { "es-ES", "Spanish" }, { "te-IN", "Telugu" },
            { "tt-TT", "Tetum" }, { "vi-VN", "Vietnamese" }, { "sr-Cyrl-CS", "Serbian (Cyrillic, Serbia)" }, { "uk-UA", "Ukrainian" }, { "sq-AL", "Albanian" }, { "so-SO", "Somali (Latin)" }, { "tg-Cyrl-TJ", "Tajik (Cyrillic)" },
            { "pt-BR", "Portuguese" }, { "lo-LA", "LAO" }, { "ku-Arab-IQ", "Central Kurdish" }, { "or-IN", "Odia" }, { "th-TH", "Thai" }, { "bn-IN", "Bangla (India)" }, { "fi-FI", "Finnish" }, { "sv-SE", "Swedish" },
            { "zh-CN", "Chinese (Simplified)" }, { "zh-TW", "Chinese (Traditional)" }, { "nl-NL", "Dutch" }, { "rw-RW", "Kinyarwanda" }, { "id-ID", "Indonesian" }, { "fil-PH", "Filipino" }, { "km-KH", "Khmer" },
            { "ru-RU", "Russian" }, { "ja-JP", "Japanese" }, { "uz-Latn-UZ", "Uzbek (Latin)" }, { "sr-Latn-ME", "Serbian(Latin, Montenegro)" }, { "sr-Latn-BA", "Serbian (Latin, Serbia)" }, { "sr-Cyrl-ME", "Serbian(Cyrillic, Montenegro)" },
            { "my-MM", "Burmese" }, { "it-IT", "Italian" }, { "af-ZA", "Afrikaans" }, { "am-ET", "Amharic" }, { "he-IL", "Hebrew" }, { "de-DE", "German" },
            { "ta-IN", "Tamil" }, { "pl-PL", "Polish" }, { "kk-KZ", "Kazakh" }, { "hu-HU", "Hungarian" }, { "ky-KG", "Kyrgyz" }, { "bg-BG", "Bulgarian" },
            { "ur-PK", "Urdu" }, { "rm-CH", "Romansh" }, { "bs-Latn-BA", "Bosnian (Latin)" }, { "ro-RO", "Romanian" }, { "fo-FO", "Faroese" }, { "sk-SK", "Slovak" },
            { "hr-HR", "Croatian" }, { "pa-IN", "Punjabi (Gurmukhi)" }, { "gu-IN", "Gujarati" }, { "mr-IN", "Marathi" }, { "kn-IN", "Kannada" }, { "ml-IN", "Malayalam" }, { "as-IN", "Assamese" }, { "cy-GB", "Welsh" },
            { "sr-latn-rs", "Serbian (Latin, Serbia)" }, { "sr-cyrl-rs", "Serbian (Cyrillic, Serbia)" }, { "sr-Cyrl-BA", "Serbian (Cyrillic, Bosnia and Herzegovina)" }, { "pt-PT", "Portuguese (Portugal)" }, { "bn-BD", "Bangla (Bangladesh)" }, { "prs-AF", "Dari (Afghanistan)" }, { "ps-AF", "Pashto (Afghanistan)" },
            { "sw-CD", "Kiswahili" }, { "ne-NP", "Nepali (Nepal)" }
        };

        /// <summary>
        /// Domains allowed by default for embedding videos
        /// </summary>
        public static readonly string DefaultEmbedDomains = "youtube.com,vimeo.com";

        /// <summary>
        /// The delimeters between messages
        /// </summary>
        public static readonly string MessageDelimeter = " | ";

        /// <summary>
        /// The delimeters between values in a Questions CSV
        /// </summary>
        public static readonly string QuestionsDelimeter = ",";

        /// <summary>
        /// Answer explanations for assessments
        /// </summary>
        public static readonly string AnswerExplanations = "answerExplanations";

        /// <summary>
        /// Answer options for assessments
        /// </summary>
        public static readonly string AnswerOptions = "answerOptions";

        /// <summary>
        /// Correct answers for assessments
        /// </summary>
        public static readonly string CorrectAnswers = "correctAnswers";

        /// <summary>
        /// Key value pair for epub extension and MIME type mapping.
        /// </summary>
        public static readonly KeyValuePair<string, string> EpubContentTypeMapping = new KeyValuePair<string, string>(".epub", "application/epub+zip");

        /// <summary>
        /// Key value pairs of default HTML styles and their values for certificate template string
        /// </summary>
        public static readonly Dictionary<string, string> CertificateTemplateDefaultStyles = new Dictionary<string, string>
        {
            { "font-size", "32px" }, { "text-align", "center" }, { "width", "1500px" }
        };

        /// <summary>
        /// NOT APPLICABLE string used in stored procedure
        /// </summary>
        public static readonly string NotApplicableSP = "NOT APPLICABLE";

        /// <summary>
        /// NOT ATTEMPTED string used in stored procedure
        /// </summary>
        public static readonly string NotAttemptedSP = "NOT ATTEMPTED";

        /// <summary>
        /// Zero as string
        /// </summary>
        public static readonly string ZeroString = "0";

        /// <summary>
        /// Named httpclient for azure streaming service.
        /// </summary>
        public static readonly string HLSProxyHttpClient = "HLSProxyClient";

        /// <summary>
        /// Named httpclient for summary generation service.
        /// </summary>
        public static readonly string SummaryGenerationHttpClient = "SummaryGenerationClient";

        /// <summary>
        /// Named httpclient for Phone Auth service interaction.
        /// </summary>
        public static readonly string PhoneAuthHttpClient = "PhoneAuthHttpClient";

        /// <summary>
        /// Named httpclient for certificate service.
        /// </summary>
        public static readonly string CertificateHttpClient = "CertificateHttpClient";

        /// <summary>
        /// Request timeout value in seconds used for HLS Proxy http client
        /// </summary>
        public static readonly int HLSProxyRequestTimeout = 30;

        /// <summary>
        /// Max concurrent connections that can be made to HLS proxy service.
        /// </summary>
        public static readonly int HLSProxyMaxConnections = 50;

        /// <summary>
        /// Max concurrent http connections that can be made to azure key vault.
        /// </summary>
        public static readonly int KeyVaultClientMaxConnections = 50;

        /// <summary>
        /// Duration for which an idle connection can be reused from the pool.
        /// </summary>
        public static readonly int PooledConnectionTimeout = 5;

        /// <summary>
        /// Maximum number of retries the retry policy should execute in case of transient SQL failures
        /// </summary>
        public static readonly int SqlDatabaseMaxRetryCount = 3;

        /// <summary>
        /// Maximum retry delay between successive delays for transient SQL failure retries
        /// </summary>
        public static readonly int SqlDatabaseMaxRetryDelayInSeconds = 10;

        /// <summary>
        /// DateFormat validation regex.
        /// </summary>
        public static readonly string DateDDMMYYYRegex = @"^(0[1-9]|[12][0-9]|3[01])(\/)(((0)[1-9])|((1)[0-2]))(\/)\d{4}$";

        /// <summary>
        /// NumeralsFormat validation regex.
        /// </summary>
        public static readonly string Numerals0To9AnyNumberRegex = "^[0-9]+$";

        /// <summary>
        /// Url of the MsLearn site
        /// </summary>
        public static readonly string MsLearnUrl = "docs.microsoft.com";

        /// <summary>
        /// Path of the MsLearn site Version 1
        /// </summary>
        public static readonly string MsLearnPathV1 = "/learn/";

        /// <summary>
        /// Path of the MsLearn site Version 2
        /// </summary>
        public static readonly string MsLearnPathV2 = "/training/";

        /// <summary>
        /// Tracking Parameter of the MsLearn site
        /// </summary>
        public static readonly string MsLearnTrackingParameter = "?wt.mc_id=mct_inproduct_content_learner";

        /// <summary>
        /// The minimum number of threads when distributed cache is enabled
        /// </summary>
        public static readonly int MinNumberOfThreads = Environment.ProcessorCount * 256;

        /// <summary>
        /// The list of request headers required to be tracked in a request
        /// </summary>
        public static readonly List<string> TrackedRequestHeaders = new List<string> { "ClientType" };

        /// <summary>
        /// The list of response headers required to be tracked in a request
        /// </summary>
        public static readonly List<string> TrackedResponseHeaders = new List<string> { "X-Trace-Id" };

        /// <summary>
        /// The string to store when the answer is imported
        /// </summary>
        public static readonly string AnswerImportedTag = "@[Answer correctness imported as] ";

        /// <summary>
        /// The client type bucket when the client type is unknown
        /// </summary>
        public static readonly string UnknownClientType = "Unknown";

        /// <summary>
        /// The message when threshold is exceeded
        /// </summary>
        public static readonly string ThresholdExceededMessage = "API calls quota exceeded";

        /// <summary>
        /// The message details when threshold is exceeded
        /// </summary>
        public static readonly string ThresholdExceededDetails = "Quota exceeded. Maximum allowed: {0} per {1}. Please try again in {2} second(s).";

        /// <summary>
        /// The query parameter name for media content key auth token
        /// </summary>
        public static readonly string MediaContentKeyAuthTokenQueryParameter = "token";

        /// <summary>
        /// Scheme name for bearer token based authentication;
        /// This is available in JwtBearerDefaults.AuthenticationScheme but since
        /// DAL project is .NET Standard 2.1
        /// </summary>
        public static readonly string BearerTokenAuthenticationScheme = "Bearer";

        #region Offline constants

        /// <summary>
        /// The device name of the edge device
        /// </summary>
        public static readonly string EdgeDeviceName = Environment.GetEnvironmentVariable("IOTEDGE_DEVICEID");

        /// <summary>
        /// JSON key for "messages" object in device proprties (Desired/Reported) of DeviceTwin JSON document
        /// </summary>
        public static readonly string DevicePropertiesMessagesJsonKey = "messages";

        /// <summary>
        /// JSON key for "metadata" object in device proprties (Desired/Reported) of DeviceTwin JSON document
        /// </summary>
        public static readonly string DevicePropertiesMetadataJsonKey = "$metadata";

        /// <summary>
        /// JSON key for "lastUpdated" object in device proprties (Desired/Reported) of DeviceTwin JSON document
        /// </summary>
        public static readonly string DevicePropertiesLastUpdatedJsonKey = "$lastUpdated";

        /// <summary>
        /// JSON key for "identity" object in device proprties (Desired/Reported) of DeviceTwin JSON document
        /// </summary>
        public static readonly string DevicePropertiesIdentityJsonKey = "identity";

        /// <summary>
        /// The name of "mctwebsite" module
        /// </summary>
        public static readonly string MctwebsiteModuleName = "mctwebsite";

        /// <summary>
        /// Constant string offlineSync
        /// </summary>
        public static readonly string OfflineSync = "OfflineSync";

        /// <summary>
        /// Separator between device id and user selected username in offline.
        /// </summary>
        public static readonly string OfflineUsernameSeparator = "-";

        #endregion Offline constants

        /// <summary>
        /// Gets or sets the maximum retry count for syncing quizzes on the edge devices.
        /// </summary>
        public static readonly int EdgeDeviceQuizSyncMaxRetryCount = 50;

        /// <summary>
        /// Gets or sets the maximum retry count for downloading assesment images and uploading on the edge devices.
        /// </summary>
        public static readonly int AssessmentImageDownloadAndUploadMaxRetryCount = 10;

        /// <summary>
        /// Gets or sets the maximum concurrency of course item download on the edge devices.
        /// </summary>
        public static readonly int EdgeDeviceCourseItemDownloadMaxConcurrency = 3;

        /// <summary>
        /// The paramater for fetching urls from Questions Images regex match results.
        /// </summary>
        public static readonly string HtmlQuestionImageRegexPatternKey = "url";

        /// <summary>
        /// The regex pattern string to fetch image path for question options
        /// </summary>
        public static readonly string HtmlQuestionOptionsImageRegexPattern = @"(?<=src=')[^']+\.\w+";

        /// <summary>
        /// The regex pattern string to fetch image path for questions.
        /// </summary>
        public static readonly string HtmlQuestionImageRegexPattern = $@"<img\s+[^>]*src=""(?<{HtmlQuestionImageRegexPatternKey}>[^""]+)""";

        /// <summary>
        /// Value used to convert bytes to GB.
        /// </summary>
        public static readonly int BytetoGbConversionValue = 1024;

        /// <summary>
        /// Power exponent used to convert bytes to GB.
        /// </summary>
        public static readonly int BytetoGbConversionPower = 3;

        /// <summary>
        /// Conversion used to convert bytes to GB.
        /// </summary>
        public static readonly double BytetoGbConversion = Math.Pow(BytetoGbConversionValue, BytetoGbConversionPower);

        /// <summary>
        /// Dummy Search service name
        /// </summary>
        public static readonly string DummySearchServiceName = "DummySearchServiceName";

        /// <summary>
        /// dummy search service api
        /// </summary>
        public static readonly string DummySearchServiceApiKey = "DummySearchServiceApiKey";
    }
}
