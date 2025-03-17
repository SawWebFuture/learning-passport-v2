// ***********************************************************************
// <copyright file="DBCourseRegistrationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="DBCourseRegistrationManager" />
    /// </summary>
    public class DBCourseRegistrationManager : IDBCourseRegistrationManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBCourseRegistrationManager> DBCourseRegistration =
            new Lazy<DBCourseRegistrationManager>(() => new DBCourseRegistrationManager());

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBConfigurationManager ";

        /// <summary>
        /// Prevents a default instance of the <see cref="DBCourseRegistrationManager"/> class from being created.
        /// </summary>
        private DBCourseRegistrationManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBCourseRegistrationManager Instance => DBCourseRegistration.Value;

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        /// <param name="registrationStatus">The registrationStatus<see cref="EnumHelper.CourseRegistrationStatus"/></param>
        /// <returns></returns>
        public List<Category> GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus registrationStatus)
        {
            List<Category> allUnRegisteredCoursesList = new List<Category>();
            try
            {
                allUnRegisteredCoursesList.AddRange(this.dbAccessLayer.GetCategoriesByRegistrationStatus(registrationStatus));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllUnRegisteredCourses " + ex.Message);
                throw;
            }
            return allUnRegisteredCoursesList;
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        public void RegisterCourse(Course courseData)
        {
            try
            {
                DBCourseManager.Instance.UpdateCourseDetails(courseData);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllUnRegisteredCourses " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The SetAllUnRegisteredCategories
        /// </summary>
        public void SetAllUnRegisteredCategories()
        {
        }
    }
}
