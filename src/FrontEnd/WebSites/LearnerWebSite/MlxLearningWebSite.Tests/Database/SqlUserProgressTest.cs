// ***********************************************************************************
// <copyright file="SqlUserProgressTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Xunit;
    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlUserProgressTest : SqlTestBase
    {
        private readonly DatabaseFixture Fixture;

        private readonly SqlUserProgress sqlUserProgress;

        public SqlUserProgressTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlUserProgress = new SqlUserProgress(30, DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public async Task DeleteUserProgressFromCourse_Success_ValidCourse()
        {
            (MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath) = DataSetup_Add_User_Courses_LP();

            PopulateUserProgressCourseLP(user, course, courseItem01, courseItem02, learningPath);

            using var dbContextbefore = DbTestsHelper.GetDatabaseContext();

            Assert.NotEmpty(dbContextbefore.LearnerModuleProgress.Where(x => x.CourseId == course.CourseID && x.UserId == user.UserID));
            Assert.NotEmpty(dbContextbefore.LearnerCourseActivity.Where(x => x.CourseID == course.CourseID && x.UserID == user.UserID));
            var beforeDelete = dbContextbefore.LearningPathUserActivity.Where(x => x.LearningPathID == learningPath.LearningPathID && x.UserID == user.UserID).FirstOrDefault();
            Assert.Equal((byte)1, beforeDelete.CompletionStatus);

            await sqlUserProgress.DeleteProgressUserAsync(course.CourseID, user.EmailAddress, false, user.UserID);

            using var dbContextafter = DbTestsHelper.GetDatabaseContext();

            Assert.Empty(dbContextafter.LearnerModuleProgress.Where(x => x.CourseId == course.CourseID && x.UserId == user.UserID));
            Assert.Empty(dbContextafter.LearnerCourseActivity.Where(x => x.CourseID == course.CourseID && x.UserID == user.UserID));
            var afterDelete = dbContextafter.LearningPathUserActivity.Where(x => x.LearningPathID == learningPath.LearningPathID && x.UserID == user.UserID).FirstOrDefault();
            Assert.Equal((byte)0, afterDelete.CompletionStatus);
        }

        [Fact]
        public async Task DeleteUserProgressFromLearningPath_Success_ValidLearningPath()
        {
            (MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath) = DataSetup_Add_User_Courses_LP();

            PopulateUserProgressCourseLP(user, course, courseItem01, courseItem02, learningPath);

            using var dbContextbefore = DbTestsHelper.GetDatabaseContext();

            Assert.NotEmpty(dbContextbefore.LearnerModuleProgress.Where(x => x.CourseId == course.CourseID && x.UserId == user.UserID));
            Assert.NotEmpty(dbContextbefore.LearnerCourseActivity.Where(x => x.CourseID == course.CourseID && x.UserID == user.UserID));
            var beforeDelete = dbContextbefore.LearningPathUserActivity.Where(x => x.LearningPathID == learningPath.LearningPathID && x.UserID == user.UserID).FirstOrDefault();
            Assert.Equal((byte)1, beforeDelete.CompletionStatus);

            await sqlUserProgress.DeleteProgressUserAsync(learningPath.LearningPathID, user.EmailAddress, true, user.UserID);

            using var dbContextafter = DbTestsHelper.GetDatabaseContext();

            Assert.Empty(dbContextafter.LearnerModuleProgress.Where(x => x.CourseId == course.CourseID && x.UserId == user.UserID));
            Assert.Empty(dbContextafter.LearnerCourseActivity.Where(x => x.CourseID == course.CourseID && x.UserID == user.UserID));
            var afterDelete = dbContextafter.LearningPathUserActivity.Where(x => x.LearningPathID == learningPath.LearningPathID && x.UserID == user.UserID).FirstOrDefault();
            Assert.Equal((byte)0, afterDelete.CompletionStatus);
        }       

        [Theory]
        [InlineData(100)]
        public async Task DeleteUserProgressFromLearningPath_Failure_NotExisitngLearningPath(int learningPathId)
        {
            var user = DbTestsHelper.CreateUser(RandomString(8), 127);

            var ex = await Assert.ThrowsAsync<SangamException>(() => sqlUserProgress.DeleteProgressUserAsync(learningPathId, user.EmailAddress, true, user.UserID));
            Assert.Equal(System.Net.HttpStatusCode.NotFound, ex.HttpStatusCode);
        }

        [Theory]
        [InlineData(TestConstants.TestPhoneContact)]
        public async Task DeleteUserProgressFromLearningPath_Failure_NotExisitngUser(string userContact)
        {
            var user = DbTestsHelper.CreateUser(RandomString(8), 127);

            var ex = await Assert.ThrowsAsync<SangamException>(() => sqlUserProgress.DeleteProgressUserAsync(TestConstants.TestLearningPathId, userContact, true, user.UserID));
            Assert.Equal(System.Net.HttpStatusCode.NotFound, ex.HttpStatusCode);
        }

        private static void PopulateUserProgressCourseLP(MLXUser user, Course course, CourseItems courseItem01, CourseItems courseItem02, LearningPath learningPath)
        {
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

            DbTestsHelper.AddLearnerCourseActivity(
               user.UserID,
               course.CourseID,
               0,
               0);
            DbTestsHelper.AddLearningPathUserActivity(
               user.UserID,
               learningPath.LearningPathID,
               1);
        }

        private static (MLXUser, Course, CourseItems, CourseItems, LearningPath) DataSetup_Add_User_Courses_LP()
        {
            var user = DbTestsHelper.CreateUser(RandomString(8), 127);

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
