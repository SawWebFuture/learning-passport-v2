// <copyright file="ExternalCourseDataAccessorMSLearn.cs" company="Microsoft Corporation">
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
    /// API based implemenetation for fetching MS learn content.
    /// </summary>
    public class ExternalCourseDataAccessorMSLearn : IExternalCourse
    {        
        /// <summary>
        /// Instance of DB Course service
        /// </summary>
        private readonly ExternalContentMsLearnAPIContext externalContentMsLearnAPIContext;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly IExternalCourseContentCache externalCourseCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalCourseDataAccessorMSLearn" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="externalContentMsLearnAPIContext">The external content ms learn API context.</param>
        /// <param name="externalCourseCache">The external course cache.</param>
        public ExternalCourseDataAccessorMSLearn(ILogger<ExternalCourseDataAccessorMSLearn> logger, ExternalContentMsLearnAPIContext externalContentMsLearnAPIContext, IExternalCourseContentCache externalCourseCache = null)
        {
            this.externalContentMsLearnAPIContext = externalContentMsLearnAPIContext;
            this.externalCourseCache = externalCourseCache ?? new ExternalCourseContentCache(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Get external courses.
        /// </summary>
        /// <param name="contentProviderId">contentProviderId.</param>
        /// <param name="pageSize">Number of record in page.</param>
        /// <param name="skip">Number of record to skip.</param>
        /// <returns>
        /// Paginated list of the external courses.
        /// </returns>
        public virtual async Task<ExternalDigitalContentPaginatedResponse> GetExternalCoursesAsync(int contentProviderId, int pageSize, int skip)
        {
            List<ExternalContentCourseModel> externalDigitalContentCourseModels = externalCourseCache.Get(contentProviderId);
            if (externalDigitalContentCourseModels == null)
            {
                externalDigitalContentCourseModels = await externalContentMsLearnAPIContext.GetMsLearnContentAsync();
                externalCourseCache.Set(externalDigitalContentCourseModels, contentProviderId);
            }

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = new ExternalDigitalContentPaginatedResponse();
            externalDigitalContentPaginatedResponse.courseList = externalDigitalContentCourseModels.Skip(skip).Take(pageSize).ToList();
            externalDigitalContentPaginatedResponse.totalCourses = externalDigitalContentCourseModels.Count;
            return externalDigitalContentPaginatedResponse;
        }

        /// <summary>
        /// Searches the external courses asynchronous.
        /// </summary>
        /// <param name="contentProviderId">The search term.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="skip">The skip.</param>
        /// <returns>
        /// List of external courses matching search term
        /// </returns>
        public virtual async Task<ExternalDigitalContentPaginatedResponse> SearchExternalCoursesAsync(int contentProviderId, string searchTerm, int pageSize, int skip)
        {
            List<ExternalContentCourseModel> externalDigitalContentCourseModels = externalCourseCache.Get(contentProviderId);
            if (externalDigitalContentCourseModels == null)
            {
                externalDigitalContentCourseModels = await externalContentMsLearnAPIContext.GetMsLearnContentAsync();
                externalCourseCache.Set(externalDigitalContentCourseModels, contentProviderId);
            }
            
            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = new ExternalDigitalContentPaginatedResponse();
            List<ExternalContentCourseModel> externalContentSearchCourses = externalDigitalContentCourseModels.Where(x => x.CourseName.ToLower().Contains(searchTerm.ToLower())).ToList();
            externalDigitalContentPaginatedResponse.courseList = externalContentSearchCourses.Skip(skip).Take(pageSize).ToList();
            externalDigitalContentPaginatedResponse.totalCourses = externalContentSearchCourses.Count;
            return externalDigitalContentPaginatedResponse;
        }
    }
}