// ***********************************************************************
// <copyright file="RequestData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class RequestData
    /// </summary>
    public class RequestData
    {
        /// <summary>
        /// Gets or sets the Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the HTTP method
        /// </summary>
        public string HttpMethod { get; set; }

        /// <summary>
        /// Gets or sets the Url referrer
        /// </summary>
        public string UrlReferrer { get; set; }

        /// <summary>
        /// Gets or sets the User agent
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// Gets or sets the user Id hash
        /// </summary>
        public string UserIdHash { get; set; }
    }
}
