//-------------------------------------------------------------------------------------
// <copyright file="DataHelper.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper
{
    using System;
    using System.Collections.Generic;
    using Entities;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Data Helper - entry point for all data related activities
    /// </summary>
    public class DataHelper : IDataHelper
    {
        /// <summary>
        /// Database connection string
        /// </summary>
        private string databaseConnectionString;

        /// <summary>
        /// Storage connection string
        /// </summary>
        private string storageConnectionString;

        /// <summary>
        /// Instance of DBHelper class
        /// </summary>
        private IDBHelper databaseHelper;

        /// <summary>
        /// Instance of AzureTableHelper class
        /// </summary>
        private IAzureTableHelper tableHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataHelper"/> class 
        /// </summary>
        public DataHelper()
        {
            this.databaseConnectionString = "INSERT_DATABASE_CONNECTION_STRING_HERE";
            this.storageConnectionString = "INSERT_STORAGE_CONNECTION_STRING_HERE";
            this.databaseHelper = new DBHelper(this.databaseConnectionString);
            this.tableHelper = new AzureTableHelper(this.storageConnectionString);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataHelper"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public DataHelper(string connectionString)
        {
            this.databaseConnectionString = connectionString;
            this.databaseHelper = new DBHelper(this.databaseConnectionString);
        }

        /// <summary>
        /// Create user entry in the MLXUser table
        /// </summary>
        /// <param name="emailAddress">Email address</param>
        /// <param name="createDateTime">Create date time</param>
        /// <param name="changeDateTime">Change date time</param>
        /// <param name="createdBy">Created by</param>
        /// <param name="isActive">Is Active</param>
        /// <param name="organizationID">Organization ID</param>
        /// <param name="roleTypeBitMaskList">Role type bit mask list</param>
        /// <param name="points">User points</param>
        /// <param name="isReferrer">Is Referrer</param>
        /// <param name="isMsp">Is MSP</param>
        /// <param name="firstName">First name</param>
        /// <param name="lastName">Last name</param>
        /// <returns>Output or default value of -1</returns>
        public MLXUser AddUser(string emailAddress, DateTime? createDateTime = default(DateTime?), DateTime? changeDateTime = default(DateTime?), int createdBy = -1, int isActive = 1, int organizationID = 1, int roleTypeBitMaskList = 1, int points = 0, int isReferrer = 0, int isMsp = 0, string firstName = "", string lastName = "")
        {
            return this.databaseHelper.AddUser(emailAddress, createDateTime, changeDateTime, createdBy, isActive, organizationID, roleTypeBitMaskList, points, isReferrer, isMsp, firstName, lastName);
        }

        /// <summary>
        /// Delete user entry from MLXUser table
        /// </summary>
        /// <param name="emailAddress">Email Address</param>
        /// <returns>Delete user id</returns>
        public int DeleteUser(string emailAddress)
        {
            return this.databaseHelper.DeleteUser(emailAddress);
        }

        /// <summary>
        /// Delete user entry from MLXUser table
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>True if successful otherwise false</returns>
        public int DeleteUser(int userId)
        {
            return this.databaseHelper.DeleteUser(userId);
        }

        #region Organization helper methods

        /// <summary>
        /// Add organizations
        /// </summary>
        /// <param name="organizationEntities">List of organization entities</param>
        /// <returns>List of organization entities with created ids</returns>
        public List<OrganizationEntity> AddOrganizations(List<OrganizationEntity> organizationEntities)
        {
            return this.databaseHelper.AddOrganizations(organizationEntities);
        }

        /// <summary>
        /// Add an organization
        /// </summary>
        /// <param name="organizationName">Organization name</param>
        /// <param name="iconUrl">Icon Url</param>
        /// <returns>Created organization</returns>
        public OrganizationEntity AddOrganization(string organizationName, string iconUrl)
        {
            return this.databaseHelper.AddOrganization(organizationName, iconUrl);
        }

        /// <summary>
        /// Delete organizations
        /// </summary>
        /// <param name="organizationIds">List of organization Ids to be deleted</param>
        /// <returns>List of Ids deleted</returns>
        public List<int> DeleteOrganizations(List<int> organizationIds)
        {
            return this.databaseHelper.DeleteOrganizations(organizationIds);
        }

        /// <summary>
        /// Delete organizations
        /// </summary>
        /// <param name="organizationId">List of organization Ids to be deleted</param>
        /// <returns>Boolean value containing the operation status</returns>
        public bool DeleteOrganization(int organizationId)
        {
            return this.databaseHelper.DeleteOrganization(organizationId);
        }

        #endregion

        #region Offer helper methods
        /// <summary>
        /// Add offers (L2). 
        /// </summary>
        /// <param name="offerEntities">List of offer entities</param>
        /// <returns>List of offer entities with created ids</returns>
        public List<OfferEntity> AddOffers(List<OfferEntity> offerEntities)
        {
            return this.databaseHelper.AddOffers(offerEntities);
        }

        /// <summary>
        /// Add a single offer to an organization
        /// </summary>
        /// <param name="organizationId">Organization Id</param>
        /// <param name="offerName">Offer Name</param>
        /// <param name="logoUrl">Logo Url</param>
        /// <returns>Created offer entity</returns>
        public OfferEntity AddOffer(int organizationId, string offerName, string logoUrl)
        {
            return this.databaseHelper.AddOffer(organizationId, offerName, logoUrl);
        }

        /// <summary>
        /// Delete offers (L2s)
        /// </summary>
        /// <param name="offerIds">List of offer Ids to be deleted</param>
        /// <returns>List of offer Ids deleted</returns>
        public List<int> DeleteOffers(List<int> offerIds)
        {
            return this.databaseHelper.DeleteOffers(offerIds);
        }

        /// <summary>
        /// Delete offer (L3)
        /// </summary>
        /// <param name="offerId">Offer Id</param>
        /// <returns>Boolean value defining the operation result</returns>
        public bool DeleteOffer(int offerId)
        {
            return this.databaseHelper.DeleteOffer(offerId);
        }

        #endregion

        #region Course helper methods
        /// <summary>
        /// Add courses (L3)
        /// </summary>
        /// <param name="courseEntities">List of course entities</param>
        /// <returns>List of course entities with created ids</returns>
        public List<CourseEntity> AddCourses(List<CourseEntity> courseEntities)
        {
            return this.databaseHelper.AddCourses(courseEntities);
        }

        /// <summary>
        /// Add a single course to an offer
        /// </summary>
        /// <param name="courseName">Course Name</param>
        /// <param name="courseDescription">Course Description</param>
        /// <param name="iconUrl">Icon Url</param>
        /// <param name="offerId">Offer Id</param>
        /// <param name="courseRegistrationFlow">Course Registration Flow</param>
        /// <returns>Course created</returns>
        public CourseEntity AddCourse(string courseName, string courseDescription, string iconUrl, int offerId, Microsoft.Learning.Mlx.Models.CourseRegistrationFlow courseRegistrationFlow)
        {
            return this.databaseHelper.AddCourse(courseName, courseDescription, iconUrl, offerId, courseRegistrationFlow);
        }

        /// <summary>
        /// Delete courses
        /// </summary>
        /// <param name="courseIds">List of course Ids to be deleted</param>
        /// <returns>Ids of the courses deleted</returns>
        public List<int> DeleteCourses(List<int> courseIds)
        {
            return this.databaseHelper.DeleteCourses(courseIds);
        }

        /// <summary>
        /// Delete courses
        /// </summary>
        /// <param name="courseId">Course Id to be deleted</param>
        /// <returns>Boolean value containing the operation status</returns>
        public bool DeleteCourse(int courseId)
        {
            return this.databaseHelper.DeleteCourse(courseId);
        }

        #endregion

        #region User-course mapping helper methods

        /// <summary>
        /// Add users to a course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userIds">List of User Ids</param>
        /// <returns>Id of users successfully added</returns>
        public List<int> AddUsersToCourse(int courseId, List<int> userIds)
        {
            return this.databaseHelper.AddUsersToCourse(courseId, userIds);
        }

        /// <summary>
        /// Add a single user to a course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <returns>Boolean value containing the operation success status</returns>
        public bool AddUserToCourse(int courseId, int userId)
        {
            return this.databaseHelper.AddUserToCourse(courseId, userId);
        }

        /// <summary>
        /// Remove users from course
        /// </summary>
        /// <param name="courseid">Course Id</param>
        /// <param name="userIds">List of user Ids to be removed</param>
        /// <returns>List of user Ids deleted successfully</returns>
        public List<int> RemoveUsersFromCourse(int courseid, List<int> userIds)
        {
            return this.databaseHelper.RemoveUsersFromCourse(courseid, userIds);
        }

        /// <summary>
        /// Remove user from course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">List of user Ids to be removed</param>
        /// <returns>Boolean value containing operation success status</returns>
        public bool RemoveUserFromCourse(int courseId, int userId)
        {
            return this.databaseHelper.RemoveUserFromCourse(courseId, userId);
        }

        #endregion

        /// <summary>
        /// Update course item publish status
        /// </summary>
        /// <param name="courseItemId">Course Item Id</param>
        /// <param name="publishStatus">Publish status, 1 -> published, 0 -> unpublished</param>
        /// <returns>True if query executed successfully, false otherwise</returns>
        public bool UpdateCourseItemPublishStatus(int courseItemId, int publishStatus)
        { 
            return this.databaseHelper.UpdateCourseItemPublishStatus(courseItemId, publishStatus);
        }

        /// <summary>
        /// Update course publish status
        /// </summary>
        /// <param name="courseID">Course ID</param>
        /// <param name="publishStatus">Publish status, 1 -> published, 0 -> unpublished</param>
        /// <returns>True if query executed successfully, false otherwise</returns>
        public bool UpdateCoursePublishStatus(int courseID, int publishStatus)
        {
            return this.databaseHelper.UpdateCoursePublishStatus(courseID, publishStatus);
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
            return this.tableHelper.CreateForumPostEntry(userId, lessonId, message);
        }

        /// <summary>
        /// Gets the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>List of Forum Post Entry.</returns>
        public IEnumerable<ForumPostEntry> GetForumPosts(int courseId, int lessonId)
        {
            return this.tableHelper.GetForumPosts(courseId, lessonId);
        }

        /// <summary>
        /// Gets forum posts in bulk.
        /// </summary>
        /// <param name="courseLessons"> Dictionary with key as CourseId and value as List of Lesson Ids corresponding to that course Id.</param>
        /// <returns>Dictionary with key as course Id and value as Dictionary with key as lesson Id and value as list of forum posts corresponding to that lesson Id.</returns>
        public Dictionary<int, Dictionary<int, List<ForumPostEntry>>> GetForumPostsBulk(Dictionary<int, List<int>> courseLessons)
        {
            return this.tableHelper.GetForumPostsBulk(courseLessons);
        }

        /// <summary>
        /// Posts to forum.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        public int PostToForum(int courseId, ForumPostEntry post)
        {
            return this.tableHelper.PostToForum(courseId, post);
        }

        /// <summary>
        /// Posts to forums in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool PostToForumBulk(Dictionary<int, List<ForumPostEntry>> forumPosts)
        {
            return this.tableHelper.PostToForumBulk(forumPosts);
        }

        /// <summary>
        /// Deletes forum post.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="post">The post.</param>
        /// <returns>Success status.</returns>
        public int DeleteForumPost(int courseId, ForumPostEntry post)
        {
            return this.tableHelper.DeleteForumPost(courseId, post);
        }

        /// <summary>
        /// Deletes forum posts in bulk.
        /// </summary>
        /// <param name="forumPosts">Dictionary with key as Course Id and value as list of forum posts corresponding to that course id.</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool DeleteForumPostBulk(Dictionary<int, List<ForumPostEntry>> forumPosts)
        {
            return this.tableHelper.DeleteForumPostBulk(forumPosts);
        }

        /// <summary>
        /// Post course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        public int AddOrUpdateCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID)
        {
            return this.tableHelper.AddOrUpdateCourseUsageData(activityAndUsageData, organizationID);
        }

        /// <summary>
        /// Post course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool AddOrUpdateCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID)
        {
            return this.tableHelper.AddOrUpdateCourseUsageDataBulk(usageDataList, organizationID);
        }

        /// <summary>
        /// Delete course usage data to Azure Table
        /// </summary>
        /// <param name="activityAndUsageData">ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Whether successful or failure Http status code</returns>
        public int DeleteCourseUsageData(ActivityAndUsageData activityAndUsageData, string organizationID)
        {
            return this.tableHelper.DeleteCourseUsageData(activityAndUsageData, organizationID);
        }

        /// <summary>
        /// Delete course usage data to Azure Table in bulk
        /// </summary>
        /// <param name="usageDataList">List of ActivityAndUsageData model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Boolean value indicating the bulk operation success status</returns>
        public bool DeleteCourseUsageDataBulk(List<ActivityAndUsageData> usageDataList, string organizationID)
        {
            return this.tableHelper.DeleteCourseUsageDataBulk(usageDataList, organizationID);
        }

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="userEmailAddress">The user email address.</param>
        /// <returns>List of users added</returns>
        public List<MLXUser> AddUsers(List<string> userEmailAddress)
        {
            return this.databaseHelper.AddUsers(userEmailAddress);
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Deleted user id list</returns>
        public List<int> DeleteUsers(List<int> userIds)
        {
            return this.databaseHelper.DeleteUsers(userIds);
        }

        /// <summary>
        /// Adds the lessons.
        /// </summary>
        /// <param name="lessonNames">The lesson names.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of lessons</returns>
        public List<Lesson> AddLessonsToCourse(List<string> lessonNames, int courseId)
        {
            return this.databaseHelper.AddLessonsToCourse(lessonNames, courseId);
        }

        /// <summary>
        /// Gets all lessons.
        /// </summary>
        /// <returns>List of lessons</returns>
        public List<Lesson> GetAllLessons()
        {
            return this.databaseHelper.GetAllLessons();
        }

        /// <summary>
        /// Gets all quiz.
        /// </summary>
        /// <returns>List of quiz</returns>
        public List<KC> GetAllQuizzes()
        {
            return this.databaseHelper.GetAllQuizzes();
        }

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns>
        /// List of users
        /// </returns>
        public List<MLXUser> GetAllUsers()
        {
            return this.databaseHelper.GetAllUsers();
        }

        /// <summary>
        /// Gets all courses.
        /// </summary>
        /// <returns>List of courses</returns>
        public List<Course> GetAllCourses()
        {
            return this.databaseHelper.GetAllCourses();
        }

        /// <summary>
        /// Gets all offers.
        /// </summary>
        /// <returns>
        /// List of offers
        /// </returns>
        public List<Offer> GetAllOffers()
        {
            return this.databaseHelper.GetAllOffers();
        }

        /// <summary>
        /// Adds the lesson to course.
        /// </summary>
        /// <param name="lessonName">Lesson name</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns Lesson</returns>
        public Lesson AddLessonToCourse(string lessonName, int courseId)
        {
            return this.databaseHelper.AddLessonToCourse(lessonName, courseId);
        }

        /// <summary>
        /// Add question to question bank
        /// </summary>
        /// <param name="questionContent">Question content</param>
        /// <param name="answer">Answer to question</param>
        /// <param name="answerOptions">Answer options</param>
        /// <param name="questionTypeId">Question type</param>
        /// <param name="isActive">Is active</param>
        /// <param name="isPrivate">Is private</param>
        /// <param name="createDateTime">Create date time</param>
        /// <param name="answerComments">Answer comments</param>
        /// <param name="usageCount">Usage count</param>
        /// <param name="isShuffleAnswers">Is shuffle answers</param>
        /// <param name="weightage">Weightage given to question</param>
        /// <returns>Question ID if successful, -1 otherwise</returns>
        public int AddQuestion(string questionContent, string answer, string answerOptions, int questionTypeId = 2, int isActive = 1, int isPrivate = 0, DateTime? createDateTime = null, string answerComments = "", int usageCount = 0, int isShuffleAnswers = 0, int weightage = 1)
        {
            return this.databaseHelper.AddQuestion(questionContent, answer, answerOptions, questionTypeId, isActive, isPrivate, createDateTime, answerComments, usageCount, isShuffleAnswers, weightage);
        }

        /// <summary>
        /// Add question to quiz
        /// </summary>
        /// <param name="quizId">Quiz ID</param>
        /// <param name="questionId">Question ID</param>
        /// <param name="displayOrder">Display order</param>
        /// <returns>Quiz question ID if successful, -1 otherwise</returns>
        public int AddQuestionToKC(int quizId, int questionId, int displayOrder = 1)
        {
            return this.databaseHelper.AddQuestionToKC(quizId, questionId, displayOrder);
        }

        /// <summary>
        /// Add quiz to course
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="courseId">Course ID</param>
        /// <param name="totalScore">The total score.</param>
        /// <param name="totalQuestions">The total questions.</param>
        /// <param name="createDateTime">The create date time.</param>
        /// <param name="startDateTime">The start date time.</param>
        /// <param name="endDateTime">The end date time.</param>
        /// <param name="isShuffleQuestions">The is shuffle questions.</param>
        /// <param name="isCertificationKc">The is certification quiz.</param>
        /// <param name="canRetakeQuiz">The can retake quiz.</param>
        /// <param name="isAnswerCorrectnessHidden">The is answer correctness hidden.</param>
        /// <param name="isSurvey">The is survey.</param>
        /// <returns>Quiz object</returns>
        public KC AddKcToCourse(string title, int courseId, int totalScore = 100, int totalQuestions = 0, DateTime? createDateTime = default(DateTime?), DateTime? startDateTime = default(DateTime?), DateTime? endDateTime = default(DateTime?), int isShuffleQuestions = 0, int isCertificationKc = 0, int canRetakeQuiz = 0, int isAnswerCorrectnessHidden = 0, int isSurvey = 0)
        {
            return this.databaseHelper.AddKcToCourse(title, courseId, totalScore, totalQuestions, createDateTime, startDateTime, endDateTime, isShuffleQuestions, isCertificationKc, canRetakeQuiz, isAnswerCorrectnessHidden, isSurvey);
        }

        /// <summary>
        /// Add quizzes to course
        /// </summary>
        /// <param name="quizTitles">The quiz titles.</param>
        /// <param name="courseId">Course ID</param>
        /// <returns>List of KC</returns>
        public List<KC> AddKcsToCourse(List<string> quizTitles, int courseId)
        {
            return this.databaseHelper.AddKcsToCourse(quizTitles, courseId);
        }

        /// <summary>
        /// Get learner answers
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="moduleId">Module Id</param>
        /// <returns>List of learner answers</returns>
        public List<LearnerKcAnswersEntity> GetLearnerAnswers(int userId, int moduleId)
        {
            return this.databaseHelper.GetLearnerAnswers(userId, moduleId);
        }

        /// <summary>
        /// Get learner progress
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="moduleId">Module Id</param>
        /// <returns>List of learner progress entity</returns>
        public List<LearnerModuleProgressEntity> GetLearnerProgress(int userId, int courseId, int moduleId)
        {
            return this.databaseHelper.GetLearnerProgress(userId, courseId, moduleId);
        }

        /// <summary>
        /// Deletes the course item.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>
        /// Deleted course item id
        /// </returns>
        public int DeleteCourseItem(int courseItemId)
        {
            return this.databaseHelper.DeleteCourseItem(courseItemId);
        }

        /// <summary>
        /// Deletes the course items.
        /// </summary>
        /// <param name="courseItemIds">The course item ids.</param>
        /// <returns>
        /// Deleted course item ids
        /// </returns>
        public List<int> DeleteCourseItems(List<int> courseItemIds)
        {
            return this.databaseHelper.DeleteCourseItems(courseItemIds);
        }
    }
}
