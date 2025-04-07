// <copyright file="ExternalCourseDataAccessorDigitalContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Storage table based implementation.
    /// </summary>
    public class ExternalCourseDataAccessorDigitalContent : IExternalCourse
    {
        /// <summary>
        /// Instance of external content storage, azure storage table based implementation.
        /// </summary>
        private readonly ExternalContentStorageTableContext externalContentStorageTableContext;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly IExternalCourseContentCache externalCourseCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalCourseDataAccessorDigitalContent" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="externalContentStorageTableContext">The external content storage table context.</param>
        /// <param name="externalCourseCache">The external course cache.</param>
        public ExternalCourseDataAccessorDigitalContent(ILogger<ExternalCourseDataAccessorDigitalContent> logger, ExternalContentStorageTableContext externalContentStorageTableContext, IExternalCourseContentCache externalCourseCache = null)
        {
            this.externalContentStorageTableContext = externalContentStorageTableContext;
            this.externalCourseCache = externalCourseCache ?? new ExternalCourseContentCache(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Get external courses.
        /// </summary>
        /// <param name="contentProviderId">Id of Content Providers.</param>
        /// <param name="pageSize">Number of record in page.</param>
        /// <param name="skip">Number of record to skip.</param>
        /// <returns>
        /// Paginated list of the external courses.
        /// </returns>
        public virtual Task<ExternalDigitalContentPaginatedResponse> GetExternalCoursesAsync(int contentProviderId, int pageSize, int skip)
        {
            List<ExternalContentCourseModel> externalContentCourses = externalCourseCache.Get(contentProviderId);
            if (externalContentCourses == null)
            {
                externalContentCourses = externalContentStorageTableContext.GetContentCoursesByProviderId(contentProviderId);
                externalCourseCache.Set(externalContentCourses, contentProviderId);
            }
            
            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = new ExternalDigitalContentPaginatedResponse();
            externalDigitalContentPaginatedResponse.courseList = externalContentCourses.Skip(skip).Take(pageSize).ToList();
            externalDigitalContentPaginatedResponse.totalCourses = externalContentCourses.Count;
            return Task.FromResult(externalDigitalContentPaginatedResponse);
        }

        /// <summary>
        /// Searches the external courses asynchronous.
        /// </summary>
        /// <param name="contentProviderId">Id of the Content Provider.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="skip">The skip.</param>
        /// <returns>
        /// List of external courses matching search term
        /// </returns>
        public virtual Task<ExternalDigitalContentPaginatedResponse> SearchExternalCoursesAsync(int contentProviderId, string searchTerm, int pageSize, int skip)
        {
            List<ExternalContentCourseModel> externalContentCourses = externalCourseCache.Get(contentProviderId);
            if (externalContentCourses == null)
            {
                externalContentCourses = externalContentStorageTableContext.GetContentCoursesByProviderId(contentProviderId);
                externalCourseCache.Set(externalContentCourses, contentProviderId);
            }

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = new ExternalDigitalContentPaginatedResponse();
            List<ExternalContentCourseModel> externalContentSearchCourses = externalContentCourses.Where(x => x.CourseName.ToLower().Contains(searchTerm.ToLower())).ToList();
            externalDigitalContentPaginatedResponse.courseList = externalContentSearchCourses.Skip(skip).Take(pageSize).ToList();
            externalDigitalContentPaginatedResponse.totalCourses = externalContentSearchCourses.Count;
            return Task.FromResult(externalDigitalContentPaginatedResponse);
        }
    }
}