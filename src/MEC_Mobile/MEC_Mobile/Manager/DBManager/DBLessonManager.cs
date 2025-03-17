// ***********************************************************************
// <copyright file="DBLessonManager.cs" 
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
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="DBLessonManager" />
    /// </summary>
    internal class DBLessonManager : IDBLessonManager
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBLessonManager ";

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBLessonManager> DBLesson =
            new Lazy<DBLessonManager>(() => new DBLessonManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBLessonManager"/> class from being created.
        /// </summary>
        private DBLessonManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBLessonManager Instance => DBLesson.Value;

        /// <summary>
        /// The GetAllLessons
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllLessons(int courseId)
        {
            List<Lesson> lessonList = null;
            try
            {
                lessonList = (this.dbAccessLayer.GetLessonsByCourse(courseId));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetLessonsByCourse " + ex.Message);
                throw;
            }
            return lessonList;
        }

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{SecondaryContent}"/></returns>
        public List<SecondaryContent> GetSecondaryContentOfLesson(int lessonId)
        {
            List<SecondaryContent> secondaryContentList = null;
            try
            {
                secondaryContentList = (this.dbAccessLayer.GetSecondaryContentOfLesson(lessonId));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetLessonsByCourse " + ex.Message);
                throw;
            }
            return secondaryContentList;
        }

        /// <summary>
        /// The SetSecondaryContentDetails
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId)
        {
            try
            {
                this.dbAccessLayer.insertSecondaryContentList(secondaryContentList, lessonId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetSecondaryContentDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonDetails(int Id)
        {
            List<Lesson> lessonDetails = null;
            try
            {
                lessonDetails = (this.dbAccessLayer.GetLessonDataById(Id));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetLessonDetails " + ex.Message);
                throw;
            }
            return lessonDetails;
        }

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        public void SetLessonComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="Lesson">The Lesson<see cref="Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(Lesson Lesson, int lessonId)
        {
            try
            {
                this.dbAccessLayer.InsertUpdateCourseLessons(Lesson, lessonId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetLessonDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="LessonList">The LessonList<see cref="List{Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(List<Lesson> LessonList, int lessonId)
        {
            try
            {
                foreach (Lesson lesson in LessonList)
                {
                    this.dbAccessLayer.InsertUpdateCourseLessons(lesson, lessonId);
                }
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetLessonDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllDownloadedLessons()
        {
            List<Lesson> downloadedLessons = null;
            try
            {
                downloadedLessons = (this.dbAccessLayer.GetAllDownloadedLesson());
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllDownloadedLessons " + ex.Message);
                throw;
            }
            return downloadedLessons;
        }

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        public void DeleteDownloadedLesson(Lesson lesson)
        {
            try
            {
                lesson.LocalPath = null;
                lesson.TextTracksLocal = null;
                lesson.isLocal = ConvertValue<int>(LessonStatus.Online);
                this.dbAccessLayer.InsertUpdateCourseLessons(lesson, lesson.Id, true);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteLessons " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The DeleteLessons
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{Lesson}"/></param>
        public void DeleteLessons(List<Lesson> lessonList)
        {
            try
            {
                this.dbAccessLayer.delete(DatabaseConstants.TABLE_LESSON, lessonList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteLessons " + ex.Message);
                throw;
            }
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
                lessonName = this.dbAccessLayer.GetLessonName(lessonId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error on GetLessonName " + ex.Message);
                throw;
            }

            return lessonName;
        }
    }
}
