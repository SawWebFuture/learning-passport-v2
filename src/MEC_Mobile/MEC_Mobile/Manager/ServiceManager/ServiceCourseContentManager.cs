// ***********************************************************************
// <copyright file="ServiceCourseContentManager.cs" 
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
    /// Defines the <see cref="ServiceCourseContentManager" />
    /// </summary>
    public class ServiceCourseContentManager : IServiceCourseContentManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceCourseContentManager> ServiceCourseContent =
            new Lazy<ServiceCourseContentManager>(() => new ServiceCourseContentManager());

        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceCourseContentManager"/> class from being created.
        /// </summary>
        private ServiceCourseContentManager()
        {
        }

        /// <summary>
        /// The GetAllCourseContent
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="CourseContent"/></returns>
        public async Task<CourseContent> GetAllCourseContent(Course courseObj)
        {
            CourseContent Result = null;
            try
            {
                this.irest = IRestService.Instance;
                Result = (await this.irest.GetCourseContent(courseObj));
            }
            catch (Exception)
            {
                throw;
            }

            return Result;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceCourseContentManager Instance => ServiceCourseContent.Value;
    }
}
