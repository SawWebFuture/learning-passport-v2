// <copyright file="CacheCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation for ICCourse
    /// </summary>
    public class CacheCourse : ICCourse
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheCourse"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheCourse(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Get an instance of the course 
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Course object</returns>
        public DataAccess.Entities.Course GetCourseMetaData(int courseId)
        {
            string keyName = string.Concat(CacheConstants.CoursesMetaDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, courseId);
            return this.cacheService.Get<DataAccess.Entities.Course>(logger, keyName);
        }

        /// <summary>
        /// Get an instance of the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="course">Course Object</param>
        public void SetCourseMetaData(int courseId, DataAccess.Entities.Course course)
        {
            string keyName = string.Concat(CacheConstants.CoursesMetaDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, courseId);
            this.cacheService.Add(logger, keyName, course);
        }

        /// <summary>
        /// Remove entry for course metadata from cache
        /// </summary>
        /// <param name="courseId">Course Id</param>
        public void RemoveCourseMetaData(int courseId)
        {
            string keyName = string.Concat(CacheConstants.CoursesMetaDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, courseId);
            try
            {
                this.cacheService.Remove(keyName);
            }
            catch (Exception ex)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorCourseMetadataRemovalCache, courseId), ErrorResourceCode.ErrorCourseMetadataRemoval, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }

        /// <summary>
        /// Get all self and auto-enrolled courses with category details
        /// </summary>
        /// <returns>List Common Model which is alphabetically sorted first based on Category name and then course name</returns>
        public List<CommonModel> GetSelfAndAutoEnrolledCourses()
        {
            return this.cacheService.Get<List<CommonModel>>(logger, CacheConstants.LandingPageCoursesKeyName);
        }

        /// <summary>
        /// Set all self and auto-enrolled courses with category details
        /// </summary>
        /// <param name="courseList">Course list</param>
        public void SetSelfAndAutoEnrolledCourses(List<CommonModel> courseList)
        {
            this.cacheService.Add(logger, CacheConstants.LandingPageCoursesKeyName, courseList);
        }

        /// <summary>
        /// Remove all self and auto-enrolled courses with category details from cache
        /// </summary>
        public void RemoveSelfAndAutoEnrolledCourses()
        {
            try
            {
                this.cacheService.Remove(CacheConstants.LandingPageCoursesKeyName);
                this.cacheService.Remove(CacheConstants.AutoEnrollPublishedCourseIds);
                this.cacheService.Remove(CacheConstants.AdminManagedPublishedCourseIds);
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorRemovingSelfEnroledCourseCache, ErrorResourceCode.ErrorSelfEnrollmentCoursesRemoval, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }

        /// <summary>
        /// Delete course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        public void RemoveCourse(int courseId)
        {
            this.RemoveCourseMetaData(courseId);
            this.RemoveSelfAndAutoEnrolledCourses();
        }

        /// <summary>
        /// Gets a list of course ids for auto enrolled and published courses from cache
        /// </summary>
        /// <returns>List of course ids</returns>
        public IEnumerable<int> GetAutoEnrollPublishedCourseIds()
        {
            return this.cacheService.Get<IEnumerable<int>>(logger, CacheConstants.AutoEnrollPublishedCourseIds);
        }

        /// <summary>
        /// Sets the list of auto enrolled and published course ids into the cache
        /// </summary>
        /// <param name="autoEnrollPublishedCourseIds">List of course ids</param>
        public void SetAutoEnrollPublishedCourseIds(IEnumerable<int> autoEnrollPublishedCourseIds)
        {
            this.cacheService.Add(logger, CacheConstants.AutoEnrollPublishedCourseIds, autoEnrollPublishedCourseIds);
        }

        /// <summary>
        /// Gets a list of course ids for admin managed and published courses from cache
        /// </summary>
        /// <returns>List of course ids</returns>
        public IEnumerable<int> GetAdminManagedPublishedCourseIds()
        {
            return this.cacheService.Get<IEnumerable<int>>(logger, CacheConstants.AdminManagedPublishedCourseIds);
        }

        /// <summary>
        /// Sets the list of admin managed and published course ids into the cache
        /// </summary>
        /// <param name="adminManagedPublishedCourseIds">List of course ids</param>
        public void SetAdminManagedPublishedCourseIds(IEnumerable<int> adminManagedPublishedCourseIds)
        {
            this.cacheService.Add(logger, CacheConstants.AdminManagedPublishedCourseIds, adminManagedPublishedCourseIds);
        }

        /// <summary>
        /// Gets child course by language for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <returns>Child course with matching language.</returns>
        public DataAccess.Entities.Course GetChildCourseByLanguage(int parentCourseId, int contentLanguage)
        {
            string keyName = string.Concat(CacheConstants.ChildCoursePrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId, CacheConstants.CacheKeyNameDelimiter, contentLanguage);
            return this.cacheService.Get<DataAccess.Entities.Course>(logger, keyName);
        }

        /// <summary>
        /// Sets child course of a course based on language
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <param name="childCourse">The child course</param>
        public void SetChildCourseByLanguage(int parentCourseId, int contentLanguage, DataAccess.Entities.Course childCourse)
        {
            string childCourseKeyName = string.Concat(CacheConstants.ChildCoursePrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId, CacheConstants.CacheKeyNameDelimiter, contentLanguage);
            this.cacheService.Add(logger, childCourseKeyName, childCourse);
            List<int> courseTranslations = this.GetCachedCourseTranslations(parentCourseId);
            courseTranslations.Add(contentLanguage);
            string courseTranslationListKeyName = string.Concat(CacheConstants.CourseTranslationListPrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId);
            this.cacheService.Remove(courseTranslationListKeyName);
            this.cacheService.Add(logger, courseTranslationListKeyName, courseTranslations);
        }

        /// <summary>
        /// Gets the list of languages for which translations exist for the specific course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <returns>List of languages for which translations exist for the specific course.</returns>
        public List<int> GetCachedCourseTranslations(int parentCourseId)
        {
            string keyName = string.Concat(CacheConstants.CourseTranslationListPrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId);
            return this.cacheService.Get<List<int>>(logger, keyName) ?? new List<int>();
        }

        /// <summary>
        /// delete child courses from cache for a specific course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        public void RemoveCachedCourseTranslations(int parentCourseId)
        {
            List<int> courseTranslations = this.GetCachedCourseTranslations(parentCourseId);
            foreach (int contentLanguage in courseTranslations)
            {
                string childCourseKeyName = string.Concat(CacheConstants.ChildCoursePrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId, CacheConstants.CacheKeyNameDelimiter, contentLanguage);
                this.cacheService.Remove(childCourseKeyName);
            }
            
            string courseTranslationListKeyName = string.Concat(CacheConstants.CourseTranslationListPrefix, CacheConstants.CacheKeyNameDelimiter, parentCourseId);
            this.cacheService.Remove(courseTranslationListKeyName);
        }
    }
}