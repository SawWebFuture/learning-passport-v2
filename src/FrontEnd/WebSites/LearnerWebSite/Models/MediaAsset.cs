// ***********************************************************************
// <copyright file="MediaAsset.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Contain all the MediaAssets created while uploading media files
    /// </summary>
    public class MediaAsset
    {
        /// <summary>
        /// Gets or sets the ThumbnailAssetName.
        /// </summary>
        /// <value>
        /// The ThumbnailAssetName.
        /// </value>
        public string ThumbnailAssetName { get; set; }

        /// <summary>
        /// Gets or sets the InputMediaAssetName.
        /// </summary>
        /// <value>
        /// The InputMediaAssetName.
        /// </value>
        public string InputMediaAssetName { get; set; }

        /// <summary>
        /// Gets or sets the OutputMediaAssetName.
        /// </summary>
        /// <value>
        /// The OutputMediaAssetName.
        /// </value>
        public string OutputMediaAssetName { get; set; }
    }
}