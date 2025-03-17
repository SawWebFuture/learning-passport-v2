// ***********************************************************************
// <copyright file="ActivityAndUsageProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// CourseUsageProvider class
    /// </summary>
    public class ActivityAndUsageProvider : IActivityAndUsageProvider
    {
        /// <summary>
        /// CourseTableStoreContext object
        /// </summary>
        private ActivityAndUsageTableStoreContext courseTableStoreContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityAndUsageProvider" /> class.
        /// </summary>
        public ActivityAndUsageProvider()
        {
            this.courseTableStoreContext = new ActivityAndUsageTableStoreContext();
        }

        /// <summary>
        /// Post a course to Azure Table
        /// </summary>
        /// <param name="entity">ActivityAndUsageEntity model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        public int AddOrUpdateCourseUsageData(ActivityAndUsageEntry entity, string organizationID)
        {
            this.EnsureCreateContext();

            try
            {
                CloudTable activityAndUsageTable = ActivityAndUsageTableStoreContext.CreateCourseUsageTableForOrganization(organizationID);

                IEnumerable<ActivityAndUsageEntry> usageData = from usageEntities in activityAndUsageTable.CreateQuery<ActivityAndUsageEntry>()
                                                               where usageEntities.PartitionKey == entity.PartitionKey
                                                               && usageEntities.RowKey == entity.RowKey
                                                               select usageEntities;

                if (usageData != null && usageData.Count() > 0)
                {
                    ActivityAndUsageEntry usageEntry = usageData.ElementAt(0);
                    entity.PageVisits += usageEntry.PageVisits;
                    entity.TimeSpent += usageEntry.TimeSpent;
                }

                TableOperation insertOperation = TableOperation.InsertOrReplace(entity);
                var result = activityAndUsageTable.Execute(insertOperation);
                return result.HttpStatusCode;
            }
            catch (Exception)
            {
                return (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Check if context has been created
        /// </summary>
        private void EnsureCreateContext()
        {
            if (this.courseTableStoreContext == null)
            {
                this.courseTableStoreContext = new ActivityAndUsageTableStoreContext();
            }
        }
    }
}