// ***********************************************************************
// <copyright file="DBAccessLayer.cs" 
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
    using System.Reflection;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Newtonsoft.Json;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using SQLiteNetExtensions.Extensions;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Manager.DBManager.DatabaseConstants;

    /// <summary>
    /// Defines the <see cref="DBAccessLayer" />
    /// </summary>
    public sealed class DBAccessLayer
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBAccessLayer: ";

        /// <summary>
        /// Defines the database
        /// </summary>
        public SQLiteConnection database;

        /// <summary>
        /// Defines the collisionLock
        /// </summary>
        private static readonly object collisionLock = new object();

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBAccessLayer> DBLayer =
            new Lazy<DBAccessLayer>(() => new DBAccessLayer());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBAccessLayer"/> class from being created.
        /// </summary>
        private DBAccessLayer()
        {
            this.IntializeDatabase();
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBAccessLayer Instance => DBLayer.Value;

        /// <summary>
        /// Appends immediate stack trace and innerException info, and throws new DBManagerError which logs onto AppCenter
        /// </summary>
        /// <param name="message">Custom error message</param>
        /// <param name="ex">Thrown Exception that needs to be handled</param>
        private void HandleDBException(string message, Exception ex)
        {
            message = LOG_TAG + message + ": " + ex.Message + "\n";
            if (null != ex.StackTrace)
            {
                message += "StackTrace: " + ex.StackTrace + "\n";
            }

            Debug.WriteLine(message);
            throw new ErrorManager.DBManagerError(message, ex.InnerException);
        }

        /// <summary>
        /// Intializes the database.
        /// </summary>
        private void IntializeDatabase()
        {
            try
            {
                this.openDatabase();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error Intializing Database", ex);
            }
        }

        /// <summary>
        /// The OpenDBConnection
        /// </summary>
        /// <returns>The <see cref="SQLiteConnection"/></returns>
        private SQLiteConnection OpenDBConnection()
        {
            SQLiteConnection conn = null;
            try
            {
                conn = DependencyService.Get<ISQLite>().GetConnection();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error opening Database", ex);
            }
            return conn;
        }

        /// <summary>
        /// The CreateMECTables
        /// </summary>
        /// <param name="conn">The conn<see cref="SQLiteConnection"/></param>
        private void CreateMECTables(SQLiteConnection conn)
        {
            try
            {
                conn.BeginTransaction();
                conn.CreateTable<Category>();
                conn.CreateTable<Course>();
                conn.CreateTable<CategoryCourse>();
                conn.CreateTable<CourseItem>();
                conn.CreateTable<Lesson>();
                conn.CreateTable<Quiz>();
                conn.CreateTable<Question>();
                conn.CreateTable<Job>();
                conn.CreateTable<JobCourse>();
                conn.CreateTable<SecondaryContent>();
                //conn.CreateTable<ProfileElement>();
                conn.CreateTable<ForumComment>();
                conn.CreateTable<Reply>();
                conn.CreateTable<AnalyticsEventKeyTracker>();
                conn.CreateTable<Notification>();
                conn.CreateTable<UserProfileModel>();
                conn.CreateTable<DownloadQueue>();
                conn.Commit();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error creating database tables", ex);
            }
        }

        /// <summary>
        /// Closes the database connection. Delete sqlite file is happening once the connection closed.
        /// </summary>
        public void CloseDatabaseConnection()
        {
            try
            {
                this.database.Close();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error creating database tables", ex);
            }
        }

        /// <summary>
        /// Opens the database connection. It will create the connection and tables.
        /// </summary>
        public void OpenDatabaseConnection()
        {
            this.IntializeDatabase();
        }

        /// <summary>
        /// Handles database upgrade changes in case where auto migration
        /// is not taken care by SQlite.Net package
        /// </summary>
        /// <param name="db">Sqlite database connection</param>
        /// <param name="oldVersion">old version</param>
        /// <param name="newVersion">new version</param>
        private void onUpgrade(SQLiteConnection db, int oldVersion, int newVersion)
        {
            /**
             * Needs handling of Column updates on table and other db upgrade changes
             */
            Debug.WriteLine(LOG_TAG + "Database onupgrade " + oldVersion + " " + newVersion);


            //Added loop for db version updates. if suppose app's old version is 0, and user needs to update app from 0 to db version 4, then through for loop app will update from 0 to 4 one by one, like first to 1 db version, then to 2 db version, then to 3 db version and then to 4.
            for (int i = oldVersion + 1; i <= newVersion; i++)
            {
                switch (i)
                {
                    case 2:
                        this.UpdateJobTable(db);
                        break;
                    case 4:
                        this.HandleDBMigrationChanges(db);
                        break;
                    case 5:
                        this.UpdateForumTable(db);
                        break;
                    case 6:
                        this.UpdateLogin(db);
                        break;
                    case 7:
                        {
                            this.HandleDBChangesForCategoryCourses(db);
                            this.HandleDBChangesForUserProfile(db);
                        }
                        break;
                    case 8:
                        this.HandleDBChangesForUserProfileV2(db);
                        break;
                    case 9:
                        this.HandleDBChangesForCourseAssessments(db);
                        break;
                    default:
                        break;

                }
            }
        }

        /// <summary>
        /// The UpdateLogin
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void UpdateLogin(SQLiteConnection db)
        {
            AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
        }

        /// <summary>
        /// The UpdateForumTable
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void UpdateForumTable(SQLiteConnection db)
        {
            try
            {
                this.database.DropTable<ForumComment>();
                this.database.DropTable<Reply>();
                this.database.CreateTable<ForumComment>();
                this.database.CreateTable<Reply>();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating Forum Comment and Reply Tables", ex);
            }
        }

        /// <summary>
        /// The UpdateJobTable
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void UpdateJobTable(SQLiteConnection db)
        {
            try
            {
                this.database.DropTable<Job>();
                this.database.CreateTable<Job>();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating Job Table", ex);
            }
        }

        /// <summary>
        /// The GetLocalQuizId
        /// </summary>
        /// <param name="quizServerId">The quizServerId<see cref="int"/></param>
        /// <returns>The <see cref="int"/></returns>
        private int GetLocalQuizId(int quizServerId)
        {
            int result = -1;
            try
            {
                CourseItem courseItem = this.database.Table<CourseItem>().Where(Ci => Ci.ItemType == (int)CourseItemType.Quiz && Ci.Id == quizServerId).FirstOrDefault();
                if (courseItem != null)
                {
                    Quiz quizItem = this.database.Table<Quiz>().Where(Q => Q.CourseItemId == courseItem._courseItemid).FirstOrDefault();
                    if (quizItem != null)
                    {
                        result = quizItem._id;
                    }
                    else
                    {
                        throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure,
                                        new Exception(LocResources.AppResource.DatabaseOperationFailure));
                    }
                }
                else
                {
                    throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure,
                                       new Exception(LocResources.AppResource.DatabaseOperationFailure));
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error getting local quiz id from server quiz id", ex);
            }

            return result;
        }

        /// <summary>
        /// Gets the course details by category.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        internal List<Course> GetCourseDetailsByCategory(int courseId)
        {
            List<Course> result = null;

            string CategoryCourseQuery = "SELECT course.* FROM Course course " +
                           "INNER JOIN CategoryCourse catCourse " +
                           "ON course._id = catCourse.CourseId " +
                          "INNER JOIN Category category " +
                          "ON catCourse.CategoryId = category._id " +
                          "WHERE course.Id = ?";

            try
            {
                List<Course> query = this.database.Query<Course>(CategoryCourseQuery, new object[] { courseId });
                result = query.ToList();

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetCourseDetailsByCategory database", ex);
            }
            return result;
        }

        /// <summary>
        /// Updates the user answer.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        public void UpdateUserAnswer(int quizId, List<SubmitAnswer> submitAnswers)
        {
            try
            {
                int localQuizId = this.GetLocalQuizId(quizId);
                foreach (SubmitAnswer answer in submitAnswers)
                {
                    string updateCourseItemQuery = "UPDATE Question SET UserAnswer = ?  WHERE Question.Id == ? AND Question.QuizId == ?;";
                    List<Question> query = this.database.Query<Question>(updateCourseItemQuery, new object[] { answer.Answer, answer.QuestionId, localQuizId });
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating Question table", ex);
            }
        }

        /// <summary>
        /// Saves the user quiz attempt.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        public void SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage)
        {
            try
            {
                this.UpdateUserAnswer(quizId, submitAnswers);
                this.UpdateCourseModuleStatus(quizId, completionPercentage, (int)SyncState.NotSynced, CourseItemType.Quiz);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error SaveUserQuizAttempt", ex);
            }
        }

        /// <summary>
        /// Checks the current db version and if db version change is found
        /// updates the user_version of database with given version. Invokes
        /// the onUpgrade function to handle db upgrade changes
        /// </summary>
        /// <param name="db">Sqlite database connection</param>
        private void CheckNotifyDatabaseUpgrade(SQLiteConnection db)
        {
            try
            {
                this.database.BeginTransaction();

                /**
                 * Get the current db version
                 */
                SQLiteCommand cmd = db.CreateCommand("PRAGMA user_version", new object[] { });
                int oldDbVersion = (int)cmd.ExecuteScalar<int>();
                if (oldDbVersion < DatabaseConstants.DATABASE_VERSION)
                {
                    /**
                     * Set the db version
                     */
                    string queryStr = string.Format("PRAGMA user_version={0}", DatabaseConstants.DATABASE_VERSION);
                    SQLiteCommand updCmd = db.CreateCommand(queryStr);
                    updCmd.ExecuteNonQuery();
                }

                if (oldDbVersion > 0 && oldDbVersion < DatabaseConstants.DATABASE_VERSION)
                {
                    this.onUpgrade(db, oldDbVersion, DatabaseConstants.DATABASE_VERSION);
                }

                this.database.Commit();

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error execute PRAGMA", ex);
            }
        }

        /// <summary>
        /// The openDatabase
        /// </summary>
        private void openDatabase()
        {
            try
            {
                /**
                 * Ensuring connection establistment and db creation
                 * before any requests(Create,insert,delete) are sent to db.
                 */
                this.database = this.OpenDBConnection();
                this.CreateMECTables(this.database);
                /**
                 * Handling upgrade Database
                 */
                this.CheckNotifyDatabaseUpgrade(this.database);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error open database", ex);
            }
        }

        /// <summary>
        /// The insert
        /// </summary>
        /// <param name="tableName">The tableName<see cref="string"/></param>
        /// <param name="dbObject">The dbObject<see cref="object"/></param>
        /// <returns>The <see cref="int"/></returns>
        public int insert(string tableName, object dbObject)
        {
            int numberOfRows = -1;

            if (dbObject == null)
            {
                return -1;
            }
            try
            {
                lock (collisionLock)
                {
                    switch (tableName)
                    {
                        case DatabaseConstants.TABLE_COURSE:
                            {
                                Course course = (Course)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    List<Course> CourseList = this.GetCourseDataById(course.Id);
                                    if (CourseList.Count == 1)
                                    {
                                        numberOfRows = this.database.Update(course);
                                    }
                                    else
                                    {
                                        numberOfRows = this.database.Insert(course);
                                    }
                                });
                                this.database.Commit();
                                Debug.WriteLine(LOG_TAG + "InsertAsync rowid" + numberOfRows);
                                break;
                            }
                        case DatabaseConstants.TABLE_QUESTION:
                            {
                                Question question = (Question)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    numberOfRows = this.database.Insert(question);
                                });
                                this.database.Commit();
                                Debug.WriteLine(LOG_TAG + "InsertAsync rowid" + numberOfRows);
                                break;
                            }
                        case DatabaseConstants.TABLE_CATEGORY:
                            {

                                Category organization = (Category)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    List<Category> OrganizationList = this.GetCategoryDataById(organization.Id);
                                    if (OrganizationList.Count == 1)
                                    {
                                        numberOfRows = this.database.Update(organization);
                                    }
                                    else
                                    {
                                        numberOfRows = this.database.Insert(organization);
                                    }
                                });
                                this.database.Commit();
                                Debug.WriteLine(LOG_TAG + "InsertAsync rowid" + numberOfRows);
                                break;
                            }
                        case DatabaseConstants.TABLE_CATEGORY_COURSE:
                            {

                                CategoryCourse OrgCourse = (CategoryCourse)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    numberOfRows = this.database.Insert(OrgCourse);
                                });
                                this.database.Commit();
                                // numberOfRows = await database.InsertWithChildren(OrgCourse);
                                Debug.WriteLine(LOG_TAG + "InsertAsync rowid" + numberOfRows);
                                break;
                            }
                        case DatabaseConstants.TABLE_USER:
                            {
                                UserProfileModel profileObjects = (UserProfileModel)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    this.database.InsertOrReplace(profileObjects);
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_NOTIFICATION:
                            {
                                Notification notification = (Notification)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    List<Notification> databaseNotificationList = this.GetNotificationByPrimaryKeyOrServerKey(notification._id, notification.NotificationId);
                                    if (databaseNotificationList != null && databaseNotificationList.Count > 0)
                                    {
                                        //// Notification already exists
                                        Notification dbNotification = databaseNotificationList.FirstOrDefault();

                                        //// Check if the notification status in the database is already ahead the notification status being set...in this case dont update db status
                                        if (UtilityHelper.NotificationStatusComparator((NotificationStatus)dbNotification.Status, (NotificationStatus)notification.Status) > 0)
                                        {
                                            notification.Status = dbNotification.Status;
                                        }

                                        numberOfRows = this.database.Update(notification);
                                    }
                                    else
                                    {
                                        //// Notification does not exists
                                        numberOfRows = this.database.Insert(notification);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_DOWNLOAD_QUEUE:
                            {
                                DownloadQueue downloadQueueObject = (DownloadQueue)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    this.database.InsertOrReplace(downloadQueueObject);
                                });
                                this.database.Commit();
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException(string.Format("Error insert into {0} table", tableName), ex);
            }
            return numberOfRows;
        }

        /// <summary>
        /// The delete
        /// </summary>
        /// <param name="tableName">The tableName<see cref="string"/></param>
        /// <param name="dbObject">The dbObject<see cref="object"/></param>
        public void delete(string tableName, object dbObject)
        {
            try
            {
                lock (collisionLock)
                {
                    switch (tableName)
                    {
                        case DatabaseConstants.TABLE_COURSE:
                            {
                                List<Course> courseList = (List<Course>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Course course in courseList)
                                    {
                                        this.database.Delete(course);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_LESSON:
                            {
                                List<Lesson> lessonList = (List<Lesson>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Lesson lesson in lessonList)
                                    {
                                        this.database.Delete(lesson);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_QUIZ:
                            {
                                List<Quiz> quizList = (List<Quiz>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Quiz quiz in quizList)
                                    {
                                        this.database.Delete(quiz);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_QUESTION:
                            {
                                List<Question> questionList = (List<Question>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Question question in questionList)
                                    {
                                        this.database.Delete(question);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_JOB:
                            {
                                List<Job> jobList = (List<Job>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Job job in jobList)
                                    {
                                        this.database.Delete(job);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_AnalyticsEventKeyTracker:
                            {
                                List<AnalyticsEventKeyTracker> pageViewEventList = (List<AnalyticsEventKeyTracker>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (AnalyticsEventKeyTracker pageViewEvent in pageViewEventList)
                                    {
                                        this.database.Delete(pageViewEvent);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_USER:
                            {
                                UserProfileModel profileModel = (UserProfileModel)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    this.database.Delete(profileModel);
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_DOWNLOAD_QUEUE:
                            {
                                DownloadQueue downloadQueueModel = (DownloadQueue)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    this.database.Delete(downloadQueueModel);
                                });
                                this.database.Commit();
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException(string.Format("Error delete into {0} table", tableName), ex);
            }
        }

        /// <summary>
        /// The update
        /// </summary>
        /// <param name="tableName">The tableName<see cref="string"/></param>
        /// <param name="dbObject">The dbObject<see cref="object"/></param>
        public void update(string tableName, object dbObject)
        {
            try
            {
                lock (collisionLock)
                {
                    switch (tableName)
                    {
                        case DatabaseConstants.TABLE_JOB:
                            {
                                List<Job> jobList = (List<Job>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Job job in jobList)
                                    {
                                        this.database.Update(job);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        case DatabaseConstants.TABLE_COURSE:
                            {
                                List<Course> courseList = (List<Course>)dbObject;
                                this.database.RunInTransaction(() =>
                                {
                                    foreach (Course course in courseList)
                                    {
                                        this.database.Update(course);
                                    }
                                });
                                this.database.Commit();
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException(string.Format("Error update into {0} table", tableName), ex);
            }
        }

        /// <summary>
        /// The HandleDBChangesForUserProfile
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        public void HandleDBChangesForUserProfile(SQLiteConnection db)
        {
            try
            {
                List<UserProfileTemp> UserList = null;
                UserProfileTemp currentUser = new UserProfileTemp();
                this.database.RunInTransaction(() =>
                {
                    string UserCourseQuery = "SELECT * FROM UserProfile";
                    List<UserProfileTemp> query = this.database.Query<UserProfileTemp>(UserCourseQuery);
                    UserList = query.ToList();
                    currentUser = UserList.FirstOrDefault();
                    int i = 1;

                    if (currentUser != null)
                    {
                        List<ProfileElement> profileObjects = new List<ProfileElement>();
                        Dictionary<string, string> userDict = new Dictionary<string, string>();

                        PropertyInfo[] propInfos = currentUser.GetType().GetProperties();

                        foreach (PropertyInfo prop in propInfos)
                        {
                            string key = prop.Name;
                            object valueObj = prop.GetValue(currentUser, null);
                            string value = (valueObj == null) ? string.Empty : valueObj.ToString();

                            userDict.Add(key, value);
                        }

                        foreach (string userValue in userDict.Keys)
                        {
                            if (userValue != "IsComplete")
                            {
                                ProfileElement profileElement = new ProfileElement
                                {
                                    Key = userValue,
                                    Value = userDict[userValue],
                                    Editable = (userValue == "UniqueId") ? false : true,
                                    MappingId = -1,
                                    DisplayOrder = i++
                                };
                                profileObjects.Add(profileElement);
                            }
                        }

                        foreach (ProfileElement elem in profileObjects)
                        {
                            this.database.Insert(elem);
                        }
                    }

                    string dropUserQuery = "DROP TABLE UserProfile";
                    this.database.Query<UserProfileTemp>(dropUserQuery);

                });
                this.database.Commit();

                Settings.IsProfileCompleted = false;
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetUserDetailsFromDB database", ex);
            }
        }

        /// <summary>
        /// The GetUserDetailsFromDB
        /// </summary>
        /// <returns>The <see cref="List{UserProfileItem}"/></returns>
        public List<UserProfileItem> GetUserDetailsFromDB()
        {
            List<UserProfileItem> itemList = new List<UserProfileItem>();

            try
            {
                UserProfileModel userDetails = this.database.Table<UserProfileModel>().FirstOrDefault();
                if (userDetails != null && !string.IsNullOrWhiteSpace(userDetails.ProfileFieldsJson))
                {
                    itemList.AddRange(JsonConvert.DeserializeObject<List<UserProfileItem>>(userDetails.ProfileFieldsJson));
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetUserDetailsFromDB database", ex);
            }

            return itemList;
        }

        /// <summary>
        /// The GetCoursesFromAllOrganizations
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        private List<Course> GetCoursesFromAllOrganizations()
        {
            List<Course> Result = null;

            /*string orgIdQueryStr = "(SELECT Organization.Id from Organization)";
            string OrgCourseQuery = "SELECT course._id,course.Id,course.Name,course.Grade,course.Level,course.Description,course.Url,course.Status,course.contentURL,course.Offline,course.Logo FROM Course course " +
                "INNER JOIN OrganizationCourse orgCourse " +
                            "ON course._id = orgCourse.CourseId " +
                "INNER JOIN Organization organization " +
                            "ON orgCourse.OrganizationId = organization._id " +
                "WHERE organization.Id IN "+ orgIdQueryStr;*/
            string OrgCourseQuery = "SELECT * FROM Course";
            try
            {

                List<Course> query = this.database.Query<Course>(OrgCourseQuery);
                Result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetCoursesFromAllOrganizations database", ex);
            }

            return Result;
        }

        /// <summary>
        /// The GetLessonsByCourse
        /// </summary>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonsByCourse(int CourseValue)
        {
            string lessonColumns = "lesson._id,lesson.Id,lesson.ThumbUrl,lesson.Name,lesson.LessonContentUrl,lesson.LessonDownloadUrl" +
                ",lesson.isCompleted,lesson.isLocal,lesson.LocalPath,lesson.BytesReceived,lesson.TotalBytesToReceive" +
                ",lesson.ProgressPercentage,lesson.LessonSizeOnDisk,lesson.isExam,lesson.ServerCourseId,lesson.VideoTextTracks,lesson.TextTracksLocal";

            string lessonCourseQuery = "SELECT " + lessonColumns + " FROM Lesson lesson " +
                  "INNER JOIN Course course " +
                  "ON lesson.CourseId = course._id " +
                  "WHERE course.Id = ?";

            List<Lesson> query = this.database.Query<Lesson>(lessonCourseQuery, new object[] { CourseValue });
            List<Lesson> lessonList = query.ToList();


            // TODO: removing commented code
            /* List<Lesson> lessonList = new List<Lesson>();
             try
             {                
                 List<Course> CourseList = GetCourseDataById(CourseValue);
                 if (CourseList.Count == 1)
                 {
                     Course parentCourse = CourseList.ElementAt(0);
                     Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                     .FindWithChildren<Course>(database, parentCourse._id);
                     if (parentChildCourse != null && parentChildCourse.CourseLessons != null)
                     {
                         lessonList.AddRange(parentChildCourse.CourseLessons);
                     }
                 }
             } catch (Exception ex)
             {
                 Debug.WriteLine(LOG_TAG + "Error GetLessonsByCourse database: " + ex.Message);
                 throw new ErrorManager.DBManagerError(ex.Message, ex.InnerException);
             }*/
            return lessonList;
        }

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{SecondaryContent}"/></returns>
        public List<SecondaryContent> GetSecondaryContentOfLesson(int lessonId)
        {
            string secondaryContentLessonQuery = "SELECT * FROM SecondaryContent secondaryContent " +
                  "WHERE secondaryContent.lessonId = ?";

            List<SecondaryContent> query = this.database.Query<SecondaryContent>(secondaryContentLessonQuery, new object[] { lessonId });
            List<SecondaryContent> secondaryContentList = query.ToList();
            return secondaryContentList;
        }

        /// <summary>
        /// Gets the category data by identifier.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns></returns>
        private List<Category> GetCategoryDataById(int Id)
        {
            List<Category> result = null;
            try
            {
                TableQuery<Category> query = this.database.Table<Category>().Where(v => v.Id == Id);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetCategoryDataById database", ex);
            }
            return result;
        }

        /// <summary>
        /// Gets all not synced courses.
        /// </summary>
        /// <returns>List of all not synced courses</returns>
        public List<Course> GetAllNotSyncedCourses()
        {
            List<Course> courseResultList = null;
            string NotSyncedCourseQuery = "SELECT * FROM Course where EntitiesSyncCounter > ? ";
            try
            {
                List<Course> query = this.database.Query<Course>(NotSyncedCourseQuery, new object[] { StringConstants.ResetCourseCounter });
                courseResultList = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetNotSyncedCourses database", ex);
            }

            return courseResultList;
        }

        /// <summary>
        /// Gets all not synced course lessons.
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <returns>List of all not synced course lessons</returns>
        private List<CourseItem> GetAllNotSyncedCourseItems(Course course)
        {
            List<CourseItem> courseItemsResultList = null;
            try
            {
                courseItemsResultList = this.GetCourseContent(course).CourseItems;
                courseItemsResultList = courseItemsResultList?.Where(c => c.SyncStateEnum == (int)SyncState.NotSynced).ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllNotSyncedCourseItems database", ex);
            }

            return courseItemsResultList;
        }

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="courseItems">The courseItems<see cref="List{CourseItem}"/></param>
        /// <returns>Get All Not Synced Course Quiz</returns>
        public Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> courseItems)
        {
            Dictionary<int, List<SubmitAnswer>> dict = new Dictionary<int, List<SubmitAnswer>>();
            try
            {
                foreach (CourseItem ci in courseItems)
                {
                    int localQuizId = this.GetLocalQuizId(ci.Id);
                    List<SubmitAnswer> offlineSubmittedAnswers = null;
                    string NotSyncedCourseQuizQuery = "SELECT UserAnswer As Answer, Id As QuestionId FROM Question where QuizId == ? ";
                    List<SubmitAnswer> QuizQuery = this.database.Query<SubmitAnswer>(NotSyncedCourseQuizQuery, new object[] { localQuizId });

                    offlineSubmittedAnswers = QuizQuery.ToList();
                    dict.Add(ci.Id, offlineSubmittedAnswers);
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllNotSyncedCourseQuiz database", ex);
            }
            return dict;
        }

        /// <summary>
        /// The GetAllNotSyncedCourseItems
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public List<CourseItem> GetAllNotSyncedCourseItems()
        {
            List<CourseItem> courseItemsResultList = new List<CourseItem>();
            try
            {
                List<Course> courseResultList = this.GetAllNotSyncedCourses();
                foreach (Course item in courseResultList)
                {
                    List<CourseItem> notSyncedCourseItems = this.GetAllNotSyncedCourseItems(item);
                    if (notSyncedCourseItems != null)
                    {
                        courseItemsResultList.AddRange(notSyncedCourseItems);
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllNotSyncedCourseItems database", ex);
            }
            return courseItemsResultList;
        }

        /// <summary>
        /// The GetAllCoursesFromOrganizations
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        public List<Course> GetAllCoursesFromOrganizations()
        {
            List<Course> courseResultList = null;
            try
            {
                courseResultList = this.GetCoursesFromAllOrganizations();
                /* TableQuery<Organization> query = database.Table<Organization>();
                 List<Organization> orgList = query.ToList();               
                 foreach (Organization organization in orgList)
                 {
                     courseResultList.AddRange(GetCoursesByOrganization(organization.Id));
                     /*Organization parentChildOrg = SQLiteNetExtensions.Extensions.ReadOperations
                                                 .FindWithChildren<Organization>(database, organization._id);
                     if (parentChildOrg != null && parentChildOrg.orgCourses != null)
                     {
                         foreach (OrganizationCourse organizationCourse in parentChildOrg.orgCourses)
                         {
                             TableQuery<Course> courseQuery = database.Table<Course>().Where(v => v._id == organizationCourse.CourseId);
                            // List<Course> courseReadItem = courseQuery.ToList();
                             courseResultList.AddRange(courseQuery.ToList());
                         }
                     }*/
                //}
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllCoursesFromOrganizations database", ex);
            }

            return courseResultList;
        }

        /**
         * Reads DB for downloaded lessons from all organization/courses
         * @return list of downloaded lessons
         *         null no downloaded lessons
         */
        /// <summary>
        /// The GetAllDownloadedLesson
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllDownloadedLesson()
        {
            List<Lesson> downloadedLessons = null;

            /* string orgIdQueryStr = "(SELECT Organization.Id from Organization)";
             string OrgCourseQuery = "SELECT "+lessonColumns+" FROM Lesson lesson " +
                 "INNER JOIN Course course " +
                   "ON lesson.CourseId = course._id " +
                 "INNER JOIN OrganizationCourse orgCourse " +
                             "ON course._id = orgCourse.CourseId " +
                 "INNER JOIN Organization organization " +
                             "ON orgCourse.OrganizationId = organization._id " +
                 "WHERE lesson.isLocal = 3 AND organization.Id IN " + orgIdQueryStr;*/
            string allDownloadedLessonsQuery = "SELECT * FROM Lesson WHERE lesson.isLocal = ?";
            try
            {
                List<Lesson> query = this.database.Query<Lesson>(allDownloadedLessonsQuery, new object[] { (int)LessonStatus.Local });
                downloadedLessons = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetCoursesFromAllOrganizations database", ex);
            }
            /*  foreach (Lesson lesson in downloadedLessons)
              {
                  lesson.course = new Course();
                  lesson.course.Id = CourseValue;
              }*/
            /* List<Lesson> downloadedLessons = new List<Lesson>();
             try
             {
                 TableQuery<Organization> query = database.Table<Organization>();
                 List<Organization> orgList = query.ToList();

                 foreach (Organization organization in orgList)
                 {
                     Organization parentChildOrg = SQLiteNetExtensions.Extensions.ReadOperations
                                                 .FindWithChildren<Organization>(database, organization._id);
                     if (parentChildOrg != null && parentChildOrg.orgCourses != null)
                     {
                         foreach (OrganizationCourse organizationCourse in parentChildOrg.orgCourses)
                         {
                             Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                .FindWithChildren<Course>(database, organizationCourse.CourseId);
                             IEnumerable<Lesson> childLessons = parentChildCourse.CourseLessons.Where(l => l.isLocal == true);
                             if (childLessons.Count() > 0)
                             {
                                 downloadedLessons.AddRange(childLessons);
                             }
                         }
                     }
                 }
             }
             catch (Exception ex)
             {
                 Debug.WriteLine(LOG_TAG + "Error reading downloaded lessons " + ex.Message);
                 throw new ErrorManager.DBManagerError(ex.Message, ex.InnerException);
             }*/

            return downloadedLessons;
        }

        /// <summary>
        /// The GetCourseDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Course}"/></returns>
        public List<Course> GetCourseDataById(int Id)
        {
            List<Course> result = null;
            try
            {
                TableQuery<Course> query = this.database.Table<Course>().Where(v => v.Id == Id);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading courses", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetCourseDataByPrimaryKey
        /// </summary>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Course}"/></returns>
        public List<Course> GetCourseDataByPrimaryKey(int _courseId)
        {
            List<Course> result = null;
            try
            {
                TableQuery<Course> query = this.database.Table<Course>().Where(v => v._id == _courseId);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading courses", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetLessonDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonDataById(int Id)
        {
            List<Lesson> result = null;
            try
            {
                result = this.GetCourseLessonDataById(Id);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading courses", ex);
            }
            return result;
        }

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        public string GetLessonName(int lessonId)
        {
            string lessonName = string.Empty;
            try
            {
                string lessonCourseQuery = "SELECT * FROM CourseItem ci WHERE ci.Id == ? AND ci.ItemType == ? ";

                List<CourseItem> query = this.database.Query<CourseItem>(lessonCourseQuery, new object[] { lessonId, (int)CourseItemType.Lesson });
                CourseItem courseItem = query.FirstOrDefault();

                if (courseItem != null)
                {
                    lessonName = courseItem.Title;
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading lesson name", ex);
            }
            return lessonName;
        }

        /// <summary>
        /// The GetSecondaryDataByContentUrl
        /// </summary>
        /// <param name="contentUrl">The contentUrl<see cref="string"/></param>
        /// <returns>The <see cref="List{SecondaryContent}"/></returns>
        public List<SecondaryContent> GetSecondaryDataByContentUrl(string contentUrl)
        {
            List<SecondaryContent> result = null;
            try
            {
                TableQuery<SecondaryContent> query = this.database.Table<SecondaryContent>().Where(v => v.contentUrl == contentUrl);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading secondary data of lesson", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetJobDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetJobDataById(int Id)
        {
            List<Job> result = null;
            try
            {
                TableQuery<Job> query = this.database.Table<Job>().Where(v => v.Id == Id);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading courses", ex);
            }
            return result;
        }

        /// <summary>
        /// The insertCourseWithChildren
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void insertCourseWithChildren(Course course, int OrganizationValue)
        {
            if (OrganizationValue <= 0)
            {
                this.HandleDBException("Missing Organization Id", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    Category organization = null;
                    List<Category> OrganizationList = this.GetCategoryDataById(OrganizationValue);
                    if (OrganizationList.Count == 1)
                    {
                        Category parentOrg = OrganizationList.ElementAt(0);
                        Category parentChildOrg = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Category>(this.database, parentOrg._id);
                        if (parentChildOrg == null)
                        {
                            organization = parentOrg;
                        }
                        else
                        {
                            organization = parentChildOrg;
                        }
                    }
                    /**
                    * Create mapping of organization id and saved course
                    */
                    if (organization != null)
                    {
                        this.database.RunInTransaction(() =>
                        {
                            CategoryCourse organizationCourse = new CategoryCourse();
                            course.CategoryCourses = new List<CategoryCourse>
                            {
                                organizationCourse
                            };
                            SQLiteNetExtensions.Extensions.WriteOperations.InsertWithChildren(this.database, course);
                            if (organization.categoryCourses == null)
                            {
                                organization.categoryCourses = new List<CategoryCourse>();
                            }
                            organization.categoryCourses.Add(organizationCourse);
                            SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, organization);
                        });
                        this.database.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertCourseWithChildren database", ex);
            }
        }

        /// <summary>
        /// Inserts the category courses with children.
        /// </summary>
        /// <param name="category">The category<see cref="Category"/></param>
        /// <param name="categoryCoursesList">The list courses.</param>
        public void InsertCategoryCoursesWithChildren(Category category, List<CategoryCourse> categoryCoursesList)
        {

            if (category == null)
            {
                this.HandleDBException("Missing Category", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    Category parentCategory = this.GetParentCategory(category.Id);

                    /**
                    * Create mapping of category id and saved course
                    */
                    if (parentCategory != null)
                    {
                        foreach (CategoryCourse categoryCourse in categoryCoursesList)
                        {
                            this.InsertUpdateCategoryCourseData(parentCategory, categoryCourse);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertCourseWithChildren database", ex);
            }
        }

        /// <summary>
        /// Inserts the update category course data.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <param name="categoryCourse">The category courses list.</param>
        private void InsertUpdateCategoryCourseData(Category category, CategoryCourse categoryCourse)
        {
            Course course = categoryCourse.Course;
            List<Course> CourseList = this.GetCourseDataById(course.Id);
            if (CourseList.Count == 0)
            {
                course.CategoryCourses = new List<CategoryCourse>
                {
                    categoryCourse
                };
                SQLiteNetExtensions.Extensions.WriteOperations.InsertWithChildren(this.database, course);
                if (category.categoryCourses == null)
                {
                    category.categoryCourses = new List<CategoryCourse>();
                }
                category.categoryCourses.Add(categoryCourse);
                SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, category);
            }
            else
            {
                Course parentCourse = CourseList.ElementAt(0);
                Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                .FindWithChildren<Course>(this.database, parentCourse._id);
                if (parentChildCourse == null)
                {
                    course._id = parentCourse._id;
                    course.CategoryCourses = new List<CategoryCourse>();
                }
                else
                {
                    course.CategoryCourses = parentChildCourse.CategoryCourses;
                    course._id = parentChildCourse._id;
                    if (parentChildCourse.CourseItemList != null && parentChildCourse.CourseItemList.Count > 0)
                    {
                        course.CourseItemList = parentChildCourse.CourseItemList;
                    }
                }
                bool courseRegisteredOnOrganization = false;
                if (category.categoryCourses != null)
                {
                    foreach (CategoryCourse categoryCourseData in category.categoryCourses)
                    {
                        if (categoryCourseData.CourseId == course._id)
                        {
                            /**
                             * Course registered with category
                             */
                            courseRegisteredOnOrganization = true;
                            break;
                        }
                    }
                }
                if (!courseRegisteredOnOrganization)
                {
                    /**
                     * Same course exists for multiple categories, course
                     * needs to be registered for new category.
                     */
                    CategoryCourse categoryCourseData = new CategoryCourse();
                    this.database.Insert(categoryCourseData);
                    course.CategoryCourses.Add(categoryCourseData);
                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                    if (category.categoryCourses == null)
                    {
                        category.categoryCourses = new List<CategoryCourse>();
                    }
                    category.categoryCourses.Add(categoryCourseData);
                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, category);
                }
                else
                {
                    /**
                     * Course already registered with category, updating data of course
                     */
                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                }
            }
        }

        /// <summary>
        /// Gets the parent caregory.
        /// </summary>
        /// <param name="categoryValue">The category value.</param>
        /// <returns></returns>
        private Category GetParentCategory(int categoryValue)
        {
            Category category = null;
            List<Category> categoryList = this.GetCategoryDataById(categoryValue);
            if (categoryList.Count == 1)
            {
                Category parentCategory = categoryList.ElementAt(0);
                Category parentChildCategory = SQLiteNetExtensions.Extensions.ReadOperations
                                                .FindWithChildren<Category>(this.database, parentCategory._id);
                if (parentChildCategory == null)
                {
                    category = parentCategory;
                }
                else
                {
                    category = parentChildCategory;
                }
            }
            return category;
        }

        /// <summary>
        /// The insertCourseWithChildren
        /// </summary>
        /// <param name="ListCourses">The ListCourses<see cref="List{Course}"/></param>
        /// <param name="CategoryValue">The CategoryValue<see cref="int"/></param>
        public void insertCourseWithChildren(List<Course> ListCourses, int CategoryValue)
        {

            if (CategoryValue <= 0)
            {
                this.HandleDBException("Missing Organization Id", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    Category organization = null;
                    List<Category> OrganizationList = this.GetCategoryDataById(CategoryValue);
                    if (OrganizationList.Count == 1)
                    {
                        Category parentOrg = OrganizationList.ElementAt(0);
                        Category parentChildOrg = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Category>(this.database, parentOrg._id);
                        if (parentChildOrg == null)
                        {
                            organization = parentOrg;
                        }
                        else
                        {
                            organization = parentChildOrg;
                        }
                    }
                    /**
                    * Create mapping of organization id and saved course
                    */
                    if (organization != null)
                    {

                        // TODO: for multiple organization need to handle
                        // getcourse if it not available perform below
                        // otherwise update children                        
                        foreach (Course course in ListCourses)
                        {
                            List<Course> CourseList = this.GetCourseDataById(course.Id);
                            this.database.RunInTransaction(() =>
                            {
                                if (CourseList.Count == 0)
                                {
                                    course.CategoryCourses = new List<CategoryCourse>();
                                    CategoryCourse organizationCourse = new CategoryCourse();
                                    course.CategoryCourses.Add(organizationCourse);
                                    SQLiteNetExtensions.Extensions.WriteOperations.InsertWithChildren(this.database, course);
                                    if (organization.categoryCourses == null)
                                    {
                                        organization.categoryCourses = new List<CategoryCourse>();
                                    }
                                    organization.categoryCourses.Add(organizationCourse);
                                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, organization);
                                }
                                else
                                {
                                    // TODO: need to handle one course in multiple organizations                                                
                                    Course parentCourse = CourseList.ElementAt(0);
                                    Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                    .FindWithChildren<Course>(this.database, parentCourse._id);
                                    if (parentChildCourse == null)
                                    {
                                        course.CategoryCourses = new List<CategoryCourse>();
                                    }
                                    else
                                    {
                                        course.CategoryCourses = parentChildCourse.CategoryCourses;
                                        course._id = parentChildCourse._id;
                                        if (parentChildCourse.CourseItemList != null && parentChildCourse.CourseItemList.Count > 0)
                                        {
                                            course.CourseItemList = parentChildCourse.CourseItemList;
                                        }
                                    }
                                    bool courseRegisteredOnOrganization = false;
                                    if (organization.categoryCourses != null)
                                    {
                                        foreach (CategoryCourse organCourse in organization.categoryCourses)
                                        {
                                            if (organCourse.CourseId == course._id)
                                            {
                                                /**
                                                 * Course registered with organization
                                                 */
                                                courseRegisteredOnOrganization = true;
                                                break;
                                            }
                                        }
                                    }
                                    if (!courseRegisteredOnOrganization)
                                    {
                                        /**
                                         * Same course exists for multiple organizations, course
                                         * needs to be registered for new organization.
                                         */
                                        CategoryCourse organizationCourse = new CategoryCourse();
                                        this.database.Insert(organizationCourse);
                                        course.CategoryCourses.Add(organizationCourse);
                                        SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                                        if (organization.categoryCourses == null)
                                        {
                                            organization.categoryCourses = new List<CategoryCourse>();
                                        }
                                        organization.categoryCourses.Add(organizationCourse);
                                        SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, organization);
                                    }
                                    else
                                    {
                                        /**
                                         * Course already registered with organization, updating data of course
                                         */
                                        SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                                    }
                                }
                            });
                            this.database.Commit();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertCourseWithChildren database", ex);
            }
        }

        /// <summary>
        /// The insertLessons
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void insertLessons(Lesson lesson, int CourseValue)
        {
            if (CourseValue <= 0)
            {
                this.HandleDBException("Missing Course Id", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    Course course = null;
                    List<Course> CourseList = this.GetCourseDataById(CourseValue);
                    if (CourseList.Count == 1)
                    {
                        Course parentCourse = CourseList.ElementAt(0);
                        Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Course>(this.database, parentCourse._id);
                        if (parentChildCourse == null)
                        {
                            course = parentCourse;
                        }
                        else
                        {
                            course = parentChildCourse;
                        }
                    }
                    /**
                    * Create mapping of course table and lesson table
                    */
                    if (course != null)
                    {
                        this.database.RunInTransaction(() =>
                        {
                            List<Lesson> lessonsSaved = this.GetLessonDataById(lesson.Id);
                            int numberOfRows = 0;
                            if (lessonsSaved.Count == 1)
                            {
                                lesson._id = lessonsSaved.First()._id;
                                lesson.CourseId = lessonsSaved.First().CourseId;
                                numberOfRows = this.database.Update(lesson);
                            }
                            else
                            {
                                numberOfRows = this.database.Insert(lesson);
                            }
                            if (numberOfRows == 1)
                            {
                                if (course.CourseLessons == null)
                                {
                                    course.CourseLessons = new List<Lesson>();
                                }
                                course.CourseLessons.Add(lesson);
                                SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                            }
                        });
                        this.database.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertLessons database", ex);
            }
        }

        /// <summary>
        /// The insertAllLessons
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{Lesson}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void insertAllLessons(List<Lesson> lessonList, int CourseValue)
        {
            if (lessonList == null)
            {
                /**
                 * No lessons to store in db
                 */
                return;
            }
            if (CourseValue <= 0)
            {
                this.HandleDBException("Missing Course Id", new Exception());
            }

            foreach (Lesson lesson in lessonList)
            {
                //  lesson.ServerCourseId = CourseValue;
            }
            try
            {
                lock (collisionLock)
                {
                    Course course = null;
                    List<Course> CourseList = this.GetCourseDataById(CourseValue);
                    if (CourseList.Count == 1)
                    {
                        Course parentCourse = CourseList.ElementAt(0);
                        Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Course>(this.database, parentCourse._id);
                        if (parentChildCourse == null)
                        {
                            course = parentCourse;
                        }
                        else
                        {
                            course = parentChildCourse;
                        }
                    }
                    /**
                    * Create mapping of course table and lesson table
                    */
                    if (course != null)
                    {
                        foreach (Lesson lesson in lessonList)
                        {
                            this.database.RunInTransaction(() =>
                            {
                                List<Lesson> lessonsSaved = this.GetLessonDataById(lesson.Id);
                                int numberOfRows = 0;
                                if (lessonsSaved.Count == 1)
                                {
                                    // Checks the properties of dbObject and serverObject
                                    if (!lessonsSaved.First().Compare(lesson))
                                    {

                                        lesson._id = lessonsSaved.First()._id;
                                        lesson.CourseId = lessonsSaved.First().CourseId;
                                        //Check to know if file changed on Server. 
                                        //If changed we need to remove the download check and make the file again available for download
                                        //Else IF only name change then show its downloaded with updated name.
                                        if (lesson.LessonDownloadUrl == lessonsSaved.First().LessonDownloadUrl)
                                        {
                                            lesson.isLocal = lessonsSaved.First().isLocal;
                                            lesson.LocalPath = lessonsSaved.First().LocalPath;
                                            lesson.TextTracksLocal = lessonsSaved.First().TextTracksLocal;
                                        }
                                    }
                                    numberOfRows = this.database.Update(lesson);
                                }
                                else
                                {
                                    numberOfRows = this.database.Insert(lesson);

                                }
                                if (numberOfRows == 1)
                                {
                                    if (course.CourseLessons == null)
                                    {
                                        course.CourseLessons = new List<Lesson>();
                                    }
                                    course.CourseLessons.Add(lesson);
                                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                                }
                            });
                            this.database.Commit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertAllLessons database", ex);
            }

            // Insert secondary content for all lessons
            try
            {
                foreach (Lesson lesson in lessonList)
                {
                    this.insertSecondaryContentList(lesson.secondaryContent, lesson.Id);
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertAllLessons database", ex);
            }
        }

        /// <summary>
        /// The insertSecondaryContentList
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void insertSecondaryContentList(List<SecondaryContent> secondaryContentList, int lessonId)
        {
            if (secondaryContentList == null)
            {
                return;
            }
            if (lessonId <= 0)
            {
                this.HandleDBException("Missing lesson Id", new Exception());
            }

            try
            {
                lock (collisionLock)
                {
                    Lesson lesson = null;
                    List<Lesson> lessonList = this.GetLessonDataById(lessonId);
                    if (lessonList.Count == 1)
                    {
                        Lesson parentLesson = lessonList.ElementAt(0);
                        Lesson parentChildLesson = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Lesson>(this.database, parentLesson._id);
                        if (parentChildLesson == null)
                        {
                            lesson = parentLesson;
                        }
                        else
                        {
                            lesson = parentChildLesson;
                        }
                    }
                    /**
                    * Create mapping of lesson table and secondaryLesson table
                    */
                    if (lesson != null)
                    {
                        foreach (SecondaryContent secondaryContent in secondaryContentList)
                        {
                            this.database.RunInTransaction(() =>
                            {
                                List<SecondaryContent> secondaryContentSaved = this.GetSecondaryDataByContentUrl(secondaryContent.contentUrl);
                                int numberOfRows = 0;
                                if (secondaryContentSaved.Count == 1)
                                {
                                    numberOfRows = this.database.Update(secondaryContent);
                                }
                                else
                                {
                                    numberOfRows = this.database.Insert(secondaryContent);

                                }
                                if (numberOfRows == 1)
                                {
                                    if (lesson.secondaryContent == null)
                                    {
                                        lesson.secondaryContent = new List<SecondaryContent>();
                                    }
                                    lesson.secondaryContent.Add(secondaryContent);
                                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, lesson);
                                }
                            });
                            this.database.Commit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertSecondaryContent database", ex);
            }
        }

        /// <summary>
        /// The insertCourseJobs
        /// </summary>
        /// <param name="JobList">The JobList<see cref="List{Job}"/></param>
        public void insertCourseJobs(List<Job> JobList)
        {
            if (JobList == null)
            {
                /**
                 * No lessons to store in db
                 */
                return;
            }

            try
            {
                lock (collisionLock)
                {
                    foreach (Job job in JobList)
                    {
                        this.database.RunInTransaction(() =>
                        {
                            List<Job> JobsSaved = this.GetJobDataById(job.Id);

                            if (JobsSaved.Count == 1)
                            {
                                Job jobSavedData = JobsSaved.First();
                                job._id = jobSavedData._id;
                                job.ApplyStatus = jobSavedData.ApplyStatus;
                                SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, job);

                            }
                            else
                            {
                                SQLiteNetExtensions.Extensions.WriteOperations.InsertOrReplaceWithChildren(this.database, job);
                            }

                        });
                        this.database.Commit();
                    }

                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertCourseJobs database", ex);
            }
        }

        /// <summary>
        /// The GetJobsByCourse
        /// </summary>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetJobsByCourse(int CourseValue)
        {
            string jobColumns = "job._id,job.Id,job.Title,job.Organization_Name,job.City,job.Country," +
                "job.Salary,job.Period,job.Type,job.JobPostDate,job.JobValidUpto,job.Status";

            string CourseJobQuery = "SELECT " + jobColumns + " FROM Job job " +
                "INNER JOIN JobCourse jobCourse " +
                          "ON job._id = jobCourse.JobId " +
                "INNER JOIN Course course " +
                          "ON jobCourse.CourseId = course._id " +
                "WHERE course.Id = ?";

            List<Job> query = this.database.Query<Job>(CourseJobQuery, new object[] { CourseValue });
            List<Job> jobList = query.ToList();

            return jobList;
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetAllJobs()
        {
            /* string jobColumns = "job._id,job.Id,job.Title,job.Organization_Name,job.City,job.Country," +
                 "job.Salary,job.Salary_Meta,job.Type,job.JobPostDate,job.JobValidUpto,job.Status";*/

            string AllJobsQuery = "SELECT * FROM Job";

            List<Job> query = this.database.Query<Job>(AllJobsQuery);
            List<Job> jobList = query.ToList();

            return jobList;
        }

        /// <summary>
        /// The UpdateCourseCertificate
        /// </summary>
        /// <param name="courseobj">The courseobj<see cref="Course"/></param>
        public void UpdateCourseCertificate(Course courseobj)
        {
            try
            {
                this.database.Update(courseobj);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error UpdateCourseCertificate database", ex);
            }
        }

        /// <summary>
        /// The HandleDBMigrationChanges
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void HandleDBMigrationChanges(SQLiteConnection db)
        {
            try
            {
                //Rename of db tables to get backup of old db data
                string renameLessonTableQuery = "ALTER TABLE Lesson RENAME TO LessonTempModel";
                string renameQuizTableQuery = "ALTER TABLE Quiz RENAME TO QuizTempModel";
                string renameSecondaryTableQuery = "ALTER TABLE SecondaryContent RENAME TO SecondaryContentTempModel";
                string renameQuestionTableQuery = "ALTER TABLE Question RENAME TO QuestionTempModel";

                int result = this.database.ExecuteScalar<int>(renameLessonTableQuery);
                int resultQuiz = this.database.ExecuteScalar<int>(renameQuizTableQuery);
                int resultse = this.database.ExecuteScalar<int>(renameSecondaryTableQuery);
                int questionrename = this.database.ExecuteScalar<int>(renameQuestionTableQuery);


                List<Course> finalCourseList = db.GetAllWithChildren<Course>(null, true);
                List<Course> finalCourseListWithCourseItems = this.GetDBCourseListWithCourseItems(db);

                this.database.DropTable<Course>();
                this.database.DropTable<LessonTempModel>();
                this.database.DropTable<QuizTempModel>();
                this.database.DropTable<SecondaryContentTempModel>();
                this.database.DropTable<QuestionTempModel>();
                this.database.CreateTable<Course>();
                this.database.CreateTable<CourseItem>();
                this.database.CreateTable<Lesson>();
                this.database.CreateTable<SecondaryContent>();
                this.database.CreateTable<Quiz>();
                this.database.CreateTable<Question>();


                this.HandleDBMigrationForCourses(finalCourseList);
                this.HandleDBMigrationOfCourseItemsWithChildrens(finalCourseListWithCourseItems);

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error HandleDBMigrationChanges", ex);
            }
        }

        /// <summary>
        /// The HandleDBMigrationOfCourseItemsWithChildrens
        /// </summary>
        /// <param name="finalCourseList">The finalCourseList<see cref="List{Course}"/></param>
        private void HandleDBMigrationOfCourseItemsWithChildrens(List<Course> finalCourseList)
        {
            foreach (Course course in finalCourseList)
            {
                this.InsertAllCourseItems(course.CourseItemList, null, null, course);
            }
        }

        /// <summary>
        /// The HandleDBMigrationForCourses
        /// </summary>
        /// <param name="finalCourseList">The finalCourseList<see cref="List{Course}"/></param>
        private void HandleDBMigrationForCourses(List<Course> finalCourseList)
        {
            Category organization = new Category()
            {
                Id = 1,
                Logo = "Dummy Logo",
                Name = "Dummy Name",
                Description = "Dummy Description"
            };
            this.insert(DatabaseConstants.TABLE_CATEGORY, organization);
            int OrganizationValue = organization.Id;
            if (OrganizationValue <= 0)
            {
                this.HandleDBException("Missing Organization Id", new Exception());
            }

            this.insertCourseWithChildren(finalCourseList, OrganizationValue);
        }

        /// <summary>
        /// The GetDBCourseListWithCourseItems
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        /// <returns>The <see cref="List{Course}"/></returns>
        private List<Course> GetDBCourseListWithCourseItems(SQLiteConnection db)
        {
            List<Course> finalCourseList = new List<Course>();
            List<Course> courseList = db.GetAllWithChildren<Course>(null, true);
            foreach (Course course in courseList)
            {
                Course courseData = new Course();
                List<CourseItem> CourseItemListData = new List<CourseItem>();
                courseData.Id = course.Id;
                courseData.Name = course.Name;
                courseData.Offline = course.Offline;
                courseData.Status = course.Status;
                courseData.Url = course.Url;
                courseData.contentURL = course.contentURL;
                courseData.Description = course.Description;
                courseData.Grade = course.Grade;
                courseData.Level = course.Level;
                courseData.Logo = course.Logo;
                courseData.Offline = course.Offline;
                courseData.JobCourses = course.JobCourses;
                course.CategoryCourses = course.CategoryCourses;


                List<LessonTempModel> lessonDataList = this.database.GetAllWithChildren<LessonTempModel>((e => (e.CourseId == course._id)), true);
                List<QuizTempModel> quizDataList = this.database.GetAllWithChildren<QuizTempModel>((e => (e.CourseId == course._id)), true);

                foreach (LessonTempModel lesson in lessonDataList)
                {
                    CourseItem courseItem = new CourseItem
                    {
                        Id = lesson.Id,
                        Title = lesson.Name,
                        Description = lesson.LessonName,
                        ThumbUrl = lesson.ThumbUrl,
                        ItemType = (int)CourseItemType.Lesson,
                        ServerCourseId = course.Id,
                        LessonData = new Lesson
                        {
                            LessonDownloadUrl = lesson.LessonDownloadUrl,
                            LessonContentUrl = lesson.LessonContentUrl,
                            TotalBytesToReceive = lesson.TotalBytesToReceive,
                            ProgressPercentage = lesson.ProgressPercentage,
                            isLocal = lesson.isLocal,
                            LocalPath = lesson.LocalPath,
                            isCompleted = lesson.isCompleted,
                            LessonSizeOnDisk = lesson.LessonSizeOnDisk,
                            TextTracksLocal = lesson.TextTracksLocal
                        }
                    };
                    courseItem.LessonData.ProgressPercentage = lesson.ProgressPercentage;
                    courseItem.LessonData.TotalBytesToReceive = lesson.TotalBytesToReceive;
                    courseItem.LessonData.ProgressPercentage = lesson.ProgressPercentage;
                    courseItem.LessonData.LessonSizeOnDisk = lesson.LessonSizeOnDisk;
                    courseItem.LessonData.isExam = lesson.isExam;
                    CourseItemListData.Add(courseItem);
                }

                foreach (QuizTempModel quiz in quizDataList)
                {
                    CourseItem courseItem = new CourseItem
                    {
                        Id = quiz.Id,
                        Title = quiz.Title,
                        ItemType = (int)CourseItemType.Quiz,
                        ServerCourseId = course.Id,
                        QuizData = new Quiz
                        {
                            StartTime = quiz.StartTime,
                            EndTime = quiz.EndTime,
                            QuizQuestions = new List<Question>()
                        }
                    };
                    foreach (QuestionTempModel questionTempModel in quiz.QuizQuestions)
                    {
                        // Here we have removed UserAnswerExplanation, AnswerOptionsList, CorrectAnswerString
                        // because these are entities that is generated in the view model and has no reason to be stored in the DB
                        // AnswerOptionList and CorrectAnswerString are already marked as [Ignore] in the model
                        // UserAnswerExplanation need not be store in DB as we do not store any user input and the quiz starts afresh
                        Question question = new Question
                        {
                            Id = questionTempModel.Id,
                            QuestionContent = questionTempModel.QuestionContent,
                            QuestionNumberText = questionTempModel.QuestionNumberText,
                            QuestionTypeId = questionTempModel.QuestionTypeId,
                            IsShuffleAnswers = questionTempModel.IsShuffleAnswers,
                            IsCorrect = questionTempModel.IsCorrect,
                            UserAnswer = questionTempModel.UserAnswer,                            
                            Answer = questionTempModel.Answer,
                            AnswerOptions = questionTempModel.AnswerOptions,                                                        
                        };
                        courseItem.QuizData.QuizQuestions.Add(question);
                    }

                    CourseItemListData.Add(courseItem);
                }

                course.CourseItemList = CourseItemListData;

                finalCourseList.Add(course);
            }

            return finalCourseList;
        }

        /// <summary>
        /// The GetCourseQuizzes
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Quiz}"/></returns>
        public List<Quiz> GetCourseQuizzes(int courseId)
        {
            List<Quiz> result = null;
            try
            {
                int? dbCourseId = this.database.Table<Course>().Where(c => c.Id == courseId).Select(c => c._id).FirstOrDefault();
                if (dbCourseId != null)
                {
                    TableQuery<Quiz> query = this.database.Table<Quiz>().Where(v => v.CourseId == dbCourseId);
                    result = query.ToList();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetCourseQuizzes database", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <returns>The <see cref="List{Question}"/></returns>
        public List<Question> GetQuizQuestions(int quizId)
        {
            List<Question> result = null;
            try
            {
                TableQuery<Question> query = this.database.Table<Question>().Where(v => v.QuizId == quizId);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetQuizQuestions database", ex);
            }
            return result;
        }

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateLocalUserScore(double score, int quizId)
        {
            try
            {
                string updateScore = "UPDATE Quiz SET Score = ?  WHERE CourseItemId == ?";
                List<Quiz> query = this.database.Query<Quiz>(updateScore, new object[] { score, quizId });
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error UpdateLocalUserScore database", ex);
            }
        }

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateExamAttempts(int userAttempts, int quizId)
        {
            try
            {
                string updateNumOfUserAttempts = "UPDATE Quiz SET NumOfUserAttempts = ?  WHERE CourseItemId == ?";
                List<Quiz> query = this.database.Query<Quiz>(updateNumOfUserAttempts, new object[] { userAttempts, quizId });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(LOG_TAG + "Error updateNumOfUserAttempts database: " + ex.Message);
                throw new ErrorManager.DBManagerError(ex.Message, ex.InnerException);
            }
        }

        /// <summary>
        /// The GetNumberOfQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <returns>The <see cref="int"/></returns>
        public int GetNumberOfQuizQuestions(int quizId)
        {
            int quizQuestioncount = 0;
            try
            {
                List<Question> getAllQuizQuestions = this.database.Table<Question>().Where(q => q.QuizId == quizId).ToList();
                quizQuestioncount = getAllQuizQuestions.Count();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetNumberOfQuizQuestions database", ex);
            }

            return quizQuestioncount;
        }

        /// <summary>
        /// The InsertOrUpdateQuizzes
        /// </summary>
        /// <param name="quizList">The quizList<see cref="List{Quiz}"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        public void InsertOrUpdateQuizzes(List<Quiz> quizList, int courseId)
        {
            if (quizList == null || quizList.Count == 0)
            {
                /**
                 * No quizzes to store in db
                 */
                return;
            }
            if (courseId <= 0)
            {
                this.HandleDBException("Missing Course Id", new Exception());
            }

            foreach (Quiz quiz in quizList)
            {
                quiz.CourseId = courseId;
            }
            try
            {
                lock (collisionLock)
                {
                    Course course = null;
                    List<Course> courseList = this.GetCourseDataById(courseId);
                    if (courseList.Count == 1)
                    {
                        Course parentCourse = courseList.ElementAt(0);
                        Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<Course>(this.database, parentCourse._id);
                        if (parentChildCourse == null)
                        {
                            course = parentCourse;
                        }
                        else
                        {
                            course = parentChildCourse;
                        }
                    }
                    /**
                    * Create mapping of course table and quiz table
                    */
                    if (course != null)
                    {
                        foreach (Quiz quiz in quizList)
                        {
                            this.database.RunInTransaction(() =>
                            {
                                List<Quiz> quizzesSaved = this.GetQuizDataById(quiz.Id);

                                if (quizzesSaved.Count == 1)
                                {
                                    Quiz parentQuiz = quizzesSaved.ElementAt(0);
                                    Quiz parentQuizWithChildren = SQLiteNetExtensions.Extensions.ReadOperations
                                                    .FindWithChildren<Quiz>(this.database, parentQuiz._id);

                                    quiz._id = parentQuiz._id;
                                    quiz.CourseId = quizzesSaved.First().CourseId;
                                    if (parentQuizWithChildren.QuizQuestions != null && parentQuizWithChildren.QuizQuestions.Count > 0)
                                    {
                                        quiz.QuizQuestions = parentQuizWithChildren.QuizQuestions;
                                    }
                                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, quiz);

                                }
                                else
                                {

                                    quiz.CourseId = course._id;
                                    SQLiteNetExtensions.Extensions.WriteOperations.InsertWithChildren(this.database, quiz);

                                    if (course.CourseQuizzes == null)
                                    {
                                        course.CourseQuizzes = new List<Quiz>();
                                    }
                                    course.CourseQuizzes.Add(quiz);
                                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, course);
                                }
                            });
                            this.database.Commit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertQuizzes database", ex);
            }
        }

        /// <summary>
        /// The InsertOrUpdateQuizQuestions
        /// </summary>
        /// <param name="questionList">The questionList<see cref="List{Question}"/></param>
        /// <param name="quiz">The quiz<see cref="Quiz"/></param>
        public void InsertOrUpdateQuizQuestions(List<Question> questionList, Quiz quiz)
        {
            if (questionList == null || questionList.Count == 0)
            {
                /**
                 * No questions to store in db
                 */
                return;
            }
            if (quiz._id <= 0)
            {
                this.HandleDBException("Missing Quiz Id", new Exception());
            }


            try
            {
                int numberOfRows = 0;
                Quiz parentChildQuiz = SQLiteNetExtensions.Extensions.ReadOperations.FindWithChildren<Quiz>(this.database, quiz._id);
                if (parentChildQuiz != null)
                {
                    quiz = parentChildQuiz;

                    /**
                    * Create mapping of quiz table and questions table
                    */

                    foreach (Question question in quiz.QuizQuestions)
                    {
                        List<Question> questionsSaved = this.GetCourseQuizQuestionDataById(question.Id, quiz._id);

                        if (questionsSaved.Count == 1)
                        {
                            question._id = questionsSaved.First()._id;
                            question.QuizId = questionsSaved.First().QuizId;

                            // delete the existing old quiz and exam data.
                            numberOfRows = numberOfRows + this.database.Delete(question);
                        }
                    }
                }

                // inserting the latest questions to the quiz or exam.
                if (quiz != null && numberOfRows >= 0)
                {

                    foreach (Question question in questionList)
                    {
                        numberOfRows = this.database.Insert(question);

                        if (numberOfRows == 1)
                        {
                            if (quiz.QuizQuestions == null)
                            {
                                quiz.QuizQuestions = new List<Question>();
                            }
                            quiz.QuizQuestions.Add(question);
                            SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, quiz);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertQuizQuestions database", ex);
            }
        }

        /// <summary>
        /// The GetQuizDataById
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <returns>The <see cref="List{Quiz}"/></returns>
        public List<Quiz> GetQuizDataById(int quizId)
        {
            List<Quiz> result = null;
            try
            {
                TableQuery<Quiz> query = this.database.Table<Quiz>().Where(v => v.CourseItemId == quizId);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading Quiz", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetQuestionDataById
        /// </summary>
        /// <param name="questionId">The questionId<see cref="int"/></param>
        /// <returns>The <see cref="List{Question}"/></returns>
        public List<Question> GetQuestionDataById(int questionId)
        {
            List<Question> result = null;
            try
            {
                TableQuery<Question> query = this.database.Table<Question>().Where(v => v.Id == questionId);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading Question", ex);
            }
            return result;
        }

        /// <summary>
        /// The InsertAllCourseItems
        /// </summary>
        /// <param name="CourseItemInsertList">The CourseItemInsertList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseItemUpdateList">The CourseItemUpdateList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseItemDeleteList">The CourseItemDeleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void InsertAllCourseItems(List<CourseItem> CourseItemInsertList, List<CourseItem> CourseItemUpdateList, List<CourseItem> CourseItemDeleteList, Course courseObj)
        {
            this.InsertUpdateCourseItemsList(CourseItemInsertList, courseObj.Id, OperationType.Insert);
            this.InsertUpdateCourseItemsList(CourseItemUpdateList, courseObj.Id, OperationType.Update);
            this.DeleteAllCourseItems(CourseItemDeleteList, courseObj.Id);
        }

        /// <summary>
        /// The InsertUpdateCourseItemsList
        /// </summary>
        /// <param name="CourseItemList">The CourseItemList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <param name="CourseItemDbOperationType">The CourseItemDbOperationType<see cref="OperationType"/></param>
        public void InsertUpdateCourseItemsList(List<CourseItem> CourseItemList, int CourseValue, OperationType CourseItemDbOperationType)
        {
            if (CourseItemList == null || CourseItemList.Count == 0)
            {
                /**
                 * No lessons to store in db
                 */
                return;
            }
            if (CourseValue <= 0)
            {
                this.HandleDBException("Missing Course Id", new Exception());
            }

            foreach (CourseItem courseItem in CourseItemList)
            {
                courseItem.ServerCourseId = CourseValue;
            }

            lock (collisionLock)
            {
                Course course = this.GetParentCourse(CourseValue);

                if (course != null)
                {

                    if (CourseItemDbOperationType == OperationType.Insert)
                    {
                        this.InsertAllCourseItems(CourseItemList, CourseValue, course);
                    }
                    else if (CourseItemDbOperationType == OperationType.Update)
                    {
                        this.UpdateAllCourseItems(CourseItemList, CourseValue, course);
                    }



                }
            }
        }

        /// <summary>
        /// The GetParentCourse
        /// </summary>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        private Course GetParentCourse(int CourseValue)
        {
            Course course = null;
            try
            {
                List<Course> CourseList = this.GetCourseDataById(CourseValue);
                if (CourseList.Count == 1)
                {
                    Course parentCourse = CourseList.ElementAt(0);
                    Course parentChildCourse = SQLiteNetExtensions.Extensions.ReadOperations
                                                    .FindWithChildren<Course>(this.database, parentCourse._id);
                    if (parentChildCourse == null)
                    {
                        course = parentCourse;
                    }
                    else
                    {
                        course = parentChildCourse;
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error Get parent course database", ex);
            }
            return course;
        }

        /// <summary>
        /// The InsertAllCourseItems
        /// </summary>
        /// <param name="CourseItemList">The CourseItemList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <param name="Course">The Course<see cref="Course"/></param>
        public void InsertAllCourseItems(List<CourseItem> CourseItemList, int CourseValue, Course Course)
        {
            lock (collisionLock)
            {
                if (Course != null)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (CourseItem courseItem in CourseItemList)
                        {
                            int numOfRows = this.InsertCourseItem(Course, courseItem);
                            if (numOfRows == 1 && courseItem.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                            {
                                this.InsertUpdateCourseLessons(courseItem.LessonData, courseItem.Id);
                            }
                            else if (numOfRows == 1 && courseItem.ItemType == ConvertValue<int>(CourseItemType.Quiz))
                            {
                                this.InsertUpdateCourseQuiz(courseItem.QuizData, courseItem.Id);
                            }
                        }
                    });
                    this.database.Commit();
                }
            }
        }

        /// <summary>
        /// The UpdateAllCourseItems
        /// </summary>
        /// <param name="CourseItemList">The CourseItemList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        /// <param name="Course">The Course<see cref="Course"/></param>
        public void UpdateAllCourseItems(List<CourseItem> CourseItemList, int CourseValue, Course Course)
        {
            lock (collisionLock)
            {
                if (Course != null)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (CourseItem courseItem in CourseItemList)
                        {
                            int numOfRows = this.UpdateCourseItem(Course, courseItem);
                            if (numOfRows == 1 && courseItem.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                            {
                                this.InsertUpdateCourseLessons(courseItem.LessonData, courseItem.Id);
                            }
                            else
                            {
                                this.InsertUpdateCourseQuiz(courseItem.QuizData, courseItem.Id);
                            }
                        }
                    });
                    this.database.Commit();
                }
            }
        }

        /// <summary>
        /// The InsertCourseItem
        /// </summary>
        /// <param name="Course">The Course<see cref="Course"/></param>
        /// <param name="CourseItem">The CourseItem<see cref="CourseItem"/></param>
        /// <returns>The <see cref="int"/></returns>
        private int InsertCourseItem(Course Course, CourseItem CourseItem)
        {
            int numberOfRows = 0;
            try
            {
                numberOfRows = this.database.Insert(CourseItem);
                if (numberOfRows == 1)
                {
                    /**
                      * Create mapping of course table and CourseItem table
                     */
                    if (Course.CourseItemList == null)
                    {
                        Course.CourseItemList = new List<CourseItem>();
                    }
                    Course.CourseItemList.Add(CourseItem);
                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, Course);
                }

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error InsertCourseItem database", ex);
            }
            return numberOfRows;
        }

        /// <summary>
        /// The UpdateCourseItem
        /// </summary>
        /// <param name="Course">The Course<see cref="Course"/></param>
        /// <param name="CourseItem">The CourseItem<see cref="CourseItem"/></param>
        /// <returns>The <see cref="int"/></returns>
        private int UpdateCourseItem(Course Course, CourseItem CourseItem)
        {
            int numberOfRows = 0;
            try
            {
                numberOfRows = this.database.Update(CourseItem);
                if (numberOfRows == 1)
                {
                    /**
                      * Create mapping of course table and CourseItem table
                     */
                    if (Course.CourseItemList == null)
                    {
                        Course.CourseItemList = new List<CourseItem>();
                    }
                    Course.CourseItemList.Add(CourseItem);
                    SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, Course);
                }

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error InsertCourseItem database", ex);
            }
            return numberOfRows;
        }

        /// <summary>
        /// The DeleteAllCourseItems
        /// </summary>
        /// <param name="CourseItemList">The CourseItemList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        private void DeleteAllCourseItems(List<CourseItem> CourseItemList, int CourseValue)
        {
            try
            {
                if (CourseItemList == null || CourseItemList.Count == 0)
                {
                    /**
                     * No lessons to store in db
                     */
                    return;
                }
                if (CourseValue <= 0)
                {
                    this.HandleDBException("Missing Course Id", new Exception());
                }

                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (CourseItem courseItemData in CourseItemList)
                        {
                            List<CourseItem> dataDeleteList = new List<CourseItem>
                            {
                                courseItemData
                            };
                            this.database.DeleteAll(dataDeleteList, true);     //this method takes list of items but deletes only one item at a time. That is the reason adding each item in list and then passing it to deleteall function
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error DeleteAll CourseItems from database", ex);
            }
        }

        /// <summary>
        /// The DeleteAllCourseItemsWithinTransaction
        /// </summary>
        /// <param name="CourseItemList">The CourseItemList<see cref="List{CourseItem}"/></param>
        /// <param name="CourseId">The CourseId<see cref="int"/></param>
        private void DeleteAllCourseItemsWithinTransaction(List<CourseItem> CourseItemList, int CourseId)
        {
            try
            {
                if (CourseItemList == null || CourseItemList.Count == 0)
                {
                    /**
                     * No lessons to store in db
                     */
                    return;
                }
                if (CourseId <= 0)
                {
                    this.HandleDBException("Missing Course Id", new Exception());
                }

                lock (collisionLock)
                {                    
                        foreach (CourseItem courseItemData in CourseItemList)
                        {
                            List<CourseItem> dataDeleteList = new List<CourseItem>
                            {
                                courseItemData
                            };
                            this.database.DeleteAll(dataDeleteList, true);     //this method takes list of items but deletes only one item at a time. That is the reason adding each item in list and then passing it to deleteall function
                        }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error DeleteAll CourseItems WithinTransaction from database", ex);
            }
        }

        /// <summary>
        /// The GetCourseItemByIdAndItemType
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <param name="ItemType">The ItemType<see cref="CourseItemType"/></param>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public List<CourseItem> GetCourseItemByIdAndItemType(int Id, CourseItemType ItemType)
        {
            List<CourseItem> result = null;
            try
            {
                TableQuery<CourseItem> query = this.database.Table<CourseItem>().Where(v => v.Id == Id && v.ItemType == (int)ItemType);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error retrieving CourseItems..", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetAllCourseItems
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public CourseContent GetCourseContent(Course courseObj)
        {
            CourseContent courseContent = null;
            try
            {
                List<CourseItem> courseItemListWithChildren = null;
                lock (collisionLock)
                {
                    string courseItemQuery = "SELECT * FROM CourseItem ci where ci.ServerCourseId == ? order by ci.DisplayOrder asc";
                    string lessonsQuery = "SELECT * FROM Lesson les where les.CourseItemId == ?";
                    string quizsQuery = "SELECT * FROM Quiz quiz where quiz.CourseItemId == ?";
                    string learningFlowTypeQuery = "SELECT * FROM COURSE course where course.Id == ?";

                    courseContent = new CourseContent();
                    Course courseData = this.database.Query<Course>(learningFlowTypeQuery, new object[] { courseObj.Id }).FirstOrDefault();
                    if(courseData != null)
                    {
                        courseContent.LearningFlowType = courseData.LearningFlowType;
                    }
                    
                    List<CourseItem> query = this.database.Query<CourseItem>(courseItemQuery, new object[] { courseObj.Id });
                    courseItemListWithChildren = query.ToList();

                    foreach (CourseItem course in courseItemListWithChildren)
                    {
                        if (course.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                        {
                            List<Lesson> lesquery = this.database.Query<Lesson>(lessonsQuery, new object[] { course._courseItemid });
                            course.LessonData = lesquery.ToList().FirstOrDefault();
                        }
                        else if (course.ItemType == ConvertValue<int>(CourseItemType.Quiz))
                        {
                            List<Quiz> quizquery = this.database.Query<Quiz>(quizsQuery, new object[] { course._courseItemid });
                            course.QuizData = quizquery.ToList().FirstOrDefault();
                        }
                        else
                        { }
                    }
                }

                courseContent.CourseItems = courseItemListWithChildren;
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error retrieving Lesson and quiz from CourseItems..", ex);
            }

            return courseContent;
        }

        /// <summary>
        /// Updates the course entities synchronize counter.
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        private void UpdateCourseEntitiesSyncCounter(int courseId)
        {
            try
            {
                int localEntitiesSyncCounter = 0;
                Course course = this.database.Table<Course>().Where(C => C.Id == courseId).FirstOrDefault();
                if (course != null)
                {
                    localEntitiesSyncCounter = course.EntitiesSyncCounter + 1;
                    string updateCourseQuery = "UPDATE Course SET EntitiesSyncCounter = ?  WHERE Course.Id == ?";
                    List<Course> query = this.database.Query<Course>(updateCourseQuery, new object[] { localEntitiesSyncCounter, courseId });
                }
                else
                {
                    throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure,
                        new Exception(LocResources.AppResource.DatabaseOperationFailure));
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating Course Sync Counter", ex);
            }
        }

        /// <summary>
        /// Updates the course entities LearningFlowType.
        /// </summary>
        /// <param name="courseObj">The courseId<see cref="Course"/></param>
        public void SetLearningFlowType(Course courseObj)
        {
            try
            {
                List<SQLiteConnection.ColumnInfo> tableInfo = this.database.GetTableInfo("Course");
                Course course = this.database.Table<Course>().Where(C => C.Id == courseObj.Id).FirstOrDefault();
                if (course != null)
                {
                    this.database.Update(courseObj);
                }
                else
                {
                    throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure,
                    new Exception(LocResources.AppResource.DatabaseOperationFailure));
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating Course Sync Counter", ex);
            }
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
            double percentage = 0;
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        CourseItem courseItem = this.database.Table<CourseItem>().Where(CI => CI.Id == courseItemId && CI.ItemType == (int)type).FirstOrDefault();
                        if (courseItem != null && courseItem.CompletionPercentage <= completionPercentage)
                        {
                            string updateCourseItemQuery = "UPDATE CourseItem SET CompletionPercentage = ?, SyncStateEnum = ?  WHERE CourseItem.Id == ? AND CourseItem.ItemType == ?;";
                            List<CourseItem> query = this.database.Query<CourseItem>(updateCourseItemQuery, new object[] { completionPercentage, syncState, courseItemId, (int)type });
                            this.UpdateCourseEntitiesSyncCounter(courseItem.ServerCourseId);
                            this.UpdateLocalCourseLastLesson(courseItem.ServerCourseId, courseItemId);
                        }
                        percentage = this.UpdateCourseCompletionPercentage(courseItem.ServerCourseId, completionPercentage, type);
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating course module ", ex);
                //    return 0;
            }
            return percentage;
        }

        /// <summary>
        /// Resets the course entities synchronize counter.
        /// </summary>
        /// <param name="courseIds">The course ids.</param>
        private void ResetCourseEntitiesSyncCounter(List<int> courseIds)
        {
            List<int> uniqueCourseIdList = new List<int>();
            if (courseIds != null)
                uniqueCourseIdList = courseIds.Distinct().ToList();
            try
            {
                foreach (int courseId in uniqueCourseIdList)
                {
                    Course course = this.database.Table<Course>().Where(C => C.Id == courseId).FirstOrDefault();
                    if (course != null)
                    {
                        int numberOfItemsSynced = courseIds.Where(id => id == course.Id).ToList().Count;
                        int resetEntitiesSyncCounter = course.EntitiesSyncCounter - numberOfItemsSynced;

                        string updateCourseQuery = "UPDATE Course SET EntitiesSyncCounter = ?  WHERE Course.Id == ?";
                        if (resetEntitiesSyncCounter < 0)
                        {
                            resetEntitiesSyncCounter = 0;
                        }

                        List<Course> query = this.database.Query<Course>(updateCourseQuery, new object[] { resetEntitiesSyncCounter, courseId });
                    }
                    else
                    {
                        throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure,
                                new Exception(LocResources.AppResource.DatabaseOperationFailure));
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on reset sync counter for course", ex);
            }
        }

        /// <summary>
        /// Clears the state of the synchronize.
        /// </summary>
        /// <param name="courseItemIdList">The course item identifier list.</param>
        /// <param name="type">The type.</param>
        public void ClearSyncState(List<int> courseItemIdList, CourseItemType type)
        {
            List<int> courseListToSync = new List<int>();
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        List<CourseItem> itemList = this.database.Table<CourseItem>()
                             .Where(l => l.ItemType == (int)type && courseItemIdList.Contains(l.Id)).ToList();
                        foreach (CourseItem item in itemList)
                        {
                            if (item.SyncStateEnum != (int)SyncState.Synced)
                            {
                                string updateCourseItemQuery = "UPDATE CourseItem SET SyncStateEnum = ?  WHERE CourseItem.Id == ? AND CourseItem.ItemType == ?;";
                                List<CourseItem> query = this.database.Query<CourseItem>(updateCourseItemQuery, new object[] { SyncState.Synced, item.Id, (int)type });
                                if (item != null)
                                {
                                    courseListToSync.Add(item.ServerCourseId);
                                }
                            }
                        }
                        this.ResetCourseEntitiesSyncCounter(courseListToSync);
                    });
                    this.database.Commit();
                }

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating Sync State ", ex);
            }
        }

        /// <summary>
        /// Updates course completion percentage when a courseModule is updated
        /// </summary>
        /// <param name="courseId">Course ID of concerned course</param>
        /// <param name="courseItemCompletionPercentage">Completion Percentage of Course Item</param>
        /// <param name="type">Type of course item</param>
        /// <returns>Completion Percentage of Course after course item updates</returns>
        public double UpdateCourseCompletionPercentage(int courseId, double courseItemCompletionPercentage, CourseItemType type)
        {
            double totalCompletedPercentage = 0;
            try
            {
                if (courseItemCompletionPercentage < StringConstants.courseCompletedPercentage)
                {
                    string selectCourseQuery = "SELECT * FROM Course WHERE Course.Id == ?";
                    return this.database.Query<Course>(selectCourseQuery, new object[] { courseId }).FirstOrDefault().CompletionPercentage;
                }

                List<CourseItem> courseItemsList = this.database.Table<CourseItem>().Where(CI => CI.ServerCourseId == courseId).ToList();
                int completedLessons = courseItemsList.Where(CI => CI.CompletionPercentage == StringConstants.courseCompletedPercentage).Count();
                totalCompletedPercentage = (courseItemsList.Count == 0) ? 0 : ((double)completedLessons / courseItemsList.Count) * 100;

                string updateCourseQuery = "UPDATE Course SET CompletionPercentage = ?  WHERE Course.Id == ?";
                List<Course> query = this.database.Query<Course>(updateCourseQuery, new object[] { totalCompletedPercentage, courseId });
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating completion percentage", ex);
            }

            return totalCompletedPercentage;
        }

        /// <summary>
        /// The UpdateCourseVideoLessonToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        public void UpdateCourseVideoLessonToken(int courseId, string token, double timestamp)
        {
            try
            {
                string updateCourseQuery = "UPDATE Course SET VideoLessonToken = ? AND TokenValidTime = ? WHERE Course.Id == ?";
                List<Course> query = this.database.Query<Course>(updateCourseQuery, new object[] { token, timestamp, courseId });
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating course secure token", ex);
            }
        }

        /// <summary>
        /// The InsertUpdateCourseLessons
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="CourseItemIdValue">The CourseItemIdValue<see cref="int"/></param>
        /// <param name="isDelete">The isDelete<see cref="bool"/></param>
        public void InsertUpdateCourseLessons(Lesson lesson, int CourseItemIdValue, bool isDelete = false)
        {
            if (CourseItemIdValue <= 0)
            {
                this.HandleDBException("Missing Course Item Id", new Exception());
            }
            try
            {
                CourseItem courseItem = null;
                List<CourseItem> CourseItemList = this.GetCourseItemByIdAndItemType(CourseItemIdValue, CourseItemType.Lesson);
                if (CourseItemList.Count == 1)
                {
                    CourseItem parentCourseItem = CourseItemList.ElementAt(0);
                    CourseItem parentChildCourseItem = SQLiteNetExtensions.Extensions.ReadOperations
                                                    .FindWithChildren<CourseItem>(this.database, parentCourseItem._courseItemid);
                    if (parentChildCourseItem == null)
                    {
                        courseItem = parentCourseItem;
                    }
                    else
                    {
                        courseItem = parentChildCourseItem;
                    }
                }

                if (courseItem != null)
                {
                    List<Lesson> lessonsSaved = this.GetCourseLessonDataById(courseItem.Id);
                    int numberOfRows = 0;
                    if (lessonsSaved.Count == 1)
                    {
                        // Checks the properties of dbObject and serverObject
                        if (!isDelete && !lessonsSaved.First().Compare(lesson))
                        {
                            lesson._id = lessonsSaved.First()._id;
                            lesson.CourseId = lessonsSaved.First().CourseId;
                            //Check to know if file changed on Server. 
                            //If changed we need to remove the download check and make the file again available for download
                            //Else IF only name change then show its downloaded with updated name.
                            //if (lesson.LessonDownloadUrl == lessonsSaved.First().LessonDownloadUrl)
                            // Workaround fix TBD...
                            if ((lessonsSaved.First().isLocal != ConvertValue<int>(LessonStatus.Online)) &&
                                (lesson.isLocal == ConvertValue<int>(LessonStatus.Online)))
                            {
                                lesson.isLocal = lessonsSaved.First().isLocal;
                                lesson.LocalPath = lessonsSaved.First().LocalPath;
                                lesson.TextTracksLocal = lessonsSaved.First().TextTracksLocal;
                            }

                        }
                        numberOfRows = this.database.Update(lesson);
                    }
                    else
                    {
                        numberOfRows = this.database.Insert(lesson);
                    }
                    if (numberOfRows == 1)
                    {
                        /**
                           * Create mapping of CourseItem table and Lesson table
                       */
                        if (courseItem.LessonData == null)
                        {
                            courseItem.LessonData = lesson;
                        }
                        SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, courseItem);
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error insertLessons database", ex);
            }
        }

        /// <summary>
        /// The GetCourseLessonDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetCourseLessonDataById(int Id)
        {
            List<Lesson> result = null;
            try
            {
                string lessonCourseQuery = "SELECT Lesson.*" + " FROM " + "((Lesson INNER JOIN CourseItem ON CourseItem._id = Lesson.CourseItemId))" + " WHERE CourseItem.Id == ? AND CourseItem.ItemType == ? ";

                List<Lesson> query = this.database.Query<Lesson>(lessonCourseQuery, new object[] { Id, (int)CourseItemType.Lesson });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading course lessons", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetDownloadedCourseItemLessons
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public List<CourseItem> GetDownloadedCourseItemLessons()
        {
            List<CourseItem> CourseItemDownloadedLessonListWithChildren = this.database.GetAllWithChildren<CourseItem>((e => (e.ItemType == (int)CourseItemType.Lesson)), false);

            CourseItemDownloadedLessonListWithChildren = CourseItemDownloadedLessonListWithChildren.Where(x => x.LessonData.isLocal == (int)LessonStatus.Local).ToList();    //we don't need to sort download lesson list based on display order.

            return CourseItemDownloadedLessonListWithChildren;
        }

        /// <summary>
        /// Updates last lesson of a course.
        /// </summary>
        /// <param name="courseId">Id of course.</param>
        /// <param name="lessonId">Id of lesson.</param>
        public void UpdateLocalCourseLastLesson(int courseId, int lessonId)
        {
            try
            {
                string updateLastLessonQuery = "UPDATE Course SET LastLessonID = ? WHERE Course.Id == ?;";
                this.database.Query<Course>(updateLastLessonQuery, new object[] { lessonId, courseId });
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on updating last lesson id", ex);
            }
        }

        /// <summary>
        /// The InsertUpdateCourseQuiz
        /// </summary>
        /// <param name="quiz">The quiz<see cref="Quiz"/></param>
        /// <param name="CourseItemIdValue">The CourseItemIdValue<see cref="int"/></param>
        public void InsertUpdateCourseQuiz(Quiz quiz, int CourseItemIdValue)
        {
            if (CourseItemIdValue <= 0)
            {
                this.HandleDBException("Missing Course Item Id", new Exception());
            }
            try
            {
                CourseItem courseItem = null;
                List<CourseItem> CourseItemList = this.GetCourseItemByIdAndItemType(CourseItemIdValue, CourseItemType.Quiz);
                if (CourseItemList.Count == 1)
                {
                    CourseItem parentCourseItem = CourseItemList.ElementAt(0);
                    CourseItem parentChildCourseItem = SQLiteNetExtensions.Extensions.ReadOperations
                                                    .FindWithChildren<CourseItem>(this.database, parentCourseItem._courseItemid);
                    if (parentChildCourseItem == null)
                    {
                        courseItem = parentCourseItem;
                    }
                    else
                    {
                        courseItem = parentChildCourseItem;
                    }
                }

                if (courseItem != null)
                {

                    List<Quiz> quizSaved = this.GetCourseQuizDataById(courseItem.Id);
                    int numberOfRows = 0;
                    if (quizSaved.Count == 1)
                    {
                        // if the compare returns true check for _id in quiz which will be zero always then update  _id in quiz object
                        if (!quizSaved.First().Compare(quiz) || quiz._id == 0)
                        {
                            quiz._id = quizSaved.First()._id;
                        }

                        numberOfRows = this.database.Update(quiz);
                    }
                    else
                    {
                        numberOfRows = this.database.Insert(quiz);
                    }
                    if (numberOfRows == 1)
                    {
                        /**
                           * Create mapping of CourseItem table and Lesson table
                       */
                        this.InsertOrUpdateQuizQuestions(quiz.QuizQuestions, quiz);
                        if (courseItem.QuizData == null)
                        {
                            courseItem.QuizData = quiz;
                        }
                        SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, courseItem);
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error InsertUpdateCourseQuiz database", ex);
            }
        }

        /// <summary>
        /// The GetCourseQuizDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Quiz}"/></returns>
        public List<Quiz> GetCourseQuizDataById(int Id)
        {
            List<Quiz> result = null;
            try
            {
                string quizCourseQuery = "SELECT Quiz.*" + " FROM " + "((Quiz INNER JOIN CourseItem ON CourseItem._id = Quiz.CourseItemId))" + " WHERE CourseItem.Id == ? AND CourseItem.ItemType == ? ";

                List<Quiz> query = this.database.Query<Quiz>(quizCourseQuery, new object[] { Id, (int)CourseItemType.Quiz });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading course quizzes", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetCourseQuizQuestionDataById
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <param name="quizPrimaryKey">The quizPrimaryKey<see cref="int"/></param>
        /// <returns>The <see cref="List{Question}"/></returns>
        public List<Question> GetCourseQuizQuestionDataById(int Id, int quizPrimaryKey)
        {
            List<Question> result = null;
            try
            {
                //Query for handling duplicate question ids in multiple quizzes
                string quizCourseQuery = "SELECT Question.*" + " FROM " + "((Question INNER JOIN Quiz ON Quiz._id = Question.QuizId))" + " WHERE Question.Id == ? AND Quiz._id == ? ";

                List<Question> query = this.database.Query<Question>(quizCourseQuery, new object[] { Id, quizPrimaryKey });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading course quizzes", ex);
            }
            return result;
        }

        /// <summary>
        /// Defines the <see cref="LessonTempModel" />
        /// </summary>
        private class LessonTempModel
        {
            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the Id
            /// </summary>
            [Unique]
            public int Id { get; set; }

            /// <summary>
            /// Gets or sets the CourseId
            /// </summary>
            [ForeignKey(typeof(Course))]
            public int CourseId { get; set; }

            /// <summary>
            /// Defines the thumbUrl
            /// </summary>
            private string thumbUrl;

            /// <summary>
            /// Gets or sets the ThumbUrl
            /// </summary>
            public string ThumbUrl
            {
                get
                {
                    if (this.thumbUrl == null || this.thumbUrl == string.Empty || this.thumbUrl == ".jpeg")
                    {
                        return "Fallback_Image.png";
                    }
                    else
                    {
                        return this.thumbUrl;
                    }
                }
                set => this.thumbUrl = value;
            }

            /// <summary>
            /// Gets or sets the Name
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// Gets or sets the LessonName
            /// </summary>
            public string LessonName { get; set; }

            /// <summary>
            /// Gets or sets the LessonContentUrl
            /// </summary>
            public string LessonContentUrl { get; set; }

            /// <summary>
            /// Gets or sets the LessonDownloadUrl
            /// </summary>
            public string LessonDownloadUrl { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether isCompleted
            /// </summary>
            public bool isCompleted { get; set; }

            /// <summary>
            /// Gets or sets the isLocal
            /// </summary>
            public int isLocal { get; set; } = ConvertValue<int>(LessonStatus.Online);

            /// <summary>
            /// Gets or sets the LocalPath
            /// </summary>
            public string LocalPath { get; set; }

            /// <summary>
            /// Gets the LessonUri
            /// </summary>
            [Ignore]
            public string LessonUri
            {
                get
                {
                    if (this.LocalPath == null)
                        return this.LessonContentUrl;
                    else
                        return this.LocalPath;
                }
            }

            /// <summary>
            /// Gets or sets the BytesReceived
            /// </summary>
            public long BytesReceived { get; set; }

            /// <summary>
            /// Gets or sets the TotalBytesToReceive
            /// </summary>
            public long TotalBytesToReceive { get; set; }

            /// <summary>
            /// Gets or sets the ProgressPercentage
            /// </summary>
            public int ProgressPercentage { get; set; }

            /// <summary>
            /// Gets or sets the LessonSizeOnDisk
            /// </summary>
            public long LessonSizeOnDisk { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether isExam
            /// </summary>
            public bool isExam { get; set; }

            /// <summary>
            /// Gets or sets the ServerCourseId
            /// </summary>
            public int ServerCourseId { get; set; }

            /// <summary>
            /// Gets or sets the course
            /// </summary>
            [ManyToOne]
            public Course course { get; set; }

            /// <summary>
            /// Gets or sets the secondaryContent
            /// </summary>
            [OneToMany(CascadeOperations = CascadeOperation.All)]
            public List<SecondaryContentTempModel> secondaryContent { get; set; }

            /// <summary>
            /// Gets or sets the video text tracks.
            /// </summary>
            public string TextTracksLocal { get; set; }

            /// <summary>
            /// The Compare
            /// </summary>
            /// <param name="obj">The obj<see cref="Lesson"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public bool Compare(Lesson obj)
            {
                if ((this.BytesReceived == obj.BytesReceived) && (this.Id == obj.Id) &&
                    (this.LessonContentUrl == obj.LessonContentUrl) && (this.LessonDownloadUrl == obj.LessonDownloadUrl) && (this.LessonName == obj.LessonName)
                    && (this.LessonSizeOnDisk == obj.LessonSizeOnDisk)
                    && (this.Name == obj.Name) && (this.ProgressPercentage == obj.ProgressPercentage) && (this.ServerCourseId == obj.ServerCourseId) &&
                    (this.ThumbUrl == obj.ThumbUrl) && (this.TotalBytesToReceive == obj.TotalBytesToReceive)
                    && (this.isCompleted == obj.isCompleted) && (this.isExam == obj.isExam))
                {
                    return true;
                }
                return false;
            }

            /// <summary>
            /// The Equals
            /// </summary>
            /// <param name="obj">The obj<see cref="object"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public override bool Equals(object obj)
            {
                Lesson lessonObj = obj as Lesson;
                if (lessonObj == null)
                    return false;
                else
                    return this.Id.Equals(lessonObj.Id);
            }

            /// <summary>
            /// The GetHashCode
            /// </summary>
            /// <returns>The <see cref="int"/></returns>
            public override int GetHashCode()
            {
                return this.Id.GetHashCode();
            }
        }

        /// <summary>
        /// Defines the <see cref="QuestionTempModel" />
        /// </summary>
        private class QuestionTempModel
        {
            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the Id
            /// </summary>
            [Unique]
            public int Id { get; set; }

            /// <summary>
            /// Gets or sets the QuizId
            /// </summary>
            [ForeignKey(typeof(QuizTempModel))]
            public int QuizId { get; set; }

            /// <summary>
            /// Gets or sets the QuestionTypeId
            /// </summary>
            public int QuestionTypeId { get; set; }

            /// <summary>
            /// Gets or sets the QuestionContent
            /// </summary>
            public string QuestionContent { get; set; }

            /// <summary>
            /// Gets or sets the AnswerOptions
            /// </summary>
            public string AnswerOptions { get; set; }

            /// <summary>
            /// Gets or sets the Answer
            /// </summary>
            public string Answer { get; set; }

            /// <summary>
            /// Defines the userAnswer
            /// </summary>
            private int userAnswer;

            /// <summary>
            /// Gets or sets the UserAnswer
            /// </summary>
            public int UserAnswer { get => this.userAnswer; set => this.userAnswer = value; }

            /// <summary>
            /// Gets or sets the UserAnswerExplanation
            /// </summary>
            public string UserAnswerExplanation { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether IsCorrect
            /// </summary>
            public bool IsCorrect { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether IsShuffleAnswers
            /// </summary>
            public bool IsShuffleAnswers { get; set; }

            /// <summary>
            /// Defines the _questionNumberText
            /// </summary>
            private string _questionNumberText;

            /// <summary>
            /// Gets or sets the QuestionNumberText
            /// </summary>
            [Ignore]
            public string QuestionNumberText { get => this._questionNumberText; set => this._questionNumberText = value; }

            /// <summary>
            /// Gets or sets the AnswerOptionsList
            /// </summary>
            [Ignore]
            public List<string> AnswerOptionsList { get; set; }

            /// <summary>
            /// Gets or sets the CorrectAnswerString
            /// </summary>
            [Ignore]
            public string CorrectAnswerString { get; set; }

            /// <summary>
            /// The Compare
            /// </summary>
            /// <param name="obj">The obj<see cref="QuestionTempModel"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public bool Compare(QuestionTempModel obj)
            {
                if ((this.Answer == obj.Answer) && (this.Id == obj.Id) &&
                    (this.AnswerOptions == obj.AnswerOptions) && (this.QuestionContent == obj.QuestionContent) &&
                    (this.QuestionTypeId == obj.QuestionTypeId) && (this.IsShuffleAnswers == obj.IsShuffleAnswers)
                    && (this.QuizId == obj.QuizId))
                {
                    return true;
                }
                return false;
            }

            /// <summary>
            /// The Equals
            /// </summary>
            /// <param name="obj">The obj<see cref="object"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public override bool Equals(object obj)
            {
                QuestionTempModel questionObj = obj as QuestionTempModel;
                if (questionObj == null)
                    return false;
                else
                    return this.Id.Equals(questionObj.Id);
            }

            /// <summary>
            /// The GetHashCode
            /// </summary>
            /// <returns>The <see cref="int"/></returns>
            public override int GetHashCode()
            {
                return this.Id.GetHashCode();
            }
        }

        /// <summary>
        /// Defines the <see cref="QuizTempModel" />
        /// </summary>
        private class QuizTempModel
        {
            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the Id
            /// </summary>
            [Unique]
            public int Id { get; set; }

            /// <summary>
            /// Gets or sets the CourseId
            /// </summary>
            [ForeignKey(typeof(Course))]
            public int CourseId { get; set; }

            /// <summary>
            /// Gets or sets the Title
            /// </summary>
            public string Title { get; set; }

            /// <summary>
            /// Gets or sets the StartTime
            /// </summary>
            public string StartTime { get; set; }

            /// <summary>
            /// Gets or sets the EndTime
            /// </summary>
            public string EndTime { get; set; }

            /// <summary>
            /// Gets or sets the QuizQuestions
            /// </summary>
            [OneToMany(CascadeOperations = CascadeOperation.All)]
            public List<QuestionTempModel> QuizQuestions { get; set; }

            /// <summary>
            /// The Compare
            /// </summary>
            /// <param name="obj">The obj<see cref="QuizTempModel"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public bool Compare(QuizTempModel obj)
            {
                if ((this.CourseId == obj.CourseId) && (this.Id == obj.Id) &&
                    (this.StartTime == obj.StartTime) && (this.Title == obj.Title))
                {
                    return true;
                }
                return false;
            }

            /// <summary>
            /// The Equals
            /// </summary>
            /// <param name="obj">The obj<see cref="object"/></param>
            /// <returns>The <see cref="bool"/></returns>
            public override bool Equals(object obj)
            {
                QuizTempModel quizObj = obj as QuizTempModel;
                if (quizObj == null)
                    return false;
                else
                    return this.Id.Equals(quizObj.Id);
            }

            /// <summary>
            /// The GetHashCode
            /// </summary>
            /// <returns>The <see cref="int"/></returns>
            public override int GetHashCode()
            {
                return this.Id.GetHashCode();
            }
        }

        /// <summary>
        /// Defines the <see cref="SecondaryContentTempModel" />
        /// </summary>
        private class SecondaryContentTempModel
        {
            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the contentUrl
            /// </summary>
            [Unique]
            public string contentUrl { get; set; }

            /// <summary>
            /// Gets or sets the name
            /// </summary>
            public string name { get; set; }

            /// <summary>
            /// Gets or sets the isLocal
            /// </summary>
            public int isLocal { get; set; }

            /// <summary>
            /// Gets or sets the localPath
            /// </summary>
            public string localPath { get; set; }

            /// <summary>
            /// Gets or sets the lessonId
            /// </summary>
            [ForeignKey(typeof(LessonTempModel))]
            public int lessonId { get; set; }

            /// <summary>
            /// Gets or sets the lesson
            /// </summary>
            [ManyToOne]
            public LessonTempModel lesson { get; set; }
        }

        /// <summary>
        /// Userprofile model class
        /// </summary>
        private class UserProfileTemp
        {
            /// <summary>
            /// Gets or sets the unique identifier.
            /// </summary>
            [PrimaryKey]

            public string UniqueId { get; set; }

            /// <summary>
            /// Gets or sets the first name.
            /// </summary>
            public string FirstName { get; set; }

            /// <summary>
            /// Gets or sets the last name.
            /// </summary>
            public string LastName { get; set; }

            /// <summary>
            /// Gets or sets the phone number.
            /// </summary>
            public string Phone { get; set; }

            /// <summary>
            /// Gets or sets the email address.
            /// </summary>
            public string EmailAddress { get; set; }

            /// <summary>
            /// Gets or sets the profile pic URL.
            /// </summary>
            public string ProfilePicUrl { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether this instance is complete.
            /// </summary>
            public bool IsComplete { get; set; }
        }

        /// <summary>
        /// Reads comment data using course item id
        /// </summary>
        /// <param name="commentId">The commentId<see cref="string"/></param>
        /// <param name="Id">Course item id</param>
        /// <returns></returns>
        public List<ForumComment> GetCourseItemCommentDataById(string commentId, int Id)
        {
            List<ForumComment> result = null;
            try
            {
                string commentItemQuery = "SELECT ForumComment.*" + " FROM " + "((ForumComment INNER JOIN CourseItem ON CourseItem._id = ForumComment.CourseItemId))" + " WHERE CourseItem.Id = ? AND CourseItem.ItemType = ? AND ForumComment.Id = ?";

                List<ForumComment> query = this.database.Query<ForumComment>(commentItemQuery, new object[] { Id, (int)CourseItemType.Lesson, commentId });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading course comment", ex);
            }
            return result;
        }

        /// <summary>
        /// The InsertUpdateCourseItemComments
        /// </summary>
        /// <param name="commentList">The commentList<see cref="List{ForumComment}"/></param>
        /// <param name="CourseItemIdValue">The CourseItemIdValue<see cref="int"/></param>
        public void InsertUpdateCourseItemComments(List<ForumComment> commentList, int CourseItemIdValue)
        {
            foreach (ForumComment forumComment in commentList)
            {
                this.InsertUpdateCourseItemComments(forumComment, CourseItemIdValue);
            }
        }

        /// <summary>
        /// Insert or update of comment data using course item id
        /// </summary>
        /// <param name="comment">comment object</param>
        /// <param name="CourseItemIdValue">course item id</param>
        public void InsertUpdateCourseItemComments(ForumComment comment, int CourseItemIdValue)
        {
            if (CourseItemIdValue <= 0)
            {
                this.HandleDBException("Missing Course Item Id", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    CourseItem courseItem = null;
                    List<CourseItem> CourseItemList = this.GetCourseItemByIdAndItemType(CourseItemIdValue, CourseItemType.Lesson);
                    if (CourseItemList.Count == 1)
                    {
                        CourseItem parentCourseItem = CourseItemList.ElementAt(0);
                        CourseItem parentChildCourseItem = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<CourseItem>(this.database, parentCourseItem._courseItemid);
                        if (parentChildCourseItem == null)
                        {
                            courseItem = parentCourseItem;
                        }
                        else
                        {
                            courseItem = parentChildCourseItem;
                        }
                    }

                    if (courseItem != null)
                    {

                        List<ForumComment> commentSaved = this.GetCourseItemCommentDataById(comment.Id, courseItem.Id);
                        int numberOfRows = 0;
                        if (commentSaved.Count == 0)
                        {
                            /**
                             * Inserting comment
                             */
                            numberOfRows = this.database.Insert(comment);
                            if (courseItem.commentList == null)
                            {
                                courseItem.commentList = new List<ForumComment>();
                            }
                            else
                            {
                                courseItem.commentList.Add(comment);
                            }
                            SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, courseItem);
                        }

                        {
                            /**
                              * Insert new replies to comment
                              */
                            if (comment.RepliesList != null && comment.RepliesList.Count > 0)
                            {
                                // Insert or update the replies
                                this.InsertOrUpdateCommentReplies(comment.RepliesList, comment.Id);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error InsertUpdateCourseItemComments database", ex);
            }
        }

        /// <summary>
        /// Read reply data using comment primary key
        /// </summary>
        /// <param name="Id">server reply id</param>
        /// <param name="commentPrimaryKey">comment primary key</param>
        /// <returns></returns>
        public List<Reply> GetCommentReplyDataById(string Id, int commentPrimaryKey)
        {
            List<Reply> result = null;
            try
            {
                //Query for handling duplicate question ids in multiple quizzes
                string quizCourseQuery = "SELECT Reply.*" + " FROM " + "((Reply INNER JOIN ForumComment ON ForumComment._id = Reply.CommentId))" + " WHERE Reply.Id = ? AND ForumComment._id = ? ";

                List<Reply> query = this.database.Query<Reply>(quizCourseQuery, new object[] { Id, commentPrimaryKey });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading course comment", ex);
            }
            return result;
        }

        /// <summary>
        /// Read comments data saved
        /// </summary>
        /// <param name="commentId">server comment id</param>
        /// <returns></returns>
        public List<ForumComment> GetCommentDataById(string commentId)
        {
            List<ForumComment> result = null;
            try
            {
                TableQuery<ForumComment> query = this.database.Table<ForumComment>().Where(v => v.Id.Equals(commentId));
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading Comment", ex);
            }
            return result;
        }

        /// <summary>
        /// Handling inserting of multiple replies
        /// </summary>
        /// <param name="replyList">The replyList<see cref="List{Reply}"/></param>
        /// <param name="commentId">comment id</param>
        public void InsertOrUpdateCommentReplies(List<Reply> replyList, string commentId)
        {
            foreach (Reply rep in replyList)
            {
                this.InsertOrUpdateCommentReply(rep, commentId);
            }
        }

        /// <summary>
        /// InsertOrUpdateCommentReply inserts or updates the comment replies
        /// </summary>
        /// <param name="reply">reply</param>
        /// <param name="commentId">comment id</param>
        public void InsertOrUpdateCommentReply(Reply reply, string commentId)
        {
            if (commentId == null)
            {
                this.HandleDBException("Missing comment id", new Exception());
            }
            try
            {
                lock (collisionLock)
                {
                    ForumComment commentItem = null;
                    List<ForumComment> CommentList = this.GetCommentDataById(commentId);
                    if (CommentList.Count == 1)
                    {
                        ForumComment parentComment = CommentList.ElementAt(0);

                        ForumComment parentChildComment = SQLiteNetExtensions.Extensions.ReadOperations
                                                        .FindWithChildren<ForumComment>(this.database, parentComment._id);
                        if (parentChildComment == null)
                        {
                            commentItem = parentComment;
                        }
                        else
                        {
                            commentItem = parentChildComment;
                        }
                    }

                    if (commentItem != null)
                    {
                        List<Reply> replySaved = this.GetCommentReplyDataById(reply.Id, commentItem._id);
                        int numberOfRows = 0;
                        if (replySaved.Count == 0)
                        {
                            /**
                             * Inserting the new reply. Updates on reply is not considered
                             */
                            numberOfRows = this.database.Insert(reply);
                        }
                        if (numberOfRows == 1)
                        {
                            /**
                             * Create mapping of Comment table and Reply table
                             */
                            if (commentItem.RepliesList == null)
                            {
                                commentItem.RepliesList = new List<Reply>();
                            }
                            else
                            {
                                commentItem.RepliesList.Add(reply);
                            }
                            SQLiteNetExtensions.Extensions.WriteOperations.UpdateWithChildren(this.database, commentItem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error InsertOrUpdateCommentReply database", ex);
            }
        }

        /// <summary>
        /// The GetAllComments
        /// </summary>
        /// <param name="CourseLessonItemId">The CourseLessonItemId<see cref="int"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        public List<ForumComment> GetAllComments(int CourseLessonItemId)
        {
            List<ForumComment> forumCommentChildren = new List<ForumComment>();

            try
            {
                List<CourseItem> courseItemList = this.GetCourseItemByIdAndItemType(CourseLessonItemId,
                CourseItemType.Lesson);
                CourseItem parentCourseItem;
                if (courseItemList != null && courseItemList.Count > 0)
                {
                    parentCourseItem = courseItemList.ElementAt(0);
                }
                else
                {
                    return forumCommentChildren;
                }

                if (parentCourseItem != null)
                {
                    lock (collisionLock)
                    {
                        string forumCommentQueryStr = "SELECT * FROM ForumComment fc where fc.CourseItemId = ? order by fc.DateInMillis asc";
                        string replyCommentQueryStr = "SELECT * FROM Reply rep where rep.CommentId = ? order by rep.DateInMillis asc";

                        List<ForumComment> query = this.database.Query<ForumComment>(forumCommentQueryStr, new object[] { parentCourseItem._courseItemid });
                        forumCommentChildren.AddRange(query.ToList());

                        foreach (ForumComment fcomment in forumCommentChildren)
                        {
                            List<Reply> repquery = this.database.Query<Reply>(replyCommentQueryStr, new object[] { fcomment._id });
                            fcomment.RepliesList = repquery.ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllComments database", ex);
            }

            return forumCommentChildren;
        }

        /// <summary>
        /// The InsertAllForumComment
        /// </summary>
        /// <param name="ForumCommentInsertList">The ForumCommentInsertList<see cref="List{ForumComment}"/></param>
        /// <param name="ForumCommentUpdateList">The ForumCommentUpdateList<see cref="List{ForumComment}"/></param>
        /// <param name="ForumMainCommentDeleteList">The ForumMainCommentDeleteList<see cref="List{ForumComment}"/></param>
        /// <param name="ForumRepliesDeleteList">The ForumRepliesDeleteList<see cref="List{Reply}"/></param>
        /// <param name="CourseItemId">The CourseItemId<see cref="int"/></param>
        public void InsertAllForumComment(List<ForumComment> ForumCommentInsertList, List<ForumComment> ForumCommentUpdateList,
            List<ForumComment> ForumMainCommentDeleteList, List<Reply> ForumRepliesDeleteList, int CourseItemId)
        {
            this.InsertUpdateCourseItemComments(ForumCommentInsertList, CourseItemId);
            this.InsertUpdateCourseItemComments(ForumCommentUpdateList, CourseItemId);

            // delete
            this.DeleteCourseItemMainComments(ForumMainCommentDeleteList);
            this.DeleteCourseItemsCommentsReply(ForumRepliesDeleteList);
        }

        /// <summary>
        /// The GetForumComment
        /// </summary>
        /// <param name="forumCommentId">The forumCommentId<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="ForumComment"/></returns>
        public ForumComment GetForumComment(string forumCommentId, int lessonId)
        {
            List<ForumComment> forumCommentChildren = null;

            try
            {
                List<CourseItem> courseItemList = this.GetCourseItemByIdAndItemType(lessonId, CourseItemType.Lesson);
                CourseItem parentCourseItem;
                if (courseItemList != null && courseItemList.Count > 0)
                {
                    parentCourseItem = courseItemList.ElementAt(0);
                }
                else
                {
                    return null;
                }


                lock (collisionLock)
                {
                    string forumCommentQueryStr = "SELECT * FROM ForumComment fc where fc.CourseItemId = ? AND fc.Id = ?";
                    string replyCommentQueryStr = "SELECT * FROM Reply rep where rep.CommentId = ? order by rep.DateInMillis asc";

                    List<ForumComment> query = this.database.Query<ForumComment>(forumCommentQueryStr, new object[] { parentCourseItem._courseItemid, forumCommentId });
                    forumCommentChildren = query.ToList();

                    foreach (ForumComment fcomment in forumCommentChildren)
                    {
                        List<Reply> repquery = this.database.Query<Reply>(replyCommentQueryStr, new object[] { fcomment._id });
                        fcomment.RepliesList = repquery.ToList();
                    }
                }
                if (forumCommentChildren.Count > 0)
                {
                    return forumCommentChildren.ElementAt(0);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllComments database", ex);
            }
            return null;
        }

        /// <summary>
        /// The DeleteCourseItemMainComments
        /// </summary>
        /// <param name="ForumCommentDeleteList">The ForumCommentDeleteList<see cref="List{ForumComment}"/></param>
        private void DeleteCourseItemMainComments(List<ForumComment> ForumCommentDeleteList)
        {
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (ForumComment forumComment in ForumCommentDeleteList)
                        {
                            List<ForumComment> forumDeleteList = new List<ForumComment>
                            {
                                forumComment
                            };
                            this.database.DeleteAll(forumDeleteList, true);     //this method takes list of items but deletes only one item at a time. That is the reason adding each item in list and then passing it to deleteall function
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllComments database", ex);
            }
        }

        /// <summary>
        /// The DeleteCourseItemsCommentsReply
        /// </summary>
        /// <param name="forumRepliesDeleteList">The forumRepliesDeleteList<see cref="List{Reply}"/></param>
        private void DeleteCourseItemsCommentsReply(List<Reply> forumRepliesDeleteList)
        {
            lock (collisionLock)
            {
                this.database.RunInTransaction(() =>
                {
                    foreach (Reply replyComment in forumRepliesDeleteList)
                    {
                        this.database.Delete(replyComment);     //this method takes list of items but deletes only one item at a time. That is the reason adding each item in list and then passing it to deleteall function
                    }
                });
            }
        }

        /// <summary>
        /// Inserts the or update analytics view event key.
        /// </summary>
        /// <param name="analyticsViewEventKey">The analytics view event key.</param>
        public void InsertOrUpdateAnalyticsViewEventKey(string analyticsViewEventKey)
        {
            AnalyticsEventKeyTracker analyticsEventTracker = new AnalyticsEventKeyTracker
            {
                AnalyticsEventKey = analyticsViewEventKey
            };
            try
            {
                lock (collisionLock)
                {
                    List<AnalyticsEventKeyTracker> result = this.GetAnalyticsViewEventKey(analyticsViewEventKey);
                    this.database.RunInTransaction(() =>
                    {
                        if (result.Count == 1)
                        {
                            analyticsEventTracker._id = result.First()._id;
                            this.database.Update(analyticsEventTracker);
                        }
                        else
                        {
                            this.database.Insert(analyticsEventTracker);
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error on inserting AnalyticsViewEventKey data", ex);
            }
        }

        /// <summary>
        /// Gets the analytics view event key.
        /// </summary>
        /// <param name="analyticsViewEventKey">The analytics view event key.</param>
        /// <returns></returns>
        public List<AnalyticsEventKeyTracker> GetAnalyticsViewEventKey(string analyticsViewEventKey)
        {
            List<AnalyticsEventKeyTracker> result = null;
            try
            {
                string analyticsEventKeyTrackerQuery = "SELECT AnalyticsEventKeyTracker.*" + " FROM " + "AnalyticsEventKeyTracker" + " WHERE AnalyticsEventKeyTracker.AnalyticsEventKey = ?";

                List<AnalyticsEventKeyTracker> query = this.database.Query<AnalyticsEventKeyTracker>(analyticsEventKeyTrackerQuery, new object[] { analyticsViewEventKey });
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading AnalyticsEventKeyTracker", ex);
            }
            return result;
        }

        /// <summary>
        /// Gets all analytics view event key data.
        /// </summary>
        /// <returns></returns>
        public List<AnalyticsEventKeyTracker> GetAllAnalyticsViewEventKeyData()
        {
            List<AnalyticsEventKeyTracker> result = null;
            try
            {
                string analyticsEventKeyTrackerQuery = "SELECT AnalyticsEventKeyTracker.*" + " FROM " + "AnalyticsEventKeyTracker";

                List<AnalyticsEventKeyTracker> query = this.database.Query<AnalyticsEventKeyTracker>(analyticsEventKeyTrackerQuery);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading PageViewAnalyticsData", ex);
            }
            return result;
        }

        /// <summary>
        /// Deletes the analytics view event key data.
        /// </summary>
        /// <param name="analyticsEventKeyTrackerList">The analytics event key tracker list.</param>
        public void DeleteAnalyticsViewEventKeyData(List<AnalyticsEventKeyTracker> analyticsEventKeyTrackerList)
        {
            try
            {
                this.delete(TABLE_AnalyticsEventKeyTracker, analyticsEventKeyTrackerList);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error deleting AnalyticsEventKeyTracker", ex);
            }
        }

        /// <summary>
        /// Inserts all category details.
        /// </summary>
        /// <param name="insertCategoryList">The insert list.</param>
        /// <param name="updateCategoryList">The updateCategoryList<see cref="List{Category}"/></param>
        /// <param name="deleteCategoryList">The delete list.</param>
        /// <param name="deleteCategoryCourseList">The deleteCategoryCourseList<see cref="List{CategoryCourse}"/></param>
        public void InsertAllCategoryDetails(List<Category> insertCategoryList, List<Category> updateCategoryList, List<Category> deleteCategoryList, List<CategoryCourse> deleteCategoryCourseList)
        {
            this.InsertUpdateCategoryDetails(insertCategoryList, OperationType.Insert);
            this.InsertUpdateCategoryDetails(updateCategoryList, OperationType.Update);
            this.DeleteCategoryDetails(deleteCategoryList);
            this.DeleteCategoryCoursesForExistingCategory(deleteCategoryCourseList);
        }

        /// <summary>
        /// Deletes the category courses for existing category.
        /// </summary>
        /// <param name="deleteCategoryCourseList">The delete category course list.</param>
        private void DeleteCategoryCoursesForExistingCategory(List<CategoryCourse> deleteCategoryCourseList)
        {
            if (deleteCategoryCourseList == null || deleteCategoryCourseList.Count == 0)
            {
                /**
                 * No categories courses to delete from db
                 */
                return;
            }
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        this.DeleteCategoryCoursesData(deleteCategoryCourseList);
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error deleting category courses data", ex);
            }
        }

        /// <summary>
        /// Deletes the category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        private void DeleteCategoryDetails(List<Category> categoryList)
        {
            if (categoryList == null || categoryList.Count == 0)
            {
                /**
                 * No categories to delete from db
                 */
                return;
            }
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (Category category in categoryList)
                        {
                            // Delete categorycourses.
                            foreach (CategoryCourse categoryCourse in category.categoryCourses)
                            {
                                this.database.Delete(categoryCourse);

                                // Delete all course items of the course.
                                this.DeleteAllCourseItemsWithinTransaction(this.GetCourseContent(categoryCourse.Course).CourseItems, categoryCourse.Course.Id);
                                List<CategoryCourse> courseResultList = this.GetAllCategoryCoursesByCoursePrimaryKey(categoryCourse.Course._id);

                                // if course is not mapped with any category, then in that case we need to delete course data from DB.
                                if (courseResultList.Count == 0)
                                {
                                    this.database.Delete(categoryCourse.Course);
                                }
                            }

                            List<CategoryCourse> categoryCourseList = this.GetAllCategoryCoursesByCategoryId(category.Id); //Get all category courses(both registered or unregistered) for this category.
                            if (categoryCourseList.Count == 0)  //if there are no courses mapped to this category, delete category from database else not.
                            {
                                List<Category> listData = new List<Category>
                                {
                                    category
                                };
                                this.database.DeleteAll(listData, true);
                            }
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error deleting category data", ex);
            }
        }

        /// <summary>
        /// Deletes the category courses data.
        /// </summary>
        /// <param name="categoryCourseList">The category course list.</param>
        private void DeleteCategoryCoursesData(List<CategoryCourse> categoryCourseList)
        {
            foreach (CategoryCourse categoryCourse in categoryCourseList)
            {
                this.database.Delete(categoryCourse);

                // Delete all course items of the course.
                this.DeleteAllCourseItemsWithinTransaction(this.GetCourseContent(categoryCourse.Course).CourseItems, categoryCourse.Course.Id);
                List<CategoryCourse> courseResultList = this.GetAllCategoryCoursesByCoursePrimaryKey(categoryCourse.Course._id);

                // if course is not mapped with any category, then in that case we need to delete course data from DB.
                if (courseResultList.Count == 0)
                {
                    this.database.Delete(categoryCourse.Course);
                }
            }
        }

        /// <summary>
        /// Gets all category courses by course primary key.
        /// </summary>
        /// <param name="_id">The identifier.</param>
        /// <returns></returns>
        private List<CategoryCourse> GetAllCategoryCoursesByCoursePrimaryKey(int _id)
        {
            List<CategoryCourse> result = null; ;

            string CategoryCourseQuery = "SELECT catCourse.* FROM Course course " +
                           "INNER JOIN CategoryCourse catCourse " +
                           "ON course._id = catCourse.CourseId " +
                          "INNER JOIN Category category " +
                          "ON catCourse.CategoryId = category._id " +
                          "WHERE course._id = ?";

            try
            {
                List<CategoryCourse> query = this.database.Query<CategoryCourse>(CategoryCourseQuery, new object[] { _id });
                result = query.ToList();

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllCategoryCoursesByCategoryId database", ex);
            }
            return result;
        }

        /// <summary>
        /// Inserts the update category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        /// <param name="operationType">Type of the operation.</param>
        private void InsertUpdateCategoryDetails(List<Category> categoryList, OperationType operationType)
        {
            if (categoryList == null || categoryList.Count == 0)
            {
                /**
                 * No categories to store in db
                 */
                return;
            }

            lock (collisionLock)
            {
                if (operationType == OperationType.Insert)
                {
                    this.InsertAllCategories(categoryList);
                }
                else if (operationType == OperationType.Update)
                {
                    this.UpdateAllCategories(categoryList);
                }
            }
        }

        /// <summary>
        /// Updates all categories.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        private void UpdateAllCategories(List<Category> categoryList)
        {
            try
            {
                this.database.RunInTransaction(() =>
                {
                    foreach (Category category in categoryList)
                    {
                        this.database.Update(category);
                        this.InsertCategoryCoursesWithChildren(category, category.categoryCourses);
                    }
                });
                this.database.Commit();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating category data", ex);
            }
        }

        /// <summary>
        /// Inserts all categories.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        private void InsertAllCategories(List<Category> categoryList)
        {
            try
            {
                this.database.RunInTransaction(() =>
                {
                    foreach (Category category in categoryList)
                    {
                        List<Category> savedCategoryList = this.GetCategoryDataById(category.Id);
                        if (null != savedCategoryList && savedCategoryList.Count > 0)
                        {
                            category._id = savedCategoryList.ElementAt(0)._id;
                            this.database.Update(category);  //if category already inserted as registered while inserting unregistered data or vice-versa, then in that case we need to update category.
                        }
                        else
                        {
                            this.database.Insert(category);
                        }
                        this.InsertCategoryCoursesWithChildren(category, category.categoryCourses);
                    }
                });
                this.database.Commit();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error inserting category data", ex);
            }
        }

        /// <summary>
        /// Inserts all categories.
        /// </summary>
        /// <param name="tablename">The tablename.</param>
        /// <param name="categoryList">The category list.</param>
        public void InsertAllCategories(string tablename, List<Category> categoryList)
        {
            if (!string.IsNullOrEmpty(tablename) && categoryList != null)
            {
                foreach (Category category in categoryList)
                {
                    this.insert(tablename, category);
                }
            }
        }

        /// <summary>
        /// Gets all un registered courses.
        /// </summary>
        /// <param name="registrationStatus">The registrationStatus<see cref="EnumHelper.CourseRegistrationStatus"/></param>
        /// <returns></returns>
        public List<Category> GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus registrationStatus)
        {
            List<Category> categoryList = null;
            List<Category> unRegCategoryList = new List<Category>();
            string categoryQuery = "SELECT * FROM Category";
            try
            {
                List<Category> query = this.database.Query<Category>(categoryQuery);
                categoryList = query.ToList();
                foreach (Category category in categoryList)
                {
                    List<CategoryCourse> unRegCourses = this.GetCategoryCoursesByCategory(category.Id, ConversionHelper.ConvertValue<int>(registrationStatus));
                    if (unRegCourses != null && unRegCourses.Count > 0)
                    {
                        category.categoryCourses = unRegCourses;
                        // category.categoryCourses.AddRange(unRegCourses);
                        unRegCategoryList.Add(category);
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllUnRegisteredCourses database", ex);
            }
            return unRegCategoryList;
        }

        /// <summary>
        /// Gets the un reg courses by category.
        /// </summary>
        /// <param name="CategoryId">The category identifier.</param>
        /// <param name="registrationStatus">The registrationStatus<see cref="int"/></param>
        /// <returns></returns>
        public List<CategoryCourse> GetCategoryCoursesByCategory(int CategoryId, int registrationStatus)
        {
            List<CategoryCourse> categoryCourseResult = null;

            string CategoryCourseQuery = "SELECT catCourse.* FROM Course course INNER JOIN CategoryCourse catCourse ON course._id = catCourse.CourseId INNER JOIN Category category ON catCourse.CategoryId = category._id WHERE category.Id = ?";

            string CourseQuery = "SELECT course.* FROM Course course INNER JOIN CategoryCourse catCourse ON course._id = catCourse.CourseId WHERE catCourse._id = ?";
            try
            {
                List<CategoryCourse> categoryResultquery = null;
                if (registrationStatus == ConvertValue<int>(EnumHelper.CourseRegistrationStatus.Registered))
                {
                    CategoryCourseQuery = string.Format("{0} AND course.RegistrationStatus = ?", CategoryCourseQuery);
                    categoryResultquery = this.database.Query<CategoryCourse>(CategoryCourseQuery, new object[] { CategoryId, registrationStatus });
                }
                else
                {
                    categoryResultquery = this.database.Query<CategoryCourse>(CategoryCourseQuery, new object[] { CategoryId });
                }

                categoryCourseResult = categoryResultquery.ToList();
                foreach (CategoryCourse categoryCourseData in categoryCourseResult)
                {
                    List<Course> ResultCourse = null;
                    List<Course> courseResultQuery = this.database.Query<Course>(CourseQuery, new object[] { categoryCourseData._id });
                    ResultCourse = courseResultQuery.ToList();
                    categoryCourseData.Course = ResultCourse.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetUnRegCoursesByCategory database", ex);
            }

            return categoryCourseResult;
        }

        /// <summary>
        /// Gets all category courses by category identifier.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <returns></returns>
        public List<CategoryCourse> GetAllCategoryCoursesByCategoryId(int categoryId)
        {
            List<CategoryCourse> result = null;

            string CategoryCourseQuery = "SELECT catCourse.* FROM Course course " +
                           "INNER JOIN CategoryCourse catCourse " +
                           "ON course._id = catCourse.CourseId " +
                          "INNER JOIN Category category " +
                          "ON catCourse.CategoryId = category._id " +
                          "WHERE category.Id = ?";

            try
            {
                List<CategoryCourse> query = this.database.Query<CategoryCourse>(CategoryCourseQuery, new object[] { categoryId });
                result = query.ToList();

            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllCategoryCoursesByCategoryId database", ex);
            }
            return result;
        }

        /// <summary>
        /// Handles the database changes for category courses.
        /// </summary>
        /// <param name="db">The database.</param>
        private void HandleDBChangesForCategoryCourses(SQLiteConnection db)
        {
            try
            {
                this.database.CreateTable<Organization>();
                this.database.CreateTable<OrganizationCourse>();

                this.database.CreateTable<Category>();
                this.database.CreateTable<CategoryCourse>();

                List<Organization> resultOrganizationList = db.GetAllWithChildren<Organization>(null, true);
                List<Category> resultCategoryList = new List<Category>();
                foreach (Organization organizationData in resultOrganizationList)
                {
                    Category category = new Category
                    {
                        Id = organizationData.Id,
                        Name = organizationData.Name,
                        Description = organizationData.Description,
                        Logo = organizationData.Logo,
                        Url = organizationData.Url
                    };

                    List<CategoryCourse> categoryCourseList = new List<CategoryCourse>();

                    List<OrganizationCourse> organizationCourseList = organizationData.orgCourses;
                    if (null != organizationCourseList)
                    {
                        foreach (OrganizationCourse data in organizationCourseList)
                        {
                            CategoryCourse categoryCourse = new CategoryCourse();
                            Course savedCourseData = this.GetCourseWithChildrenByPrimaryKey(data.CourseId);

                            if (null != savedCourseData)
                            {
                                categoryCourse.Course = new Course
                                {
                                    Id = savedCourseData.Id,
                                    Name = savedCourseData.Name,
                                    Logo = savedCourseData.Logo,
                                    Level = savedCourseData.Level,
                                    Offline = savedCourseData.Offline,
                                    Url = savedCourseData.Url,
                                    VideoLessonToken = savedCourseData.VideoLessonToken,
                                    TokenValidTime = savedCourseData.TokenValidTime,
                                    RegistrationStatus = true,
                                    CourseItemList = savedCourseData.CourseItemList,
                                    JobCourses = savedCourseData.JobCourses
                                };
                                categoryCourseList.Add(categoryCourse);
                            }
                        }
                    }
                    category.categoryCourses = categoryCourseList;
                    resultCategoryList.Add(category);
                }

                this.database.DropTable<Organization>();
                this.database.DropTable<OrganizationCourse>();

                this.InsertAllCategoryDetails(resultCategoryList, null, null, null);
                // List<Category> savedResultList = GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.Registered);
                //  Debug.WriteLine(savedResultList.Count);
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error HandleDBChangesForCategoryCourses", ex);
            }
        }

        /// <summary>
        /// Gets the course with children by primary key.
        /// </summary>
        /// <param name="_courseId">The course identifier.</param>
        /// <returns></returns>
        public Course GetCourseWithChildrenByPrimaryKey(int _courseId)
        {
            List<Course> result = null;
            Course course = null;
            try
            {
                result = this.database.GetAllWithChildren<Course>((e => (e._id == _courseId)), true);
                if (result.Count == 1)
                {
                    course = result.ElementAt(0);
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading courses", ex);
            }
            return course;
        }

        /// <summary>
        /// Defines the <see cref="Organization" />
        /// </summary>
        public class Organization
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="Organization"/> class.
            /// </summary>
            public Organization()
            {
            }

            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the Id
            /// </summary>
            [Unique]
            public int Id { get; set; }

            /// <summary>
            /// Gets or sets the Description
            /// </summary>
            public string Description { get; set; }

            /// <summary>
            /// Gets or sets the Logo
            /// </summary>
            public string Logo { get; set; }

            /// <summary>
            /// Gets or sets the Name
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// Gets or sets the Url
            /// </summary>
            public string Url { get; set; }

            /// <summary>
            /// Gets or sets the orgCourses
            /// </summary>
            [OneToMany(CascadeOperations = CascadeOperation.All)]
            public List<OrganizationCourse> orgCourses { get; set; }

            /// <summary>
            /// The ToString
            /// </summary>
            /// <returns>The <see cref="string"/></returns>
            public
            override string ToString()
            {
                string result = "Organization id value: " + this.Id +
                    " Description:" + this.Description + " Logo:" + this.Logo + " Name:" + this.Name + " Url:" + this.Url;
                return result;
            }
        }

        /// <summary>
        /// Defines the <see cref="OrganizationCourse" />
        /// </summary>
        public class OrganizationCourse
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="OrganizationCourse"/> class.
            /// </summary>
            public OrganizationCourse()
            {
            }

            /// <summary>
            /// Gets or sets the _id
            /// </summary>
            [PrimaryKey, AutoIncrement]
            public int _id { get; set; }

            /// <summary>
            /// Gets or sets the OrganizationId
            /// </summary>
            [Indexed(Name = "OrgCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Organization))]
            public int OrganizationId { get; set; }

            /// <summary>
            /// Gets or sets the CourseId
            /// </summary>
            [Indexed(Name = "OrgCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Course))]
            public int CourseId { get; set; }

            /// <summary>
            /// Gets or sets the Course
            /// </summary>
            [ManyToOne]
            public Course Course { get; set; }

            /// <summary>
            /// Gets or sets the Organization
            /// </summary>
            [ManyToOne]
            public Organization Organization { get; set; }
        }

        /// <summary>
        /// The GetNotificationByPrimaryKeyOrServerKey
        /// </summary>
        /// <param name="_notificationId">The _notificationId<see cref="int"/></param>
        /// <param name="serverNotificationId">The serverNotificationId<see cref="int"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        private List<Notification> GetNotificationByPrimaryKeyOrServerKey(int _notificationId, int serverNotificationId)
        {
            List<Notification> result = null;
            try
            {
                TableQuery<Notification> query = this.database.Table<Notification>().Where(notification => notification._id == _notificationId || notification.NotificationId == serverNotificationId);
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading notifications", ex);
            }
            return result;
        }

        /// <summary>
        /// The GetUnreadNotificationStatus
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool GetUnreadNotificationStatus(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            bool unreadNotificationsExist = false;

            List<Notification> unreadNotifications = this.GetUnreadNotifications(adminOnlyNotifications, retrieveAnnouncementsOnly);

            if (unreadNotifications != null && unreadNotifications.Count > 0)
            {
                unreadNotificationsExist = true;
            }

            return unreadNotificationsExist;
        }

        /// <summary>
        /// The GetUnreadNotifications
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        private List<Notification> GetUnreadNotifications(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            List<Notification> result = null;
            try
            {
                TableQuery<Notification> query = this.database.Table<Notification>().Where(notification => notification.Status == (int)(EnumHelper.NotificationStatus.Unread)
                && (!adminOnlyNotifications || notification.CreatedBy != -1)
                && (!retrieveAnnouncementsOnly || notification.Type == (int)(EnumHelper.NotificationType.Announcement)));
                result = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading notifications", ex);
            }
            return result;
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
            List<Notification> notificationsResult = null;

            try
            {
                lock (collisionLock)
                {
                    //// Finds the database entries created before the given timestamp and fetches admin only notifications or announcements depending upon flags
                    TableQuery<Notification> query = this.database.Table<Notification>().Where(notification => notification.CreateDateTime < createdBefore
                    && (!adminOnlyNotifications || notification.CreatedBy != -1)
                    && (!retrieveAnnouncementsOnly || notification.Type == (int)(EnumHelper.NotificationType.Announcement))
                    ).OrderByDescending(notification => notification.CreateDateTime).Take(limit);
                    notificationsResult = query.ToList();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error retrieving Notifications.. ", ex);
            }

            return notificationsResult;
        }

        /// <summary>
        /// The InsertUpdateNotifications
        /// </summary>
        /// <param name="notificationInsertList">The notificationInsertList<see cref="List{Notification}"/></param>
        /// <param name="notificationUpdateList">The notificationUpdateList<see cref="List{Notification}"/></param>
        public void InsertUpdateNotifications(List<Notification> notificationInsertList, List<Notification> notificationUpdateList)
        {
            //// Insert Notifications from insert list
            if (notificationInsertList != null)
            {
                foreach (Notification notification in notificationInsertList)
                {
                    this.insert(DatabaseConstants.TABLE_NOTIFICATION, notification);
                }
            }

            //// Update Notifications from update list
            if (notificationUpdateList != null)
            {
                foreach (Notification notification in notificationUpdateList)
                {
                    this.insert(DatabaseConstants.TABLE_NOTIFICATION, notification);
                }
            }
        }

        /// <summary>
        /// The DeleteNotifications
        /// </summary>
        /// <param name="notificationDeleteList">The notificationDeleteList<see cref="List{Notification}"/></param>
        public void DeleteNotifications(List<Notification> notificationDeleteList)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetNotificationSyncFlag
        /// </summary>
        /// <param name="_id">The _id<see cref="int"/></param>
        /// <param name="state">The state<see cref="int"/></param>
        public void SetNotificationSyncFlag(int _id, int state)
        {
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        Notification notification = this.database.Table<Notification>().Where(not => not._id == _id).FirstOrDefault();
                        if (notification != null && notification.SyncState != state)
                        {
                            string updateNotificationSyncFlagQuery = "UPDATE Notification SET SyncState = ?  WHERE _id = ?;";
                            this.database.Query<Notification>(updateNotificationSyncFlagQuery, new object[] { state, _id });
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error setting Notification Sync State ", ex);
            }
        }

        /// <summary>
        /// The ClearNotificationSyncState
        /// </summary>
        /// <param name="syncedNotificationIds">The syncedNotificationIds<see cref="List{int}"/></param>
        public void ClearNotificationSyncState(List<int> syncedNotificationIds)
        {
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        foreach (int id in syncedNotificationIds)
                        {
                            Notification notification = this.database.Table<Notification>().Where(not => not._id == id).FirstOrDefault();
                            if (notification != null && notification.SyncState != (int)(SyncState.Synced))
                            {
                                string clearNotificationSyncStateQuery = "UPDATE Notification SET SyncState = ?  WHERE _id = ?;";
                                this.database.Query<Notification>(clearNotificationSyncStateQuery, new object[] { SyncState.Synced, id });
                            }
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error clearing Notification Sync State ", ex);
            }
        }

        /// <summary>
        /// Gets all notifications that are not synced with server (dirty bit set to notsynced)
        /// </summary>
        /// <returns></returns>
        public List<NotificationStatusUpdate> GetAllUnsyncedNotifications()
        {
            List<Notification> notifications = null;
            try
            {
                TableQuery<Notification> query = this.database.Table<Notification>().Where(notification => notification.SyncState == (int)(EnumHelper.SyncState.NotSynced));
                notifications = query.ToList();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error reading notifications", ex);
            }
            List<NotificationStatusUpdate> result = new List<NotificationStatusUpdate>();
            foreach (Notification notification in notifications)
            {
                result.Add(new NotificationStatusUpdate { _id = notification._id, NotificationId = notification.NotificationId, Status = (EnumHelper.NotificationStatus)notification.Status });
            }
            return result;
        }

        /// <summary>
        /// Will add check to ensure status update to higher values (once comparator is available) only
        /// </summary>
        /// <param name="notifications"></param>
        /// <param name="syncState"></param>
        public void UpdateNotificationStatus(List<NotificationStatusUpdate> notifications, SyncState syncState)
        {
            try
            {
                lock (collisionLock)
                {
                    this.database.RunInTransaction(() =>
                    {
                        string updateNotificationStatusQuery;
                        foreach (NotificationStatusUpdate notificationUpdate in notifications)
                        {
                            Notification notification = this.database.Table<Notification>().Where(not => not._id == notificationUpdate._id).FirstOrDefault();
                            //// Update only if database notification exists and the notification status in the database is less than that currently
                            if (notification != null && UtilityHelper.NotificationStatusComparator((EnumHelper.NotificationStatus)notification.Status, (notificationUpdate.Status)) < 0)
                            {
                                updateNotificationStatusQuery = "UPDATE Notification SET Status = ?, SyncState = ?  WHERE _id = ?;";
                                this.database.Query<Notification>(updateNotificationStatusQuery, new object[] { notificationUpdate.Status, syncState, notificationUpdate._id });
                            }
                        }
                    });
                    this.database.Commit();
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error updating Notification table", ex);
            }
        }

        /// <summary>
        /// The HandleDBChangesForUserProfileV2
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void HandleDBChangesForUserProfileV2(SQLiteConnection db)
        {
            // Copy the content from Profile Element table into new table as per new format and the  drop profile element table

            // get old data
            List<ProfileElement> UserList = null;
            string UserCourseQuery = "SELECT * FROM ProfileElement ORDER BY DisplayOrder ASC";
            try
            {
                List<ProfileElement> query = this.database.Query<ProfileElement>(UserCourseQuery);
                UserList = query.ToList();

                // prepare new Model
                if (UserList != null && UserList.Any())
                {
                    List<UserProfileItem> profileFieldList = new List<UserProfileItem>();
                    foreach (ProfileElement field in UserList)
                    {
                        UserProfileItem item = new UserProfileItem()
                        {
                            Name = field.Key,
                            Value = field.Value,
                            Mandatory = field.Mandatory,
                            MappingId = field.MappingId,
                            DisplayOrder = field.DisplayOrder,
                            Editable = field.Editable
                        };

                        profileFieldList.Add(item);
                    }

                    if (profileFieldList.Any())
                    {
                        string uniqueId = profileFieldList.FirstOrDefault(x => x.MappingId == (int)ProfileFields.UniqueId)?.Value?.ToString();
                        if (!string.IsNullOrWhiteSpace(uniqueId))
                        {
                            UserProfileModel model = new UserProfileModel
                            {
                                UniqueIdentifier = uniqueId,
                                ProfileFields = profileFieldList,
                                ProfileFieldsJson = JsonConvert.SerializeObject(profileFieldList)
                            };

                            // save into new table
                            this.insert(DatabaseConstants.TABLE_USER, model);
                        }
                    }
                }

                // drop old table
                db.DropTable<ProfileElement>();
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error HandleDBChangesForUserProfileV2 database", ex);
            }
        }

        /// <summary>
        /// The HandleDBChangesForCourseAssessments
        /// </summary>
        /// <param name="db">The db<see cref="SQLiteConnection"/></param>
        private void HandleDBChangesForCourseAssessments(SQLiteConnection db)
        {
            List<QuestionTempModel> questionList = null;
            string questionQuery = "SELECT * FROM Question";
            try
            {
                List<QuestionTempModel> query = this.database.Query<QuestionTempModel>(questionQuery);
                questionList = query.ToList();

                // prepare new model
                if (questionList != null && questionList.Any())
                {
                    this.database.DropTable<Question>();
                    this.database.CreateTable<Question>();
                    foreach (QuestionTempModel question in questionList)
                    {
                        Question item = new Question
                        {
                            QuizId = question.QuizId,
                            QuestionTypeId = question.QuestionTypeId,
                            QuestionContent = question.QuestionContent,
                            AnswerOptions = question.AnswerOptions,
                            Answer = question.Answer,
                            UserAnswer = question.UserAnswer,
                            IsCorrect = question.IsCorrect,
                            IsShuffleAnswers = question.IsShuffleAnswers,
                        };

                        this.insert(DatabaseConstants.TABLE_QUESTION, item);
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error HandleDBChangesForCourseAssessments database", ex);
            } 
        }

        /// <summary>
        /// Checks the should allow download course from database.
        /// if there is an entry of download full course then user should not be allowed to add another course to queue untill this one is finished.
        /// </summary>
        /// <returns></returns>
        public int CheckShouldAllowDownloadCourseFromDB()
        {
            try
            {
                var course = this.database.Table<DownloadQueue>().Where(x => x.DownloadFullCourse == true).FirstOrDefault();
                return course == null ? -1 : course.CourseId;
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllCoursesFromOrganizations database", ex);
            }

            return -1;
        }

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public bool AddCourseToDownloadQueue(int courseId)
        {
            try
            {
                DownloadQueue model = new DownloadQueue();
                model.CourseId = courseId;
                model.DownloadFullCourse = true;
                var result = this.database.InsertOrReplace(model);
                return result > 0 ? true : false;
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error GetAllCoursesFromOrganizations database", ex);
                return false;
            }
        }

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        public bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course)
        {
            try
            {
                string deleteQuery = "Delete FROM DownloadQueue Where CourseId={0} AND LessonId={1} AND DownloadFullCourse={2}";
                deleteQuery = string.Format(deleteQuery, course.CourseId, course.LessonId, course.DownloadFullCourse);
                var result = this.database.Execute(deleteQuery);
                return result > 0 ? true : false;
            }
            catch (Exception ex)
            {
                this.HandleDBException("Error RemoveCourseEntryFromDownloadQueue database", ex);
                return false;
            }
        }
    }
}
