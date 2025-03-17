// <copyright file="BlobSASCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;

    /// <summary>
    /// Implementation for ICBlobSAS for caching shared access signature.
    /// </summary>
    public class BlobSASCache : ICBlobSAS
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<BlobSASCache> logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlobSASCache"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public BlobSASCache(ILogger<BlobSASCache> logger)
        {
            this.logger = logger;
            this.cacheService = CacheFactory.GetCacheInstance();
        }

        /// <summary>
        /// Get cached SAS token for provided blob's URL
        /// </summary>
        /// <param name="absoluteBlobUrl">Absolute URL of the blob</param>
        /// <returns>Cached SAS token value</returns>
        public string GetBlobSASToken(string absoluteBlobUrl)
        {
            string keyName = string.Concat(CacheConstants.BlobUrlSASToken, CacheConstants.CacheKeyNameDelimiter, absoluteBlobUrl);
            return this.cacheService.Get<string>(logger, keyName);
        }

        /// <summary>
        /// Set SAS token value for provided blob's URL
        /// </summary>
        /// <param name="absoluteBlobUrl">Absolute URL of the blob</param>
        /// <param name="sasToken">The SAS token value to cache</param>
        public void SetBlobSASToken(string absoluteBlobUrl, string sasToken)
        {
            string keyName = string.Concat(CacheConstants.BlobUrlSASToken, CacheConstants.CacheKeyNameDelimiter, absoluteBlobUrl);
            this.cacheService.Add(logger, keyName, sasToken);
        }
    }
}