// <copyright file="ManifestBlobStorageHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    /// <summary>
    /// Common utility methods
    /// </summary>
    public class ManifestBlobStorageHelper
    {
        /// <summary>
        /// Blob storage API path 
        /// </summary>
        /// <param name="blobUrl">blobUrl</param>
        /// <returns>Api path for blob content</returns>
        public static string GetManifestBlobApiPath(string blobUrl)
        {
            if (!string.IsNullOrWhiteSpace(blobUrl) && (blobUrl.Contains(ContentDeliveryHelper.ContentEndpoint) || blobUrl.Contains(Constants.ContentEndpointPlaceholder)))
            {
                string relativePath = blobUrl.Replace(ContentDeliveryHelper.ContentEndpoint, string.Empty).
                    Replace(Constants.ContentEndpointPlaceholder, string.Empty);
                return string.Concat(Constants.ManifestBlobStorageApiPath, relativePath);
            }

            return blobUrl;
        }
    }
}
