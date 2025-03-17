// ***********************************************************************
// <copyright file="ForumsTableStoreContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Class ForumsTableStoreContext.
    /// </summary>
    public class ForumsTableStoreContext
    {
        /// <summary>
        /// The forum post base table name
        /// </summary>
        private const string ForumPostBaseTableName = "ForumPosts";

        /// <summary>
        /// The forum thread base table name
        /// </summary>
        private const string ForumThreadBaseTableName = "ForumThreads";

        /// <summary>
        /// The forum post delete audit table name
        /// </summary>
        private const string ForumPostDeleteAuditTableName = "ForumDeleteAuditTable";

        /// <summary>
        /// The table client
        /// </summary>
        private readonly CloudTableClient tableClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumsTableStoreContext"/> class.
        /// </summary>
        public ForumsTableStoreContext()
        {
            this.tableClient = CloudStorageAccount.Parse(Secrets.GetStorageConnectionString()).CreateCloudTableClient();
            CloudTable table = this.tableClient.GetTableReference(ForumThreadBaseTableName);
            table.CreateIfNotExists();

            table = this.tableClient.GetTableReference(ForumPostDeleteAuditTableName);
            table.CreateIfNotExists();
        }

        /// <summary>
        /// Creates the forum if does not exist.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        public void CreateForumIfDoesntExist(string courseId)
        {
            CloudTable table = this.tableClient.GetTableReference(ForumPostBaseTableName + courseId);
            table.CreateIfNotExists();
        }

        /// <summary>
        /// Gets the name of the forum thread table.
        /// </summary>
        /// <returns>System String.</returns>
        public string GetForumThreadTableName()
        {
            return ForumThreadBaseTableName;
        }

        /// <summary>
        /// Gets the name of the forum post table.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>System String.</returns>
        public string GetForumPostTableName(string courseId)
        {
            return ForumPostBaseTableName + courseId;
        }

        /// <summary>
        /// Gets the name of the forum post delete audit table.
        /// </summary>
        /// <returns>System String.</returns>
        public string GetForumPostDeleteAuditTableName()
        {
            return ForumPostDeleteAuditTableName;
        }

        /// <summary>
        /// Gets the table.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <returns>Cloud Table.</returns>
        internal CloudTable GetTable(string tableName)
        {
            return this.tableClient.GetTableReference(tableName);
        }
    }
}
