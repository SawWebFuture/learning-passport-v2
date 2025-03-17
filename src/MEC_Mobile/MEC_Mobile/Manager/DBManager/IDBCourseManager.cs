// ***********************************************************************
// <copyright file="IDBCourseManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBCourseManager" />
    /// </summary>
    public interface IDBCourseManager
    {
        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        List<Course> GetAllCourses();

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetails(int Id);

        /// <summary>
        /// The GetCourseDetailsByCategory
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetailsByCategory(int courseId);

        /// <summary>
        /// The SetLearningFlowType
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        void SetLearningFlowType(Course courseObj);

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        void SetCourseComplete();

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(Course course, int OrganizationValue);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Model.Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(List<Model.Course> courses, int OrganizationValue);

        /// <summary>
        /// The SetCategoryCourseDetails
        /// </summary>
        /// <param name="categoryCourseList">The categoryCourseList<see cref="List{CategoryCourse}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCategoryCourseDetails(List<CategoryCourse> categoryCourseList, int OrganizationValue);

        /// <summary>
        /// The DeleteCourses
        /// </summary>
        /// <param name="deleteList">The deleteList<see cref="List{Course}"/></param>
        void DeleteCourses(List<Course> deleteList);

        /// <summary>
        /// The GetCourseDetailsByPrimaryKey
        /// </summary>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetailsByPrimaryKey(int _courseId);

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        void UpdateCourseToken(int courseId, string token, double timestamp);

        /// <summary>
        /// The UpdateCourseDetails
        /// </summary>
        /// <param name="courseData">The courseData<see cref="Course"/></param>
        void UpdateCourseDetails(Course courseData);

        /// <summary>
        /// The UpdateCourseCertificate
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        void UpdateCourseCertificate(Course courseObj);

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
