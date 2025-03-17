//-------------------------------------------------------------------------------------
// <copyright file="IAzureTableHelper.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper
{
    using System.Collections.Generic;
    using Entities;
    using Microsoft.Learning.Mlx.DataAccess;

    /// <summary>
    /// Interface for Azure table
    /// </summary>
    public interface IAzureTableHelper
    {
        /// <summary>
        /// Tests the API update course module status delete.
        /// </summary>
        /// <param name="userId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns>Object of ForumPostEntry.</returns>
        ForumPostEntry CreateForumPostEntry(int userId, int lessonId, string message);

        /// <summary>
        /// Gets the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>List of Forum Post Entry.</returns>
        IEnumerable<ForumPostEntry> GetForumPosts(int courseId, int lessonId);

        /// <summary>
        /// Gets forum posts in bulk.
        /// </summary>
        /// <param name="courseLessons"> Dictionary with key as CourseId and value as List of Lesson Ids corresponding to that course Id.</param>
        /// <returns>Dictionary with key as course Id and value as Dictionary with key as lesson Id and value as list of forum posts corresponding to that lesson Id.</returns>
        Dictionary<int, Dictionary<int, List<ForumPostEntry>>> GetForumPostsBulk(Dictionary<int, List<int>> courseLessons);

        /// <summary>
        /// Posts to forum.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        int PostToForum(int courseId, ForumPostEntry post);

        /// <summary>
        /// Posts to forums in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        bool PostToForumBulk(Dictionary<int, List<ForumPostEntry>> forumPosts);

        /// <summary>
        /// Deletes forum post.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        int DeleteForumPost(int courseId, ForumPostEntry post);

        /// <summary>
        /// Deletes forum posts in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        bool DeleteForumPostBulk(Dictionary<int, List<ForumPostEntry>> forumPosts);

        /// <summary>
        /// Post course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        int AddOrUpdateCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID);

        /// <summary>
        /// Post course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        bool AddOrUpdateCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID);

        /// <summary>
        /// Delete course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        int DeleteCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID);

        /// <summary>
        /// Delete course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        bool DeleteCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID);
    }
}
