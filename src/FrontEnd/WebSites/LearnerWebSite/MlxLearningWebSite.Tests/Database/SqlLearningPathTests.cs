// ***********************************************************************************
// <copyright file="SqlLearningPathTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Xunit;
    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlLearningPathTests : IDisposable
    {
        private static IDataAccessFactory dataAccessFactory;

        private static IMapper mapper;

        private static SecureAccessHelper secureAccessHelper;

        private readonly DatabaseFixture Fixture;

        private readonly ILearningPath sqlLearningPath;

        public SqlLearningPathTests(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            mapper = TestMockFactory.GetMapperInstance();
            secureAccessHelper = new Mock<SecureAccessHelper>(TestMockFactory.GetMockCloudStorageHelper().Object, new Mock<BlobSASCache>(new Mock<ILogger<BlobSASCache>>().Object).Object).Object;

            var configHelper = new ConfigHelper();
            dataAccessFactory = new DataAccessFactory(new Mock<ILogger<DataAccessFactory>>().Object, mapper, secureAccessHelper, configHelper);
            sqlLearningPath = new SqlLearningPath(new Mock<ILogger<DataAccessFactory>>().Object, dataAccessFactory, null, DbTestsHelper.GetDatabaseContext());
        }

        #region Tests
        [Fact]
        public async Task GetLearningPathGroups_Success()
        {
            // create learning path, create group, assign learning path to group
            var learningPath = DbTestsHelper.CreateLearningPath(1, "new learning path");
            var group = DbTestsHelper.CreateGroup(1, "New group");
            var learningPathIds = new List<int> { learningPath.LearningPathID };

            // test method
            int groupsCountBeforeMapping = (await sqlLearningPath.GetLearningPathGroupsAsync(learningPath.LearningPathID)).Count;

            // add learning path to group
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.LearningPathGroupAssignment.AddRange(learningPathIds.Select(learningPathId => new LearningPathGroupAssignment
            {
                LearningPathID = learningPathId,
                GroupID = group.GroupID,
                AddedBy = Fixture.User.UserID,
                AddedDatetime = DateTime.UtcNow
            }).ToList());
            await dbContext.SaveChangesAsync();

            // test method after adding learing path to group
            var actualGroups = await sqlLearningPath.GetLearningPathGroupsAsync(learningPath.LearningPathID);

            // actual db method
            var expectedGroups = dbContext.LearningPathGroupAssignment.Where(lpga => lpga.LearningPathID == learningPath.LearningPathID).ToList();

            // asserts
            Assert.True(groupsCountBeforeMapping == 0);
            Assert.Single(actualGroups);
            Assert.IsType<List<Models.GroupInfo>>(actualGroups);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }

            // create another group and map it to the existing learning path
            group = DbTestsHelper.CreateGroup(1, "Another New group");
            dbContext.LearningPathGroupAssignment.AddRange(learningPathIds.Select(learningPathId => new LearningPathGroupAssignment
            {
                LearningPathID = learningPathId,
                GroupID = group.GroupID,
                AddedBy = Fixture.User.UserID,
                AddedDatetime = DateTime.UtcNow
            }).ToList());
            await dbContext.SaveChangesAsync();

            // test method
            actualGroups = await sqlLearningPath.GetLearningPathGroupsAsync(learningPath.LearningPathID);

            // actual db method
            expectedGroups = dbContext.LearningPathGroupAssignment.Where(lpga => lpga.LearningPathID == learningPath.LearningPathID).ToList();

            // assert after 2nd group addition
            Assert.Equal(2, actualGroups.Count);
            foreach (var expectedGroup in expectedGroups)
            {
                var actualGroup = actualGroups.Where(g => g.GroupId == expectedGroup.GroupID).FirstOrDefault();
                Assert.Equal(actualGroup.GroupId, expectedGroup.GroupID);
            }
        }

        [Fact]
        public void GetAdministrableLearningPathsForDefaultOrg_Success()
        {
            // Create learning path in default org
            DbTestsHelper.CreateLearningPath(1, "new learning path 1");
            DbTestsHelper.CreateLearningPath(1, "new learning path 2");

            // Create learning path not in default org
            DbTestsHelper.CreateLearningPath(DbTestsHelper.AddOrganization("New Org"), "new learning path 3");

            IEnumerable<Models.LearningPathLocalizedMetadataResponseEntity> response = sqlLearningPath.GetAdministrableLearningPathsForDefaultOrg();

            Assert.Equal(2, response.Count());
            foreach (var responseEntity in response)
            {
                Assert.Equal(1, responseEntity.OrganizationId);
            }
        }

        #endregion

        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearningPath");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM [MSLCatalog].[Group]");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearningPathGroupAssignment");
            dbContext.SaveChanges();
        }
    }
}
