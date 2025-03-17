// ***********************************************************************************
// <copyright file="SqlCourseTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Enums;

    using Xunit;

    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlCourseTest : IDisposable
    {
        private readonly int DefaultLanguage = 1033;

        private readonly int ChildCourseLanguage = 1045;

        private readonly DatabaseFixture Fixture;

        private readonly IDBCourse sqlCourse;

        public SqlCourseTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlCourse = new SqlCourse(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public async Task GetRegisteredCourses_ShouldReturnAssignedPublishedCourse()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            List<spGetRegisteredCourses_Result> result = await sqlCourse.GetRegisteredCoursesForUserAsync(Fixture.User.UserID, DefaultLanguage);
            Assert.Single(result);
            CompareEntites(course, result.First());
        }

        [Fact]
        public async Task GetRegisteredCourses_ShouldNotReturnUnpublishedCourse()
        {
            Course course = DbTestsHelper.CreateCourse(2, false);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            List<spGetRegisteredCourses_Result> result = await sqlCourse.GetRegisteredCoursesForUserAsync(Fixture.User.UserID, DefaultLanguage);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetRegisteredCourses_ShouldReturnAutoEnrolledCourses()
        {
            Course course = DbTestsHelper.CreateCourse(1, true);
            List<spGetRegisteredCourses_Result> result = await sqlCourse.GetRegisteredCoursesForUserAsync(Fixture.User.UserID, DefaultLanguage);
            Assert.Single(result);
            CompareEntites(course, result.First());
        }

        [Fact]
        public async Task GetRegisteredCourses_ReturnsParentCourseIfNoChildCourseForLanguage()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            DbTestsHelper.CreateCourse(2, true, course.CourseID, ChildCourseLanguage);

            List<spGetRegisteredCourses_Result> result = await sqlCourse.GetRegisteredCoursesForUserAsync(Fixture.User.UserID, 1053);

            Assert.Single(result);
            CompareEntites(course, result.First());
        }

        [Fact]
        public async Task GetRegisteredCourses_ReturnsParentAndChildCourseBothIfChildCoursePresentForLang()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            DbTestsHelper.CreateCourse(2, true, course.CourseID, ChildCourseLanguage);
            List<spGetRegisteredCourses_Result> result = await sqlCourse.GetRegisteredCoursesForUserAsync(Fixture.User.UserID, ChildCourseLanguage);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void AddCourse_Fails_IfCertificateTemplateInvalid()
        {
            Offer offer = DbTestsHelper.CreateOffer();
            var courseMetadata = GetCourseMetadata();
            courseMetadata.CertificateTemplateId = -100; // invalid template id

            var ex = Assert.Throws<SangamException>(() => sqlCourse.AddCourse(offer.OfferID, Fixture.AdminUser.UserID, courseMetadata));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatusCode);
            Assert.Equal(ErrorResource.ErrorCertificateTemplateNotFound, ex.Message);

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(0, dbContext.Course.Count());
            Assert.Equal(0, dbContext.Product.Count());
        }

        [Fact]
        public void AddCourse_Fails_IfIUserHasInsufficientAccess()
        {
            Offer offer = DbTestsHelper.CreateOffer();
            var courseMetadata = GetCourseMetadata();
            Assert.Throws<EntityCommandExecutionException>(() => sqlCourse.AddCourse(offer.OfferID, Fixture.User.UserID, courseMetadata));

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Assert.Equal(0, dbContext.Course.Count());
            Assert.Equal(0, dbContext.Product.Count());
        }

        [Fact]
        public void AddCourse_Success_AddsCourseAndCreatesCourseInstructors()
        {
            Offer offer = DbTestsHelper.CreateOffer();
            DbTestsHelper.AddOrgAdmin(1, Fixture.User); // org admin should also be added as course instructor.

            var courseMetadata = GetCourseMetadata();
            var dbCourseId = sqlCourse.AddCourse(offer.OfferID, Fixture.AdminUser.UserID, courseMetadata);

            Assert.NotEqual(0, dbCourseId);
            using var dbContext = DbTestsHelper.GetDatabaseContext();

            // validate audit log written
            var auditLog = dbContext.AuditLog.FirstOrDefault();
            Assert.NotNull(auditLog);
            Assert.Equal("Create [Course]", auditLog.ActionType);
            Assert.Equal(dbCourseId, auditLog.CourseId);

            Course dbCourse = dbContext.Course.Where(x => x.CourseID == dbCourseId).FirstOrDefault();
            Assert.NotNull(dbCourse);
            ValidateCourseEntity(courseMetadata, dbCourse);

            Product dbProduct = dbContext.Product.Where(x => x.ProductID == dbCourseId).FirstOrDefault();
            Assert.NotNull(dbProduct);
            Assert.Equal(dbCourseId, dbProduct.ProductID);

            OfferProduct offerProduct = dbContext.OfferProduct.Where(x => x.CourseID == dbCourseId).FirstOrDefault();
            Assert.NotNull(offerProduct);
            Assert.Equal(offerProduct.CourseID, dbCourseId);
            Assert.Equal(offerProduct.OfferID, offer.OfferID);

            List<CourseInstructors> courseInstructors = dbContext.CourseInstructors.Where(x => x.CourseId == dbCourseId).ToList();
            Assert.Equal(2, courseInstructors.Count);
        }

        [Fact]
        public void AddCourse_Success_AddsChildCourseCorrectly()
        {
            var offer = DbTestsHelper.CreateOffer();
            DbTestsHelper.AddOrgAdmin(1, Fixture.User); // org admin should also be added as course instructor.

            var parentCourse = DbTestsHelper.CreateCourse(2);
            var courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = parentCourse.CourseID;

            var dbCourseId = sqlCourse.AddCourse(offer.OfferID, Fixture.AdminUser.UserID, courseMetadata);

            Assert.NotEqual(0, dbCourseId);
            using var dbContext = DbTestsHelper.GetDatabaseContext();

            // validate audit log written
            var auditLog = dbContext.AuditLog.FirstOrDefault();
            Assert.NotNull(auditLog);
            Assert.Equal("Create [Course]", auditLog.ActionType);
            Assert.Equal(dbCourseId, auditLog.CourseId);

            Course dbCourse = dbContext.Course.Where(x => x.CourseID == dbCourseId).FirstOrDefault();
            Assert.NotNull(dbCourse);
            ValidateCourseEntity(courseMetadata, dbCourse);

            Product dbProduct = dbContext.Product.Where(x => x.ProductID == dbCourseId).FirstOrDefault();
            Assert.NotNull(dbProduct);
            Assert.Equal(dbCourseId, dbProduct.ProductID);

            OfferProduct offerProduct = dbContext.OfferProduct.Where(x => x.CourseID == dbCourseId).FirstOrDefault();
            Assert.NotNull(offerProduct);
            Assert.Equal(offerProduct.CourseID, dbCourseId);
            Assert.Equal(offerProduct.OfferID, offer.OfferID);

            List<CourseInstructors> courseInstructors = dbContext.CourseInstructors.Where(x => x.CourseId == dbCourseId).ToList();
            Assert.Equal(2, courseInstructors.Count);
        }

        [Fact]
        public void PublishCourseItems_Fails_IfInsufficientAccess()
        {
            var course = DbTestsHelper.CreateCourse(1);
            Assert.Throws<EntityCommandExecutionException>(() => sqlCourse.PublishCourseItems(course.CourseID, Fixture.User.UserID));
        }

        [Fact]
        public void PublishCourseItems_Success()
        {
            var course = DbTestsHelper.CreateCourseWithLessonAndQuiz();

            sqlCourse.PublishCourseItems(course.CourseID, Fixture.AdminUser.UserID);

            using var dbContext = DbTestsHelper.GetDatabaseContext();

            // validate audit log written
            var auditLog = dbContext.AuditLog.FirstOrDefault();
            Assert.NotNull(auditLog);
            Assert.Equal("Publish [Course]", auditLog.ActionType);
            Assert.Equal(course.CourseID, auditLog.CourseId);

            // validate course published.
            var updatedCourse = dbContext.Course.Where(x => x.CourseID == course.CourseID).FirstOrDefault();
            Assert.True(updatedCourse.IsPublished);

            // validate course items published.
            List<CourseItems> courseItems = dbContext.CourseItems.Where(x => x.CourseId == course.CourseID).ToList();
            Assert.Equal(2, courseItems.Count);
            foreach (var ci in courseItems)
            {
                Assert.True(ci.IsPublished);
            }
        }

        [Fact]
        public void ModifyCourse_UpdatesTheCourseDataCorrectly()
        {
            Course originalCourse = DbTestsHelper.CreateCourse(2);
            originalCourse.FeedbackFormURL = "http://new.url";
            originalCourse.Description = "modified desc";
            originalCourse.CourseRegistrationFlow = 1;

            sqlCourse.ModifyCourse(originalCourse.CourseID, originalCourse);
             
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Course updatedCourse = dbContext.Course.Where(c => c.CourseID == originalCourse.CourseID).FirstOrDefault();

            Assert.NotNull(updatedCourse);
            Assert.Equal("http://new.url", updatedCourse.FeedbackFormURL);
            Assert.Equal("modified desc", updatedCourse.Description);
            Assert.Equal(1, updatedCourse.CourseRegistrationFlow);
        }

        [Fact]
        public void GetCourse_ShouldReturnCourseItems_ValidCourse()
        {
            Course course = DbTestsHelper.CreateCourseWithLessonAndQuiz();
            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = sqlCourse.Get(course.CourseID);
            CompareEntites(course, result);
            Assert.Equal(2, result.CourseItems.Count);
        }

        [Fact]
        public void GetCourse_ShouldReturnCourseItems_InvalidCourse()
        {
            Course course = DbTestsHelper.CreateCourseWithLessonAndQuiz();
            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = sqlCourse.Get(course.CourseID + 100);
            Assert.Null(result);
        }

        [Fact]
        public async Task GetCourseByUUID_ShouldReturnCourseItems_ValidCourse()
        {
            Course course = DbTestsHelper.CreateCourseWithLessonAndQuiz();
            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = await sqlCourse.GetCourseByUUIDAsync(course.Uuid.ToString());
            CompareEntites(course, result);
            Assert.Equal(2, result.CourseItems.Count);
        }

        [Fact]
        public async Task GetCourseByUUID_ShouldReturnNull_InvalidCourse()
        {
            DbTestsHelper.CreateCourseWithLessonAndQuiz();
            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = await sqlCourse.GetCourseByUUIDAsync(Guid.NewGuid().ToString());
            Assert.Null(result);
        }

        [Fact]
        public void GetChildCourseByLanguage_ShouldReturnChildCourse_ChildAvailable()
        {
            Course parentCourse = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.CreateCourse(2, true, parentCourse.CourseID, 1081);
            Course childCourse2 = DbTestsHelper.CreateCourse(2, true, parentCourse.CourseID, 1084);

            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = sqlCourse.GetChildCourseByLanguage(parentCourse.CourseID, 1084);
            CompareEntites(childCourse2, result);
        }

        [Fact]
        public void GetChildCourseByLanguage_ShouldNotReturnChildCourse_ChildUnvailable()
        {
            Course parentCourse = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.CreateCourse(2, true, parentCourse.CourseID, ChildCourseLanguage);

            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = sqlCourse.GetChildCourseByLanguage(parentCourse.CourseID, 1084);
            Assert.Null(result);
        }

        [Fact]
        public void GetChildCourseByLanguage_ShouldNotReturnChildCourse_ParentUnvailable()
        {
            Course parentCourse = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.CreateCourse(2, true, parentCourse.CourseID, ChildCourseLanguage);

            Microsoft.Learning.Mlx.DataAccess.Entities.Course result = sqlCourse.GetChildCourseByLanguage(parentCourse.CourseID + 100, 1084);
            Assert.Null(result);
        }

        [Fact]
        public async Task GetCourseGroups_Success()
        {
            // Create a course, a group
            var course = DbTestsHelper.CreateCourse(2);
            var group = DbTestsHelper.CreateGroup(1, "New group");

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            var courses = new List<Models.CoursePriorityDataHolder>() { new Models.CoursePriorityDataHolder { CourseId = course.CourseID, Priority = CoursePriority.Default } };

            // Add course to the group
            int groupsCountBeforeMapping = (await sqlCourse.GetCourseGroupsAsync(course.CourseID)).Count;
            dbContext.spAddCourseGroupMapping(Fixture.User.UserID, CommonHelper.GetXMLFromObject(courses), group.GroupID);

            // test method
            var actualGroups = await sqlCourse.GetCourseGroupsAsync(course.CourseID);

            // actual db method
            var expectedGroups = dbContext.CourseGroup.Where(c => c.CourseId == course.CourseID).ToList();

            // asserts
            Assert.True(groupsCountBeforeMapping == 0);
            Assert.Single(actualGroups);
            Assert.IsType<List<Models.CourseGroupInfo>>(actualGroups);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }

            // create another group and map it to the existing course
            group = DbTestsHelper.CreateGroup(1, "Another New group");
            dbContext.spAddCourseGroupMapping(Fixture.User.UserID, CommonHelper.GetXMLFromObject(courses), group.GroupID);

            // test method
            actualGroups = await sqlCourse.GetCourseGroupsAsync(course.CourseID);

            // actual db method
            expectedGroups = dbContext.CourseGroup.Where(c => c.CourseId == course.CourseID).ToList();

            // assert after 2nd group addition
            Assert.Equal(2, actualGroups.Count);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }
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
            dbContext.Database.ExecuteSqlCommand("DELETE FROM [MSLCatalog].[Group]");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseGroup");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OfferProduct");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Product");
            dbContext.SaveChanges();
        }

        private void ValidateCourseEntity(Models.CourseMetadata courseMetadata, Course dbCourse)
        {
            if (courseMetadata.ParentCourseId == 0)
            {
                Assert.Equal(dbCourse.CourseID, dbCourse.ParentCourseId);
            }
            else
            {
                Assert.Equal(courseMetadata.ParentCourseId, dbCourse.ParentCourseId);
            }

            Assert.Equal(courseMetadata.CertificateStatus, (Models.CertificateStatus)dbCourse.CertificateStatus);
            Assert.Equal(courseMetadata.CourseRegistrationFlow, (Models.CourseRegistrationFlow)dbCourse.CourseRegistrationFlow);
            Assert.Equal(courseMetadata.LearningFlowType, (Models.LearningFlowType)dbCourse.LearningFlowType);
            Assert.Equal(courseMetadata.CourseName, dbCourse.CourseName);
            Assert.Equal(courseMetadata.CourseDesc, dbCourse.Description);
            Assert.Equal(courseMetadata.ImgUrl, dbCourse.CourseIconFileURL);
            Assert.Equal(courseMetadata.FeedbackFormUrl, dbCourse.FeedbackFormURL);
            Assert.False(dbCourse.IsPublished);
            Assert.Equal(0, dbCourse.NumPublishedKCs);
            Assert.Equal(0, dbCourse.NumPublishedLessons);
            Assert.Equal(courseMetadata.ContentLanguage, ((ContentLanguage)dbCourse.ContentLanguage).ToString());
            Assert.Equal(courseMetadata.OfflineSync, dbCourse.OfflineSync);
        }

        private Models.CourseMetadata GetCourseMetadata()
        {
            return new Models.CourseMetadata
            {
                ContentLanguage = "EN_US",
                ParentCourseId = 0,
                RegCode = "Registration code",
                CourseName = "Microsoft Course",
                CourseRegistrationFlow = Models.CourseRegistrationFlow.SelfSignup,
                Authors = "Authors",
                Skype = "Skype",
                Lync = "Lync",
                EndDate = new System.DateTime(1994, 10, 09).ToString(),
                StartDate = new System.DateTime(1994, 10, 09).ToString(),
                CourseDesc = "Course description.",
                ImgUrl = "https:://CourseIconfile.microsoft.com/",
                CertificateStatus = Models.CertificateStatus.CertificationQuiz,
                CertificateTemplateId = 0,
                LearningFlowType = Models.LearningFlowType.LearningFlowOrderedType,
                FeedbackFormUrl = "https://feedback.com",
                OfflineSync = true
            };
        }

        private void CompareEntites(Course course, spGetRegisteredCourses_Result actual)
        {
            Assert.Equal(actual.CourseID, course.CourseID);
            Assert.Equal(actual.Description, course.Description);
            Assert.Equal(actual.CourseName, course.CourseName);
            Assert.Equal(actual.CourseRegistrationFlow, course.CourseRegistrationFlow);
            Assert.Equal(actual.CertificateStatus, course.CertificateStatus);
            Assert.Equal(actual.ParentCourseId, course.ParentCourseId);
            Assert.Equal(actual.ContentLanguage, course.ContentLanguage);
        }

        private void CompareEntites(Course expected, Microsoft.Learning.Mlx.DataAccess.Entities.Course actual)
        {
            Assert.Equal(expected.CourseID, actual.CourseID);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CourseName, actual.CourseName);
            Assert.Equal(expected.CourseRegistrationFlow, actual.CourseRegistrationFlow);
            Assert.Equal(expected.CertificateStatus, actual.CertificateStatus);
            Assert.Equal(expected.ParentCourseId, actual.ParentCourseId);
            Assert.Equal(expected.ContentLanguage, actual.ContentLanguage);
        }
    }
}
