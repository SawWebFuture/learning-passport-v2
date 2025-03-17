// ***********************************************************************
// <copyright file="IDBLessonManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBLessonManager" />
    /// </summary>
    public interface IDBLessonManager
    {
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
    }
}
