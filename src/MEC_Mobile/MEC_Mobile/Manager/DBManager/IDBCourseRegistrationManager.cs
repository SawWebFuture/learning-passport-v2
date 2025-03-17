// ***********************************************************************
// <copyright file="IDBCourseRegistrationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBCourseRegistrationManager" />
    /// </summary>
    public interface IDBCourseRegistrationManager
    {
        /// <summary>
        /// Gets all un registered courses.
        /// </summary>
        /// <param name="registrationStatus">The registrationStatus<see cref="EnumHelper.CourseRegistrationStatus"/></param>
        /// <returns></returns>
        List<Category> GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus registrationStatus);

        /// <summary>
        /// The SetAllUnRegisteredCategories
        /// </summary>
        void SetAllUnRegisteredCategories();

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        void RegisterCourse(Course courseData);
    }
}
