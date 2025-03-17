//-------------------------------------------------------------------------------------
// <copyright file="ContentUrls.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Model object containing URLs relevant to some generic content
    /// </summary>
    public class ContentUrls
    {
        /// <summary>
        /// Gets or sets the Url.
        /// </summary>
        /// <value>The Url.</value>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the Download Url.
        /// </summary>
        /// <value>The Download Url.</value>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets the Thumbnail Url.
        /// </summary>
        /// <value>The Thumbnail Url.</value>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the additional information for the lesson 
        /// [currently, its only present for scorm. It is the information about lesson's hierarchy.]
        /// </summary>
        /// <value>The nested lessons.</value>
        public string AdditionalInfo { get; set; }

        /// <summary>
        /// Blob storage URL of the source video
        /// </summary>
        public string OriginalMediaBlobUrl { get; set; }
    }
}