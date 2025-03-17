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
            try
            {
                if (tableClient == null)
                {
                    var connectionString = Secrets.GetStorageConnectionString();
                    ArgumentNullException.ThrowIfNullOrWhiteSpace(connectionString);

                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
                    this.tableClient = storageAccount.CreateCloudTableClient(new TableClientConfiguration());
                }
                else
                {
                    this.tableClient = tableClient;
                }
            }
            catch (ArgumentNullException ex)
            {
                throw new ArgumentException("Azure Storage connection string is missing.", ex);
            }
            catch (Exception)
            {
                throw;
            }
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
        /// Get content/courses for Microsoft digital content.
        /// </summary>
        /// <returns>List of external digital content course model.</returns>
        public virtual List<ExternalContentCourseModel> GetMicrosoftDigitalContentCourses()
        {
            List<ExternalContentCourseModel> externalContentCourses = new List<ExternalContentCourseModel>();
            var tableQuery = new TableQuery<ExternalContentCourseModel>().Where(TableQuery.GenerateFilterCondition(
                PartitionKeyConstant, QueryComparisons.Equal, PartitionKeyForContentProvider));
            IEnumerable<ExternalContentCourseModel> dynamicTableEntities = tableClient.GetTableReference(DigitalContentTableConstant).ExecuteQuery(tableQuery);
            
            foreach (ExternalContentCourseModel model in dynamicTableEntities)
            {
                model.ContentProviderId = (int)ImportContentType.MsDigitalContent;
                externalContentCourses.Add(model);
            }

            return externalContentCourses;
        }
    }
}
