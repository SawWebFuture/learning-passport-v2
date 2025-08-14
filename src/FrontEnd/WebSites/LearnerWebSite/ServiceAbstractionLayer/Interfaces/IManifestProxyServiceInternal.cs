// ***********************************************************************
// <copyright file="IManifestProxyServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Interface to Manifest Proxy Service
    /// </summary>
    public interface IManifestProxyServiceInternal
    {
        /// <summary>
        /// Gets the top level HLS playlist.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="token">The token.</param>
        /// <param name="request">The request object.</param>
        /// <returns>The top level HLS playlist.</returns>
        Task<string> GetTopLevelHlsPlaylistAsync(string playbackUrl, string token, HttpRequest request);

        /// <summary>
        /// Gets the second level HLS playlist.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="token">The token.</param>
        /// <returns>The second level HLS playlist.</returns>
        Task<string> GetSecondLevelHlsPlaylistAsync(string playbackUrl, string token);

        /// <summary>
        /// Gets the updated HLS playlist adding SAS token to files.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="sasToken">The SAS token.</param>
        /// <returns>The Updated manifest with the SAS token attached to each fragment.</returns>
        Task<string> GetUpdatedHlsManifestAsync(string playbackUrl, string sasToken);

        /// <summary>
        /// Get conent from blob storage
        /// </summary>
        /// <param name="path"> blob path</param>
        /// <returns> blob content</returns>
        public Task<string> GetBlobContentAsync(string path);

        /// <summary>
        /// Get secure blob url
        /// </summary>
        /// <param name="path"> blob path</param>
        /// <returns> Secure blob url</returns>
        public string GetSecureBlobUrl(string path);

        /// <summary>
        /// To get the content type 
        /// </summary>
        /// <param name="path">blob path</param>
        /// <returns>Content type of Blob path</returns>
        public string GetBlobContentType(string path);

        /// <summary>
        /// Lists all blobs in a specified container
        /// </summary>
        /// <param name="containerName">The name of the container to list blobs from</param>
        /// <returns>A list of blob URIs present in the container</returns>
        Task<IEnumerable<string>> ListBlobsInContainerAsync(string containerName);
    }
}
