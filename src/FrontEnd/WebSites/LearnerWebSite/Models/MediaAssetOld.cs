// ***********************************************************************
// <copyright file="MediaAssetOld.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Contain all the MediaAssets created while uploading a video
    /// </summary>
    public class MediaAssetOld
    {
        /// <summary>
        /// Gets or sets the ThumbnailAssetID.
        /// </summary>
        /// <value>
        /// The ThumbnailAssetID.
        /// </value>
        public string ThumbnailAssetID { get; set; }

        /// <summary>
        /// Gets or sets the ActualMediaAssetID.
        /// </summary>
        /// <value>
        /// The ActualMediaAssetID.
        /// </value>
        [JsonProperty(PropertyName = "ActualVideoAssetID", Required = Required.Always)]
        public string ActualMediaAssetID { get; set; }

        /// <summary>
        /// Gets or sets the MultiBitVideoAssetID.
        /// </summary>
        /// <value>
        /// The MultiBitVideoAssetID.
        /// </value>
        public string MultiBitVideoAssetID { get; set; }
    }
}