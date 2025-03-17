// ***********************************************************************
// <copyright file="IDBConfigurationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IDBConfigurationManager" />
    /// </summary>
    public interface IDBConfigurationManager : IDBLoginManager, IDBCourseContentManager,
        IDBUserCourseManager, IDBUserManager
    {
        /// <summary>
        /// Gets all quizzes.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        List<Quiz> GetAllQuizzes(int courseId);

        /// <summary>
        /// Inserts the or update quizzes.
        /// </summary>
        /// <param name="quizzes">The quizzes.</param>
        /// <param name="courseId">The course identifier.</param>
        void InsertOrUpdateQuizzes(List<Quiz> quizzes, int courseId);

        /// <summary>
        /// Gets the quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        List<Question> GetQuizQuestions(int quizId);

        /// <summary>
        /// Inserts the or update quiz questions.
        /// </summary>
        /// <param name="quizQuestions">The quiz questions.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void InsertOrUpdateQuizQuestions(List<Question> quizQuestions, int quizId);

        /// <summary>
        /// Deletes the quizzes.
        /// </summary>
        /// <param name="quizList">The quiz list.</param>
        void DeleteQuizzes(List<Quiz> quizList);

        /// <summary>
        /// Deletes the questions.
        /// </summary>
        /// <param name="questionList">The question list.</param>
        void DeleteQuestions(List<Question> questionList);

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateLocalUserScore(double score, int quizId);

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateExamAttempts(int userAttempts, int quizId);

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        int GetNumberOfQuizQuestions(int quizId);

        /// <summary>
        /// Saves the user quiz attempt.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">The submit answer.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        void SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage);

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="courseItems">The course items.</param>
        /// <returns>Dictionary where quizId is key and Value is list of submitted answers for that quiz</returns>
        Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> courseItems);

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetAllJobs();

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetJobDetails(int Id);

        /// <summary>
        /// The GetAllDownloadedJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetAllDownloadedJobs();

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Model.Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(Model.Job Job, int CourseValue);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="JobList">The JobList<see cref="List{Model.Job}"/></param>
        void SetJobDetails(List<Model.Job> JobList);

        /// <summary>
        /// The DeleteJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        void DeleteJobs(List<Job> JobsList);

        /// <summary>
        /// The UpdateJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        void UpdateJobs(List<Job> JobsList);

        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="List{Course}"/></returns>
        List<Course> GetAllCourses();

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetails(int Id);

        /// <summary>
        /// The GetCourseDetailsByCategory
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetailsByCategory(int courseId);

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        void SetCourseComplete();

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(Course course, int OrganizationValue);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Model.Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(List<Model.Course> courses, int OrganizationValue);

        /// <summary>
        /// The DeleteCourses
        /// </summary>
        /// <param name="deleteList">The deleteList<see cref="List{Course}"/></param>
        void DeleteCourses(List<Course> deleteList);

        /// <summary>
        /// The GetCourseDetailsByPrimaryKey
        /// </summary>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        Course GetCourseDetailsByPrimaryKey(int _courseId);

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        void UpdateCourseToken(int courseId, string token, double timestamp);

        /// <summary>
        /// The SetCategoryCourseDetails
        /// </summary>
        /// <param name="categoryCourses">The categoryCourses<see cref="List{Model.CategoryCourse}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCategoryCourseDetails(List<Model.CategoryCourse> categoryCourses, int OrganizationValue);

        /// <summary>
        /// The UpdateCourseCertificate
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        void UpdateCourseCertificate(Course courseObj);

        /// <summary>
        /// The GetAllLessons
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetAllLessons(int courseId);

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetLessonDetails(int Id);

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetAllDownloadedLessons();

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{SecondaryContent}"/></returns>
        List<SecondaryContent> GetSecondaryContentOfLesson(int lessonId);

        /// <summary>
        /// The SetSecondaryContentDetails
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId);

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        void SetLessonComplete();

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="Lesson">The Lesson<see cref="Model.Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetLessonDetails(Model.Lesson Lesson, int lessonId);

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="LessonList">The LessonList<see cref="List{Model.Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetLessonDetails(List<Model.Lesson> LessonList, int lessonId);

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        void DeleteDownloadedLesson(Lesson lesson);

        /// <summary>
        /// The DeleteLessons
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{Lesson}"/></param>
        void DeleteLessons(List<Lesson> lessonList);

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        string GetLessonName(int lessonId);

        /// <summary>
        /// The GetAllCategories
        /// </summary>
        void GetAllCategories();

        /// <summary>
        /// The GetCategoryDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void GetCategoryDetails(int Id);

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="category">The category<see cref="Model.Category"/></param>
        void SetCategoryDetails(Model.Category category);

        /// <summary>
        /// The SetAllCategoryDetails
        /// </summary>
        /// <param name="categoryList">The categoryList<see cref="List{Category}"/></param>
        void SetAllCategoryDetails(List<Category> categoryList);

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{Category}"/></param>
        /// <param name="updateList">The updateList<see cref="List{Category}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{Category}"/></param>
        /// <param name="deleteCategoryCourseList">The deleteCategoryCourseList<see cref="List{CategoryCourse}"/></param>
        void SetCategoryDetails(List<Category> insertList, List<Category> updateList, List<Category> deleteList, List<CategoryCourse> deleteCategoryCourseList);

        /// <summary>
        /// The SetAllCourseItems
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{CourseItem}"/></param>
        /// <param name="updateList">The updateList<see cref="List{CourseItem}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        void SetAllCourseItems(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj);

        /// <summary>
        /// Sets the learning flow type of the course object.
        /// </summary>
        /// <param name="courseId">The insertList<see cref="int"/></param>
        void SetLearningFlowType(Course courseId);

        /// <summary>
        /// Gets the course content of the course object.
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The CourseContent<see cref="CourseContent"/></returns>
        CourseContent GetCourseContent(Course courseObj);

        /// <summary>
        /// The GetDownloadedCourseItemLessons
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        List<CourseItem> GetDownloadedCourseItemLessons();

        /// <summary>
        /// Clears the state of the synchronize.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="type">The type<see cref="CourseItemType"/></param>
        void ClearSyncState(List<int> list, CourseItemType type);

        /// <summary>
        /// Gets all not synced course lessons.
        /// </summary>
        /// <returns>List of not synced course lessons</returns>
        List<CourseItem> GetAllNotSyncedCourseItems();

        /// <summary>
        /// Updates course module status
        /// </summary>
        /// <param name="courseItemId"></param>
        /// <param name="completionPercentage"></param>
        /// <param name="syncState"></param>
        /// <param name="type"></param>
        /// <returns>Completion Percentage of course after update</returns>
        double UpdateCourseModuleStatus(int courseItemId, double completionPercentage, int syncState, CourseItemType type);

        /// <summary>
        /// The SetAllForumComments
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{ForumComment}"/></param>
        /// <param name="updateList">The updateList<see cref="List{ForumComment}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{ForumComment}"/></param>
        /// <param name="replyDeleteList">The replyDeleteList<see cref="List{Reply}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetAllForumComments(List<ForumComment> insertList, List<ForumComment> updateList, List<ForumComment> deleteList, List<Reply> replyDeleteList, int lessonId);

        /// <summary>
        /// The SetForumCommentForLesson
        /// </summary>
        /// <param name="forumData">The forumData<see cref="ForumComment"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetForumCommentForLesson(ForumComment forumData, int lessonId);

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        List<ForumComment> GetForumCommentsForLesson(int lessonId);

        /// <summary>
        /// The GetForumCommentForLesson
        /// </summary>
        /// <param name="forumCommentId">The forumCommentId<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="ForumComment"/></returns>
        ForumComment GetForumCommentForLesson(string forumCommentId, int lessonId);

        /// <summary>
        /// The SaveAnalyticsViewEventKey
        /// </summary>
        /// <param name="analyticsViewEventKey">The analyticsViewEventKey<see cref="string"/></param>
        void SaveAnalyticsViewEventKey(string analyticsViewEventKey);

        /// <summary>
        /// The GetAllAnalyticsViewEventKeys
        /// </summary>
        /// <returns>The <see cref="List{AnalyticsEventKeyTracker}"/></returns>
        List<AnalyticsEventKeyTracker> GetAllAnalyticsViewEventKeys();

        /// <summary>
        /// The DeleteAnalyticsViewEventKey
        /// </summary>
        /// <param name="analyticsViewEventKeysList">The analyticsViewEventKeysList<see cref="List{AnalyticsEventKeyTracker}"/></param>
        void DeleteAnalyticsViewEventKey(List<AnalyticsEventKeyTracker> analyticsViewEventKeysList);

        /// <summary>
        /// The GetCategoriesByRegistrationStatus
        /// </summary>
        /// <param name="registrationStatus">The registrationStatus<see cref="EnumHelper.CourseRegistrationStatus"/></param>
        /// <returns>The <see cref="List{Category}"/></returns>
        List<Category> GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus registrationStatus);

        /// <summary>
        /// The RegisterCourse
        /// </summary>
        /// <param name="courseData">The courseData<see cref="Course"/></param>
        void RegisterCourse(Course courseData);

        /// <summary>
        /// The SaveCertificate
        /// </summary>
        /// <param name="state">The state<see cref="int"/></param>
        /// <param name="certificateUrl">The certificateUrl<see cref="string"/></param>
        void SaveCertificate(int state, string certificateUrl);

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        void GetCertificatesAchieved();

        /// <summary>
        /// The ClearNotificationSyncState
        /// </summary>
        /// <param name="syncedNotificationIds">The syncedNotificationIds<see cref="List{int}"/></param>
        void ClearNotificationSyncState(List<int> syncedNotificationIds);

        /// <summary>
        /// The GetAllUnsyncedNotifications
        /// </summary>
        /// <returns>The <see cref="List{NotificationStatusUpdate}"/></returns>
        List<NotificationStatusUpdate> GetAllUnsyncedNotifications();

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <param name="limit">The limit<see cref="int"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        List<Notification> GetNotifications(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly, int limit);

        /// <summary>
        /// The SetNotifications
        /// </summary>
        /// <param name="notificationInsertList">The notificationInsertList<see cref="List{Notification}"/></param>
        /// <param name="notificationUpdateList">The notificationUpdateList<see cref="List{Notification}"/></param>
        void SetNotifications(List<Notification> notificationInsertList, List<Notification> notificationUpdateList);

        /// <summary>
        /// The DeleteNotifications
        /// </summary>
        /// <param name="notificationDeleteList">The notificationDeleteList<see cref="List{Notification}"/></param>
        void DeleteNotifications(List<Notification> notificationDeleteList);

        /// <summary>
        /// The SetNotificationSyncFlag
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        /// <param name="state">The state<see cref="int"/></param>
        void SetNotificationSyncFlag(int id, int state);

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notifications">The notifications<see cref="List{NotificationStatusUpdate}"/></param>
        /// <param name="syncState">The syncState<see cref="SyncState"/></param>
        void UpdateNotificationStatus(List<NotificationStatusUpdate> notifications, SyncState syncState);

        /// <summary>
        /// The GetUnreadNotificationStatus
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool GetUnreadNotificationStatus(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        int CheckShouldAllowDownloadCourseFromDB();

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        bool AddCourseToDownloadQueue(int courseId);

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course);
    }
}
