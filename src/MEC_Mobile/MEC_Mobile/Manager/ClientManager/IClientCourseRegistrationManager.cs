// ***********************************************************************
// <copyright file="IClientCourseRegistrationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Interface for managing registration of courses
    /// </summary>
    public interface IClientCourseRegistrationManager
    {
        /// <summary>
        /// Occurs when [view unregistered course data listener].
        /// </summary>
        event ClientConstants.UnregisteredCourseDataResponseListener ViewUnregisteredCourseDataListener;

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        void GetUnregisteredCategoriesData();

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> RegisterCourse(Course courseData);

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);
    }
}
