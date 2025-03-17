// ***********************************************************************************
// <copyright file="SqlCategoryTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Xunit;

    [Collection("DatabaseTests")]

    public class SqlCategoryTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBCategory sqlCategory;

        public SqlCategoryTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlCategory = new SqlCategory(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public async Task GetCategoryByUUID_ValidCategory()
        {
            Offer category = DbTestsHelper.CreateOffer();
            CategoryListInfo result = await sqlCategory.GetCategoryByUUIDAsync(category.Uuid.ToString());
            CompareEntites(category, result);
        }

        [Fact]
        public async Task GetCategoryByUUID_InvalidCategory()
        {
            Offer category = DbTestsHelper.CreateOffer();
            CategoryListInfo result = await sqlCategory.GetCategoryByUUIDAsync(Guid.NewGuid().ToString());
            Assert.Null(result);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.SaveChanges();
        }

        private void CompareEntites(Offer offer, CategoryListInfo actual)
        {
            Assert.Equal(actual.Id, offer.OfferID);
            Assert.Equal(actual.Name, offer.OfferName);
            Assert.Equal(actual.OrganizationId, offer.OrgId);
            Assert.Equal(actual.Uuid, offer.Uuid.ToString());
        }
    }
}
