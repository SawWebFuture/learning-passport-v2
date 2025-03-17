// ***********************************************************************
// <copyright file="DatabaseConstants.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    /// <summary>
    /// Defines the <see cref="DatabaseConstants" />
    /// </summary>
    public class DatabaseConstants
    {
        /// <summary>
        /// Defines the DATABASE_STORAGE_FILE
        /// </summary>
        public const string DATABASE_STORAGE_FILE = "mecmobiledb.db3";

        /// <summary>
        /// Defines the TABLE_COURSE
        /// </summary>
        public const string TABLE_COURSE = "Course";

        /// <summary>
        /// Defines the TABLE_CATEGORY
        /// </summary>
        public const string TABLE_CATEGORY = "Category";

        /// <summary>
        /// Defines the TABLE_CATEGORY_COURSE
        /// </summary>
        public const string TABLE_CATEGORY_COURSE = "CategoryCourse";

        /// <summary>
        /// Defines the TABLE_USER
        /// </summary>
        public const string TABLE_USER = "UserProfileModel";

        /// <summary>
        /// Defines the TABLE_LESSON
        /// </summary>
        public const string TABLE_LESSON = "Lesson";

        /// <summary>
        /// Defines the TABLE_QUIZ
        /// </summary>
        public const string TABLE_QUIZ = "Quiz";

        /// <summary>
        /// Defines the TABLE_QUESTION
        /// </summary>
        public const string TABLE_QUESTION = "Question";

        /// <summary>
        /// Defines the TABLE_JOB
        /// </summary>
        public const string TABLE_JOB = "Job";

        /// <summary>
        /// Defines the TABLE_AnalyticsEventKeyTracker
        /// </summary>
        public const string TABLE_AnalyticsEventKeyTracker = "AnalyticsEventKeyTracker";

        /// <summary>
        /// Defines the TABLE_NOTIFICATION
        /// </summary>
        public const string TABLE_NOTIFICATION = "Notification";

        /// <summary>
        /// Defines the DATABASE_VERSION
        /// </summary>
        public const int DATABASE_VERSION = 10;

        /// <summary>
        /// Defines the TABLE_DOWNLOAD_QUEUE
        /// </summary>
        public const string TABLE_DOWNLOAD_QUEUE = "DownloadQueue";
    }
}
