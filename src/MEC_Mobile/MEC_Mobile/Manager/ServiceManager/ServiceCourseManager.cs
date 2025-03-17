// ***********************************************************************
// <copyright file="ServiceCourseManager.cs" 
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
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;

    /// <summary>
    /// Defines the <see cref="ServiceCourseManager" />
    /// </summary>
    internal class ServiceCourseManager : IServiceCourseManager
    {
        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceCourseManager> ServiceCourse =
            new Lazy<ServiceCourseManager>(() => new ServiceCourseManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceCourseManager"/> class from being created.
        /// </summary>
        private ServiceCourseManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceCourseManager Instance => ServiceCourse.Value;

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void IServiceCourseManager.DownloadCourse()
        {
            return;
        }

        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        public async Task<List<Course>> GetAllCourses()
        {
            List<Course> courseList = null;

            //// Return only user's courses
            try
            {
                this.irest = IRestService.Instance;
                courseList = await this.irest.GetUserCourses();
            }
            catch (Exception)
            {
                throw;
            }
            /**
             * Returns courses from all organization
             */
            return courseList;
        }

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        public void GetCourseDetails()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        public void SetCourseComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseModuleResponseList}"/></returns>
        public async Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList list)
        {
            try
            {
                this.irest = IRestService.Instance;
                CourseModuleResponseList result = await this.irest.UpdateCourseModuleStatus(list);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetVideoLessonCourseToken(int courseId)
        {
            try
            {
                this.irest = IRestService.Instance;
                string result = await this.irest.GetCourseVideoLessonSecureToken(courseId);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The GetRegisteredCategoriesData
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        public async Task<List<Category>> GetRegisteredCategoriesData()
        {
            List<Category> categoryList = null;
            try
            {
                this.irest = IRestService.Instance;
                categoryList = await this.irest.GetRegisteredCategoriesData();
                return categoryList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the course meta data asynchronous.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        public async Task<CourseMetaContent> GetCourseMetaDataAsync(int courseId)
        {
            CourseMetaContent courseMetaData = null;
            try
            {
                this.irest = IRestService.Instance;
                courseMetaData = await this.irest.GetCourseMetaContent(courseId);
            }
            catch (Exception)
            {
                throw;
            }

            return courseMetaData;
        }

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Response model object with required results</returns>
        public async Task<CKBSearchResponse> GetCKBSearchResults(string searchString)
        {
            CKBSearchResponse searchResults = null;
            try
            {
                this.irest = IRestService.Instance;
                searchResults = await this.irest.GetCKBSearchResults(searchString);
                return searchResults;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
