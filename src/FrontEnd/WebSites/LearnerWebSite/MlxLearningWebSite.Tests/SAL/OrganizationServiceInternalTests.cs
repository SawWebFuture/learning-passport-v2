// <copyright file="OrganizationServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="OrganizationServiceInternal"/> class.
    /// </summary>
    public class OrganizationServiceInternalTests
    {
        private readonly OrganizationServiceInternal organizationService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<ContentExchangeHelper> mockContentExchangeHelper;

        private readonly Mock<BlobOperation> mockBlobOperation;
        private readonly Mock<OrgSettingSyncAsyncProcess> orgSettingSyncMock;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        // Dummy organization config data
        private readonly OrganizationConfig organizationConfigDummy = new OrganizationConfig()
        {
            OrganizationID = 1,
            OrganizationCode = "basedomain",
            Settings = @"{""Whitelist"":false,""AppTitle"":""Dummy Platform"",""BannerBgImage"":""dummyBannerBgImage.jpg"",""BannerTitle"":""Welcome To Microsoft Community Training"",""LogoUrl"":""dummyLogo.jpg"",""OrganizationName"":""DEFAULT"",""FooterTitle"":""Azure Is the World&#39;s Computer"",""FooterText"":""Microsoft Community Training"",""PrimaryColourTheme"":""purple"",""PrivacyTerms"":""dummyPrivacyTerms"",""LanguagesEnabled"":""en-US;sq-AL;ar-BH;bn-bd;nl;fr-FR;fi"",""CertificateTemplateURL"":null,""CertificateTemplateConfig"":{""URL"":null,""Language"":""en-US""},""RestrictedGroup"":false}",
            Idp = "0",
            CustomProfileFields = @"[{""Type"":0,""Hidden"":false,""DisplayOrder"":13,""Name"":""City"",""Editable"":true,""Mandatory"":true,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":8,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":6,""Name"":""ha"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":1,""Value"":null},{""Type"":1,""Hidden"":false,""DisplayOrder"":7,""Name"":""XYZ"",""Editable"":true,""Mandatory"":true,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":2,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":8,""Name"":""Multi select"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""React"",""C#"",""JavaScript"",""HTML""],""ValidationLogic"":"""",""MappingId"":3,""Value"":null},{""Type"":0,""Hidden"":true,""DisplayOrder"":9,""Name"":""Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":4,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":10,""Name"":""Non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":5,""Value"":null},{""Type"":1,""Hidden"":true,""DisplayOrder"":11,""Name"":""Dropdown and Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":6,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":12,""Name"":""Multi non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":[""AA"",""BB"",""CC"",""DD""],""ValidationLogic"":"""",""MappingId"":7,""Value"":null}]",
        };

        public OrganizationServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();

            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);
            var mockFileExtensionContentTypeProvider = new Mock<FileExtensionContentTypeProvider>();
            var mockScormHelper = new Mock<ScormHelper>();

            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            orgSettingSyncMock = new Mock<OrgSettingSyncAsyncProcess>(mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockSecureAccessHelper.Object);

            mockContentExchangeHelper = new Mock<ContentExchangeHelper>(mockBlobStore.Object, mockCommonImageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockScormHelper.Object, mockCloudStorageHelper.Object);
            mockBlobOperation = new Mock<BlobOperation>(new Mock<ILogger<BlobOperation>>().Object, mockCloudStorageHelper.Object);

            organizationService = new OrganizationServiceInternal(mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockContentExchangeHelper.Object, mockBlobOperation.Object, mockSecureAccessHelper.Object, orgSettingSyncMock.Object);
        }

        [Fact]
        public void UpdateOrganization_Success_ValidData()
        {
            var validOrgId = 2;
            var data = new Mock<OrganizationDTO>();

            var mockOrgDAO = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);

            organizationService.UpdateOrganization(It.IsAny<int>(), validOrgId, data.Object);

            // assertions
            mockOrgDAO.Verify(m => m.UpdateOrganization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrganizationInstance(), Times.Once);
        }

        [Fact]
        public void DeleteOrganization_Success_ValidData()
        {
            var validOrgId = 2;
            int userId = 1;
            var mockOrgDAO = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);

            organizationService.DeleteOrganization(userId, validOrgId);

            // assertions
            mockOrgDAO.Verify(m => m.DeleteOrganization(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrganizationInstance(), Times.Once);
        }

        [Fact]
        public void GetAllOrganizations_Success_ValidData()
        {
            var mockOrgDAO = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);

            var allOrgList = organizationService.GetAllOrganizations();
            mockOrgDAO.Verify(m => m.GetAllOrganizations(), Times.Once);
        }

        [Fact]
        public void AddOrganization_Success_ValidData()
        {
            var validUserId = 2;
            var data = new Mock<OrganizationDTO>();

            var mockOrgDAO = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);

            var orgId = organizationService.AddOrganization(validUserId, data.Object);

            // assertions
            mockOrgDAO.Verify(m => m.AddOrganization(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrganizationInstance(), Times.Once);
        }

        [Fact]
        public async Task UpdateOrganizationConfig_Success_ValidDataAsync()
        {
            var user = TestConstants.SuperAdmin;
            SourceType sourceType = SourceType.Json;
            IFormFile file = new FormFile(new MemoryStream(Encoding.UTF8.GetBytes("This is a dummy file")), 0, 100, "Data", "dummy.pdf")
            {
                Headers = new HeaderDictionary()
            };
            file.Headers.Add("Content-Type", "text/plain");
            var organizationModelMock = new Mock<OrganizationModel>();
            var organizationConfigDAO = new Mock<IOrganizationConfig>();
            var orgMock = new Mock<IOrganization>();
            var orgAdminMock = new Mock<IOrganizationAdmin>();
            var newOrgSettingString = @"{""Whitelist"":false,""AppTitle"":""Dummy Platform"",""BannerBgImage"":""dummyBannerBgImage.jpg"",""BannerTitle"":""Welcome To Microsoft Community Training"",""LogoUrl"":""dummyLogo.jpg"",""OrganizationName"":""DEFAULT"",""FooterTitle"":""Azure Is the World&#39;s Computer"",""FooterText"":""Microsoft Community Training"",""PrimaryColourTheme"":""purple"",""PrivacyTerms"":""dummyPrivacyTerms"",""LanguagesEnabled"":""en-US;sq-AL;ar-BH;bn-bd;nl;fr-FR;fi"",""CertificateTemplateURL"":null,""CertificateTemplateConfig"":{""URL"":null,""Language"":""en-US""},""RestrictedGroup"":true}";
            OrganizationSetting newOrgSettings = JsonConvert.DeserializeObject<OrganizationSetting>(newOrgSettingString, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                        
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(organizationConfigDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrgAdminInstance(DatabaseType.MSSQL)).Returns(orgAdminMock.Object);
            organizationConfigDAO.Setup(mock => mock.GetOrganization()).Returns(organizationModelMock.Object);
            organizationConfigDAO.Setup(mock => mock.GetOrganizationConfig(It.IsAny<int>())).Returns(organizationConfigDummy);

            OrganizationSetting organizationSettingDummy = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfigDummy.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);
            orgMock.Setup(mock => mock.UpdateOrganizationSettings(It.IsAny<int>(), It.IsAny<OrganizationSetting>())).Returns(organizationSettingDummy);
            orgAdminMock.Setup(mock => mock.IsUserOrganizationAdmin(It.IsAny<string>())).Returns(true);

            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), sourceType, It.IsAny<bool>())).Returns(It.IsAny<System.Threading.Tasks.Task<ContentUrls>>());
            await organizationService.UpdateOrganizationSettingAsync(1, newOrgSettings, file, file, file, user);
        }

        [Fact]
        public void DeleteOldImages_Success_ValidData()
        {
            IFormFile file = new FormFile(new MemoryStream(Encoding.UTF8.GetBytes("This is a dummy file")), 0, 100, "Data", "dummy.pdf")
            {
                Headers = new HeaderDictionary()
            };
            file.Headers.Add("Content-Type", "text/plain");
            var newOrgSettingString = @"{""Whitelist"":false,""AppTitle"":""Dummy Platform"",""BannerBgImage"":""dummyBannerBgImage.jpg"",""BannerTitle"":""Welcome To Microsoft Community Training"",""LogoUrl"":""dummyLogo.jpg"",""OrganizationName"":""DEFAULT"",""FooterTitle"":""Azure Is the World&#39;s Computer"",""FooterText"":""Microsoft Community Training"",""PrimaryColourTheme"":""purple"",""PrivacyTerms"":""dummyPrivacyTerms"",""LanguagesEnabled"":""en-US;sq-AL;ar-BH;bn-bd;nl;fr-FR;fi"",""CertificateTemplateURL"":null,""CertificateTemplateConfig"":{""URL"":null,""Language"":""en-US""},""RestrictedGroup"":true}";
            OrganizationSetting newOrgSettings = JsonConvert.DeserializeObject<OrganizationSetting>(newOrgSettingString, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            var result = organizationService.DeleteOldImagesAsync(newOrgSettings, newOrgSettings);
            Assert.Equal("RanToCompletion", result.Status.ToString());
        }
    }
}
