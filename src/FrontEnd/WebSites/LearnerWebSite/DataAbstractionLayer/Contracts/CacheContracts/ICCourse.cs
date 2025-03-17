// ***********************************************************************
// <copyright file="ICCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICCourse
    /// </summary>
    public interface ICCourse
    {
        /// <summary>
        /// Get a Course's metadata
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Course object</returns>
        DataAccess.Entities.Course GetCourseMetaData(int courseId);

        /// <summary>
        /// Set a Course's metadata
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="course">Course Object</param>
        void SetCourseMetaData(int courseId, DataAccess.Entities.Course course);

        /// <summary>
        /// Remove a Course's metadata from cache
        /// </summary>
        /// <param name="courseId">Course Id</param>
        void RemoveCourseMetaData(int courseId);

        /// <summary>
        /// Get all self and auto-enrolled courses with category details
        /// </summary>
        /// <returns>List Common Model which is alphabetically sorted first based on Category name and then course name</returns>
        List<CommonModel> GetSelfAndAutoEnrolledCourses();

        /// <summary>
        /// Insert all self and auto-enrolled courses with category details into cache
        /// </summary>
        /// <param name="courses">List of course Objects</param>
        void SetSelfAndAutoEnrolledCourses(List<CommonModel> courses);

        /// <summary>
        /// Remove all self and auto-enrolled courses with category details
        /// </summary>
        void RemoveSelfAndAutoEnrolledCourses();

        /// <summary>
        /// Remove the course from cache
        /// </summary>
        /// <param name="courseId">Course Id</param>
        void RemoveCourse(int courseId);

        /// <summary>
        /// Gets a list of course ids for auto enrolled and published courses from cache
        /// </summary>
        /// <returns>List of course ids</returns>
        IEnumerable<int> GetAutoEnrollPublishedCourseIds();

        /// <summary>
        /// Sets the list of auto enrolled and published course ids into the cache
        /// </summary>
        /// <param name="autoEnrollPublishedCourseIds">List of course ids</param>
        void SetAutoEnrollPublishedCourseIds(IEnumerable<int> autoEnrollPublishedCourseIds);

        /// <summary>
        /// Gets a list of course ids for admin managed and published courses from cache
        /// </summary>
        /// <returns>List of course ids</returns>
        IEnumerable<int> GetAdminManagedPublishedCourseIds();

        /// <summary>
        /// Sets the list of admin managed and published course ids into the cache
        /// </summary>
        /// <param name="adminManagedPublishedCourseIds">List of course ids</param>
        void SetAdminManagedPublishedCourseIds(IEnumerable<int> adminManagedPublishedCourseIds);

        /// <summary>
        /// Gets child course by language for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <returns>Child course with matching language.</returns>
        DataAccess.Entities.Course GetChildCourseByLanguage(int parentCourseId, int contentLanguage);

        /// <summary>
        /// Sets child course of a course based on language
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <param name="childCourse">The child course</param>
        void SetChildCourseByLanguage(int parentCourseId, int contentLanguage, DataAccess.Entities.Course childCourse);

        /// <summary>
        /// delete child course by language for a specific course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        void RemoveCachedCourseTranslations(int parentCourseId);

        /// <summary>
        /// Gets the list of language numbers for which translations exist for the specific course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <returns>List of languages for which translations exist for the specific course.</returns>
        List<int> GetCachedCourseTranslations(int parentCourseId);
    }
}
