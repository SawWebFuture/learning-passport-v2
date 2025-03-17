// <copyright file="PaginationEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Pagination Data for Next Page based APIs
    /// </summary>
    public class PaginationEntity
    {
        /// <summary>
        /// Gets or sets the URL for the API endpoint to get next page data
        /// </summary>
        public string NextPageLink { get; set; }
    }
}