// ***********************************************************************************
// <copyright file="UserDataAccessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.DAL.Cache
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Xunit;

    /// <summary>
    /// Test class for UserDataAccessor.
    /// </summary>
    public class UserDataAccessorTests
    {
        /// <summary>
        /// Private mocked instance of CacheUser.
        /// </summary>
        private readonly Mock<ICUser> cacheUserMock;

        /// <summary>
        /// Private mocked instance of DatabaseUser.
        /// </summary>
        private readonly Mock<IDBUser> databaseUserMock;

        /// <summary>
        /// Private mocked instance of ConfigHelper.
        /// </summary>
        private readonly Mock<ConfigHelper> configHelperMock;

        /// <summary>
        /// Private instance of UserDataAccessor.
        /// </summary>
        private readonly IUser userDataAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDataAccessorTests"/> class.
        /// </summary>
        public UserDataAccessorTests()
        {
            cacheUserMock = new Mock<ICUser>();
            databaseUserMock = new Mock<IDBUser>();

            Mock<SecureAccessHelper> secureAccessHelper = new Mock<SecureAccessHelper>(TestMockFactory.GetMockCloudStorageHelper().Object, new Mock<BlobSASCache>(new Mock<ILogger<BlobSASCache>>().Object).Object);
            configHelperMock = new Mock<ConfigHelper>();
            Mock<UserDataAccessor> userDataAccessorMock = new Mock<UserDataAccessor>(new Mock<ILogger<DataAccessFactory>>().Object, secureAccessHelper.Object, configHelperMock.Object, 1, DatabaseType.Default);

            userDataAccessorMock.SetupGet(userDataAccessor => userDataAccessor.CacheUser).Returns(cacheUserMock.Object);
            userDataAccessorMock.SetupGet(userDataAccessor => userDataAccessor.DatabaseUser).Returns(databaseUserMock.Object);
            userDataAccessor = userDataAccessorMock.Object;
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on contact when cache is not initialized
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnContact_NoCache()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(TestConstants.TestLearner);
            this.cacheUserMock.Setup(cacheUser => cacheUser.SetUserBasedOnContact(It.IsAny<string>(), It.IsAny<MLXUser>())).Verifiable();

            await userDataAccessor.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress);

            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.cacheUserMock.Verify(cacheUser => cacheUser.SetUserBasedOnContact(TestConstants.TestLearner.EmailAddress, TestConstants.TestLearner), Times.Once);
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on contact when cache is initialized
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnContact_Cached()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(TestConstants.TestLearner);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(TestConstants.TestLearner);
            this.cacheUserMock.Setup(cacheUser => cacheUser.SetUserBasedOnContact(It.IsAny<string>(), It.IsAny<MLXUser>())).Verifiable();

            this.configHelperMock.Setup(configHelper => configHelper.IsDistributedCacheEnabled()).Returns(true);
            await userDataAccessor.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress);

            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Never);
            this.cacheUserMock.Verify(cacheUser => cacheUser.SetUserBasedOnContact(TestConstants.TestLearner.EmailAddress, TestConstants.TestLearner), Times.Never);
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on objectID when information for a new user still does not exists in the DB.
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnObjectID_WhenNewUserDoesNotExistsInDB()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(It.IsAny<string>())).ReturnsAsync(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(null as MLXUser);
            this.cacheUserMock.Setup(cacheUser => cacheUser.SetUserBasedOnContact(It.IsAny<string>(), It.IsAny<MLXUser>())).Verifiable();

            MLXUser mlxUser = await userDataAccessor.GetUserBasedOnObjectIDorContactAsync(TestConstants.TestLearner.ObjectID, TestConstants.TestLearner.EmailAddress);

            Assert.Null(mlxUser);
            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Exactly(2));
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(TestConstants.TestLearner.ObjectID), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Once);
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on objectID 
        /// when information for a existing user is present in the DB, but objectId is not present.
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnObjectID_WhenExistingUserObjectIdNotPresentInDB()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(It.IsAny<string>())).ReturnsAsync(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(TestConstants.TestLearner);
            this.cacheUserMock.Setup(cacheUser => cacheUser.SetUserBasedOnContact(It.IsAny<string>(), It.IsAny<MLXUser>())).Verifiable();

            MLXUser mlxUser = await userDataAccessor.GetUserBasedOnObjectIDorContactAsync(TestConstants.TestLearner.ObjectID, TestConstants.TestLearner.EmailAddress);

            Assert.NotNull(mlxUser);
            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Exactly(2));
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(TestConstants.TestLearner.ObjectID), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.cacheUserMock.Verify(cacheUser => cacheUser.SetUserBasedOnContact(TestConstants.TestLearner.EmailAddress, TestConstants.TestLearner), Times.Once);
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on objectId when cache is not initialized
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnObjectID_WhenNotCached()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(null as MLXUser);
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(It.IsAny<string>())).ReturnsAsync(TestConstants.TestLearner);
            this.cacheUserMock.Setup(cacheUser => cacheUser.SetUserBasedOnContact(It.IsAny<string>(), It.IsAny<MLXUser>())).Verifiable();

            MLXUser mlxUser = await userDataAccessor.GetUserBasedOnObjectIDorContactAsync(TestConstants.TestLearner.ObjectID, TestConstants.TestLearner.EmailAddress);

            Assert.NotNull(mlxUser);
            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(TestConstants.TestLearner.ObjectID), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Never);
            this.cacheUserMock.Verify(cacheUser => cacheUser.SetUserBasedOnContact(TestConstants.TestLearner.EmailAddress, TestConstants.TestLearner), Times.Once);
        }

        /// <summary>
        /// Tests the scenario when a user metadata is fetched based on objectId when cache is initialized
        /// </summary>
        [Fact]
        public async Task GetUserBasedOnObjectID_WhenCached()
        {
            this.cacheUserMock.Setup(cacheUser => cacheUser.GetUserBasedOnContact(It.IsAny<string>())).Returns(TestConstants.TestLearner);

            MLXUser mlxUser = await userDataAccessor.GetUserBasedOnObjectIDorContactAsync(TestConstants.TestLearner.ObjectID, TestConstants.TestLearner.EmailAddress);

            Assert.NotNull(mlxUser);
            this.cacheUserMock.Verify(cacheUser => cacheUser.GetUserBasedOnContact(TestConstants.TestLearner.EmailAddress), Times.Once);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnObjectIDAsync(TestConstants.TestLearner.ObjectID), Times.Never);
            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserBasedOnContactAsync(TestConstants.TestLearner.EmailAddress), Times.Never);
            this.cacheUserMock.Verify(cacheUser => cacheUser.SetUserBasedOnContact(TestConstants.TestLearner.EmailAddress, TestConstants.TestLearner), Times.Never);
        }

        /// <summary>
        /// Test scenarios to fetch groups for a user
        /// </summary>
        [Fact]
        public async Task GetUserGroups_Success_DataValidation()
        {
            var expected = new List<GroupInfo> { new GroupInfo { GroupId = 1, GroupName = "G" } };
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            var actual = await userDataAccessor.GetUserGroupsAsync(TestConstants.SuperAdmin.Id);

            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserGroupsAsync(TestConstants.SuperAdmin.Id), Times.Once);
            Assert.True(actual.GetType() == typeof(List<GroupInfo>));
            Assert.IsType<List<GroupInfo>>(actual);
            Assert.True(actual.Count == expected.Count);
        }

        /// <summary>
        /// Test scenarios to fetch learning paths for a user
        /// </summary>
        [Fact]
        public async Task GetUserLearningPaths_Success_DataValidation()
        {
            var expected = new List<LearningPathMetadataResponseEntity> { new LearningPathMetadataResponseEntity { Id = 1, Name = "L" } };
            this.databaseUserMock.Setup(databaseUser => databaseUser.GetUserLearningPathsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            var actual = await userDataAccessor.GetUserLearningPathsAsync(TestConstants.SuperAdmin.Id);

            this.databaseUserMock.Verify(databaseUser => databaseUser.GetUserLearningPathsAsync(TestConstants.SuperAdmin.Id), Times.Once);
            Assert.IsType<List<LearningPathMetadataResponseEntity>>(actual);
            Assert.True(actual.Count == expected.Count);
        }
    }
}
