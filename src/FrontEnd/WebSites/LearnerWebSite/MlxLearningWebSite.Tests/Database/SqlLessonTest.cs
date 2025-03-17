// ***********************************************************************************
// <copyright file="SqlLessonTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;
    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlLessonTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBLesson sqlLesson;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLessonTest"/> class.
        /// </summary>
        /// <param name="fixture">The fixture.</param>
        public SqlLessonTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlLesson = new SqlLesson(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public void AddUpdateLesson_UpdateLesson_Success()
        {
            int userId = 1;
            Models.Lesson lesson = TestConstants.CreateLesson();

            // Initialize DB
            Course course = DbTestsHelper.CreateCourse(2, true);
            CourseItems courseItem = DbTestsHelper.CreateCourseItems(course.CourseID, 2, true);
            Lesson createdLesson = DbTestsHelper.CreateLesson(courseItem.CourseItemId);
            lesson.Id = createdLesson.LessonId.ToString();

            int responeLessonId = sqlLesson.AddUpdateLesson(lesson, course.CourseID, userId);

            // Assertion
            Assert.Equal(lesson.Id, responeLessonId.ToString());
            AssertLessonExistsInCourseItem(courseItem.CourseItemId, responeLessonId);
            AssertLessonExistsInCourse(course.CourseID, responeLessonId);
        }

        [Fact]
        public void AddUpdateLesson_UpdateAudioLesson_Success()
        {
            int userId = 1;
            Models.Lesson lesson = TestConstants.CreateLesson();
            lesson.FileType = Models.FileType.Audio.ToString();

            // Initialize DB
            Course course = DbTestsHelper.CreateCourse(2, true);
            CourseItems courseItem = DbTestsHelper.CreateCourseItems(course.CourseID, 2, true);
            Lesson createdLesson = DbTestsHelper.CreateLesson(courseItem.CourseItemId);
            DbTestsHelper.CreateActiveMediaJobs(lesson.Url);
            lesson.Id = createdLesson.LessonId.ToString();

            int responeLessonId = sqlLesson.AddUpdateLesson(lesson, course.CourseID, userId);

            // Assertion
            Assert.Equal(lesson.Id, responeLessonId.ToString());
            AssertLessonExistsInCourseItem(courseItem.CourseItemId, responeLessonId);
            AssertLessonExistsInCourse(course.CourseID, responeLessonId);
            AssertActiveMediaJobs(lesson.Url, responeLessonId, 1);
        }

        [Fact]
        public void AddUpdateLesson_NewLessonAdded_Success()
        {
            int userId = 1;
            Models.Lesson lesson = TestConstants.CreateLesson();

            // Initialize DB
            Course course = DbTestsHelper.CreateCourse(2, true);
            CourseItems courseItem = DbTestsHelper.CreateCourseItems(course.CourseID, 2, true);
            DbTestsHelper.CreateLesson(courseItem.CourseItemId);

            int responeLessonId = sqlLesson.AddUpdateLesson(lesson, course.CourseID, userId);

            // Assertion
            Assert.NotEqual(lesson.Id, responeLessonId.ToString());
            AssertLessonExistsInCourse(course.CourseID, responeLessonId);
        }

        [Fact]
        public void AddUpdateLesson_NewVideoLessonAdded_Success()
        {
            int userId = 1;
            Models.Lesson lesson = TestConstants.CreateLesson();
            lesson.FileType = Models.FileType.Video.ToString();

            // Initialize DB
            Course course = DbTestsHelper.CreateCourse(2, true);
            CourseItems courseItem = DbTestsHelper.CreateCourseItems(course.CourseID, 2, true);
            DbTestsHelper.CreateLesson(courseItem.CourseItemId);
            DbTestsHelper.CreateActiveMediaJobs(lesson.Url);

            int responeLessonId = sqlLesson.AddUpdateLesson(lesson, course.CourseID, userId);

            // Assertion
            Assert.NotEqual(lesson.Id, responeLessonId.ToString());
            AssertLessonExistsInCourse(course.CourseID, responeLessonId);
            AssertActiveMediaJobs(lesson.Url, responeLessonId, 0);
        }

        [Fact]
        public void AddUpdateLesson_Exception()
        {
            int userId = 1;
            Models.Lesson lesson = TestConstants.CreateLesson();

            Exception ex = Assert.Throws<System.Data.Entity.Core.EntityCommandExecutionException>(() => sqlLesson.AddUpdateLesson(lesson, -1, userId));
         
            // Assertion
            Assert.Equal("An error occurred while executing the command definition. See the inner exception for details.", ex.Message);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Lesson");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.KC");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseItems");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseInstructors");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OrganizationAdmins");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseUsers");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OfferProduct");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Product");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.ActiveMediaJobs");
            dbContext.SaveChanges();
        }

        private static void AssertLessonExistsInCourse(int courseId, int responeLessonId)
        {
            var dbContext = DbTestsHelper.GetDatabaseContext();
            Lesson lessonEntry = dbContext.Lesson.FirstOrDefault(x => x.LessonId == responeLessonId);
            CourseItems courseItemEntry = dbContext.CourseItems.FirstOrDefault(x => x.CourseItemId == lessonEntry.CourseItemId);
            Assert.Equal(courseId, courseItemEntry.CourseId);
        }

        private static void AssertLessonExistsInCourseItem(int courseItemId, int responeLessonId)
        {
            var dbContext = DbTestsHelper.GetDatabaseContext();
            Lesson lessonEntry = dbContext.Lesson.FirstOrDefault(x => x.LessonId == responeLessonId);
            Assert.Equal(courseItemId, lessonEntry.CourseItemId);
        }

        private static void AssertActiveMediaJobs(string assetId, int responeLessonId, byte jobType)
        {
            var dbContext = DbTestsHelper.GetDatabaseContext();
            ActiveMediaJobs activeMediaJobs = dbContext.ActiveMediaJobs.FirstOrDefault(x => x.AssetID == assetId);
            Assert.Equal(responeLessonId, activeMediaJobs.LessonId);
            Assert.Equal(jobType, activeMediaJobs.JobType);
        }
    }
}
