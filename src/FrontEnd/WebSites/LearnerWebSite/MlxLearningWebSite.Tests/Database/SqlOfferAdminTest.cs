// ***********************************************************************************
// <copyright file="SqlOfferAdminTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlOfferAdminTest : IDisposable
    {
        private readonly DatabaseFixture fixture;

        private IOfferAdmin sqlOfferAdmin;

        public SqlOfferAdminTest(DatabaseFixture fixture)
        {
            this.fixture = fixture;
            this.sqlOfferAdmin = new SqlOfferAdmin(new Mock<ILogger>().Object, DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public void GetL2sAndL3sForAdmin_ShouldReturnCourseAndCategoryItems_Valid()
        {
            Microsoft.Learning.Mlx.DataAccess.Entities.Course course = DbTestsHelper.CreateCourse(1);
            HomeModelLocalized result = sqlOfferAdmin.GetL2sAndL3sForAdmin(false);
            Assert.Single(result.Offers);
            Assert.Single(result.CourseItems);
            CompareEntities(course, result.CourseItems.FirstOrDefault());
        }

        private void CompareEntities(Microsoft.Learning.Mlx.DataAccess.Entities.Course expected, CourseCategoryLocalizedInfo actual)
        {
            Assert.Equal(expected.CourseID, actual.Id);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CourseName, actual.Name);
            Assert.Equal(expected.CourseRegistrationFlow, actual.EnrollmentType);
            Assert.Equal(expected.ParentCourseId, actual.ParentCourseId);
            Assert.Equal(expected.OfflineSync, actual.OfflineSync);

            bool expectedLearningFlowType = expected.LearningFlowType == 1; 
            Assert.Equal(expectedLearningFlowType, actual.LearningFlowType);
            Assert.Equal(expected.ImportContentType, (int)actual.ImportContentType);
            Assert.Equal(expected.ImportContentURL, actual.ImportContentURL);
            Assert.Equal(expected.OrgId, actual.OrganizationId);
            Assert.Equal(expected.NumPublishedLessons, actual.NumPublishedLessons);
            Assert.Equal(expected.NumPublishedKCs, actual.NumPublishedKCs);
            Assert.Equal(expected.FeedbackFormURL, actual.FeedbackFormUrl);
        }

        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM [MSLCatalog].[Group]");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseGroup");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OfferProduct");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Product");
            dbContext.SaveChanges();
        }
    }
}
