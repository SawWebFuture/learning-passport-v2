// ***********************************************************************
// <copyright file="IClientCourseContentManager .cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Interface for IClientCourseContentManager
    /// </summary>
    public interface IClientCourseContentManager
    {
        /// <summary>
        /// Occurs when [view course items listener].
        /// </summary>
        event ClientConstants.CourseItemsListener ViewCourseItemsListener;

        /// <summary>
        /// Occurs when [view download course item listener].
        /// </summary>
        event ClientConstants.DownloadCourseItemResponseListener ViewDownloadCourseItemListener;

        /// <summary>
        /// Gets the content of the course.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        void GetCourseContent(Course courseObj);

        /// <summary>
        /// Gets the messages.
        /// </summary>
        void GetMessages();

        /// <summary>
        /// Sends the message.
        /// </summary>
        void SendMessage();

        /// <summary>
        /// Receives the messages.
        /// </summary>
        void ReceiveMessages();

        /// <summary>
        /// Gets the downloaded course item lessons.
        /// </summary>
        void GetDownloadedCourseItemLessons();

        /// <summary>
        /// Deletes the downloaded course items.
        /// </summary>
        /// <param name="courseItem">The course item.</param>
        void DeleteDownloadedCourseItems(CourseItem courseItem);

        /// <summary>
        /// Sets the course item details.
        /// </summary>
        /// <param name="insertList">The insert list.</param>
        /// <param name="updateList">The update list.</param>
        /// <param name="deleteList">The delete list.</param>
        /// <param name="courseObj">The course object.</param>
        void SetCourseItemDetails(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj);

        /// <summary>
        /// Synchronizes the offline lesson and quiz.
        /// </summary>
        /// <returns></returns>
        Task<Status> SyncOfflineLessonAndQuiz();

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);
    }
}
