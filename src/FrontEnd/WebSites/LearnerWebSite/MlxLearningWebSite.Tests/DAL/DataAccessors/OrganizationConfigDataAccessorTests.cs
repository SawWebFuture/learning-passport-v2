// ***********************************************************************************
// <copyright file="OrganizationConfigDataAccessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.DAL.Cache
{
    using System;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;

    /// <summary>
    /// Test class for <see cref="OrganizationConfigDataAccessor"/>.
    /// </summary>
    public class OrganizationConfigDataAccessorTests
    {
        /// <summary>
        /// Private mocked instance of <see cref="ICOrganizationConfig"/>.
        /// </summary>
        private readonly Mock<ICOrganizationConfig> cacheOrgConfig;

        /// <summary>
        /// Private mocked instance of <see cref="IDBOrganizationConfig"/>.
        /// </summary>
        private readonly Mock<IDBOrganizationConfig> databaseOrgConfig;

        /// <summary>
        /// Private instance of <see cref="IOrganizationConfig"/>.
        /// </summary>
        private readonly IOrganizationConfig orgConfigDataAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationConfigDataAccessorTests"/> class.
        /// </summary>
        public OrganizationConfigDataAccessorTests()
        {
            cacheOrgConfig = new Mock<ICOrganizationConfig>();
            databaseOrgConfig = new Mock<IDBOrganizationConfig>();

            Mock<IDataAccessFactory> dataAccessFactoryMock = new Mock<IDataAccessFactory>();
            Mock<OrganizationConfigDataAccessor> orgConfigDataAccessorMock = new Mock<OrganizationConfigDataAccessor>(
                new Mock<ILogger<DataAccessFactory>>().Object, dataAccessFactoryMock.Object, null, DatabaseType.Default);

            orgConfigDataAccessorMock.SetupGet(x => x.CacheOrganizationConfig).Returns(cacheOrgConfig.Object);
            orgConfigDataAccessorMock.SetupGet(x => x.DatabaseOrganizationConfig).Returns(databaseOrgConfig.Object);
            orgConfigDataAccessor = orgConfigDataAccessorMock.Object;
        }

        /// <summary>
        /// Tests the scenario when version metadata is fetched and cache is not initialized
        /// </summary>
        [Fact]
        public void GetVersion_NoCache()
        {
            this.cacheOrgConfig.Setup(x => x.GetVersion()).Returns(null as VersionModel);
            this.cacheOrgConfig.Setup(x => x.SetVersion(It.IsAny<VersionModel>(), It.IsAny<TimeSpan>())).Verifiable();
            this.databaseOrgConfig.Setup(x => x.GetOrganizationConfig()).Returns(TestConstants.GetSampleOrganizationConfig());

            VersionModel versionModel = orgConfigDataAccessor.GetVersion();

            this.cacheOrgConfig.Verify(x => x.GetVersion(), Times.Once);
            this.databaseOrgConfig.Verify(x => x.GetOrganizationConfig(), Times.Once);
            this.cacheOrgConfig.Verify(x => x.SetVersion(It.IsAny<VersionModel>(), It.IsAny<TimeSpan>()), Times.Once);

            this.AssertVersionModelEquality(TestConstants.TestVersionModel, versionModel);
        }

        /// <summary>
        /// Tests the scenario when version metadata is fetched and cache is initialized
        /// </summary>
        [Fact]
        public void GetVersion_Cached()
        {
            this.cacheOrgConfig.Setup(x => x.GetVersion()).Returns(TestConstants.TestVersionModel);
            this.cacheOrgConfig.Setup(x => x.SetVersion(It.IsAny<VersionModel>(), It.IsAny<TimeSpan>())).Verifiable();
            this.databaseOrgConfig.Setup(x => x.GetOrganizationConfig()).Returns(TestConstants.GetSampleOrganizationConfig);

            VersionModel versionModel = orgConfigDataAccessor.GetVersion();

            this.cacheOrgConfig.Verify(x => x.GetVersion(), Times.Once);
            this.databaseOrgConfig.Verify(x => x.GetOrganizationConfig(), Times.Never);
            this.cacheOrgConfig.Verify(x => x.SetVersion(It.IsAny<VersionModel>(), It.IsAny<TimeSpan>()), Times.Never);

            this.AssertVersionModelEquality(TestConstants.TestVersionModel, versionModel);
        }

        /// <summary>
        /// Assert equality of expected and actual version model properties.
        /// </summary>
        /// <param name="expected">The expected version model.</param>
        /// <param name="actual">The actual version model.</param>
        private void AssertVersionModelEquality(VersionModel expected, VersionModel actual)
        {
            Assert.Equal(expected.Version, actual.Version);
            Assert.Equal(expected.AppVersion, actual.AppVersion);
            Assert.Equal(expected.DatabaseVersion, actual.DatabaseVersion);
            Assert.Equal(expected.PackageBuildDate, actual.PackageBuildDate);
            Assert.Equal(expected.DatabaseBuildDate, actual.DatabaseBuildDate);
            Assert.Equal(expected.VideoCertificateVersion.Id, actual.VideoCertificateVersion.Id);
            Assert.Equal(expected.VideoCertificateVersion.KeyId, actual.VideoCertificateVersion.KeyId);
            Assert.Equal(expected.VideoCertificateVersion.SecretId, actual.VideoCertificateVersion.SecretId);
        }
    }
}