// ***********************************************************************
// <copyright file="DBConfigurationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Newtonsoft.Json;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="DBConfigurationManager" />
    /// </summary>
    internal class DBConfigurationManager : IDBConfigurationManager
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBConfigurationManager ";

        /// <summary>
        /// Defines the dbConfigMgr
        /// </summary>
        internal static DBConfigurationManager dbConfigMgr;

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Prevents a default instance of the <see cref="DBConfigurationManager"/> class from being created.
        /// </summary>
        private DBConfigurationManager()
        {
        }

        /// <summary>
        /// The CreateDBConfiguration
        /// </summary>
        /// <returns>The <see cref="DBConfigurationManager"/></returns>
        public static DBConfigurationManager CreateDBConfiguration()
        {
            dbConfigMgr = new DBConfigurationManager
            {
                dbAccessLayer = DBAccessLayer.Instance
            };

            return dbConfigMgr;
        }

        /// <summary>
        /// The CloseDatabaseConnection
        /// </summary>
        public void CloseDatabaseConnection()
        {
            try
            {
                dbConfigMgr.dbAccessLayer.CloseDatabaseConnection();
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The OpenDatabaseConnection
        /// </summary>
        public void OpenDatabaseConnection()
        {
            try
            {
                dbConfigMgr.dbAccessLayer.OpenDatabaseConnection();
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The GetUserProfileDetailsFromDB
        /// </summary>
        /// <returns>The <see cref="List{UserProfileItem}"/></returns>
        public List<UserProfileItem> GetUserProfileDetailsFromDB()
        {
            List<UserProfileItem> currentUser = new List<UserProfileItem>();
            try
            {
                currentUser = dbConfigMgr.dbAccessLayer.GetUserDetailsFromDB();
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetUserProfileDetailsFromDB " + ex.Message);
                throw;
            }
            return currentUser;
        }

        /// <summary>
        /// The InsertOrUpdateUserProfileDetailsInDB
        /// </summary>
        /// <param name="userProfileItems">The userProfileItems<see cref="List{UserProfileItem}"/></param>
        public void InsertOrUpdateUserProfileDetailsInDB(List<UserProfileItem> userProfileItems)
        {
            try
            {
                UserProfileModel currentUser = new UserProfileModel
                {
                    ProfileFields = userProfileItems,
                    ProfileFieldsJson = JsonConvert.SerializeObject(userProfileItems),
                    UniqueIdentifier = userProfileItems.FirstOrDefault(x => x.MappingId == (int)ProfileFields.UniqueId)?.Value?.ToString()
                };

                // in case of update profile element
                if (string.IsNullOrWhiteSpace(currentUser.UniqueIdentifier) && userProfileItems?.Count == 1)
                {
                    List<UserProfileItem> userDetails = this.dbAccessLayer.GetUserDetailsFromDB();
                    UserProfileItem profileItemToUpdate = userDetails?.FirstOrDefault(x => x.MappingId == userProfileItems[0].MappingId);
                    if (userProfileItems[0].Type == StringConstants.ProfileMultiSelectType)
                    {
                        profileItemToUpdate.Value = new List<string>(userProfileItems[0].Value as List<string>);
                    }
                    else
                    {
                        profileItemToUpdate.Value = userProfileItems[0].Value;
                    }

                    currentUser.ProfileFields = userDetails;
                    currentUser.ProfileFieldsJson = JsonConvert.SerializeObject(userDetails);
                    currentUser.UniqueIdentifier = userDetails?.FirstOrDefault(x => x.MappingId == (int)ProfileFields.UniqueId)?.Value?.ToString();
                }

                this.dbAccessLayer.insert(DatabaseConstants.TABLE_USER, currentUser);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error InsertOrUpdateUserProfileDetailsInDB " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The DeleteUserProfileDetailsFromDB
        /// </summary>
        /// <param name="deleteUserData">The deleteUserData<see cref="List{UserProfileItem}"/></param>
        public void DeleteUserProfileDetailsFromDB(List<UserProfileItem> deleteUserData)
        {
            try
            {
                dbConfigMgr.dbAccessLayer.delete(DatabaseConstants.TABLE_USER, deleteUserData);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The DeleteQuizzes
        /// </summary>
        /// <param name="quizList">The quizList<see cref="List{Quiz}"/></param>
        public void DeleteQuizzes(List<Quiz> quizList)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.DeleteQuizzes(quizList);
        }

        /// <summary>
        /// The DeleteQuestions
        /// </summary>
        /// <param name="questionList">The questionList<see cref="List{Question}"/></param>
        public void DeleteQuestions(List<Question> questionList)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.DeleteQuestions(questionList);
        }

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateLocalUserScore(double score, int quizId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.UpdateLocalUserScore(score, quizId);
        }

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateExamAttempts(int userAttempts, int quizId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.UpdateExamAttempts(userAttempts, quizId);
        }

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public int GetNumberOfQuizQuestions(int quizId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            return dbQuizManager.GetNumberOfQuizQuestions(quizId);
        }

        /// <summary>
        /// The GetAllQuizzes
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Quiz}"/></returns>
        public List<Quiz> GetAllQuizzes(int courseId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            return dbQuizManager.GetAllQuizzes(courseId);
        }

        /// <summary>
        /// The InsertOrUpdateQuizzes
        /// </summary>
        /// <param name="quizzes">The quizzes<see cref="List{Quiz}"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        public void InsertOrUpdateQuizzes(List<Quiz> quizzes, int courseId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.InsertOrUpdateQuizzes(quizzes, courseId);
        }

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <returns>The <see cref="List{Question}"/></returns>
        public List<Question> GetQuizQuestions(int quizId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            return dbQuizManager.GetQuizQuestions(quizId);
        }

        /// <summary>
        /// The InsertOrUpdateQuizQuestions
        /// </summary>
        /// <param name="quizQuestions">The quizQuestions<see cref="List{Question}"/></param>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        public void InsertOrUpdateQuizQuestions(List<Question> quizQuestions, int quizId)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.InsertOrUpdateQuizQuestions(quizQuestions, quizId);
        }

        /// <summary>
        /// Saves the user quiz attempt.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">The submit answer.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        public void SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            dbQuizManager.SaveUserQuizAttempt(quizId, submitAnswer, completionPercentage);
        }

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="courseItems">The course items.</param>
        /// <returns>Dictionary where quizId is key and Value is list of submitted answers for that quiz</returns>
        public Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> courseItems)
        {
            IDBQuizManager dbQuizManager = DBQuizManager.Instance;
            return dbQuizManager.GetAllNotSyncedCourseQuiz(courseItems);
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetAllJobs()
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            return dbJobManager.GetAllJobs();
        }

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetJobDetails(int Id)
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            return dbJobManager.GetJobDetails(Id);
        }

        /// <summary>
        /// The GetAllDownloadedJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetAllDownloadedJobs()
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            return dbJobManager.GetAllDownloadedJobs();
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void SetJobDetails(Job Job, int CourseValue)
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            dbJobManager.SetJobDetails(Job, CourseValue);
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="JobList">The JobList<see cref="List{Job}"/></param>
        public void SetJobDetails(List<Job> JobList)
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            dbJobManager.SetJobDetails(JobList);
        }

        /// <summary>
        /// The DeleteJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        public void DeleteJobs(List<Job> JobsList)
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            dbJobManager.DeleteJobs(JobsList);
        }

        /// <summary>
        /// The UpdateJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        public void UpdateJobs(List<Job> JobsList)
        {
            IDBJobManager dbJobManager = DBJobManager.Instance;
            dbJobManager.UpdateJobs(JobsList);
        }

        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        public List<Course> GetAllCourses()
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.GetAllCourses();
        }

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetails(int Id)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.GetCourseDetails(Id);
        }

        /// <summary>
        /// The GetCourseDetailsByCategory
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetailsByCategory(int courseId)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.GetCourseDetailsByCategory(courseId);
        }

        /// <summary>
        /// The GetCourseDetailsByPrimaryKey
        /// </summary>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetailsByPrimaryKey(int _courseId)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.GetCourseDetailsByPrimaryKey(_courseId);
        }

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        public void SetCourseComplete()
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.SetCourseComplete();
        }

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        public void DownloadCourse()
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.DownloadCourse();
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(Course course, int OrganizationValue)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.SetCourseDetails(course, OrganizationValue);
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(List<Course> courses, int OrganizationValue)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.SetCourseDetails(courses, OrganizationValue);
        }

        /// <summary>
        /// The SetCategoryCourseDetails
        /// </summary>
        /// <param name="categoryCourses">The categoryCourses<see cref="List{Model.CategoryCourse}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCategoryCourseDetails(List<Model.CategoryCourse> categoryCourses, int OrganizationValue)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.SetCategoryCourseDetails(categoryCourses, OrganizationValue);
        }

        /// <summary>
        /// The DeleteCourses
        /// </summary>
        /// <param name="deleteList">The deleteList<see cref="List{Course}"/></param>
        public void DeleteCourses(List<Course> deleteList)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.DeleteCourses(deleteList);
        }

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        public void UpdateCourseToken(int courseId, string token, double timestamp)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.UpdateCourseToken(courseId, token, timestamp);
        }

        /// <summary>
        /// The UpdateCourseCertificate
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void UpdateCourseCertificate(Course courseObj)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.UpdateCourseCertificate(courseObj);
        }

        /// <summary>
        /// The GetAllLessons
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllLessons(int courseId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            return dbLessonManager.GetAllLessons(courseId);
        }

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonDetails(int Id)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            return dbLessonManager.GetLessonDetails(Id);
        }

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllDownloadedLessons()
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            return dbLessonManager.GetAllDownloadedLessons();
        }

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{SecondaryContent}"/></returns>
        public List<SecondaryContent> GetSecondaryContentOfLesson(int lessonId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            return dbLessonManager.GetSecondaryContentOfLesson(lessonId);
        }

        /// <summary>
        /// The SetSecondaryContentDetails
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.SetSecondaryContentDetails(secondaryContentList, lessonId);
        }

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        public void SetLessonComplete()
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.SetLessonComplete();
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="Lesson">The Lesson<see cref="Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(Lesson Lesson, int lessonId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.SetLessonDetails(Lesson, lessonId);
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="LessonList">The LessonList<see cref="List{Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(List<Lesson> LessonList, int lessonId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.SetLessonDetails(LessonList, lessonId);
        }

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        public void DeleteDownloadedLesson(Lesson lesson)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.DeleteDownloadedLesson(lesson);
        }

        /// <summary>
        /// The DeleteLessons
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{Lesson}"/></param>
        public void DeleteLessons(List<Lesson> lessonList)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            dbLessonManager.DeleteLessons(lessonList);
        }

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        public string GetLessonName(int lessonId)
        {
            IDBLessonManager dbLessonManager = DBLessonManager.Instance;
            return dbLessonManager.GetLessonName(lessonId);
        }

        /// <summary>
        /// The GetAllCategories
        /// </summary>
        public void GetAllCategories()
        {
            IDBCategoryManager dbOrgManager = DBCategoryManager.Instance;
            dbOrgManager.GetAllCategories();
        }

        /// <summary>
        /// The GetCategoryDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        public void GetCategoryDetails(int Id)
        {
            IDBCategoryManager dbOrgManager = DBCategoryManager.Instance;
            dbOrgManager.GetCategoryDetails(Id);
        }

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="category">The category<see cref="Category"/></param>
        public void SetCategoryDetails(Category category)
        {
            IDBCategoryManager dbOrgManager = DBCategoryManager.Instance;
            dbOrgManager.SetCategoryDetails(category);
        }

        /// <summary>
        /// The SetAllCategoryDetails
        /// </summary>
        /// <param name="categoryList">The categoryList<see cref="List{Model.Category}"/></param>
        public void SetAllCategoryDetails(List<Model.Category> categoryList)
        {
            IDBCategoryManager dbOrgManager = DBCategoryManager.Instance;
            dbOrgManager.SetAllCategoryDetails(categoryList);
        }

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="insertList">The insert list.</param>
        /// <param name="updateList">The update list.</param>
        /// <param name="deleteList">The delete list.</param>
        /// <param name="deleteCategoryCourseList">The deleteCategoryCourseList<see cref="List{CategoryCourse}"/></param>
        public void SetCategoryDetails(List<Category> insertList, List<Category> updateList, List<Category> deleteList, List<CategoryCourse> deleteCategoryCourseList)
        {
            IDBCategoryManager dbOrgManager = DBCategoryManager.Instance;
            dbOrgManager.SetCategoryDetails(insertList, updateList, deleteList, deleteCategoryCourseList);
        }

        /// <summary>
        /// The SetAllCourseItems
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{CourseItem}"/></param>
        /// <param name="updateList">The updateList<see cref="List{CourseItem}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void SetAllCourseItems(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj)
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            dbCourseItemManager.SetCourseItemDetails(insertList, updateList, deleteList, courseObj);
        }

        /// <summary>
        /// Sets the learning flow type of the course object.
        /// </summary>
        /// <param name="courseObj">The insertList<see cref="Course"/></param>
        public void SetLearningFlowType(Course courseObj)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            dbCourseManager.SetLearningFlowType(courseObj);
        }

        /// <summary>
        /// Gets the course content of the course object.
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="CourseContent"/></returns>
        public CourseContent GetCourseContent(Course courseObj)
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            return dbCourseItemManager.GetCourseContent(courseObj);
        }

        /// <summary>
        /// The GetDownloadedCourseItemLessons
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public List<CourseItem> GetDownloadedCourseItemLessons()
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            return dbCourseItemManager.GetDownloadedCourseItemLessons();
        }

        /// <summary>
        /// Clears the state of the synchronize.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="type">The type<see cref="CourseItemType"/></param>
        public void ClearSyncState(List<int> list, CourseItemType type)
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            dbCourseItemManager.ClearSyncState(list, type);
        }

        /// <summary>
        /// Gets all not synced course lessons.
        /// </summary>
        /// <returns>List of not synced course lessons</returns>
        public List<CourseItem> GetAllNotSyncedCourseItems()
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            return dbCourseItemManager.GetAllNotSyncedCourseItems();
        }

        /// <summary>
        /// Updates course module status
        /// </summary>
        /// <param name="courseItemId"></param>
        /// <param name="completionPercentage"></param>
        /// <param name="syncState"></param>
        /// <param name="type"></param>
        /// <returns>Completion Percentage of course after update</returns>
        public double UpdateCourseModuleStatus(int courseItemId, double completionPercentage, int syncState, CourseItemType type)
        {
            IDBCourseItemManager dbCourseItemManager = DBCourseItemManager.Instance;
            return dbCourseItemManager.UpdateCourseModuleStatus(courseItemId, completionPercentage, syncState, type);
        }

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        public List<ForumComment> GetForumCommentsForLesson(int lessonId)
        {
            IDBForumManager dbForumManager = DBForumManager.Instance;
            return dbForumManager.GetForumCommentsForLesson(lessonId);
        }

        /// <summary>
        /// The SetAllForumComments
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{ForumComment}"/></param>
        /// <param name="updateList">The updateList<see cref="List{ForumComment}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{ForumComment}"/></param>
        /// <param name="replyDeleteList">The replyDeleteList<see cref="List{Reply}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetAllForumComments(List<ForumComment> insertList, List<ForumComment> updateList, List<ForumComment> deleteList, List<Reply> replyDeleteList, int lessonId)
        {
            IDBForumManager dbForumManager = DBForumManager.Instance;
            dbForumManager.SetAllForumComments(insertList, updateList, deleteList, replyDeleteList, lessonId);
        }

        /// <summary>
        /// The GetForumCommentForLesson
        /// </summary>
        /// <param name="forumCommentId">The forumCommentId<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="ForumComment"/></returns>
        public ForumComment GetForumCommentForLesson(string forumCommentId, int lessonId)
        {
            IDBForumManager dbForumManager = DBForumManager.Instance;
            return dbForumManager.GetForumCommentForLesson(forumCommentId, lessonId);
        }

        /// <summary>
        /// The SetForumCommentForLesson
        /// </summary>
        /// <param name="forumData">The forumData<see cref="ForumComment"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetForumCommentForLesson(ForumComment forumData, int lessonId)
        {
            IDBForumManager dbForumManager = DBForumManager.Instance;
            dbForumManager.SetForumCommentForLesson(forumData, lessonId);
        }

        /// <summary>
        /// The SaveAnalyticsViewEventKey
        /// </summary>
        /// <param name="analyticsViewEventKey">The analyticsViewEventKey<see cref="string"/></param>
        public void SaveAnalyticsViewEventKey(string analyticsViewEventKey)
        {
            IDBTrackAnalyticsManager dbTrackAnalyticsManage = DBTrackAnalyticsManager.Instance;
            dbTrackAnalyticsManage.SaveAnalyticsViewEventKey(analyticsViewEventKey);
        }

        /// <summary>
        /// The GetAllAnalyticsViewEventKeys
        /// </summary>
        /// <returns>The <see cref="List{AnalyticsEventKeyTracker}"/></returns>
        public List<AnalyticsEventKeyTracker> GetAllAnalyticsViewEventKeys()
        {
            IDBTrackAnalyticsManager dbTrackAnalyticsManage = DBTrackAnalyticsManager.Instance;
            return dbTrackAnalyticsManage.GetAllAnalyticsViewEventsKeys();
        }

        /// <summary>
        /// The DeleteAnalyticsViewEventKey
        /// </summary>
        /// <param name="analyticsViewEventKeyList">The analyticsViewEventKeyList<see cref="List{AnalyticsEventKeyTracker}"/></param>
        public void DeleteAnalyticsViewEventKey(List<AnalyticsEventKeyTracker> analyticsViewEventKeyList)
        {
            IDBTrackAnalyticsManager dbTrackAnalyticsManage = DBTrackAnalyticsManager.Instance;
            dbTrackAnalyticsManage.DeleteAnalyticsViewEventKeys(analyticsViewEventKeyList);
        }

        /// <summary>
        /// Gets all un registered courses.
        /// </summary>
        /// <param name="registrationStatus">The registrationStatus<see cref="EnumHelper.CourseRegistrationStatus"/></param>
        /// <returns></returns>
        public List<Category> GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus registrationStatus)
        {
            IDBCourseRegistrationManager dbCourseRegistrationManager = DBCourseRegistrationManager.Instance;
            return dbCourseRegistrationManager.GetCategoriesByRegistrationStatus(registrationStatus);
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        public void RegisterCourse(Course courseData)
        {
            IDBCourseRegistrationManager dbCourseRegistrationManager = DBCourseRegistrationManager.Instance;
            dbCourseRegistrationManager.RegisterCourse(courseData);
        }

        /// <summary>
        /// The SaveCertificate
        /// </summary>
        /// <param name="state">The state<see cref="int"/></param>
        /// <param name="certificateUrl">The certificateUrl<see cref="string"/></param>
        public void SaveCertificate(int state, string certificateUrl)
        {
            IDBCertificateManager dbCertificateManager = DBCertificateManager.Instance;
            dbCertificateManager.SaveCertificate(state, certificateUrl);
        }

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        public void GetCertificatesAchieved()
        {
            IDBCertificateManager dbCertificateManager = DBCertificateManager.Instance;
            dbCertificateManager.GetCertificatesAchieved();
        }

        /// <summary>
        /// The ClearNotificationSyncState
        /// </summary>
        /// <param name="syncedNotificationIds">The syncedNotificationIds<see cref="List{int}"/></param>
        public void ClearNotificationSyncState(List<int> syncedNotificationIds)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            dbNotificationManager.ClearNotificationSyncState(syncedNotificationIds);
        }

        /// <summary>
        /// The GetAllUnsyncedNotifications
        /// </summary>
        /// <returns>The <see cref="List{NotificationStatusUpdate}"/></returns>
        public List<NotificationStatusUpdate> GetAllUnsyncedNotifications()
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            return dbNotificationManager.GetAllUnsyncedNotifications();
        }

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <param name="limit">The limit<see cref="int"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        public List<Notification> GetNotifications(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly, int limit)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            return dbNotificationManager.GetNotifications(createdBefore, adminOnlyNotifications, retrieveAnnouncementsOnly, limit);
        }

        /// <summary>
        /// The SetNotifications
        /// </summary>
        /// <param name="notificationInsertList">The notificationInsertList<see cref="List{Notification}"/></param>
        /// <param name="notificationUpdateList">The notificationUpdateList<see cref="List{Notification}"/></param>
        public void SetNotifications(List<Notification> notificationInsertList, List<Notification> notificationUpdateList)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            dbNotificationManager.SetNotifications(notificationInsertList, notificationUpdateList);
        }

        /// <summary>
        /// The DeleteNotifications
        /// </summary>
        /// <param name="notificationDeleteList">The notificationDeleteList<see cref="List{Notification}"/></param>
        public void DeleteNotifications(List<Notification> notificationDeleteList)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            dbNotificationManager.DeleteNotifications(notificationDeleteList);
        }

        /// <summary>
        /// The SetNotificationSyncFlag
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        /// <param name="state">The state<see cref="int"/></param>
        public void SetNotificationSyncFlag(int id, int state)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            dbNotificationManager.SetNotificationSyncFlag(id, state);
        }

        /// <summary>
        /// Called should handle thrown Exceptions
        /// </summary>
        /// <param name="notifications"></param>
        /// <param name="syncState"></param>
        public void UpdateNotificationStatus(List<NotificationStatusUpdate> notifications, SyncState syncState)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            dbNotificationManager.UpdateNotificationStatus(notifications, syncState);
        }

        /// <summary>
        /// The GetUnreadNotificationStatus
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool GetUnreadNotificationStatus(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            IDBNotificationManager dbNotificationManager = DBNotificationManager.Instance;
            return dbNotificationManager.GetUnreadNotificationStatus(adminOnlyNotifications, retrieveAnnouncementsOnly);
        }

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        public int CheckShouldAllowDownloadCourseFromDB()
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.CheckShouldAllowDownloadCourseFromDB();
        }

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public bool AddCourseToDownloadQueue(int courseId)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.AddCourseToDownloadQueue(courseId);
        }

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        public bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course)
        {
            IDBCourseManager dbCourseManager = DBCourseManager.Instance;
            return dbCourseManager.RemoveCourseEntryFromDownloadQueue(course);
        }
    }
}
