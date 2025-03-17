// ***********************************************************************
// <copyright file="ServiceLessonManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="ServiceLessonManager" />
    /// </summary>
    internal class ServiceLessonManager : IServiceLessonManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceLessonManager> ServiceLesson =
            new Lazy<ServiceLessonManager>(() => new ServiceLessonManager());

        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceLessonManager"/> class from being created.
        /// </summary>
        private ServiceLessonManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceLessonManager Instance => ServiceLesson.Value;

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        public void DownloadLesson(int Id)
        {
        }

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllDownloadedLessons()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The GetAllCourseItems
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="Task{List{CourseItem}}"/></returns>
        public async Task<List<CourseItem>> GetAllCourseItems(Course courseObj)
        {
            List<CourseItem> Result = new List<CourseItem>();
            try
            {
                this.irest = IRestService.Instance;
                Result.AddRange((await this.irest.GetCourseContent(courseObj)).CourseItems);
            }
            catch (Exception)
            {
                throw;
            }

            return Result;
        }

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonDetails(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        public void SetLessonComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId)
        {
            string Result = string.Empty;
            try
            {
                this.irest = IRestService.Instance;
                Result = await this.irest.GetValidBlobUrl(lessonBlobUrl, lessonId);
            }
            catch (Exception)
            {
                throw;
            }

            return Result;
        }

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Lesson}}"/></returns>
        public async Task<List<Lesson>> GetAllLessonValidBlobUrl(int courseId)
        {
            List<Lesson> Result = new List<Lesson>();
            try
            {
                this.irest = IRestService.Instance;
                Result.AddRange(await this.irest.GetAllLessonValidBlobUrl(courseId));
            }
            catch (Exception)
            {
                throw;
            }

            return Result;
        }
    }
}
