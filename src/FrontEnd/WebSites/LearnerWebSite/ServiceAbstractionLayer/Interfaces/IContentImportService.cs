// ***********************************************************************
// <copyright file="IContentImportService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for content import service, it include importing content from the externa content providers and bulk upload content using files like json or zip.
    /// </summary>
    public interface IContentImportService
    {
        /// <summary>
        /// Import content
        /// </summary>
        /// <param name="content">Content to be imported as course in given category.</param>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user id</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        public System.Threading.Tasks.Task ImportContentAsync(string content, int categoryId, int userId, string requestBaseUrl);
    }
}
