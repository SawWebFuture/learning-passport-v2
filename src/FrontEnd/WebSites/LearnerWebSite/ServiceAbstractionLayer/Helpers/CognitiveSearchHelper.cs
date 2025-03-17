// ***********************************************************************
// <copyright file="CognitiveSearchHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Search.Models;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.SAL.Implementations;

    /// <summary>
    /// Cognitive Services helper class
    /// </summary>
    /// <seealso cref="CognitiveSearchHelper" />
    public class CognitiveSearchHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CognitiveSearchHelper> logger;

        /// <summary>
        /// Instance of SearchServiceClient
        /// </summary>
        private readonly SearchServiceClient searchClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CognitiveSearchHelper" /> class from being created.
        /// </summary>
        /// <param name="searchServiceClient">Instance of SearchServiceClient</param>
        public CognitiveSearchHelper(SearchServiceClient searchServiceClient, ILogger<CognitiveSearchHelper> logger)
        {
            this.logger = logger;
            this.searchClient = searchServiceClient;
        }

        /// <summary>
        /// Search for given text in the Doc Content Index
        /// </summary>
        /// <param name="searchText">input key</param>
        public async Task<(bool, string)> SearchAsync(string searchText)
        {
            ISearchIndexClient indexClient = this.searchClient.Indexes.GetClient(ConfigHelper.DocContentIndexName);
            SearchParameters parameters = new ()
            {
                SearchMode = SearchMode.All,
                QueryType = QueryType.Full,
                Top = 10,
                IncludeTotalResultCount = true,
                Select = SAL.Constants.DocIndexParameters,
                SearchFields = new[] { "metadata_storage_name" }
            };

            DocumentSearchResult<Document> searchResult = await indexClient.Documents.SearchAsync<Document>(searchText, parameters);
            foreach (var result in searchResult.Results)
            {
                var name = result.Document.GetValueOrDefault("metadata_storage_name", string.Empty);
                if (name.ToString() == searchText)
                {
                    var documentData = result.Document.GetValueOrDefault("content").ToString();
                    documentData = Regex.Replace(documentData, @"[\s]+", " ").Trim();
                    return (true, documentData);
                }
            }

            return (false, string.Empty);
        }

        /// <summary>
        /// Run the indexer on specified index
        /// </summary>
        public async Task RunIndexerOnDocContentIndexAsync()
        {
            try
            {
                await this.searchClient.Indexers.RunAsync(ConfigHelper.DocContentIndexerName);
            }
            catch (Exception ex)
            {
                logger.LogDebug($"Error while running indexer: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Geta the indexer status
        /// </summary>
        /// <returns>Indexer status</returns>
        public IndexerExecutionInfo GetIndexerStatus()
        {
            return this.searchClient.Indexers.GetStatus(ConfigHelper.DocContentIndexerName);
        }
    }
}
