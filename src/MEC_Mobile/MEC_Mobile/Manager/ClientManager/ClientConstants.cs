// ***********************************************************************
// <copyright file="ClientConstants.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="ClientConstants" />
    /// </summary>
    public class ClientConstants
    {
        /// <summary>
        /// Defines the ClientConfigUserResponse
        /// </summary>
        public enum ClientConfigUserResponse
        {
            /// <summary>
            /// Defines the RELOGIN
            /// </summary>
            RELOGIN,
            /// <summary>
            /// Defines the USER_NOT_REGISTERED
            /// </summary>
            USER_NOT_REGISTERED,
            /// <summary>
            /// Defines the NO_COURSES_FOUND
            /// </summary>
            NO_COURSES_FOUND,
            /// <summary>
            /// Defines the SUCCESS
            /// </summary>
            SUCCESS,
            /// <summary>
            /// Defines the FAILURE
            /// </summary>
            FAILURE,
            /// <summary>
            /// Defines the NETWORK_FAILURE_ERROR
            /// </summary>
            NETWORK_FAILURE_ERROR
        }

        /// <summary>
        /// The CourseResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Course}"/></param>
        public delegate void CourseResponseListener(object sender, ViewEventArgs<Course> list);

        /// <summary>
        /// The LessonResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Lesson}"/></param>
        public delegate void LessonResponseListener(object sender, ViewEventArgs<Lesson> list);

        /// <summary>
        /// The LessonSecondaryContentResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{SecondaryContent}"/></param>
        public delegate void LessonSecondaryContentResponseListener(object sender, ViewEventArgs<SecondaryContent> list);

        /// <summary>
        /// The DownloadLessonsResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Lesson}"/></param>
        public delegate void DownloadLessonsResponseListener(object sender, ViewEventArgs<Lesson> list);

        /// <summary>
        /// The LessonPlayListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        public delegate void LessonPlayListener(object sender, ViewerEventArgs eventArgs);

        /// <summary>
        /// The LessonDownloadListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        public delegate void LessonDownloadListener(object sender, ViewerEventArgs eventArgs);

        /// <summary>
        /// The LessonDownloadProgressListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        public delegate void LessonDownloadProgressListener(object sender, ViewerEventArgs eventArgs);

        /// <summary>
        /// The LessonDeleteListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{String}"/></param>
        public delegate void LessonDeleteListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// The UserProfileDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="user">The user<see cref="ViewEventArgs{IDictionary{string,string}}"/></param>
        public delegate void UserProfileDataListener(object sender, ViewEventArgs<IDictionary<string, string>> user);

        /// <summary>
        /// The CourseMetaDetailsListener
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="courseMetaData">The <see cref="ViewEventArgs{CourseMetaContent}"/> instance containing the event data.</param>
        public delegate void CourseMetaDetailsListener(object sender, ViewEventArgs<CourseMetaContent> courseMetaData);

        /// <summary>
        /// The QuizResponseListener
        /// </summary>
        /// 
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Quiz}"/></param>
        public delegate void QuizResponseListener(object sender, ViewEventArgs<Quiz> list);

        /// <summary>
        /// The QuizQuestionsResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Question}"/></param>
        public delegate void QuizQuestionsResponseListener(object sender, ViewEventArgs<Question> list);

        /// <summary>
        /// The IsUserImageTakenForExamQuiz
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{string}"/></param>
        public delegate void IsUserImageTakenForExamQuiz(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// The JobResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Job}"/></param>
        public delegate void JobResponseListener(object sender, ViewEventArgs<Job> list);

        /// <summary>
        /// The CourseItemsListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{CourseItem}"/></param>
        public delegate void CourseItemsListener(object sender, ViewEventArgs<CourseItem> eventArgs);

        /// <summary>
        /// The DownloadCourseItemResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{CourseItem}"/></param>
        public delegate void DownloadCourseItemResponseListener(object sender, ViewEventArgs<CourseItem> list);

        /// <summary>
        /// The CourseItemDeleteListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{String}"/></param>
        public delegate void CourseItemDeleteListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// The ForumsDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        public delegate void ForumsDataListener(object sender, ViewEventArgs<ForumComment> eventArgs);

        /// <summary>
        /// The SubmitForumsDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        public delegate void SubmitForumsDataListener(object sender, ViewEventArgs<ForumComment> eventArgs);

        /// <summary>
        /// The UnregisteredCourseDataResponseListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="list">The list<see cref="ViewEventArgs{Category}"/></param>
        public delegate void UnregisteredCourseDataResponseListener(object sender, ViewEventArgs<Category> list);

        /// <summary>
        /// The NotificationDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{Notification}"/></param>
        public delegate void NotificationDataListener(object sender, ViewEventArgs<Notification> eventArgs);

        /// <summary>
        /// The NotificationStatusListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="statusArgs">The statusArgs<see cref="ViewStatusArgs"/></param>
        public delegate void NotificationStatusListener(object sender, ViewStatusArgs statusArgs);

        /// <summary>
        /// The AnnouncementDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{Notification}"/></param>
        public delegate void AnnouncementDataListener(object sender, ViewEventArgs<Notification> eventArgs);

        /// <summary>
        /// The AnnouncementStatusListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="statusArgs">The statusArgs<see cref="ViewStatusArgs"/></param>
        public delegate void AnnouncementStatusListener(object sender, ViewStatusArgs statusArgs);

        /// <summary>
        /// The CourseDownloadListener
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="statusArgs">The status arguments.</param>
        public delegate void CourseAddedForDownloadListener(object sender, ViewStatusArgs statusArgs);
    }
}
