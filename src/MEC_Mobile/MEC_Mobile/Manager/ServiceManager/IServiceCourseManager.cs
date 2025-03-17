// ***********************************************************************
// <copyright file="IServiceCourseManager.cs" 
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
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;

    /// <summary>
    /// Defines the <see cref="IServiceCourseManager" />
    /// </summary>
    public interface IServiceCourseManager
    {
        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        Task<List<Course>> GetAllCourses();

        /// <summary>
        /// The GetRegisteredCategoriesData
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        Task<List<Category>> GetRegisteredCategoriesData();

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Response model object with required results</returns>
        Task<CKBSearchResponse> GetCKBSearchResults(string searchString);

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseModuleResponseList}"/></returns>
        Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList list);

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        void GetCourseDetails();

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        void SetCourseComplete();

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetVideoLessonCourseToken(int courseId);

        /// <summary>Gets the course meta data asynchronous.</summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        Task<CourseMetaContent> GetCourseMetaDataAsync(int courseId);
    }
}
