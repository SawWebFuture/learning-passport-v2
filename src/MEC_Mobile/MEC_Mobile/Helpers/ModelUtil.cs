// ***********************************************************************
// <copyright file="ModelUtil.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System.Collections.ObjectModel;
    using System.Linq;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Class Model Utility
    /// </summary>
    internal class ModelUtil
    {
        /// <summary>
        /// The data updated
        /// </summary>
        private static bool dataUpdated = false;

        /// <summary>
        /// Prepares the course item list.
        /// </summary>
        /// <param name="courseItemData">The course item data.</param>
        /// <param name="result">The result.</param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool PrepareCourseItemList(ObservableCollectionExtended<CourseItem> courseItemData, ObservableCollection<CourseItem> result)
        {
            if (courseItemData == null || result == null)
            {
                return dataUpdated;
            }

            if (courseItemData.Count == 0)
            {
                courseItemData.AddRange(result);
            }
            else
            {
                foreach (CourseItem courseItem in result)
                {
                    if (courseItem.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                    {
                        AddLessonItemList(courseItemData, courseItem);
                    }
                    else if (courseItem.ItemType == ConvertValue<int>(CourseItemType.Quiz))
                    {
                        AddQuizItemList(courseItemData, courseItem);
                    }
                    else
                    {
                    }
                }

                foreach (CourseItem courseItem in courseItemData.ToList())
                {
                    if (courseItem.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                    {
                        RemoveLessonItemList(courseItemData, result, courseItem);
                    }
                    else if (courseItem.ItemType == ConvertValue<int>(CourseItemType.Quiz))
                    {
                        RemoveQuizItemList(courseItemData, result, courseItem);
                    }
                    else
                    {
                    }
                }
            }

            ObservableCollectionExtended<CourseItem> sortedCourseItems = new ObservableCollectionExtended<CourseItem>(courseItemData.OrderBy(c => c.DisplayOrder));
            courseItemData.Reset(sortedCourseItems);
            return dataUpdated;
        }

        /// <summary>
        /// Removes the quiz item list.
        /// </summary>
        /// <param name="courseItemData">The course item data.</param>
        /// <param name="result">The result.</param>
        /// <param name="courseItem">The course item.</param>
        /// <returns>Data updated bool value</returns>
        private static bool RemoveQuizItemList(ObservableCollection<CourseItem> courseItemData, ObservableCollection<CourseItem> result, CourseItem courseItem)
        {
            Quiz quiz = courseItem.QuizData;
            if (result.Any(p => (p.QuizData != null && quiz != null && p.Id == courseItem.Id)) == false)
            {
                courseItemData.Remove(courseItem);
                dataUpdated = true;
            }

            return dataUpdated;
        }

        /// <summary>
        /// Removes the lesson item list.
        /// </summary>
        /// <param name="courseItemData">The course item data.</param>
        /// <param name="result">The result.</param>
        /// <param name="courseItem">The course item.</param>
        /// <returns>Updated boolean value</returns>
        private static bool RemoveLessonItemList(ObservableCollection<CourseItem> courseItemData, ObservableCollection<CourseItem> result, CourseItem courseItem)
        {
            Lesson lesson = courseItem.LessonData;
            if (result.Any(p => (p.LessonData != null && lesson != null && p.Id == courseItem.Id)) == false)
            {
                courseItemData.Remove(courseItem);
                dataUpdated = true;
            }

            return dataUpdated;
        }

        /// <summary>
        /// Adds the lesson item list.
        /// </summary>
        /// <param name="courseItemData">The course item data.</param>
        /// <param name="courseItem">The course item.</param>
        /// <returns>Data updated bool value</returns>
        private static bool AddLessonItemList(ObservableCollection<CourseItem> courseItemData, CourseItem courseItem)
        {
            Lesson lesson = courseItem.LessonData;
            if (string.IsNullOrEmpty(lesson.LessonContentUrl) || lesson.LessonContentUrl.Contains("iframe"))
            {
                return dataUpdated;
            }

            // insert opearation
            if (courseItemData.Any(p => (p.LessonData != null && p.Id == courseItem.Id && p.ItemType ==
                ConvertValue<int>(CourseItemType.Lesson))) == false)
            {
                courseItemData.Add(courseItem);
                dataUpdated = true;
            }
            else
            {
                // update operation
                CourseItem courseItemDB = courseItemData.FirstOrDefault(p => p.LessonData != null && p.Id == courseItem.Id);
                int index = courseItemData.IndexOf(courseItemData.First(p => p.Id == courseItem.Id));

                if (!courseItemDB.Compare(courseItem) && courseItemDB.CompletionPercentage < StringConstants.courseCompletedPercentage)
                {
                    courseItem._courseItemid = courseItemDB._courseItemid;
                    courseItem.CourseId = courseItemDB.CourseId;

                    courseItemData[index] = courseItem;
                    dataUpdated = true;
                }

                Lesson lessonDb = courseItemDB.LessonData;
                if (!lessonDb.Compare(lesson))
                {
                    lesson._id = lessonDb._id;
                    lesson.CourseId = lessonDb.CourseId;
                    if (lesson.LessonDownloadUrl == lessonDb.LessonDownloadUrl)
                    {
                        lesson.isLocal = lessonDb.isLocal;
                        lesson.LocalPath = lessonDb.LocalPath;
                        lesson.TextTracksLocal = lessonDb.TextTracksLocal;
                    }

                    courseItemData[index] = courseItem;
                    dataUpdated = true;
                }
            }

            return dataUpdated;
        }

        /// <summary>
        /// Adds the quiz item list.
        /// </summary>
        /// <param name="courseItemData">The course item data.</param>
        /// <param name="courseItem">The course item.</param>
        /// <returns>Data updated bool value</returns>
        private static bool AddQuizItemList(ObservableCollection<CourseItem> courseItemData, CourseItem courseItem)
        {
            Quiz quiz = courseItem.QuizData;

            // insert operation
            if (courseItemData.Any(p => (p.QuizData != null && p.Id == courseItem.Id &&
                    p.ItemType == ConvertValue<int>(CourseItemType.Quiz))) == false)
            {
                courseItemData.Add(courseItem);
                dataUpdated = true;
            }
            else
            {
                // update operation
                CourseItem dataBaseCombinedItemsQuiz = courseItemData.FirstOrDefault(p => (p.QuizData != null && p.Id == courseItem.Id));
                int index = courseItemData.IndexOf(courseItemData.First(p => (p.QuizData != null && p.Id == courseItem.Id)));
                if (!dataBaseCombinedItemsQuiz.Compare(courseItem) && dataBaseCombinedItemsQuiz.CompletionPercentage < StringConstants.courseCompletedPercentage)
                {
                    courseItem._courseItemid = dataBaseCombinedItemsQuiz._courseItemid;
                    courseItem.CourseId = dataBaseCombinedItemsQuiz.CourseId;

                    courseItemData[index] = courseItem;
                    dataUpdated = true;
                }

                Quiz quizfromDB = dataBaseCombinedItemsQuiz.QuizData;
                if (!quizfromDB.Compare(quiz))
                {
                    quiz._id = quizfromDB._id;
                    quiz.CourseId = quizfromDB.CourseId;
                    courseItemData[index] = courseItem;
                    dataUpdated = true;
                }
            }

            return dataUpdated;
        }
    }
}
