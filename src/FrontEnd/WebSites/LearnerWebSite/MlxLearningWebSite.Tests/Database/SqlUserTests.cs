// ***********************************************************************************
// <copyright file="SqlUserTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using AutoMapper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Xunit;

    /// <summary>
    /// Class for User database tests
    /// </summary>
    [Collection("DatabaseTests")]
    public class SqlUserTests : IDisposable
    {
        /// <summary>
        /// Instance of DatabaseFixture
        /// </summary>
        private readonly DatabaseFixture Fixture;

        /// <summary>
        /// Instance of IDBUser
        /// </summary>
        private readonly IDBUser sqlUser;

        public SqlUserTests(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlUser = new SqlUser(new Mock<ILogger<DataAccessFactory>>().Object, DbTestsHelper.GetDatabaseContext(), null);
        }

        [Fact]
        public async Task GetUserGroups_Success()
        {
            // create group, add user to the group
            var group = DbTestsHelper.CreateGroup(1, "New group");
            List<int> groupIds = new List<int> { group.GroupID };

            // test method
            int numberOfGroupsBefore = (await sqlUser.GetUserGroupsAsync(Fixture.User.UserID)).Count;
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.spAddUserToGroups(Fixture.AdminUser.UserID, string.Join(",", groupIds), Fixture.User.UserID);
            var actualGroups = await sqlUser.GetUserGroupsAsync(Fixture.User.UserID);

            // actual db method
            var expectedGroups = dbContext.GroupUser.Where(c => c.UserId == Fixture.User.UserID).ToList();

            // asserts
            Assert.True(numberOfGroupsBefore == 0);
            Assert.Single(actualGroups);
            Assert.IsType<List<GroupInfo>>(actualGroups);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }

            // create another group and map it to the same user
            group = DbTestsHelper.CreateGroup(1, "Another New group");
            groupIds = new List<int> { group.GroupID };
            dbContext.spAddUserToGroups(Fixture.AdminUser.UserID, string.Join(",", groupIds), Fixture.User.UserID);

            // test method
            actualGroups = await sqlUser.GetUserGroupsAsync(Fixture.User.UserID);

            // actual db method
            expectedGroups = dbContext.GroupUser.Where(c => c.UserId == Fixture.User.UserID).ToList();

            // assert after 2nd group addition
            Assert.Equal(2, actualGroups.Count);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }
        }

        [Fact]
        public async Task GetUserLearningPaths_Success()
        {
            // create group, learning path. Add user to the group
            var group = DbTestsHelper.CreateGroup(1, "New group");
            List<int> groupIds = new List<int> { group.GroupID };
            var learningPath = DbTestsHelper.CreateLearningPath(1, "new learning path");
            var learningPathIds = new List<int> { learningPath.LearningPathID };

            // test method
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.spAddUserToGroups(Fixture.AdminUser.UserID, string.Join(",", groupIds), Fixture.User.UserID);

            int numberOfLearningPathsBefore = (await sqlUser.GetUserLearningPathsAsync(Fixture.User.UserID)).Count;

            // associate created group with new created learning path
            dbContext.LearningPathGroupAssignment.AddRange(learningPathIds.Select(learningPathId => new LearningPathGroupAssignment
            {
                LearningPathID = learningPathId,
                GroupID = group.GroupID,
                AddedBy = Fixture.User.UserID,
                AddedDatetime = DateTime.UtcNow
            }).ToList());
            await dbContext.SaveChangesAsync();

            // test method after adding learing path to group
            var actualLearningPaths = await sqlUser.GetUserLearningPathsAsync(Fixture.User.UserID);

            // actual db method
            var expectedLearningPaths = dbContext.LearningPathGroupAssignment.Where(lpga => lpga.GroupID == group.GroupID).ToList();

            // asserts
            Assert.True(numberOfLearningPathsBefore == 0);
            Assert.Single(actualLearningPaths);
            Assert.IsType<List<LearningPathMetadataResponseEntity>>(actualLearningPaths);
            foreach (var expectedLearningPath in expectedLearningPaths)
            {
                var actualGroup = actualLearningPaths.Where(g => g.Id == expectedLearningPath.LearningPathID).FirstOrDefault();
                Assert.Equal(actualGroup.Id, expectedLearningPath.LearningPathID);
            }

            // create another learning path, associate it with existing group
            learningPath = DbTestsHelper.CreateLearningPath(1, "new learning path");
            learningPathIds = new List<int> { learningPath.LearningPathID };
            dbContext.LearningPathGroupAssignment.AddRange(learningPathIds.Select(learningPathId => new LearningPathGroupAssignment
            {
                LearningPathID = learningPathId,
                GroupID = group.GroupID,
                AddedBy = Fixture.User.UserID,
                AddedDatetime = DateTime.UtcNow
            }).ToList());
            await dbContext.SaveChangesAsync();

            // test method after adding learing path to group
            actualLearningPaths = await sqlUser.GetUserLearningPathsAsync(Fixture.User.UserID);

            // actual db method
            expectedLearningPaths = dbContext.LearningPathGroupAssignment.Where(lpga => lpga.GroupID == group.GroupID).ToList();

            // asserts
            Assert.Equal(2, actualLearningPaths.Count);
            foreach (var expectedLearningPath in expectedLearningPaths)
            {
                var actualGroup = actualLearningPaths.Where(g => g.Id == expectedLearningPath.LearningPathID).FirstOrDefault();
                Assert.Equal(actualGroup.Id, expectedLearningPath.LearningPathID);
            }
        }

        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseUsers");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.GroupUser");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM [MSLCatalog].[Group]");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseGroup");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearningPath");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearningPathGroupAssignment");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser where UserID > 4");
            dbContext.SaveChanges();
        }
    }
}
