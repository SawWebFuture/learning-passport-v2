// ***********************************************************************************
// <copyright file="HomeControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;    
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.StAL;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="HomeController"/> class.
    /// </summary>
    public class HomeControllerTests
    {
        private readonly HomeController homeController;

        private readonly Mock<ICourseServiceInternal> mockCourseService;
        private readonly Mock<Microsoft.Extensions.Configuration.IConfiguration> mockConfiguration;
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<ContentExchangeHelper> mockContentExchangeHelper;
        private readonly Mock<FileExtensionContentTypeProvider> mockFileExtensionContentTypeProvider;
        private readonly Mock<IEventProcessorClient> mockEventProcessorClient;
        private readonly Mock<ConfigHelper> mockConfigHelper;
        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;
        private readonly Mock<LandingPageHelper> mockLandingPageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryControllerTests"/> class.
        ///  sets up required mocks and controller classes.
        /// </summary>
        public HomeControllerTests()
        {
            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            mockCourseService = new Mock<ICourseServiceInternal>();
            mockConfiguration = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);
            mockFileExtensionContentTypeProvider = new Mock<FileExtensionContentTypeProvider>();
            var mockScormHelper = new Mock<ScormHelper>();

            mockContentExchangeHelper = new Mock<ContentExchangeHelper>(mockBlobStore.Object, mockCommonImageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockScormHelper.Object, mockCloudStorageHelper.Object);

            mockEventProcessorClient = new Mock<IEventProcessorClient>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockLandingPageHelper = new Mock<LandingPageHelper>();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);

            homeController = new HomeController(new Mock<ILogger<HomeController>>().Object, mockCourseService.Object, mockConfiguration.Object, mockDataAccessFactory.Object, mockContentExchangeHelper.Object, mockCloudStorageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockEventProcessorClient.Object, mockSecureAccessHelper.Object, mockConfigHelper.Object, mockLandingPageHelper.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            homeController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetLandingPageAsync_SendEvent_Enabled()
        {
            mockConfigHelper.Setup(mock => mock.ShouldSendHomePageViewEvent()).Returns(true);
            mockLandingPageHelper.Setup(mock => mock.SortCategoriesAndCourses(It.IsAny<ContentEntity>())).Returns(new List<CategoryEntity>());
            var mockOrg = new Mock<IOrganization>();
            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                LanguagesEnabled = "en-US",
                AppTitle = "Dummy Platform"
            };

            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockOrg.Object);
            mockOrg.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            await homeController.GetLandingPageAsync();
            mockEventProcessorClient.Verify(c => c.SendHomePageViewEvent(It.IsAny<HomePageViewEvent>()), Times.Once);
        }

        [Fact]
        public async Task GetLandingPageAsync_SendEvent_Disabled()
        {
            mockConfigHelper.Setup(mock => mock.ShouldSendHomePageViewEvent()).Returns(false);
            mockLandingPageHelper.Setup(mock => mock.SortCategoriesAndCourses(It.IsAny<ContentEntity>())).Returns(new List<CategoryEntity>());
            var mockOrg = new Mock<IOrganization>();
            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                LanguagesEnabled = "en-US",
                AppTitle = "Dummy Platform"
            };

            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockOrg.Object);
            mockOrg.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);
            await homeController.GetLandingPageAsync();
            mockEventProcessorClient.Verify(c => c.SendHomePageViewEvent(It.IsAny<HomePageViewEvent>()), Times.Never);
        }
    }
}
