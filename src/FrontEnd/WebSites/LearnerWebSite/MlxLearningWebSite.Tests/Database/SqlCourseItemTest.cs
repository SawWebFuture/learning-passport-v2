// ***********************************************************************************
// <copyright file="SqlCourseItemTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Data.Entity.Core;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlCourseItemTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBCourseItem sqlCourseItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLessonTest"/> class.
        /// </summary>
        /// <param name="fixture">The fixture.</param>
        public SqlCourseItemTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlCourseItem = new SqlCourseItem(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public void UpdateItemsOrder_Success()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            CourseItems courseItem1 = DbTestsHelper.CreateCourseItems(course.CourseID, 1, true);
            CourseItems courseItem2 = DbTestsHelper.CreateCourseItems(course.CourseID, 2, true);
            CourseItems courseItem3 = DbTestsHelper.CreateCourseItems(course.CourseID, 3, true);

            string newDisplayOrder = string.Format("{0},{1},{2}", courseItem3.CourseItemId, courseItem2.CourseItemId, courseItem1.CourseItemId);
            int userId = 1;

            sqlCourseItem.UpdateItemsOrder(course.CourseID, newDisplayOrder, userId);

            AssertCourseOrder(course.CourseID, "3,2,1");
        }

        [Fact]
        public void DeleteCourseItem_FailsIfInvalidPermissions()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            Lesson lesson = DbTestsHelper.AddLessonToCourse(course, true);

            Assert.Throws<EntityCommandExecutionException>(() => sqlCourseItem.Delete(course.CourseID, lesson.CourseItemId, "Title", Fixture.User.UserID));
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(1, dbContext.CourseItems.Count());
        }

        [Fact]
        public void DeleteCourseItem_RemovesLessonAndUpdatesMetadata()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            Lesson lesson1 = DbTestsHelper.AddLessonToCourse(course, true);
            Lesson lesson2 = DbTestsHelper.AddLessonToCourse(course, true);

            sqlCourseItem.Delete(course.CourseID, lesson2.CourseItemId, "Title", Fixture.AdminUser.UserID);
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            
            Assert.Equal(1, dbContext.CourseItems.Count());

            Course dbCourse = dbContext.Course.Where(x => x.CourseID == course.CourseID).FirstOrDefault();
            Assert.Equal(1, dbCourse.NumPublishedLessons);
            Assert.True(dbCourse.IsPublished); // there are still published lessons, so Course should still be in published state.
        }

        [Fact]
        public void DeleteCourseItem_SetsCourseUnpublished_IfLastCourseItem()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            Lesson lesson = DbTestsHelper.AddLessonToCourse(course, true);

            sqlCourseItem.Delete(course.CourseID, lesson.CourseItemId, "Title", Fixture.AdminUser.UserID);
            
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(0, dbContext.CourseItems.Count());

            Course dbCourse = dbContext.Course.Where(x => x.CourseID == course.CourseID).FirstOrDefault();
            Assert.False(dbCourse.IsPublished);
        }

        [Fact]
        public void DeleteCourseItem_ResetLearnerProgress_IfAllCompletedLessonsDeleted()
        {
            int userId = Fixture.User.UserID;
            Course course = DbTestsHelper.CreateCourse(2, true);
            Lesson lesson = DbTestsHelper.AddLessonToCourse(course, true);

            DbTestsHelper.AddLearnerCourseActivity(userId, course.CourseID, 0, 0, 1);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, lesson.CourseItemId, true, 0, null, 0);

            sqlCourseItem.Delete(course.CourseID, lesson.CourseItemId, "Title", Fixture.AdminUser.UserID);

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(0, dbContext.CourseItems.Count());

            Course dbCourse = dbContext.Course.Where(x => x.CourseID == course.CourseID).FirstOrDefault();
            Assert.False(dbCourse.IsPublished);

            Assert.Equal(0, dbContext.LearnerModuleProgress.Count());
            LearnerCourseActivity lca = dbContext.LearnerCourseActivity.Where(l => l.CourseID == course.CourseID).FirstOrDefault();
            Assert.Null(lca.CourseEndDatetime);
            Assert.Equal(0, lca.CompletionStatus);
        }

        [Fact]
        public void DeleteCourseItem_MarksCourseCompleteForUser_IfOnlyIncompleteLessonDeleted()
        {
            int userId = Fixture.User.UserID;
            Course course = DbTestsHelper.CreateCourse(2, true);
            Lesson lesson1 = DbTestsHelper.AddLessonToCourse(course, true);
            Lesson lesson2 = DbTestsHelper.AddLessonToCourse(course, true);

            DbTestsHelper.AddLearnerCourseActivity(userId, course.CourseID, 0, 0, 0);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, lesson1.CourseItemId, true, 0, null, 0);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, lesson2.CourseItemId, false, 0, null, 0);

            sqlCourseItem.Delete(course.CourseID, lesson2.CourseItemId, "Title", Fixture.AdminUser.UserID);

            using var dbContext = DbTestsHelper.GetDatabaseContext();

            Assert.Equal(1, dbContext.LearnerModuleProgress.Count());
            
            // Ensure learner progress updated correctly.
            LearnerCourseActivity lca = dbContext.LearnerCourseActivity.Where(l => l.CourseID == course.CourseID).FirstOrDefault();
            Assert.Equal(1, lca.CompletionStatus);
            Assert.NotNull(lca.CourseEndDatetime);
        }

        [Fact]
        public void DeleteCourseItem_QuizDeletion_HandlesLearnerScoreUpdate()
        {
            int userId = Fixture.User.UserID;
            Course course = DbTestsHelper.CreateCourse(2, true);

            // add Exam
            KC kc1 = DbTestsHelper.CreateQuiz(course.CourseID, 1);

            // add quiz
            KC kc2 = DbTestsHelper.CreateQuiz(course.CourseID, 0);
            KC kc3 = DbTestsHelper.CreateQuiz(course.CourseID, 0);

            DbTestsHelper.AddLearnerCourseActivity(userId, course.CourseID, 30, 90, 0);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, kc1.CourseItemId, true, 30, null, 1);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, kc2.CourseItemId, true, 40, null, 1);
            DbTestsHelper.AddLearnerModuleProgress(userId, course.CourseID, kc3.CourseItemId, true, 50, null, 1);

            sqlCourseItem.Delete(course.CourseID, kc3.CourseItemId, "Title", Fixture.AdminUser.UserID);

            using var dbContext = DbTestsHelper.GetDatabaseContext();

            // check KC is deleted.
            Assert.Null(dbContext.KC.Where(kc => kc.KCId == kc3.KCId).FirstOrDefault());

            // check num published KCs updated.
            var dbCourse = dbContext.Course.Where(c => c.CourseID == course.CourseID).FirstOrDefault();
            Assert.Equal(2, dbCourse.NumPublishedKCs);

            // check score and exam score updated for learner.
            LearnerCourseActivity lca = dbContext.LearnerCourseActivity.Where(l => l.CourseID == course.CourseID).FirstOrDefault();
            Assert.Equal((float)40.0F, lca.Score);
            Assert.Equal((float)30.0F, lca.ExamScore);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearnerModuleProgress");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearnerCourseActivity");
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

        private static void AssertCourseOrder(int courseId, string expectedOrder)
        {
            var dbContext = DbTestsHelper.GetDatabaseContext();
            string result = string.Join(",", dbContext.CourseItems.Where(x => x.CourseId == courseId).Select(x => x.DisplayOrder).ToList());
            Assert.Equal(expectedOrder, result);
        }
    }
}
