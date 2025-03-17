// ***********************************************************************************
// <copyright file="SqlLearningPathCourseTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;
    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlLearningPathCourseTest : SqlTestBase
    {
        private readonly int DefaultContentLanguage = 1033;

        private readonly DatabaseFixture Fixture;

        private readonly SqlLearningPathCourse sqlLearningPathCourses;

        public SqlLearningPathCourseTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlLearningPathCourses = new SqlLearningPathCourse(DbTestsHelper.GetDataAccessFactory(), 30, DbTestsHelper.GetDatabaseContext());
        }

        /*
        // Adds new Learning path course
        [Fact]
        public async Task UpsertLearningPathCourses_AddNew()
        {
            // TODO check if someone has mocked audit log

            var userId = Fixture.User.UserID;
            (Course course01, Course course02, Course course03, LearningPath learningPath) = DataSetup01(userId);

            List<Models.LearningPathCourseBase> learningPathCourseBases = new List<Models.LearningPathCourseBase>();
            learningPathCourseBases.Add(ConvertCourseToLearningPathCourseBase(course01, 1));
            learningPathCourseBases.Add(ConvertCourseToLearningPathCourseBase(course02, 2));
            learningPathCourseBases.Add(ConvertCourseToLearningPathCourseBase(course03, 3));

            sqlLearningPathCourses.UpsertLearningPathCourses(DefaultOrgId, userId, learningPath.LearningPathID, learningPathCourseBases, new List<int>(), new List<Models.LearningPathCourse>());

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(0, dbContext.LearningPathCourseMap.Count());
        }*/

        [Fact]
        public void DoesCourseMappingsExist_True()
        {
            // check if learning path has all the registered courses in it
            (_,  Course course01, Course course02) = DataSetup_Add_User_Courses_CourseItems_LMP();
            LearningPath learningPath = DataSetup_AddLP(course01, course02);

            Assert.True(sqlLearningPathCourses.DoesCourseMappingsExist(learningPath.LearningPathID, new List<int> { course01.CourseID, course02.CourseID}));
        }

        [Fact]
        public void DoesCourseMappingsExist_False()
        {
            // check if learning path has all the registered courses in it
            (_, Course course01, Course course02) = DataSetup_Add_User_Courses_CourseItems_LMP();
            LearningPath learningPath = DataSetup_AddLP(course01);

            Assert.False(sqlLearningPathCourses.DoesCourseMappingsExist(learningPath.LearningPathID, new List<int> { course01.CourseID, course02.CourseID }));
        }

        // 3 Cases
        // 1st: Completed the sample course
        [Fact]
        public void GetCoursesForRegisteredLearningPathUser_CompletedCourse()
        {
            (MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath) = DataSetup_Add_User_Courses_LP();

            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem01.CourseItemId,
                true,
                90.00f,
                null,
                1);

            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem02.CourseItemId,
                true,
                90.00f,
                null,
                1);

            var results = sqlLearningPathCourses.GetCoursesForRegisteredLearningPathUser(user.UserID, learningPath.LearningPathID, DefaultContentLanguage);
            Assert.NotNull(results);
            Assert.Single(results);
            Assert.NotNull(results.Where(x => x.CourseID == course.CourseID));
            Assert.NotNull(results.Where(x => x.LocalizedLearningPathNames == learningPath.LocalizedNames));
            Assert.NotNull(results.Where(x => x.CompletionPercentage == 100.00f));
        }

        // 2nd: Course in progress
        [Fact]
        public void GetCoursesForRegisteredLearningPathUser_PartiallyCompleted()
        {
            (MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath) = DataSetup_Add_User_Courses_LP();

            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem01.CourseItemId,
                true,
                90.00f,
                null,
                1);

            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem02.CourseItemId,
                false,
                00.00f,
                null,
                0);

            var results = sqlLearningPathCourses.GetCoursesForRegisteredLearningPathUser(user.UserID, learningPath.LearningPathID, DefaultContentLanguage);
            Assert.NotNull(results);
            Assert.Single(results);
            Assert.NotNull(results.Where(x => x.CourseID == course.CourseID));
            Assert.NotNull(results.Where(x => x.LocalizedLearningPathNames == learningPath.LocalizedNames));
            Assert.NotNull(results.Where(x => x.CompletionPercentage == 50.00f));
        }

        // 3rd: 0% Completed
        [Fact]
        public void GetCoursesForRegisteredLearningPathUser_NotAttempted()
        {
            (MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath) = DataSetup_Add_User_Courses_LP();
            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem01.CourseItemId,
                false,
                00.00f,
                null,
                0);

            DbTestsHelper.AddLearnerModuleProgress(
                user.UserID,
                course.CourseID,
                courseItem02.CourseItemId,
                false,
                00.00f,
                null,
                0);

            var results = sqlLearningPathCourses.GetCoursesForRegisteredLearningPathUser(user.UserID, learningPath.LearningPathID, DefaultContentLanguage);
            Assert.NotNull(results);
            Assert.Single(results);
            Assert.NotNull(results.Where(x => x.CourseID == course.CourseID));
            Assert.NotNull(results.Where(x => x.LocalizedLearningPathNames == learningPath.LocalizedNames));
            Assert.NotNull(results.Where(x => x.CompletionPercentage == 00.00f));
        }

        [Fact]
        public void GetCoursesForRegisteredLearningPathUser_AutoAssignFlow()
        {
            (MLXUser user, Course course01, Course course02) = DataSetup_Add_User_Courses_CourseItems_LMP();
            LearningPath learningPath = DataSetup_AddLP(course01, course02);

            var results = sqlLearningPathCourses.GetCoursesForRegisteredLearningPathUser(user.UserID, learningPath.LearningPathID, DefaultContentLanguage);
            var resultList = results.ToList();
            Assert.NotNull(resultList);
            Assert.Equal(2, resultList.Count());
            Assert.NotNull(resultList.Where(x => x.CourseID == course01.CourseID));
            Assert.Equal(0.00f, resultList.Where(x => x.CourseID == course01.CourseID).FirstOrDefault().CompletionPercentage);
            Assert.NotNull(resultList.Where(x => x.CourseID == course02.CourseID));
            Assert.Equal(50.00f, resultList.Where(x => x.CourseID == course02.CourseID).FirstOrDefault().CompletionPercentage);
            Assert.Equal(2, resultList.Where(x => x.LocalizedLearningPathNames == learningPath.LocalizedNames).Count());
        }

        [Fact]
        public void GetCoursesForRegisteredLearningPathUser_AutoAssignFlow_OneCourseInLP()
        {
            (MLXUser user, Course course01, Course course02) = DataSetup_Add_User_Courses_CourseItems_LMP();
            LearningPath learningPath = DataSetup_AddLP(course01);

            var results = sqlLearningPathCourses.GetCoursesForRegisteredLearningPathUser(user.UserID, learningPath.LearningPathID, DefaultContentLanguage);
            var resultList = results.ToList();
            Assert.NotNull(resultList);
            Assert.Single(resultList);
            Assert.NotNull(resultList.Where(x => x.CourseID == course01.CourseID));
            Assert.Equal(0.00f, resultList.Where(x => x.CourseID == course01.CourseID).FirstOrDefault().CompletionPercentage);
        }

        private static (MLXUser, Course, CourseItems, CourseItems, LearningPath) DataSetup_Add_User_Courses_LP()
        {
            var user = DbTestsHelper.CreateUser(RandomString(8), 1);

            // Create test course with Lessons and Quiz
            var course = DbTestsHelper.CreateCourse(1);

            var courseItem01 = DbTestsHelper.AddCourseItem(course.CourseID, 1);
            DbTestsHelper.AddQuiz(courseItem01.CourseItemId, 1);
            DbTestsHelper.IncrementPublishedKCs(course.CourseID);

            var courseItem02 = DbTestsHelper.AddCourseItem(course.CourseID, 1);
            DbTestsHelper.AddLesson(courseItem02.CourseItemId);
            DbTestsHelper.IncrementNumPublishedLessons(course.CourseID);

            // Create test learning path
            LearningPath learningPath = DataSetup_AddLP(course);

            return (user, course, courseItem01, courseItem02, learningPath);
        }

        private static (MLXUser, Course, Course) DataSetup_Add_User_Courses_CourseItems_LMP()
        {
            var user = DbTestsHelper.CreateUser(RandomString(8), 1);

            // Create normal test course with Lessons and Quiz
            var course01 = DbTestsHelper.CreateCourse(1);

            // Create course item for quiz
            // Add quiz to course item
            // Increment publishsed quiz for the course
            var courseItem01 = DbTestsHelper.AddCourseItem(course01.CourseID, 1);
            DbTestsHelper.AddQuiz(courseItem01.CourseItemId, 1);
            DbTestsHelper.IncrementPublishedKCs(course01.CourseID);

            // Create course item for lesson
            // Add lesson to course item
            // Increment publishsed lessons for the course
            var courseItem02 = DbTestsHelper.AddCourseItem(course01.CourseID, 1);
            DbTestsHelper.AddLesson(courseItem02.CourseItemId);
            DbTestsHelper.IncrementNumPublishedLessons(course01.CourseID);

            // Add LPM for course item 01
            DbTestsHelper.AddLearnerModuleProgress(
                userId: user.UserID,
                courseId: course01.CourseID,
                courseItemId: courseItem01.CourseItemId,
                isComplete: false,
                score: 00.00f,
                videoProgressDuration: null,
                userAttempts: 0);

            // Add LPM for course item 02
            DbTestsHelper.AddLearnerModuleProgress(
                userId: user.UserID,
                courseId: course01.CourseID,
                courseItemId: courseItem02.CourseItemId,
                isComplete: false,
                score: 00.00f,
                videoProgressDuration: null,
                userAttempts: 0);

            // Create auto enroll test course with Lessons and Quiz
            var course02 = DbTestsHelper.CreateCourse(2);

            // Add course user
            DbTestsHelper.AddCourseUser(course02, user);

            // Create course item for quiz
            // Add quiz to course item
            // Increment publishsed quiz for the course
            var courseItem03 = DbTestsHelper.AddCourseItem(course02.CourseID, 1);
            DbTestsHelper.AddQuiz(courseItem03.CourseItemId, 1);
            DbTestsHelper.IncrementPublishedKCs(course02.CourseID);

            // Create course item for lesson
            // Add lesson to course item
            // Increment publishsed lessons for the course
            var courseItem04 = DbTestsHelper.AddCourseItem(course02.CourseID, 1);
            DbTestsHelper.AddLesson(courseItem04.CourseItemId);
            DbTestsHelper.IncrementNumPublishedLessons(course02.CourseID);

            // Add LPM for course item 03
            DbTestsHelper.AddLearnerModuleProgress(
                userId: user.UserID,
                courseId: course02.CourseID,
                courseItemId: courseItem03.CourseItemId,
                isComplete: true,
                score: 80.00f,
                videoProgressDuration: null,
                userAttempts: 1);

            // Add LPM for course item 04
            DbTestsHelper.AddLearnerModuleProgress(
                userId: user.UserID,
                courseId: course02.CourseID,
                courseItemId: courseItem04.CourseItemId,
                isComplete: false,
                score: 00.00f,
                videoProgressDuration: null,
                userAttempts: 0);

            return (user, course01, course02);
        }

        // Adds LP and LP course map
        private static LearningPath DataSetup_AddLP(params Course[] courses)
        {
            // Create test learning path
            LearningPath learningPath = DbTestsHelper.AddLearningPath();
            DbTestsHelper.AddLearningPathCourseMap(
                learningPathID: learningPath.LearningPathID,
                courseIDs: courses.Select(x => x.CourseID).ToArray());

            return learningPath;
        }

        private static string RandomString(int length)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
