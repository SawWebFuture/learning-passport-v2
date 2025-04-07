// ***********************************************************************
// <copyright file="ExternalContentStorageTableContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// ExternalContentStorageTableContext class
    /// </summary>
    public class ExternalContentStorageTableContext
    {
        /// <summary>
        /// Content provider table name constant.
        /// </summary>
        private const string ContentProviderTableConstant = "contentProviders";

        /// <summary>
        /// Microsoft digital content table name constant.
        /// </summary>
        private const string DigitalContentTableConstant = "SangamPartnerContent";

        /// <summary>
        /// Azure storage partition key constant.
        /// </summary>
        private const string PartitionKeyConstant = "PartitionKey";

        /// <summary>
        /// Azure storage parition key value for content providers
        /// </summary>
        private const string PartitionKeyForContentProvider = "default";

        /// <summary>
        /// CloudTableClient object
        /// </summary>
        private readonly CloudTableClient tableClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentStorageTableContext" /> class.
        /// </summary>
        /// <param name="tableClient">Cloud table client.</param>
        public ExternalContentStorageTableContext(CloudTableClient tableClient = null)
        {
            this.tableClient = tableClient ?? CreateCloudTableClient();
        }

        /// <summary>
        /// Get all the content providers from the azure table.
        /// </summary>
        /// <returns>List of the content privder model.</returns>
        public List<ContentProviderModel> GetAllExternalContentProviders()
        {
            var tableQuery = new TableQuery<ContentProviderModel>().Where(TableQuery.GenerateFilterCondition(
                PartitionKeyConstant, QueryComparisons.Equal, PartitionKeyForContentProvider));
            IEnumerable<ContentProviderModel> dynamicTableEntities = tableClient.GetTableReference(ContentProviderTableConstant).ExecuteQuery(tableQuery);
            List<ContentProviderModel> contentProviderModelList = new List<ContentProviderModel>();

            foreach (ContentProviderModel model in dynamicTableEntities)
            {
                contentProviderModelList.Add(model);
            }

            return contentProviderModelList;
        }

        /// <summary>
        /// Get content/courses by Content Provider Id.
        /// </summary>
        /// <returns>List of external digital content course model.</returns>
        public virtual List<ExternalContentCourseModel> GetContentCoursesByProviderId(int contentProviderId)
        {
            List<ExternalContentCourseModel> externalContentCourses = new List<ExternalContentCourseModel>();
            var filter = TableQuery.CombineFilters(
                                    TableQuery.GenerateFilterCondition(PartitionKeyConstant, QueryComparisons.Equal, PartitionKeyForContentProvider),
                                    TableOperators.And,
                                    TableQuery.GenerateFilterConditionForInt("ContentProviderId", QueryComparisons.Equal, contentProviderId));
            var tableQuery = new TableQuery<ExternalContentCourseModel>().Where(filter);

            IEnumerable<ExternalContentCourseModel> dynamicTableEntities = tableClient.GetTableReference(DigitalContentTableConstant).ExecuteQuery(tableQuery);
            
            foreach (ExternalContentCourseModel model in dynamicTableEntities)
            {
                externalContentCourses.Add(model);
            }

            return externalContentCourses;
        }

        /// <summary>
        /// Creates and returns a CloudTableClient instance using the Azure Storage connection string.
        /// </summary>
        /// <returns>A configured CloudTableClient instance.</returns>
        /// <exception cref="ArgumentException">Thrown when the connection string is missing or empty.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the connection string format is invalid.</exception>
        private static CloudTableClient CreateCloudTableClient()
        {
            var connectionString = Secrets.GetStorageConnectionString();
            ArgumentNullException.ThrowIfNullOrWhiteSpace(nameof(connectionString));

            return CloudStorageAccount
                    .Parse(connectionString)
                    .CreateCloudTableClient(new TableClientConfiguration());
        }
    }
}
