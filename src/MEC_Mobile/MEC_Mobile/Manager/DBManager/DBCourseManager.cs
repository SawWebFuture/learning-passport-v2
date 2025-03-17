// ***********************************************************************
// <copyright file="DBCourseManager.cs" 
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
    using System.Linq;
    using MEC_Mobile.Model;
    
    /// <summary>
    /// Defines the <see cref="DBCourseManager" />
    /// </summary>
    internal class DBCourseManager : IDBCourseManager
    {
        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBConfigurationManager ";

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBCourseManager> DBCourse =
            new Lazy<DBCourseManager>(() => new DBCourseManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBCourseManager"/> class from being created.
        /// </summary>
        private DBCourseManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBCourseManager Instance => DBCourse.Value;

        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        public List<Course> GetAllCourses()
        {
            List<Course> allCoursesList = null;
            try
            {
                allCoursesList = (this.dbAccessLayer.GetAllCoursesFromOrganizations());
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllCourses " + ex.Message);
                throw;
            }
            return allCoursesList;
        }

        /// <summary>
        /// The DeleteCourses
        /// </summary>
        /// <param name="deleteList">The deleteList<see cref="List{Course}"/></param>
        public void DeleteCourses(List<Course> deleteList)
        {
            try
            {
                this.dbAccessLayer.delete(DatabaseConstants.TABLE_COURSE, deleteList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteCourses " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetails(int Id)
        {
            Course course = null;
            List<Course> courseList = this.dbAccessLayer.GetCourseDataById(Id);
            if (courseList != null && courseList.Count > 0)
            {
                course = courseList.ElementAt(0);
            }
            return course;
        }

        /// <summary>
        /// The GetCourseDetailsByPrimaryKey
        /// </summary>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetailsByPrimaryKey(int _courseId)
        {
            Course course = null;
            List<Course> courseList = this.dbAccessLayer.GetCourseDataByPrimaryKey(_courseId);
            if (courseList != null && courseList.Count > 0)
            {
                course = courseList.ElementAt(0);
            }
            return course;
        }

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        public void SetCourseComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        public void DownloadCourse()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(Course course, int OrganizationValue)
        {
            if (OrganizationValue <= 0)
            {
                throw new ErrorManager.DBManagerError("Missing Organization Id");
            }
            try
            {
                this.dbAccessLayer.insertCourseWithChildren(course, OrganizationValue);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetCourseDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(List<Course> courses, int OrganizationValue)
        {
            if (OrganizationValue <= 0)
            {
                throw new ErrorManager.DBManagerError("Missing Organization Id");
            }
            try
            {
                this.dbAccessLayer.insertCourseWithChildren(courses, OrganizationValue);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetCourseDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        public void UpdateCourseToken(int courseId, string token, double timestamp)
        {
            if (courseId <= 0)
            {
                throw new ErrorManager.DBManagerError("Missing course Id");
            }
            try
            {
                this.dbAccessLayer.UpdateCourseVideoLessonToken(courseId, token, timestamp);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateCourseTokenByPrimaryKey " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Sets the category course details.
        /// </summary>
        /// <param name="categoryCourseList">The category course list.</param>
        /// <param name="categoryId">The category identifier.</param>
        public void SetCategoryCourseDetails(List<CategoryCourse> categoryCourseList, int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ErrorManager.DBManagerError("Missing Category Id");
            }
            try
            {
                // dbAccessLayer.InsertCategoryCoursesWithChildren(categoryCourseList, categoryId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetCategoryCourseDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Set Learning Flow Type
        /// </summary>
        /// <param name="courseObj">The course identifier.</param>
        public void SetLearningFlowType(Course courseObj)
        {
            this.dbAccessLayer.SetLearningFlowType(courseObj);
        }

        /// <summary>
        /// Gets the course details by category.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public Course GetCourseDetailsByCategory(int courseId)
        {
            Course course = null;
            List<Course> courseList = this.dbAccessLayer.GetCourseDetailsByCategory(courseId);
            if (courseList != null && courseList.Count > 0)
            {
                course = courseList.ElementAt(0);
            }
            return course;
        }

        /// <summary>
        /// The UpdateCourseDetails
        /// </summary>
        /// <param name="courseData">The courseData<see cref="Course"/></param>
        public void UpdateCourseDetails(Course courseData)
        {
            try
            {
                List<Course> courseList = new List<Course>
                {
                    courseData
                };
                this.dbAccessLayer.update(DatabaseConstants.TABLE_COURSE, courseList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateCourseDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The UpdateCourseCertificate
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void UpdateCourseCertificate(Course courseObj)
        {
            try
            {
                this.dbAccessLayer.UpdateCourseCertificate(courseObj);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateCourseCertificate " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        public int CheckShouldAllowDownloadCourseFromDB()
        {
            try
            {
                return this.dbAccessLayer.CheckShouldAllowDownloadCourseFromDB();
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error CheckShouldAllowDownloadCourseFromDB " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public bool AddCourseToDownloadQueue(int courseId)
        {
            try
            {
                return this.dbAccessLayer.AddCourseToDownloadQueue(courseId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error AddCourseToDownloadQueue " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        public bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course)
        {
            try
            {
                return this.dbAccessLayer.RemoveCourseEntryFromDownloadQueue(course);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error RemoveCourseEntryFromDownloadQueue " + ex.Message);
                throw;
            }
        }
    }
}
