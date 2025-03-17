// ***********************************************************************
// <copyright file="ICBlobStorage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    /// <summary>
    /// Interface ICBlobStorage for caching shared access signature.
    /// </summary>
    public interface ICBlobSAS
    {
        /// <summary>
        /// Get cached SAS token for provided blob's URL
        /// </summary>
        /// <param name="absoluteBlobUrl">Absolute URL of the blob</param>
        /// <returns>Cached SAS token value</returns>
        string GetBlobSASToken(string absoluteBlobUrl);

        /// <summary>
        /// Set SAS token value for provided blob's URL
        /// </summary>
        /// <param name="absoluteBlobUrl">Absolute URL of the blob</param>
        /// <param name="sasToken">The SAS token value to cache</param>
        void SetBlobSASToken(string absoluteBlobUrl, string sasToken);
    }
}
