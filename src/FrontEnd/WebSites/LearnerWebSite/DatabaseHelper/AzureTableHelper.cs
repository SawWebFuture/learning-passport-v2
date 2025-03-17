//-------------------------------------------------------------------------------------
// <copyright file="AzureTableHelper.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Entities;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.DataAccess.Helpers;

    /// <summary>
    /// Helper class for Azure table
    /// </summary>
    public class AzureTableHelper : IAzureTableHelper
    {
        /// <summary>
        /// The forum post base table name
        /// </summary>
        private const string ForumPostBaseTableName = "ForumPosts";

        /// <summary>
        /// The Lesson Thread Id Prefix
        /// </summary>
        private const string LessonThreadIdPrefix = "content0000";

        /// <summary>
        /// The Usage base table name (Azure Table)
        /// </summary>
        private const string UsageBaseTable = "ActivityAndUsageTable";

        /// <summary>
        /// The storage Connection String
        /// </summary>
        private string storageConnectionString;

        /// <summary>
        /// The cloud Storage Account
        /// </summary>
        private CloudStorageAccount cloudStorageAccount;

        /// <summary>
        /// The table client
        /// </summary>
        private CloudTableClient tableClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureTableHelper" /> class.
        /// </summary>
        /// <param name="storageConnectionString">Storage Connection string</param>
        public AzureTableHelper(string storageConnectionString)
        {
            this.storageConnectionString = storageConnectionString;
            this.GetCloudStorageAccount();
            this.tableClient = this.cloudStorageAccount.CreateCloudTableClient();
        }

        /// <summary>
        /// Gets the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>List of Forum Post Entry.</returns>
        public IEnumerable<ForumPostEntry> GetForumPosts(int courseId, int lessonId)
        {
            string threadId = LessonThreadIdPrefix + lessonId.ToString();
            CloudTable forumTable = this.GetTable(ForumPostBaseTableName + courseId.ToString());
            IEnumerable<ForumPostEntry> result = (from posts in forumTable.CreateQuery<ForumPostEntry>()
                                                  where posts.PartitionKey == threadId
                                                  select posts).ToArray();
            return result;
        }

        /// <summary>
        /// Gets forum posts in bulk.
        /// </summary>
        /// <param name="courseLessons"> Dictionary with key as CourseId and value as List of Lesson Ids corresponding to that course Id.</param>
        /// <returns>Dictionary with key as course Id and value as Dictionary with key as lesson Id and value as list of forum posts corresponding to that lesson Id.</returns>
        public Dictionary<int, Dictionary<int, List<ForumPostEntry>>> GetForumPostsBulk(Dictionary<int, List<int>> courseLessons)
        {
            Dictionary<int, Dictionary<int, List<ForumPostEntry>>> result = new Dictionary<int, Dictionary<int, List<ForumPostEntry>>>();
            foreach (KeyValuePair<int, List<int>> entry in courseLessons)
            {
                int courseId = entry.Key;
                Dictionary<int, List<ForumPostEntry>> coursePosts = new Dictionary<int, List<ForumPostEntry>>();
                foreach (int lesson in entry.Value)
                {
                    IEnumerable<ForumPostEntry> lessonPosts = this.GetForumPosts(courseId, lesson);
                    coursePosts.Add(lesson, lessonPosts.ToList());
                }

                result.Add(courseId, coursePosts);
            }

            return result;
        }

        /// <summary>
        /// Posts to forum.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        public int PostToForum(int courseId, ForumPostEntry post)
        {
            try
            {
                CloudTable forumPostTable = this.GetTable(ForumPostBaseTableName + courseId.ToString());
                post.Timestamp = DateTime.UtcNow;
                post.DatePosted = DateTime.UtcNow;
                TableOperation operation = TableOperation.Insert(post);

                var result = forumPostTable.Execute(operation);

                return result.HttpStatusCode;
            }
            catch (Exception)
            {
                return (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Posts to forums in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool PostToForumBulk(Dictionary<int, List<ForumPostEntry>> forumPosts)
        {
            bool isAllSuccessful = true;
            foreach (KeyValuePair<int, List<ForumPostEntry>> entry in forumPosts)
            {
                int courseId = entry.Key;
                foreach (ForumPostEntry post in entry.Value)
                {
                    int result = this.PostToForum(courseId, post);
                    if (result == (int)HttpStatusCode.InternalServerError)
                    {
                        isAllSuccessful = false;
                    }
                }
            }

            return isAllSuccessful;
        }

        /// <summary>
        /// Deletes forum post.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        public int DeleteForumPost(int courseId, ForumPostEntry post)
        {
            try
            {
                CloudTable forumPostTable = this.GetTable(ForumPostBaseTableName + courseId.ToString());
                post.ETag = "*";

                post.ETag = "*";
                TableOperation operation = TableOperation.Delete(post);

                var result = forumPostTable.Execute(operation);

                return result.HttpStatusCode;
            }
            catch (Exception)
            {
                return (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Deletes forum posts in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool DeleteForumPostBulk(Dictionary<int, List<ForumPostEntry>> forumPosts)
        {
            bool isAllSuccessful = true;
            foreach (KeyValuePair<int, List<ForumPostEntry>> entry in forumPosts)
            {
                int courseId = entry.Key;
                foreach (ForumPostEntry post in entry.Value)
                {
                    int result = this.DeleteForumPost(courseId, post);
                    if (result == (int)HttpStatusCode.InternalServerError)
                    {
                        isAllSuccessful = false;
                    }
                }
            }

            return isAllSuccessful;
        }

        /// <summary>
        /// Post course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        public int AddOrUpdateCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID)
        {
            try
            {
                ActivityAndUsageEntry entity = this.CreateActivityAndUsageEntry(activityAndUsageData);
                CloudTable activityAndUsageTable = this.GetTable(UsageBaseTable + organizationID);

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
        /// Post course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool AddOrUpdateCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID)
        {
            bool isAllSuccessful = true;
            foreach (ActivityAndUsageData usageData in usageDataList)
            {
                int result = this.AddOrUpdateCourseUsageData(usageData, organizationID);
                if (result == (int)HttpStatusCode.InternalServerError)
                {
                    isAllSuccessful = false;
                }
            }

            return isAllSuccessful;
        }

        /// <summary>
        /// Delete course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        public int DeleteCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID)
        {
            try
            {
                CloudTable activityAndUsageTable = this.GetTable(UsageBaseTable + organizationID);
                ActivityAndUsageEntry entity = this.CreateActivityAndUsageEntry(activityAndUsageData);
                entity.ETag = "*";
                TableOperation deleteOperation = TableOperation.Delete(entity);
                var result = activityAndUsageTable.Execute(deleteOperation);
                return result.HttpStatusCode;
            }
            catch (Exception)
            {
                return (int)HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Delete course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool DeleteCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID)
        {
            bool isAllSuccessful = true;
            foreach (ActivityAndUsageData usageData in usageDataList)
            {
                int result = this.DeleteCourseUsageData(usageData, organizationID);
                if (result == (int)HttpStatusCode.InternalServerError)
                {
                    isAllSuccessful = false;
                }
            }

            return isAllSuccessful;
        }

        /// <summary>
        /// Tests the API update course module status delete.
        /// </summary>
        /// <param name="userId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns>Object of ForumPostEntry.</returns>
        public ForumPostEntry CreateForumPostEntry(int userId, int lessonId, string message)
        {
            ForumPostEntry post = new ForumPostEntry()
            {
                RowKey = Guid.NewGuid().ToString(),
                AuthorId = userId,
                PostMessage = message,
                Likes = 0,
                PartitionKey = this.CreatePartitionKey(lessonId),
            };
            return post;
        }

        /// <summary>
        /// Tests the API update course module status delete.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>Partition Key String.</returns>
        private string CreatePartitionKey(int lessonId)
        {
            return LessonThreadIdPrefix + lessonId.ToString();
        }

        /// <summary>
        /// Gets the cloud table reference.
        /// </summary>
        /// <param name="tableName">The table name.</param>
        /// <returns>Cloud table reference.</returns>
        private CloudTable GetTable(string tableName)
        {
            CloudTable table = this.tableClient.GetTableReference(tableName);
            table.CreateIfNotExists();
            return table;
        }

        /// <summary>
        /// Gets the cloud storage account.
        /// </summary>
        /// <returns>Cloud Storage Account.</returns>
        private CloudStorageAccount GetCloudStorageAccount()
        {
            if (this.cloudStorageAccount == null)
            {
                this.cloudStorageAccount = CloudStorageAccount.Parse(this.storageConnectionString);
            }

            return this.cloudStorageAccount;
        }

        /// <summary>
        /// Creates the activity and usage entry.
        /// </summary>
        /// <param name="activityAndUsageData">The activity and usage data.</param>
        /// <returns>Activity and usage entry</returns>
        private ActivityAndUsageEntry CreateActivityAndUsageEntry(ActivityAndUsageData activityAndUsageData)
        {
            string partitionKey = string.Join("_", new string[] { activityAndUsageData.CourseId.ToString(), activityAndUsageData.CourseItemId.ToString(), Convert.ToInt32(activityAndUsageData.CourseItemType).ToString() });

            ActivityAndUsageEntry activityAndUsageEntry = new ActivityAndUsageEntry(partitionKey, CommonHelper.AzureDateFormatter(activityAndUsageData.Date));

            activityAndUsageEntry.PageVisits = activityAndUsageData.PageVisits;
            activityAndUsageEntry.TimeSpent = activityAndUsageData.TimeSpent;

            return activityAndUsageEntry;
        }
    }
}
