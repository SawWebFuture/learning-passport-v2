// ***********************************************************************
// <copyright file="IServiceCourseRegistrationManager.cs" 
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
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IServiceCourseRegistrationManager" />
    /// </summary>
    public interface IServiceCourseRegistrationManager
    {
        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        Task<List<Category>> GetAllUnRegisteredCourses();

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> RegisterCourse(Course courseData);
    }
}
