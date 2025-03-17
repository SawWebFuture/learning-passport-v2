// ***********************************************************************
// <copyright file="IndexerCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL.Models
{
    /// <summary>
    /// Model class representing cache definition for an Indexer running on Azure Search
    /// </summary>
    public class IndexerCache
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IndexerCache"/> class.
        /// </summary>
        /// <param name="storageConnectionString">The storage connection string</param>
        /// <param name="enableReprocessing">The flag to enable reprocessing of modified data in the index</param>
        public IndexerCache(string storageConnectionString, bool enableReprocessing = true)
        {
            this.StorageConnectionString = storageConnectionString;
            this.EnableReprocessing = enableReprocessing;
        }

        /// <summary>
        /// Gets or sets the connection string of the storage account used for incremental enrichment
        /// </summary>
        [Newtonsoft.Json.JsonProperty(PropertyName = "storageConnectionString")]
        public string StorageConnectionString { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to reprocess modified data in the index
        /// </summary>
        [Newtonsoft.Json.JsonProperty(PropertyName = "enableReprocessing")]
        public bool EnableReprocessing { get; set; }
    }
}