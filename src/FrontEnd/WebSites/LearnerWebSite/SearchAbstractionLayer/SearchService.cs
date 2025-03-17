// ***********************************************************************
// <copyright file="SearchService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.EntityClient;
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Xml;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Search.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SeAL.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class containing generic Azure search service operations
    /// </summary>
    internal class SearchService : ISearchService
    {
        /// <summary>
        /// POST API for creating or updating an indexer definition in the search service
        /// </summary>
        private const string CreateUpdateIndexerPreviewEndpoint = "https://{0}.search.windows.net/indexers/{1}?api-version=2019-05-06-Preview";

        /// <summary>
        /// Singleton instance of this search service class for calling basic Azure search APIs
        /// </summary>
        private static readonly Lazy<ISearchService> SearchServiceInstance = new Lazy<ISearchService>(() => new SearchService());

        /// <summary>
        /// Cognitive services instance used for AI enrichment
        /// </summary>
        private readonly CognitiveServices cognitiveServices;

        /// <summary>
        /// Client instance for calling Azure search service APIs
        /// </summary>
        private readonly SearchServiceClient searchServiceClient;

        /// <summary>
        /// Prevents a default instance of the <see cref="SearchService"/> class from being created.
        /// </summary>
        private SearchService()
        {
            if (string.IsNullOrWhiteSpace(ConfigHelper.SearchServiceName) || string.IsNullOrWhiteSpace(ConfigHelper.SearchServiceAdminApiKey))
            {
                throw new SangamException(ErrorResource.ErrorSearchServiceInvalidConfiguration, ErrorResourceCode.ErrorSearchServiceInvalidConfiguration, HttpStatusCode.NotFound, LoggingConstants.Severity.Minor);
            }

            this.searchServiceClient = new SearchServiceClient(
                ConfigHelper.SearchServiceName,
                new SearchCredentials(
                    ConfigHelper.SearchServiceAdminApiKey));

            this.cognitiveServices = new CognitiveServicesByKey(ConfigHelper.CognitiveServicesApiKey);
        }

        /// <summary>
        /// Gets singleton instance of this class.
        /// </summary>
        /// <returns>Singleton Class instance</returns>
        public static ISearchService GetInstance()
        {
            return SearchServiceInstance.Value;
        }

        /// <summary>
        /// Creates or updates a new Search Index of the specified type with the provided index name
        /// </summary>
        /// <typeparam name="T">The type of the search index to create</typeparam>
        /// <param name="indexName">Name of the search index</param>
        /// <param name="suggesters">The Suggestor object determining the source fields to add for returning auto complete or suggestion list</param>
        /// <param name="analyzers">The list of analyzers to define and create</param>
        /// <param name="tokenFilters">List of token filters with custom setttings used for defining custom analyzers</param>
        public void CreateOrUpdateIndex<T>(string indexName, IList<Suggester> suggesters, IList<Analyzer> analyzers, IList<TokenFilter> tokenFilters)
        {
            // Create a new search index structure that matches the properties of Type T.
            this.searchServiceClient.Indexes.CreateOrUpdate(
                new Azure.Search.Models.Index()
                {
                    Name = indexName,
                    Fields = FieldBuilder.BuildForType<T>(),
                    Suggesters = suggesters,
                    Analyzers = analyzers,
                    TokenFilters = tokenFilters
                });
        }

        /// <summary>
        /// Create or update a synonym map resource in the search service
        /// </summary>
        /// <param name="synonymMapsName">The name of the synonym map</param>
        /// <param name="solrFormatSynonymFilter">The synonym map in Apache Solr format</param>
        public void CreateOrUpdateSynonymMap(string synonymMapsName, string solrFormatSynonymFilter)
        {
            SynonymMap synonymMap = new SynonymMap()
            {
                Name = synonymMapsName,
                Synonyms = solrFormatSynonymFilter
            };

            this.searchServiceClient.SynonymMaps.CreateOrUpdate(synonymMap);
        }

        /// <summary>
        /// Create or update a skillset resource in the search service
        /// </summary>
        /// <param name="skillsetName">The name of the skillset</param>
        /// <param name="skillsetDescription">The skillset description</param>
        /// <param name="skills">List of skills present in the skillset</param>
        public void CreateOrUpdateSkillset(string skillsetName, string skillsetDescription, IList<Skill> skills)
        {
            this.searchServiceClient.Skillsets.CreateOrUpdate(
                new Skillset(
                    skillsetName,
                    skillsetDescription,
                    skills,
                    this.cognitiveServices));
        }

        /// <summary>
        /// Deletes a Search Index with the provided name if it already exists
        /// </summary>
        /// <param name="indexName">Name of the search index</param>
        public void DeleteIndex(string indexName)
        {
            if (this.searchServiceClient.Indexes.Exists(indexName))
            {
                this.searchServiceClient.Indexes.Delete(indexName);
            }
        }

        /// <summary>
        /// Creates or updates an existing data source using MCT's Azure SQL DB
        /// </summary>
        /// <param name="dataSourceName">The name of the data source</param>
        /// <param name="tableOrViewName">The name of the table or view</param>
        /// <param name="highWaterMarkColumnName">The name of the high water mark column to use for change detection</param>
        public void CreateOrUpdateAzureSqlDataSource(string dataSourceName, string tableOrViewName, string highWaterMarkColumnName)
        {
            this.searchServiceClient.DataSources.CreateOrUpdate(
                DataSource.AzureSql(
                    dataSourceName,
                    new EntityConnectionStringBuilder(Secrets.GetDatabaseConnectionString()).ProviderConnectionString,
                    tableOrViewName,
                    new HighWaterMarkChangeDetectionPolicy(highWaterMarkColumnName)));
        }

        /// <summary>
        /// Creates or updates an existing indexer
        /// </summary>
        /// <param name="indexer">The indexer instance to create or update</param>
        public void CreateOrUpdateIndexer(Indexer indexer)
        {
            string existingIndexerDefinition = JsonConvert.SerializeObject(indexer, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            dynamic newIndexerDefinition = JsonConvert.DeserializeObject(existingIndexerDefinition);
            newIndexerDefinition.cache = JToken.FromObject(new IndexerCache(Secrets.GetStorageConnectionString()));
            newIndexerDefinition.schedule.interval = XmlConvert.ToString(indexer.Schedule.Interval);

            ServicePointManager.CheckCertificateRevocationList = true;
            WebRequest webRequest = WebRequest.Create(new Uri(string.Format(CreateUpdateIndexerPreviewEndpoint, ConfigHelper.SearchServiceName, indexer.Name)));
            webRequest.Method = "PUT";
            webRequest.Headers.Add("api-key", ConfigHelper.SearchServiceAdminApiKey);
            webRequest.ContentType = "application/json";

            string postBody = JsonConvert.SerializeObject(newIndexerDefinition, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            byte[] postBytes = Encoding.ASCII.GetBytes(postBody);
            webRequest.ContentLength = postBytes.Length;
            using (Stream postStream = webRequest.GetRequestStream())
            {
                postStream.Write(postBytes, 0, postBytes.Length);
            }

            webRequest.GetResponse();
        }

        /// <summary>
        /// Runs an indexer of the specified name
        /// </summary>
        /// <param name="indexerName">The name of the indexer to run</param>
        public void RunIndexer(string indexerName)
        {
            this.searchServiceClient.Indexers.Run(indexerName);
        }

        /// <summary>
        /// Gets a search index client for performing or consuming Azure search APIs that are specific to a search index
        /// </summary>
        /// <param name="indexName">The name of the search index</param>
        /// <returns>An instance of a search index client</returns>
        public SearchIndexClient GetSearchIndexClient(string indexName)
        {
            return new SearchIndexClient(
                    ConfigHelper.SearchServiceName,
                    indexName,
                    this.searchServiceClient.SearchCredentials);
        }

        /// <summary>
        /// Implementation of IDisposable interface to safely dispose of the search service client instance
        /// </summary>
        public void Dispose()
        {
            this.searchServiceClient.Dispose();
        }
    }
}
