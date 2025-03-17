// <copyright file="OrganizationDataAccessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.DAL.DataAccessors
{
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;

    public class OrganizationDataAccessorTests
    {
        /// <summary>
        /// Private mocked instance of <see cref="ICOrganization"/>.
        /// </summary>
        private readonly Mock<ICOrganization> cacheOrg;

        /// <summary>
        /// Private mocked instance of <see cref="IOrganization"/>.
        /// </summary>
        private readonly Mock<IOrganization> databaseOrg;

        /// <summary>
        /// Private instance of <see cref="IOrganizationConfig"/>.
        /// </summary>
        private readonly IOrganization orgDataAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDataAccessorTests"/> class.
        /// </summary>
        public OrganizationDataAccessorTests()
        {
            cacheOrg = new Mock<ICOrganization>();
            databaseOrg = new Mock<IOrganization>();

            Mock<IDataAccessFactory> dataAccessFactoryMock = new Mock<IDataAccessFactory>();
            Mock<OrganizationDataAccessor> orgDataAccessorMock = new Mock<OrganizationDataAccessor>(new Mock<ILogger<DataAccessFactory>>().Object, dataAccessFactoryMock.Object, DatabaseType.Default);

            orgDataAccessorMock.SetupGet(x => x.CacheOrganization).Returns(cacheOrg.Object);
            orgDataAccessorMock.SetupGet(x => x.DatabaseOrganization).Returns(databaseOrg.Object);
            orgDataAccessor = orgDataAccessorMock.Object;
        }

        /// <summary>
        /// Tests the scenario where organization settings are html decoded before returning
        /// </summary>
        [Fact]
        public void GetOrganizationSettings_Success_HtmlDecoded()
        {
           OrganizationSetting organizationSettingEncoded = new OrganizationSetting()
           {
                AppTitle = "Welcome to India Learning - &#225;"
           };

           OrganizationSetting organizationSettingDecoded = new OrganizationSetting()
           {
                AppTitle = "Welcome to India Learning - á"
           };

           this.databaseOrg.Setup(x => x.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingEncoded);
           OrganizationSetting organizationSettingResult = this.orgDataAccessor.GetOrganizationSettings(1);

           Assert.Equal(organizationSettingResult.AppTitle, organizationSettingDecoded.AppTitle);
        }

        /// <summary>
        /// Tests the scenario where organization settings are html encoded before saving to DB
        /// </summary>
        [Fact]
        public void UpdateOrganizationSettings_Success_HtmlEncoded()
        {
            OrganizationSetting organizationSetting = new OrganizationSetting()
            {
                AppTitle = "Welcome to India Learning - á"
            };

            OrganizationSetting organizationSettingEncoded = new OrganizationSetting()
            {
                AppTitle = "Welcome to India Learning - &#225;"
            };

            this.databaseOrg.Setup(x => x.UpdateOrganizationSettings(It.IsAny<int>(), It.IsAny<OrganizationSetting>())).Returns((int orgId, OrganizationSetting organizationSettings) => organizationSettings);
            OrganizationSetting organizationSettingResult = this.orgDataAccessor.UpdateOrganizationSettings(1, organizationSetting);

            Assert.Equal(organizationSettingResult.AppTitle, organizationSettingEncoded.AppTitle);
        }
    }
}
