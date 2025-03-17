// ***********************************************************************
// <copyright file="IClientLessonManager.cs" 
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
    /// Interface for IClientLessonManager
    /// </summary>
    public interface IClientLessonManager
    {
        /// <summary>
        /// Occurs when [view lesson listener].
        /// </summary>
        event ClientConstants.LessonResponseListener ViewLessonListener;

        /// <summary>
        /// Occurs when [view secondary content listener].
        /// </summary>
        event ClientConstants.LessonSecondaryContentResponseListener ViewSecondaryContentListener;

        /// <summary>
        /// Occurs when [view download lessons listener].
        /// </summary>
        event ClientConstants.DownloadLessonsResponseListener ViewDownloadLessonsListener;

        /// <summary>
        /// Occurs when [view play listener].
        /// </summary>
        event ClientConstants.LessonPlayListener ViewPlayListener;

        /// <summary>
        /// Occurs when [view download listener].
        /// </summary>
        event ClientConstants.LessonDownloadListener ViewDownloadListener;

        /// <summary>
        /// Occurs when [view download progress listener].
        /// </summary>
        event ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener;

        /// <summary>
        /// Occurs when [view delete downloaded lesson listener].
        /// </summary>
        event ClientConstants.LessonDeleteListener ViewDeleteDownloadedLessonListener;

        /// <summary>
        /// Gets the secondary content of lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        void GetSecondaryContentOfLesson(int lessonId);

        /// <summary>
        /// Sets the secondary content details.
        /// </summary>
        /// <param name="secondaryContentList">The secondary content list.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId);

        /// <summary>
        /// Gets all downloaded lessons.
        /// </summary>
        void GetAllDownloadedLessons();

        /// <summary>
        /// Sets the lesson complete.
        /// </summary>
        void SetLessonComplete();

        /// <summary>
        /// Sets the lesson details.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        void SetLessonDetails(Model.Lesson lesson, int lessonId);

        /// <summary>
        /// Sets the lesson details.
        /// </summary>
        /// <param name="lessonList">The lesson list.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        void SetLessonDetails(List<Model.Lesson> lessonList, int lessonId);

        /// <summary>
        /// Downloads the lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <returns> The <see cref="Bool" /></returns>
        bool DownloadLesson(Model.Lesson lesson, int courseId, string lessonName);

        /// <summary>
        /// Opens the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <returns> The <see cref="Bool" /></returns>
        bool OpenLesson(int lessonId, string lessonUrl, string lessonName);

        /// <summary>
        /// Deletes the downloaded lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        void DeleteDownloadedLesson(Lesson lesson);

        /// <summary>
        /// Determines whether [is lesson downloading] [the specified lesson identifier].
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>The <see cref="bool"/></returns>
        bool IsLessonDownloading(int lessonId);

        /// <summary>
        /// Adds to downloading cache.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        void AddToDownloadingCache(int lessonId);

        /// <summary>
        /// Removes from downloading cache.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        void RemoveFromDownloadingCache(int lessonId);

        /// <summary>
        /// Deletes the local file.
        /// </summary>
        /// <param name="localFilePath">The local file path.</param>
        void DeleteLocalFile(string localFilePath);

        /// <summary>
        /// Gets the valid BLOB URL.
        /// </summary>
        /// <param name="lessonBlobUrl">The lesson BLOB URL.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns> The <see cref="Task{string}" /></returns>
        Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId);

        /// <summary>
        /// Opens the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="courseDBPrimaryKey">The course database primary key.</param>
        /// <returns>The <see cref="Task{Bool}" /></returns>
        Task<bool> OpenLesson(int lessonId, string lessonUrl, string lessonName, int courseDBPrimaryKey);

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);

        /// <summary>
        /// Pushes the lesson status.
        /// </summary>
        /// <param name="lessonList">The lesson list.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> PushLessonStatus(List<CourseItem> lessonList);

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>The <see cref="string" /></returns>
        string GetLessonName(int lessonId);
    }
}
