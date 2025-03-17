// ***********************************************************************
// <copyright file="ApiConstants.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// This class contains API constants used across the app.
    /// </summary>
    internal class ApiConstants
    {
        /// <summary>
        /// The job apply URL
        /// </summary>
        public const string JobApplyUrl = "v2/basicJobApplications";

        /// <summary>
        /// The course URI
        /// </summary>
        public const string CourseUri = "v1/Courses";

        /// <summary>
        /// The course URI v2
        /// </summary>
        public const string CourseUriV2 = "v2/Courses";

        /// <summary>
        /// The lesson URI
        /// </summary>
        public const string LessonUri = "v1/lessons";

        /// <summary>
        /// The get profile data URI
        /// </summary>
        public const string ProfileUri = "v1/Profile";

        /// <summary>
        /// The profile URI v2
        /// </summary>
        public const string ProfileUriV2 = "v2/Profile";

        /// <summary>
        /// The update profile picture URI
        /// </summary>
        public const string UpdateProfilePictureUri = ProfileUri + "/Picture";

        /// <summary>
        /// The quiz URI
        /// </summary>
        public const string QuizUri = "v1/quizzes";

        /// <summary>
        /// The update course module URI
        /// </summary>
        public const string UpdateCourseModuleUri = CourseUri + "/Status";

        /// <summary>
        /// The page view event analytics API. TODO: This constant is not being used currently but, it may be used in future.
        /// </summary>
        public const string PageViewEventAnalyticsApi = "ActivityAndUsage/SubmitActivityAndUsageData";

        /// <summary>
        /// The notifications URL
        /// </summary>
        public const string NotificationsUrl = "v1/notifications";

        /// <summary>
        /// The RefreshToken URI
        /// </summary>
        public const string RefreshTokenUri = "v1/ExternalAuthToken/RefreshToken";

        /// <summary>
        /// The base URL
        /// </summary>
        public static string BaseUrl = DeploymentConstants.BaseUrl;

        /// <summary>
        /// The API URL
        /// </summary>
        public static string ApiUrl = BaseUrl + "/api";

        /// <summary>
        /// The search API
        /// </summary>
        public const string SearchApi = "v1/content";
    }
}
