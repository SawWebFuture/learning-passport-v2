// <copyright file="SqlGroupMappingTest .cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlGroupMappingTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly SqlGroupMapping sqlGroupMapping;

        public SqlGroupMappingTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            this.sqlGroupMapping = new SqlGroupMapping(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public async Task UpdateGroupMappingTenantId_Success_Async()
        {
            // Prepare Data
            string originalTenantID = "Tenant1";
            string updatedTenantID = "Tenant2";

            Group group = DbTestsHelper.CreateGroup(1, "G1");
            DbTestsHelper.CreateGroupMapping(group.GroupID, originalTenantID);
            
            // DB Call
            await sqlGroupMapping.UpdateGroupMappingTenantIdAsync(group.GroupID, updatedTenantID);
            
            // Assert
            GroupMapping updateGroupMapping = await GetGroupMappingAsync(group.GroupID);
            Assert.Equal(updatedTenantID, updateGroupMapping.TenantId);
        }

        [Fact]
        public async Task UpdateGroupMappingTenantId_WhenGroupMappingDoesNotExist_Async()
        {
            // Prepare Data
            string updatedTenantID = "Tenant2";
            Group group = DbTestsHelper.CreateGroup(1, "G1");

            // DB Call
            await sqlGroupMapping.UpdateGroupMappingTenantIdAsync(group.GroupID, updatedTenantID);

            // Assert
            GroupMapping updateGroupMapping = await GetGroupMappingAsync(group.GroupID);
            Assert.Null(updateGroupMapping);
        }

        public void Dispose()
        {
            using var context = DbTestsHelper.GetDatabaseContext();
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.GroupMapping");
            context.SaveChanges();
        }

        private async Task<GroupMapping> GetGroupMappingAsync(int groupId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            return await dbContext.GroupMapping.Where(gm => gm.GroupId == groupId).FirstOrDefaultAsync();
        }
    }
}
