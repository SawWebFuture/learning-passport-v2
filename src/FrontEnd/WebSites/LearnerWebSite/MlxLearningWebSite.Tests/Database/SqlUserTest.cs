// ***********************************************************************************
// <copyright file="SqlUserTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using Moq;

    using Newtonsoft.Json.Linq;

    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlUserTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBUser sqlUser;

        public SqlUserTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlUser = new SqlUser(new Mock<ILogger<DataAccessFactory>>().Object, DbTestsHelper.GetDatabaseContext(),  null);
        }

        [Fact]
        public async Task UpdateProfilePicture_Success()
        {
            MLXUser currentUser = DbTestsHelper.CreateUser("testProfilePicUpdate", 1);

            var mockUser = new Mock<IUser>();
            mockUser.Setup(x => x.Get(It.IsAny<int>())).Returns(currentUser);

            MLXUser userWithUpdatedProfilePic = currentUser;
            userWithUpdatedProfilePic.ProfilePicUrl = "updated profile pic url";
            userWithUpdatedProfilePic.FirstName = "updated first name";
            userWithUpdatedProfilePic.LastName = "updated last name";

            Microsoft.Learning.Mlx.Models.MlxUser currentUserModel = new MlxUser()
            {
                EmailAddress = userWithUpdatedProfilePic.EmailAddress,
                FirstName = userWithUpdatedProfilePic.FirstName,
                LastName = userWithUpdatedProfilePic.LastName,
                RoleBitmask = userWithUpdatedProfilePic.RoleTypeBitMaskList,
                OrganizationId = userWithUpdatedProfilePic.OrganizationID,
                ProfilePicUrl = userWithUpdatedProfilePic.ProfilePicUrl,
                Id = userWithUpdatedProfilePic.UserID
            };
            bool update = sqlUser.Update(currentUserModel);

            // retrieve data of updated user
            using var context = DbTestsHelper.GetDatabaseContext();
            var updatedUserInDb = context.MLXUser.Where(x => x.EmailAddress == "testProfilePicUpdate").FirstOrDefault();

            // assert
            Assert.True(update);
            Assert.Equal("updated profile pic url", updatedUserInDb.ProfilePicUrl);
            Assert.Equal("updated first name", updatedUserInDb.FirstName);
            Assert.Equal("updated last name", updatedUserInDb.LastName);
            Assert.True(updatedUserInDb.IsComplete);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using (var dbContext = DbTestsHelper.GetDatabaseContext())
            {
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OrganizationConfig");
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = 'testProfileUpdate'");
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = 'testProfileGet'");
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = 'testProfilePictureUpdate'");
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = 'testProfileHiddenGet'");
                dbContext.SaveChanges();
            }
        }
    }
}
