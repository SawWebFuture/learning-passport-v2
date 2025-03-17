// ***********************************************************************
// <copyright file="IServiceLessonManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IServiceLessonManager" />
    /// </summary>
    public interface IServiceLessonManager
    {
        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetLessonDetails(int Id);

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetAllDownloadedLessons();

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        void SetLessonComplete();

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void DownloadLesson(int Id);

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId);

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Lesson}}"/></returns>
        Task<List<Lesson>> GetAllLessonValidBlobUrl(int courseId);
    }
}
