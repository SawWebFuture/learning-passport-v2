// ***********************************************************************
// <copyright file="ServiceCourseRegistrationManager.cs" 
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
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ServiceCourseRegistrationManager" />
    /// </summary>
    public class ServiceCourseRegistrationManager : IServiceCourseRegistrationManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceCourseRegistrationManager> ServiceCourseRegistration =
            new Lazy<ServiceCourseRegistrationManager>(() => new ServiceCourseRegistrationManager());

        /// <summary>
        /// The irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceCourseRegistrationManager"/> class from being created.
        /// </summary>
        private ServiceCourseRegistrationManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceCourseRegistrationManager Instance => ServiceCourseRegistration.Value;

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Category>> GetAllUnRegisteredCourses()
        {
            List<Category> unRegisteredCategoryList = null;
            try
            {
                this.irest = IRestService.Instance;
                unRegisteredCategoryList = await this.irest.GetUnRegisteredCourses();
            }
            catch (Exception)
            {
                throw;
            }
            return unRegisteredCategoryList;
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> RegisterCourse(Course courseData)
        {
            try
            {
                this.irest = IRestService.Instance;
                Status status = await this.irest.RegisterCourse(courseData);
                return status;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
