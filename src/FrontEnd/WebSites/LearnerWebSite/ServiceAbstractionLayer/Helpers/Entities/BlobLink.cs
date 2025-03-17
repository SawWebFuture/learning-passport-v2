// ***********************************************************************
// <copyright file="BlobLink.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    /// <summary>
    /// Blob Link Entity to receive and return response from Valid blob API
    /// </summary>
    public class BlobLink
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BlobLink"/> class.
        /// </summary>
        /// <param name="link">returns the entity</param>
        public BlobLink(string link)
        {
            this.BlobUrl = link;
        }

        /// <summary>
        /// Gets or sets the BlobUrl
        /// </summary>
        public string BlobUrl { get; set; }
    }
}