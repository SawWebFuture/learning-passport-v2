// ***********************************************************************
// <copyright file="ExternalContentService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class ExternalContentService
    /// </summary>
    /// <seealso cref="IExternalContentService" />
    public class ExternalContentService : IExternalContentService
    {
        /// <summary>
        /// External content storage table context, it will help service to interact with azure storage table.
        /// </summary>
        private ExternalContentStorageTableContext externalContentStorageTableContext;

        /// <summary>
        /// External course instace to fetch external courses from Microsoft learn.
        /// </summary>
        private ExternalCourseDataAccessorMSLearn externalCourseMsLearn;

        /// <summary>
        /// External course instace to fetch external courses from Microsoft digital content.
        /// </summary>
        private ExternalCourseDataAccessorDigitalContent externalCourseMsDigitalContent;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentService"/> class.
        /// </summary>
        /// <param name="externalContentStorageTableContext">administrator service object by DI</param>
        /// <param name="externalCourseMsLearn">External course instance to fetch external courses from Microsoft learn.</param>
        /// <param name="externalCourseMsDigitalContent">External instance to fetch external courses from Microsoft digital content.</param>
        public ExternalContentService(ExternalContentStorageTableContext externalContentStorageTableContext, ExternalCourseDataAccessorMSLearn externalCourseMsLearn, ExternalCourseDataAccessorDigitalContent externalCourseMsDigitalContent)
        {
            this.externalContentStorageTableContext = externalContentStorageTableContext;
            this.externalCourseMsLearn = externalCourseMsLearn;
            this.externalCourseMsDigitalContent = externalCourseMsDigitalContent;
        }

        /// <summary>
        /// Get list of all content providers.
        /// </summary>
        /// <returns>Returns list of content providers.</returns>
        [ExcludeFromCodeCoverage]
        public List<ContentProviderModel> GetContentProviders()
        {
            return externalContentStorageTableContext.GetAllExternalContentProviders();
        }

        /// <summary>
        /// Get course content by content provider Id.
        /// </summary>
        /// <param name="contentProviderId">Content provider Id.</param>
        /// <param name="pageSize">Number of records.</param>
        /// <param name="skip">Number of records to be skipped.</param>
        /// <returns>Returns list of external courses.</returns>
        public Task<ExternalDigitalContentPaginatedResponse> GetExternalContentProvidersAsync(int contentProviderId, int pageSize, int skip)
        {
            if (contentProviderId == (int)ContentProvider.MicrosoftDigitalContent)
            {
                return externalCourseMsDigitalContent.GetExternalCoursesAsync(pageSize, skip);
            }
            else if (contentProviderId == (int)ContentProvider.MSLearn)
            {
                return externalCourseMsLearn.GetExternalCoursesAsync(pageSize, skip);
            }

            return Task.FromResult<ExternalDigitalContentPaginatedResponse>(null);
        }

        /// <summary>
        /// Searches the external content providers asynchronous.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="contentProviderId">The content provider identifier.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="skip">The skip.</param>
        /// <returns>
        /// List of external courses matching search term.
        /// </returns>
        public Task<ExternalDigitalContentPaginatedResponse> SearchExternalContentProvidersAsync(string searchTerm, int contentProviderId, int pageSize, int skip)
        {
            if (contentProviderId == (int)ContentProvider.MicrosoftDigitalContent)
            {
                return externalCourseMsDigitalContent.SearchExternalCoursesAsync(searchTerm, pageSize, skip);
            }
            else if (contentProviderId == (int)ContentProvider.MSLearn)
            {
                return externalCourseMsLearn.SearchExternalCoursesAsync(searchTerm, pageSize, skip);
            }

            return Task.FromResult<ExternalDigitalContentPaginatedResponse>(null);
        }
    }
}