// ***********************************************************************
// <copyright file="ContentDeliveryHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    /// <summary>
    /// This class will have helpers for content delivery endpoint transformations
    /// </summary>
    public class ContentDeliveryHelper
    {
        /// <summary>
        /// Gets final content endpoint that is served to clients.
        /// </summary>
        public static string ContentEndpoint { get; private set; }

        /// <summary>
        /// Gets the endpoint of the blob storage account.
        /// </summary>
        public static string BlobEndpoint { get; private set; }

        /// <summary>
        /// Set the ContentEndpoint based on the BlobEndpoint.
        /// </summary>
        /// <param name="blobEndpoint">BlobEndpoint for Cloud Storage.</param>
        public static void SetContentEndpoint(string blobEndpoint)
        {
            BlobEndpoint = blobEndpoint;
            ContentEndpoint = string.IsNullOrWhiteSpace(ConfigHelper.ContentEndpoint)
                                                             ? blobEndpoint
                                                             : ConfigHelper.ContentEndpoint;
        }

        /// <summary>
        /// Transforms the provided relative content URL into an absolute URL with the configured content endpoint.
        /// </summary>
        /// <param name="relativeContentUrl">The relative URL to transform</param>
        /// <returns>The transformed absolute URL</returns>
        public static string GetAbsoluteContentUrl(string relativeContentUrl)
        {
            return GetAbsoluteContentUrl(relativeContentUrl, ContentEndpoint);
        }

        /// <summary>
        /// Transforms the provided relative content URL into an absolute URL with the provided content endpoint.
        /// </summary>
        /// <param name="relativeContentUrl">The relative URL to transform</param>
        /// <param name="contentEndpoint">The content endpoint</param>
        /// <returns>The transformed absolute URL</returns>
        public static string GetAbsoluteContentUrl(string relativeContentUrl, string contentEndpoint)
        {
            if (string.IsNullOrWhiteSpace(relativeContentUrl) || string.IsNullOrWhiteSpace(contentEndpoint))
            {
                return relativeContentUrl;
            }

            string absoluteUrl = relativeContentUrl.Replace(Constants.ContentEndpointPlaceholder, contentEndpoint);
            if (!string.IsNullOrWhiteSpace(BlobEndpoint) && absoluteUrl.Contains(BlobEndpoint) && !BlobEndpoint.Equals(contentEndpoint))
            {
                absoluteUrl = absoluteUrl.Replace(BlobEndpoint, contentEndpoint);
            }

            return absoluteUrl;
        }

        /// <summary>
        /// Transforms the provided absolute content URL into a relative URL with the provided placeholder.
        /// </summary>
        /// <param name="absoluteUrl">The absolute URL to transform</param>
        /// <returns>The transformed relative URL</returns>
        public static string GetRelativeContentUrl(string absoluteUrl)
        {
            return GetRelativeContentUrl(absoluteUrl, ContentEndpoint);
        }

        /// <summary>
        /// Transforms the provided absolute content URL into a relative URL with the provided placeholder.
        /// </summary>
        /// <param name="absoluteUrl">The absolute URL to transform</param>
        /// <param name="contentEndpoint">The content endpoint section of the provided absolute URL</param>
        /// <param name="relativeUrlPlaceholder">The placeholder to use</param>
        /// <returns>The transformed relative URL</returns>
        public static string GetRelativeContentUrl(string absoluteUrl, string contentEndpoint, string relativeUrlPlaceholder = Commons.Constants.ContentEndpointPlaceholder)
        {
            if (string.IsNullOrWhiteSpace(absoluteUrl)
                || string.IsNullOrWhiteSpace(contentEndpoint)
                || string.IsNullOrWhiteSpace(relativeUrlPlaceholder)
                || absoluteUrl.Contains(relativeUrlPlaceholder))
            {
                return absoluteUrl;
            }

            return absoluteUrl.Replace(contentEndpoint, relativeUrlPlaceholder);
        }

        /// <summary>
        /// Transforms the provided manifest API content URL into a relative URL with the provided placeholder.
        /// </summary>
        /// <param name="absoluteManifestApi">Manifest Content Api path </param>
        /// <param name="manifestApiPath">Manifest API path</param>
        /// <param name="relativeUrlPlaceholder">The placeholder to user</param>
        /// <returns>The transformed relative URL</returns>
        public static string GetRelativeContentUrlFromManifestPath(string absoluteManifestApi, string manifestApiPath = Constants.ManifestBlobStorageApiUrl, string relativeUrlPlaceholder = Constants.ContentEndpointPlaceholder)
        {
            if (string.IsNullOrWhiteSpace(absoluteManifestApi)
                || string.IsNullOrWhiteSpace(manifestApiPath)
                || string.IsNullOrWhiteSpace(relativeUrlPlaceholder)
                || absoluteManifestApi.Contains(relativeUrlPlaceholder))
            {
                return absoluteManifestApi;
            }

            return absoluteManifestApi.Replace(manifestApiPath, relativeUrlPlaceholder);
        }

        /// <summary>
        /// Replaces the contend endpoint in the provided absolute URL with the provided content endpoint
        /// </summary>
        /// <param name="absoluteUrl">The absolute URL to transform</param>
        /// <param name="newContentEndpoint">The new content endpoint</param>
        /// <returns>The transformed absolute URL</returns>
        public static string ReplaceContentEndpoint(string absoluteUrl, string newContentEndpoint)
        {
            return GetAbsoluteContentUrl(GetRelativeContentUrl(absoluteUrl), newContentEndpoint);
        }

        /// <summary>
        /// Replaces the content endpoint in the provided absolute URL with the provided content endpoint
        /// </summary>
        /// <param name="absoluteUrl">The absolute URL to transform</param>
        /// <param name="oldContentEndpoint">The content endpoint section of the provided absolute URL</param>
        /// <param name="newContentEndpoint">The new content endpoint to use</param>
        /// <returns>The transformed absolute URL</returns>
        public static string ReplaceContentEndpoint(string absoluteUrl, string oldContentEndpoint, string newContentEndpoint)
        {
            return GetAbsoluteContentUrl(GetRelativeContentUrl(absoluteUrl, oldContentEndpoint), newContentEndpoint);
        }
    }
}
