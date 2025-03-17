// ***********************************************************************
// <copyright file="ActivityAndUsageTableStoreContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// CourseTableStoreContext class
    /// </summary>
    public class ActivityAndUsageTableStoreContext
    {
        /// <summary>
        /// CloudTableClient object
        /// </summary>
        private static CloudTableClient tableClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityAndUsageTableStoreContext" /> class.
        /// </summary>
        public ActivityAndUsageTableStoreContext()
        {
            tableClient = CloudStorageAccount.Parse(Secrets.GetStorageConnectionString()).CreateCloudTableClient();
        }

        /// <summary>
        /// CreateCourseUsageTableForOrganization method
        /// </summary>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>CloudTable reference</returns>
        public static CloudTable CreateCourseUsageTableForOrganization(string organizationID)
        {
            CloudTable table = tableClient.GetTableReference(string.Format(Constants.UsageBaseTable + organizationID));
            table.CreateIfNotExists();
            return table;
        }
    }
}
