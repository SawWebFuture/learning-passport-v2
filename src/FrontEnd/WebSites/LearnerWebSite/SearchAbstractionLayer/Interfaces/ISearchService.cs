// ***********************************************************************
// <copyright file="ISearchService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Search.Models;
    using Microsoft.Learning.Mlx.SeAL.Models;

    /// <summary>
    /// Interface for Search Index operations
    /// </summary>
    internal interface ISearchService : IDisposable
    {
        /// <summary>
        /// Creates a new Search Index with the provided index name
        /// </summary>
        /// <typeparam name="T">The type of the search index to create</typeparam>
        /// <param name="indexName">Name of the search index</param>
        /// <param name="suggesters">The Suggestor object determining the source fields to add for returning auto complete or suggestion list</param>
        /// <param name="analyzers">The list of analyzers to define and create</param>
        /// <param name="tokenFilters">List of token filters with custom setttings used for defining custom analyzers</param>
        void CreateOrUpdateIndex<T>(string indexName, IList<Suggester> suggesters, IList<Analyzer> analyzers, IList<TokenFilter> tokenFilters);

        /// <summary>
        /// Create or update a synonym map resource in the search service
        /// </summary>
        /// <param name="synonymMapsName">The name of the synonym map</param>
        /// <param name="solrFormatSynonymFilter">The synonym map in Apache Solr format</param>
        void CreateOrUpdateSynonymMap(string synonymMapsName, string solrFormatSynonymFilter);

        /// <summary>
        /// Create or update a skillset resource in the search service
        /// </summary>
        /// <param name="skillsetName">The name of the skillset</param>
        /// <param name="skillsetDescription">The skillset description</param>
        /// <param name="skills">List of skills present in the skillset</param>
        void CreateOrUpdateSkillset(string skillsetName, string skillsetDescription, IList<Skill> skills);

        /// <summary>
        /// Deletes a Search Index with the provided name if it already exists
        /// </summary>
        /// <param name="indexName">Name of the search index</param>
        void DeleteIndex(string indexName);

        /// <summary>
        /// Creates or updates an existing data source using MCT's Azure SQL DB
        /// </summary>
        /// <param name="dataSourceName">The name of the data source</param>
        /// <param name="tableOrViewName">The name of the table or view</param>
        /// <param name="highWaterMarkColumnName">The name of the high water mark column to use for change detection</param>
        void CreateOrUpdateAzureSqlDataSource(string dataSourceName, string tableOrViewName, string highWaterMarkColumnName);

        /// <summary>
        /// Creates or updates an existing indexer
        /// </summary>
        /// <param name="indexer">The indexer instance to create or update</param>
        void CreateOrUpdateIndexer(Indexer indexer);

        /// <summary>
        /// Runs an indexer of the specified name
        /// </summary>
        /// <param name="indexerName">The name of the indexer to run</param>
        void RunIndexer(string indexerName);

        /// <summary>
        /// Gets a search index client for performing or consuming Azure search APIs that are specific to a search index
        /// </summary>
        /// <param name="indexName">The name of the search index</param>
        /// <returns>An instance of a search index client</returns>
        SearchIndexClient GetSearchIndexClient(string indexName);
    }
}
