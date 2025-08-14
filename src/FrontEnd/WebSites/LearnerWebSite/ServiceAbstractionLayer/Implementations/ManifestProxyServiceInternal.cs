// ***********************************************************************
// <copyright file="ManifestProxyServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using System.Web;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.StAL;

    //// Reference - https://azure.microsoft.com/en-us/blog/how-to-make-token-authorized-aes-encrypted-hls-stream-working-in-safari/

    /// <summary>
    /// ManifestProxyServiceInternal class
    /// </summary>
    public class ManifestProxyServiceInternal : IManifestProxyServiceInternal
    {
        /// <summary>
        /// HttpClientFactory to make requests to media service endpoint.
        /// </summary>
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManifestProxyServiceInternal" /> class.
        /// </summary>
        /// <param name="httpClientFactory">The HTTP client factory.</param>
        /// <param name="cloudStorageHelper">Injected instance of cloudStorageHelper.</param>
        /// <param name="secureAccessHelper">Injected instance of SecureAccessHelper.</param>
        public ManifestProxyServiceInternal(IHttpClientFactory httpClientFactory, CloudStorageHelper cloudStorageHelper, SecureAccessHelper secureAccessHelper)
        {
            this.httpClientFactory = httpClientFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.secureAccessHelper = secureAccessHelper;
        }

        #region Public

        /// <summary>
        /// Gets the top level HLS playlist.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="token">The token.</param>
        /// <param name="request">The request object.</param>
        /// <returns>The top level HLS playlist.</returns>
        public async Task<string> GetTopLevelHlsPlaylistAsync(string playbackUrl, string token, HttpRequest request)
        {
            var hlsProxyClient = httpClientFactory.CreateClient(Constants.HLSProxyHttpClient);
            var httpResponse = await hlsProxyClient.GetAsync(new Uri(playbackUrl)); // lgtm [cs/ssrf] lgtm [cs/request-forgery] This is a trusted source.
            string newContent = string.Empty;

            if (httpResponse.IsSuccessStatusCode)
            {
                const string QualityLevelRegex = @"(QualityLevels\(\d+\)/Manifest\(.+\))";

                var toplevelmanifestcontent = await httpResponse.Content.ReadAsStringAsync();

                var topLevelManifestBaseUrl = playbackUrl.Substring(0, playbackUrl.IndexOf(".ism", StringComparison.OrdinalIgnoreCase)) + ".ism";
                var urlEncodedTopLeveLManifestBaseUrl = HttpUtility.UrlEncode(topLevelManifestBaseUrl);
                var urlEncodedToken = HttpUtility.UrlEncode(token);
                var manifestProxyUrl = string.Format(Constants.ManifestProxyUrl, string.Concat(request.Scheme, Uri.SchemeDelimiter, request.Host.Value));

                var replacement = string.Format(
                                    CultureInfo.InvariantCulture,
                                    "{0}?playbackUrl={1}/$1&token={2}",
                                    manifestProxyUrl,
                                    urlEncodedTopLeveLManifestBaseUrl,
                                    urlEncodedToken);
                newContent = Regex.Replace(toplevelmanifestcontent, QualityLevelRegex, replacement);
            }

            return newContent;
        }

        /// <summary>
        /// Gets the second level HLS playlist.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="token">The token.</param>
        /// <returns>The second level HLS playlist.</returns>
        public async Task<string> GetSecondLevelHlsPlaylistAsync(string playbackUrl, string token)
        { 
            var hlsProxyClient = httpClientFactory.CreateClient(Constants.HLSProxyHttpClient);
            var httpResponse = await hlsProxyClient.GetAsync(new Uri(playbackUrl)); // lgtm [cs/ssrf] lgtm [cs/request-forgery] - This is a trusted source.
            string newContent = string.Empty;

            if (httpResponse.IsSuccessStatusCode)
            {
                const string QualityLevelRegex = @"(QualityLevels\(\d+\))";
                const string FragmentsRegex = @"(Fragments\([\w\d=-]+,[\w\d=-]+\))";
                const string UrlRegex = @"("")(https?:\/\/(?:www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b(?:[-a-zA-Z0-9()@:%_\+.~#?&\/=]*))("")";

                var baseUrl = playbackUrl.Substring(0, playbackUrl.IndexOf(".ism", StringComparison.OrdinalIgnoreCase)) + ".ism";
                var content = await httpResponse.Content.ReadAsStringAsync();
                string urlEncodedToken = HttpUtility.UrlEncode(token);

                newContent = Regex.Replace(content, UrlRegex, string.Format(CultureInfo.InvariantCulture, "$1$2&token={0}$3", urlEncodedToken));
                var match = Regex.Match(playbackUrl, QualityLevelRegex);
                if (match.Success)
                {
                    var qualityLevel = match.Groups[0].Value;
                    newContent = Regex.Replace(newContent, FragmentsRegex, m => string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", baseUrl, qualityLevel, m.Value));
                }
            }

            return newContent;
        }

        /// <summary>
        /// Gets the updated HLS playlist adding SAS token to files.
        /// </summary>
        /// <param name="playbackUrl">The playback URL.</param>
        /// <param name="sasToken">The SAS token.</param>
        /// <returns>The Updated manifest with the SAS token attached to each fragment.</returns>
        public async Task<string> GetUpdatedHlsManifestAsync(string playbackUrl, string sasToken)
        {
            var hlsProxyClient = httpClientFactory.CreateClient(Constants.HLSProxyHttpClient);
            var manifestUrl = $"https://{playbackUrl}{sasToken}";
            var httpResponse = await hlsProxyClient.GetAsync(new Uri(manifestUrl)); // CodeQL [SM03781] This step is required to validate the url. Safe to ignore.
            string manifest = string.Empty;

            if (httpResponse.IsSuccessStatusCode)
            {
                manifest = await httpResponse.Content.ReadAsStringAsync();
                var storageRoute = GetStorageRoute(playbackUrl);

                string manifestPattern = @"([^\n""]+\.m3u8)";
                string mp4Pattern = @"([^\n""]+\.mp4)";
                string m4sPattern = @"([^\n""]+\.m4s)";

                string replacement = $"$1{sasToken}";
                string replacementSegments = $@"https://{storageRoute}/$1{sasToken}";

                manifest = Regex.Replace(manifest, manifestPattern, replacement);
                manifest = Regex.Replace(manifest, mp4Pattern, replacementSegments);
                manifest = Regex.Replace(manifest, m4sPattern, replacementSegments);

                return manifest;
            }

            return manifest;
        }

        /// <summary>
        /// Get content from blob storage
        /// </summary>
        /// <param name="path"> blob path</param>
        /// <returns> blob content</returns>
        public Task<string> GetBlobContentAsync(string path)
        {
            // Get link with blob storage endpoint for creating SAS token.
            string blobpath = string.Concat(cloudStorageHelper.Storage.BlobEndpoint, "/", path);

            ////Get a reference to a blob within the container.
            CloudBlockBlob blob = new CloudBlockBlob(new Uri(blobpath), cloudStorageHelper.Storage.GetCloudBlobClient().Credentials);
            return blob.DownloadTextAsync();
        }

        /// <summary>
        /// Get secure blob url
        /// </summary>
        /// <param name="path"> blob path</param>
        /// <returns> Secure blob url</returns>
        public string GetSecureBlobUrl(string path)
        {
            // Get link with blob storage endpoint for creating SAS token.
            string blobLink = string.Concat(ContentDeliveryHelper.ContentEndpoint, "/", path);

            ////Get a reference to a blob within the container.
            return secureAccessHelper.GetBlobSasUri(blobLink);
        }

        /// <summary>
        /// To get the content type 
        /// </summary>
        /// <param name="path">blob path</param>
        /// <returns>Content type of Blob path</returns>
        public string GetBlobContentType(string path)
        {
            string fileExtension = System.IO.Path.GetExtension(path).ToLower(CultureInfo.InvariantCulture);

            return MimeMapping.MimeUtility.GetMimeMapping(fileExtension);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> ListBlobsInContainerAsync(string containerName)
        {
            var blobs = await cloudStorageHelper.ListContainerBlobsAsync(containerName);
            var blobPaths = blobs.Select(blob => blob.Uri.ToString());

            // Transform paths to use content endpoint and add SAS token
            var securedPaths = blobPaths.Select(path =>
            {
                var uri = new Uri(path);
                var relativePath = uri.AbsolutePath.TrimStart('/');
                var contentPath = $"{ContentDeliveryHelper.ContentEndpoint}/{relativePath}";
                return secureAccessHelper.GetBlobSasUri(contentPath);
            });

            return securedPaths;
        }

        /// <summary>
        /// Returns the location of manifest for given playback URL
        /// </summary>
        /// <param name="url">Playback URL</param>
        /// <returns>Location of manifest for given playback URL</returns>
        private string GetStorageRoute(string url)
        {
            var storageRouteIndex = url.LastIndexOf("/");
            var storageRoute = url.Substring(0, storageRouteIndex);
            return storageRoute;
        }
        #endregion
    }
}
