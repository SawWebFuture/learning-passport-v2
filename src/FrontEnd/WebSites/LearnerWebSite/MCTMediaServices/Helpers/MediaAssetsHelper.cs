// <copyright file="MediaAssetsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.Commons;

namespace Microsoft.Learning.Mlx.MCTMediaServices.Helpers
{
    /// <summary>
    /// Helper methods for media assets
    /// </summary>
    public class MediaAssetsHelper
    {
        /// <summary>
        /// Gets the Output Url
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the Output Url (e.g. "{ContentEndpoint}/output-bcbad923-3de5-499b-b063-90977f0b70f3/")</returns>
        public static string GetOutputUrl(string assetId)
        {
            var url = $"{Constants.ContentEndpointPlaceholder}/{GetOutputRelativePath(assetId)}";
            return url;
        }

        /// <summary>
        /// Gets the Download Url
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the download url (e.g. "{ContentEndpoint}/output-bcbad923-3de5-499b-b063-90977f0b70f3/video/download.mp4")</returns>
        public static string GetDownloarUrl(string assetId)
        {
            var url = $"{GetOutputUrl(assetId)}{MediaConstants.DefaultMp4OutputPath}/{MediaConstants.DefaultMp4DownloadFileName}";
            return url;
        }

        /// <summary>
        /// Gets the Manifest Url for Dash
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the manifest url for Dash (e.g. "{ContentEndpoint}/output-bcbad923-3de5-499b-b063-90977f0b70f3/manifest.mpd")</returns>
        public static string GetDashManifestUrl(string assetId)
        {
            var url = $"{GetOutputUrl(assetId)}{MediaConstants.DefaultManifestsOutputPath}{MediaConstants.DefaultDashManifestFileName}";
            return url;
        }

        /// <summary>
        /// Gets the Manifest Url for Hls
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the manifest url for Hls (e.g. "{ContentEndpoint}/output-bcbad923-3de5-499b-b063-90977f0b70f3/manifest.m3u8")</returns>
        public static string GetHlsManifestUrl(string assetId)
        {
            var url = $"{GetOutputUrl(assetId)}{MediaConstants.DefaultManifestsOutputPath}{MediaConstants.DefaultHlsManifestFileName}";
            return url;
        }

        /// <summary>
        /// Gets the Thumbnail Url
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the Thumbnail url (e.g. "{ContentEndpoint}/output-bcbad923-3de5-499b-b063-90977f0b70f3/thumbnail/thumbnail.png")</returns>
        public static string GetThumbnailUrl(string assetId)
        {
            var url = $"{GetOutputUrl(assetId)}{MediaConstants.DefaultThumbnailOutputPath}/{MediaConstants.DefaultThumbnailFileName}";
            return url;
        }

        /// <summary>
        /// Gets the relative Input Path
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the relative Input Path (e.g. "input-6b7cc3d9-e8a0-465a-8e5e-db85a915cc53")</returns>
        public static string GetInputRelativePath(string assetId)
        {
            string inputAssetName = $"{MediaConstants.InputAssetNamePrefix}-{assetId}";
            return inputAssetName;
        }

        /// <summary>
        /// Gets the relative Output Path
        /// </summary>
        /// <param name="assetId">ID of the asset</param>
        /// <returns>Returns the relative Output Path (e.g. "output-6b7cc3d9-e8a0-465a-8e5e-db85a915cc53")</returns>
        public static string GetOutputRelativePath(string assetId)
        {
            string outputAssetName = $"{MediaConstants.OutputAssetNamePrefix}-{assetId}";
            return outputAssetName;
        }
    }
}
