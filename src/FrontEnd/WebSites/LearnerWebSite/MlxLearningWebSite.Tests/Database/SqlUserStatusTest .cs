// <copyright file="SqlUserStatusTest .cs" company="Microsoft Corporation">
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
    public class SqlUserStatusTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly SqlUserStatus sqlUserStatus;

        public SqlUserStatusTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            this.sqlUserStatus = new SqlUserStatus(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public async Task UpdateTenantId_Success_Async()
        {
            // Prepare Data
            string updatedTenantID = "TenantId";
            MLXUser user = DbTestsHelper.CreateUser("User1", 1);
            DbTestsHelper.CreateUserStatus(user.UserID, null);
            
            // DB Call
            await sqlUserStatus.UpdateTenantIdAsync(user.UserID, updatedTenantID);
            
            // Assert
            UserStatus updatedUserStatus = await GetUserStatusAsync(user.UserID);
            Assert.Equal(updatedTenantID, updatedUserStatus.TenantId);
        }

        [Fact]
        public async Task UpdateTenantId_WhenUserStatusDoesNotExist_Async()
        {
            // Prepare Data
            string updatedTenantID = "Tenant2";
            MLXUser user = DbTestsHelper.CreateUser("User2", 1);

            // DB Call
            await sqlUserStatus.UpdateTenantIdAsync(user.UserID, updatedTenantID);

            // Assert
            UserStatus updatedUserStatus = await GetUserStatusAsync(user.UserID);
            Assert.Null(updatedUserStatus);
        }

        public void Dispose()
        {
            using var context = DbTestsHelper.GetDatabaseContext();
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.UserStatus");
            context.SaveChanges();
        }

        private async Task<UserStatus> GetUserStatusAsync(int userID)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            return await dbContext.UserStatus.Where(u => u.UserId == userID).FirstOrDefaultAsync();
        }
    }
}
