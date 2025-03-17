// ***********************************************************************
// <copyright file="IClientCourseManager.cs" 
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
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;

    /// <summary>
    /// Defines the <see cref="IClientCourseManager" />
    /// </summary>
    public interface IClientCourseManager
    {
        /// <summary>
        /// Defines the ViewCourseListener
        /// </summary>
        event ClientConstants.CourseResponseListener ViewCourseListener;

        /// <summary>
        /// The GetUserStatus
        /// </summary>
        /// <returns>The <see cref="Task{ClientConstants.ClientConfigUserResponse}"/></returns>
        Task<ClientConstants.ClientConfigUserResponse> GetUserStatus();

        /// <summary>
        /// The GetRegisteredCourses
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> GetRegisteredCourses();

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetails(int Id);

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        void SetLoginObjectType(IClientLoginManager loginObject);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Model.Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(Model.Course course, int OrganizationValue);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Model.Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(List<Model.Course> courses, int OrganizationValue);

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseCompletionPercentageResponse}"/></returns>
        Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list);

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        void UpdateCourseToken(int courseId, string token, double timestamp);

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <returns>The <see cref="Task"/></returns>
        Task GetVideoLessonCourseToken(Course course);

        /// <summary>
        /// Gets search results for specified search term.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Model object with required results</returns>
        /// <returns>Response model object with required results</returns>
        Task<CKBSearchResponse> GetCKBSearchResults(string searchString);

        /// <summary>
        /// The GetRegisteredLocalCourses
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> GetRegisteredLocalCourses();

        /// <summary>
        /// Gets the course meta data asynchronous.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        Task<CourseMetaContent> GetCourseMetaDataAsync(int courseId);

        /// <summary>
        /// Gets the course list from database.
        /// </summary>
        /// <returns>course list</returns>
        List<Course> GetAllCoursesFromDB();

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        int CheckShouldAllowDownloadCourseFromDB();

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        bool AddCourseToDownloadQueue(int courseId);

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course);
    }
}
