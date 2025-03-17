// ***********************************************************************************
// <copyright file="CertificateServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;    
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Newtonsoft.Json;

    using Xunit;

    /// <summary>
    /// Certificate Service Internal Test Class.
    /// </summary>
    public class CertificateServiceInternalTests
    {     
        private const string DummyUrl = "dummyUrl";

        private const string DefaultCertificateTemplate = "DefaultCertificateTemplate.pdf";

        private const string TemplateStringValidDummyCourse = @"<div>
                                                      This is to certify that <br /><br />
                                                      <b>[FIRST NAME] [LAST NAME] </b><br />
                                                      with contact [UNIQUE IDENTITY] from section [FIELD:XYZ] <br/>
                                                      with ha [FIELD:ha] and interests [FIELD:Multi select]<br/>
                                                      and multi non editable [FIELD:Multi non editable] <br/>
                                                      has successfully completed the course<br /><br />
                                                      <b>[COURSE NAME] </b><br /> and [LEARNING PATH NAME]
                                                      offered by [INSTANCE NAME] with a score of [AVERAGE EXAM SCORE]%
                                                    </div>";

        private const string TemplateStringValidDummyLearningPath = @"<div>
                                                      This is to certify that <br /><br />
                                                      <b>[FIRST NAME] [LAST NAME] </b><br />
                                                      with contact [UNIQUE IDENTITY] from section [FIELD:XYZ] <br/>
                                                      with ha [FIELD:ha] and interests [FIELD:Multi select]<br/>
                                                      and multi non editable [FIELD:Multi non editable] <br/>
                                                      has successfully completed the learning path<br /><br />
                                                      <b>[LEARNING PATH NAME] </b><br /> and [COURSE NAME]
                                                      offered by [INSTANCE NAME] on [LEARNING PATH COMPLETION DATE]
                                                    </div>";

        private const string TemplateStringValidDummyCoursePlaceholdersReplacedForPreview = @"<div>
                                                      This is to certify that <br /><br />
                                                      <b>First Name Last Name </b><br />
                                                      with contact Identity from section XYZ <br/>
                                                      with ha ha and interests Multi select<br/>
                                                      and multi non editable Multi non editable <br/>
                                                      has successfully completed the course<br /><br />
                                                      <b>Introduction to Contoso </b><br /> and Contoso Series
                                                      offered by Dummy Platform with a score of 100%
                                                    </div>";

        private const string TemplateStringValidDummyCoursePlaceholdersReplacedForLearner = @"<div>
                                                      This is to certify that <br /><br />
                                                      <b>Dummy  </b><br />
                                                      with contact DummyEmail@contosso.com from section B <br/>
                                                      with ha MCTJKhk6 and interests React, C#, JavaScript<br/>
                                                      and multi non editable  <br/>
                                                      has successfully completed the course<br /><br />
                                                      <b>Dummy Course </b><br /> and 
                                                      offered by Dummy Platform with a score of 75%
                                                    </div>";

        private const string TemplateStringValidDummyLearningPathPlaceholdersReplacedForLearner = @"<div>
                                                      This is to certify that <br /><br />
                                                      <b>Dummy  </b><br />
                                                      with contact DummyEmail@contosso.com from section B <br/>
                                                      with ha MCTJKhk6 and interests React, C#, JavaScript<br/>
                                                      and multi non editable  <br/>
                                                      has successfully completed the learning path<br /><br />
                                                      <b>Dummy Learning Path </b><br /> and 
                                                      offered by Dummy Platform on January 01, 2000
                                                    </div>";

        private const string TemplateStringValidField = @"FIELD:Multi non editable FIELD:Multi FIELD:Multiple lang";

        private const string DummyCertificateTextString = "This is to certify that {0} has successfully completed the course {1} offered by {2} on {3}";
        
        private static string learningPathName = "Dummy Learning Path";

        private static LocalizedData lpName = new LocalizedData
        {
            LanguageCode = "en-US",
            Value = learningPathName
        };

        private static LocalizedCertificateTemplateData lpCertificateID = new LocalizedCertificateTemplateData
        {
            LanguageCode = "en-US",
            CertificateTemplateId = 2
        };

        private static object[] lpNames = { lpName };
        private static object[] lpCertificateIDs = { lpCertificateID };
        private static string localizedNames = JsonConvert.SerializeObject(lpNames);
        private static string localizedCertificateTemplateIds = JsonConvert.SerializeObject(lpCertificateIDs);

        private readonly Mock<IDataAccessFactory> dataAccessFactoryMock;
        private readonly Mock<CloudStorageHelper> cloudStorageHelperMock;
        private readonly Mock<BlobOperation> blobOperationMock;
        private readonly Mock<OrgSettingSyncAsyncProcess> orgSettingSyncMock;
        private readonly Mock<IPDFHelper> pdfHelperMock;
        private readonly Mock<IHttpClientFactory> httpClientFactoryMock;
        private readonly CertificateServiceInternal certificateServiceInternal;

        // Dummy organization config data
        private readonly OrganizationConfig organizationConfigDummy = new OrganizationConfig()
        {
            OrganizationID = 1,
            OrganizationCode = "basedomain",
            Settings = @"{""Whitelist"":false,""AppTitle"":""Dummy Platform"",""BannerBgImage"":""dummyBannerBgImage.jpg"",""BannerTitle"":""Welcome To Microsoft Community Training"",""LogoUrl"":""dummyLogo.jpg"",""OrganizationName"":""DEFAULT"",""FooterTitle"":""Azure Is the World&#39;s Computer"",""FooterText"":""Microsoft Community Training"",""PrimaryColourTheme"":""purple"",""PrivacyTerms"":""dummyPrivacyTerms"",""LanguagesEnabled"":""en-US;sq-AL;ar-BH;bn-bd;nl;fr-FR;fi"",""CertificateTemplateURL"":null,""CertificateTemplateConfig"":{""URL"":null,""Language"":""en-US""},""RestrictedGroup"":false}",
            Idp = "0",
            CustomProfileFields = @"[{""Type"":0,""Hidden"":false,""DisplayOrder"":13,""Name"":""City"",""Editable"":true,""Mandatory"":true,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":8,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":6,""Name"":""ha"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":1,""Value"":null},{""Type"":1,""Hidden"":false,""DisplayOrder"":7,""Name"":""XYZ"",""Editable"":true,""Mandatory"":true,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":2,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":8,""Name"":""Multi select"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""React"",""C#"",""JavaScript"",""HTML""],""ValidationLogic"":"""",""MappingId"":3,""Value"":null},{""Type"":0,""Hidden"":true,""DisplayOrder"":9,""Name"":""Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":4,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":10,""Name"":""Non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":5,""Value"":null},{""Type"":1,""Hidden"":true,""DisplayOrder"":11,""Name"":""Dropdown and Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":6,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":12,""Name"":""Multi non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":[""AA"",""BB"",""CC"",""DD""],""ValidationLogic"":"""",""MappingId"":7,""Value"":null}]",
        };

        private readonly MLXUser userDummy = new MLXUser()
        {
            UserID = 1,
            CreateDatetime = new DateTime(2020, 12, 07, 09, 50, 44, 997),
            ChangeDatetime = new DateTime(2021, 05, 02, 09, 22, 53, 413),
            EmailAddress = "DummyEmail@contosso.com",
            FirstName = "Dummy",
            CustomProfileFields = @"{""1"":""MCTJKhk6"",""2"":""B"",""4"":null,""5"":null,""7"":null,""3"":[""React"",""C#"",""JavaScript""],""6"":null,""8"":""Bengaluru""}",
            ProfilePicUrl = @"dummyProfilePic.png"
        };

        private readonly Microsoft.Learning.Mlx.Models.CourseDTO courseDummy = new Microsoft.Learning.Mlx.Models.CourseDTO()
        {
            CourseName = "Dummy Course",
            CourseID = 1,
            CertificateTemplateId = 1
        };

        private readonly CertificateTemplate defaultStringTemplateDummy = new CertificateTemplate()
        {
            TemplateId = Constants.DefaultCertificateTemplateId,
            UseTemplateString = false,
            Language = "en-US",
            TemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate)
        };

        private readonly CertificateTemplate templateDummyCourse = new CertificateTemplate()
        {
            TemplateId = Constants.DefaultCertificateTemplateId,
            TemplateString = @"<div style='text-align:center;font-size:1em;line-height:1.5em'>This is to certify that<div style='font-size:1.2em'><b>[First Name] [Last Name] </b></div><div> has successfully completed the course</div>
                               <b>[Course Name]</b><div>offered by [Instance Name] on [Course Completion Date] with a score of [Exam Score]%</div></div>",
            UseTemplateString = true,
            Language = "en-US",
            TemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate)
        };

        private readonly CertificateTemplate templateDummyLearningPath = new CertificateTemplate()
        {
            TemplateId = Constants.DefaultCertificateTemplateId,
            TemplateString = @"<div style='text-align:center;font-size:1em;line-height:1.5em'>This is to certify that<div style='font-size:1.2em'><b>[First Name] [Last Name] </b></div><div> has successfully completed the learning path</div>
                               <b>[Learning Path Name]</b><div>offered by [Instance Name] on [Learning Path Completion Date]</div></div>",
            UseTemplateString = true,
            Language = "en-US",
            TemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate)
        };

        private readonly LearnerCourseActivity lcaDummy = new LearnerCourseActivity()
        {
            UserID = 1,
            CourseID = 1,
            LearnerCourseActivityID = 1,
            CertificateUrl = string.Empty,
            ChangeDatetime = new DateTime(2000, 1, 1, 0, 0, 0, 0),
            ExamScore = 75
        };

        private readonly LearnerCourseCertificate learnerCourseCertificateDummy = new LearnerCourseCertificate()
        {
            CertificateUrl = string.Empty,
            LearnerCourseCertificateStatus = 0,
            CourseCertificateStatus = (byte)CertificateGenerationStatus.NoActionNeeded,
            CourseName = string.Empty
        };

        private readonly LearningPath learningPathDummy = new LearningPath()
        {
            Name = "Dummy Learning Path",
            LocalizedNames = localizedNames,
            CertificateTemplateId = 2,
            LocalizedCertificateTemplateIds = localizedCertificateTemplateIds,
            LearningPathID = 1
        };

        private readonly LearningPathUserActivity lpuaDummy = new LearningPathUserActivity()
        {
            UserID = 1,
            LearningPathID = 1,
            LearningPathUserActivityID = 1,
            CertificateUrl = string.Empty,
            ChangeDatetime = new DateTime(2000, 1, 1, 0, 0, 0, 0),
        };

        private readonly LearningPathUserCertificate learningPathUserCertificateDummy = new LearningPathUserCertificate()
        {
            CertificateUrl = string.Empty,
            ChangeDatetime = new DateTime(2000, 1, 1, 0, 0, 0, 0),
            LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
            LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.NoActionNeeded
        };

        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateServiceInternalTests"/> class.
        /// </summary>
        public CertificateServiceInternalTests()
        {
            dataAccessFactoryMock = new Mock<IDataAccessFactory>();
            cloudStorageHelperMock = TestMockFactory.GetMockCloudStorageHelper();
            orgSettingSyncMock = new Mock<OrgSettingSyncAsyncProcess> { CallBase = true };
            blobOperationMock = new Mock<BlobOperation>(new Mock<ILogger<BlobOperation>>().Object, cloudStorageHelperMock.Object);
            pdfHelperMock = new Mock<IPDFHelper>();
            pdfHelperMock.Setup(mock => mock.StampHtmlOnCertificateTemplateAsync(It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(DummyUrl);
            var mockCacheBlobSas = new Mock<ICBlobSAS>();

            var telemetryConfiguration = new TelemetryConfiguration
            {
                InstrumentationKey = Guid.NewGuid().ToString()
            };

            // telemetry client is a sealed class which cannot be mocked.
            // hence creating fresh here.
            var telemetryClient = new TelemetryClient(telemetryConfiguration);
            AppInsightsTelemetryHelper.TelemetryConfigure(telemetryClient);

            mockSecureAccessHelper = new Mock<SecureAccessHelper>(cloudStorageHelperMock.Object, mockCacheBlobSas.Object);
            orgSettingSyncMock = new Mock<OrgSettingSyncAsyncProcess>(dataAccessFactoryMock.Object, cloudStorageHelperMock.Object, mockSecureAccessHelper.Object);
            httpClientFactoryMock = new Mock<IHttpClientFactory>();

            certificateServiceInternal = new CertificateServiceInternal(
                                               new Mock<ILogger<CertificateServiceInternal>>().Object,
                                               dataAccessFactoryMock.Object,
                                               blobOperationMock.Object,
                                               pdfHelperMock.Object,
                                               mockSecureAccessHelper.Object,
                                               orgSettingSyncMock.Object,
                                               httpClientFactoryMock.Object);            
        }

        [Fact]
        public async Task GetPreviewCertificateURL_UseTemplateString_ValidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var organizationModelMock = new Mock<OrganizationModel>();
            var organizationSettingMock = new Mock<OrganizationSetting>();
            var orgMock = new Mock<IOrganization>();
            string dummyTemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate);
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelMock.Object);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingMock.Object);

            var mockOrgId = 1;
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var mockCPFs = CreateAndPopulateCustomProfileField();
            var cpfNames = CreateAndPopulateCustomProfileFieldNames();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));
            configNewMock.Setup(x => x.GetProfileFieldsNamesAsync(mockOrgId, LocResources.GenericResource.PhoneUniqueID)).Returns(Task.FromResult(cpfNames));

            var certificateMock = new Mock<ICertificateTemplate>();
            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GetPreviewCertificateAsync(templateDummyLearningPath);
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public async Task GetPreviewCertificateURL_UseTemplateString_InvalidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var organizationModelMock = new Mock<OrganizationModel>();
            var orgMock = new Mock<IOrganization>();
            var organizationSettingMock = new Mock<OrganizationSetting>();
            string dummyTemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelMock.Object);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingMock.Object);

            var mockOrgId = 1;
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var mockCPFs = CreateAndPopulateCustomProfileField();
            var cpfNames = CreateAndPopulateCustomProfileFieldNames();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));
            configNewMock.Setup(x => x.GetProfileFieldsNamesAsync(mockOrgId, LocResources.GenericResource.PhoneUniqueID)).Returns(Task.FromResult(cpfNames));

            var certificateMock = new Mock<ICertificateTemplate>();
            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GetPreviewCertificateAsync(templateDummyLearningPath);
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public async Task GetCreatedOrUpdatedCourseCertificate_UseTemplateString_ValidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            int userId = 1;
            string userContact = "DummyEmail@contosso.com";
            int courseId = 1;
            var userMock = new Mock<IUser>();
            dataAccessFactoryMock.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(userDummy);
            userMock.Setup(mock => mock.GetUserBasedOnContactAsync(userContact)).Returns(Task.FromResult(userDummy));

            var courseMock = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.GetAsync(courseId, It.IsAny<bool>())).ReturnsAsync(courseDummy);

            var lcaMock = new Mock<ILearnerCourseActivity>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(lcaMock.Object);
            lcaMock.Setup(mock => mock.GetLearnerCourseActivity(userId, courseId)).Returns(lcaDummy);
            lcaMock.Setup(mock => mock.GetLearnerCourseCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(learnerCourseCertificateDummy);

            LearnerCourseCertificateProgress currentLearnerProgress = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };

            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            var certificateMock = new Mock<ICertificateTemplate>();
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            certificateMock.Setup(mock => mock.GetTemplate(courseDummy.CertificateTemplateId)).Returns(templateDummyCourse);

            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GenerateCourseCertificateAsync(userContact, courseId, It.IsAny<CertificateStatus>(), currentLearnerProgress);
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public async Task FindAndReplaceTemplatePlaceholder_ForPreview()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            var cpfNames = CreateAndPopulateCustomProfileFieldNames();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));
            configNewMock.Setup(x => x.GetProfileFieldsNamesAsync(mockOrgId, LocResources.GenericResource.PhoneUniqueID)).Returns(Task.FromResult(cpfNames));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            var result = await certificateServiceInternal.FindAndReplaceTemplatePlaceholdersAsync(TemplateStringValidDummyCourse, "en-US", null, null, null, null, null, true, "en-US");
            Assert.Equal(result, TemplateStringValidDummyCoursePlaceholdersReplacedForPreview);
        }

        [Fact]
        public async Task FindAndReplaceTemplatePlaceholder_ForLearner()
        {
            string userContact = "DummyEmail@contosso.com";
            int userId = 1;
            int courseId = 1;
            int learningPathId = 1;

            var userMock = new Mock<IUser>();

            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            LearnerCourseCertificateProgress certificateProgressDummy = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(userDummy);
            userMock.Setup(mock => mock.GetUserBasedOnContactAsync(userContact)).Returns(Task.FromResult(userDummy));

            var courseMock = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(courseId)).Returns(courseDummy);

            var lcaMock = new Mock<ILearnerCourseActivity>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(lcaMock.Object);
            lcaMock.Setup(mock => mock.GetLearnerCourseActivity(userId, courseId)).Returns(lcaDummy);

            var learningPathMock = new Mock<ILearningPath>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearningPathInstance(dataAccessFactoryMock.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(learningPathMock.Object);
            learningPathMock.Setup(mock => mock.GetLearningPathByIdAsync(learningPathId)).ReturnsAsync(learningPathDummy);

            var result_course = await certificateServiceInternal.FindAndReplaceTemplatePlaceholdersAsync(TemplateStringValidDummyCourse, "en-US", userDummy, courseDummy, certificateProgressDummy, null, null, false, "en-US");
            Assert.Equal(TemplateStringValidDummyCoursePlaceholdersReplacedForLearner, result_course);

            var result_learningPath = await certificateServiceInternal.FindAndReplaceTemplatePlaceholdersAsync(TemplateStringValidDummyLearningPath, "en-US", userDummy, null, null, learningPathDummy, learningPathUserCertificateDummy, false, "en-US");
            Assert.Equal(TemplateStringValidDummyLearningPathPlaceholdersReplacedForLearner, result_learningPath);
        }

        [Fact]
        public async Task GetCreatedOrUpdatedLearningPathCertificate_UseTemplateString_ValidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            LearningPathUserCertificate dummyLearningPathUserCertificate = new LearningPathUserCertificate()
            {
                LearningPathCertificateStatus = 1
            };

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            int userId = 1;
            string userContact = "DummyEmail@contosso.com";
            int learningPathId = 1;
            var userMock = new Mock<IUser>();
            dataAccessFactoryMock.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(userDummy);
            userMock.Setup(mock => mock.GetUserBasedOnContactAsync(userContact)).Returns(Task.FromResult(userDummy));

            var learningPathMock = new Mock<ILearningPath>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearningPathInstance(dataAccessFactoryMock.Object, It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(learningPathMock.Object);
            learningPathMock.Setup(mock => mock.GetLearningPathByIdAsync(learningPathId)).ReturnsAsync(learningPathDummy);

            var lpuaMock = new Mock<ILearningPathUser>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(lpuaMock.Object);
            lpuaMock.Setup(mock => mock.GetLearningPathUserActivityAsync(userId, learningPathId)).ReturnsAsync(lpuaDummy);
            lpuaMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(learningPathUserCertificateDummy);

            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            var certificateMock = new Mock<ICertificateTemplate>();
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            certificateMock.Setup(mock => mock.GetTemplate(learningPathDummy.CertificateTemplateId)).Returns(templateDummyLearningPath);

            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GenerateLearningPathCertificateAsync(userContact, learningPathDummy.LearningPathID, dummyLearningPathUserCertificate, "en-US");
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public async Task GetPreviewCertificateURL_UseDefaultString_ValidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var orgMock = new Mock<IOrganization>();
            var organizationModelMock = new Mock<OrganizationModel>();
            var organizationSettingMock = new Mock<OrganizationSetting>();
            string dummyTemplateUrl = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate);
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelMock.Object);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingMock.Object);

            var mockOrgId = 1;
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var mockCPFs = CreateAndPopulateCustomProfileField();
            var cpfNames = CreateAndPopulateCustomProfileFieldNames();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));
            configNewMock.Setup(x => x.GetProfileFieldsNamesAsync(mockOrgId, LocResources.GenericResource.PhoneUniqueID)).Returns(Task.FromResult(cpfNames));

            var certificateMock = new Mock<ICertificateTemplate>();
            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            certificateMock.Setup(mock => mock.GetTemplate(courseDummy.CertificateTemplateId)).Returns(defaultStringTemplateDummy);

            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GetPreviewCertificateAsync(defaultStringTemplateDummy);
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public async Task GetCreatedOrUpdatedCertificate_UseDefaultString_ValidAsync()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            int userId = 1;
            string userContact = "DummyEmail@contosso.com";
            int courseId = 1;
            var userMock = new Mock<IUser>();
            dataAccessFactoryMock.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(userDummy);
            userMock.Setup(mock => mock.GetUserBasedOnContactAsync(userContact)).Returns(Task.FromResult(userDummy));

            var courseMock = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.GetAsync(courseId, It.IsAny<bool>())).ReturnsAsync(courseDummy);

            var lcaMock = new Mock<ILearnerCourseActivity>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(lcaMock.Object);
            lcaMock.Setup(mock => mock.GetLearnerCourseActivity(userId, courseId)).Returns(lcaDummy);
            lcaMock.Setup(mock => mock.GetLearnerCourseCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(learnerCourseCertificateDummy);

            LearnerCourseCertificateProgress currentLearnerProgress = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };

            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(DummyUrl, false)).Returns(DummyUrl);
            var certificateMock = new Mock<ICertificateTemplate>();
            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(certificateMock.Object);
            certificateMock.Setup(mock => mock.GetTemplate(courseDummy.CertificateTemplateId)).Returns(defaultStringTemplateDummy);

            cloudStorageHelperMock.Setup(mock => mock.UploadBlob(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(DummyUrl);

            var result = await certificateServiceInternal.GenerateCourseCertificateAsync(userContact, courseId, It.IsAny<CertificateStatus>(), currentLearnerProgress);
            Assert.IsType<string>(result);
            Assert.Equal(DummyUrl, result);
        }

        [Fact]
        public void GetStandardFieldValue_AverageScore_Success()
        {
            LearnerCourseCertificateProgress currentLearnerProgress = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue("AVERAGE EXAM SCORE", string.Empty, null, null, currentLearnerProgress, null, null, null, "en-US");
            Assert.Equal("75", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_MaxScore_Success()
        {
            LearnerCourseCertificateProgress currentLearnerProgress = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue("MAXIMUM EXAM SCORE", string.Empty, null, null, currentLearnerProgress, null, null, null, "en-US");
            Assert.Equal("100", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_FirstName_Success()
        {
            MLXUser currentUser = new MLXUser()
            {
                FirstName = "Dummy"
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.FirstNamePlaceholder, string.Empty, currentUser, null, null, null, null, null, "en-US");
            Assert.Equal("Dummy", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_LastName_Success()
        {
            MLXUser currentUser = new MLXUser()
            {
                LastName = "Email"
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.LastNamePlaceholder, string.Empty, currentUser, null, null, null, null, null, "en-US");
            Assert.Equal("Email", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_EmailAddress_Success()
        {
            MLXUser currentUser = new MLXUser()
            {
                EmailAddress = "DummyEmail@contosso.com"
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.UniqueIdentityPlaceholder, string.Empty, currentUser, null, null, null, null, null, "en-US");
            Assert.Equal("DummyEmail@contosso.com", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_CourseName_Success()
        {
            Microsoft.Learning.Mlx.Models.CourseDTO currentCourse = new Microsoft.Learning.Mlx.Models.CourseDTO()
            {
                CourseName = "Test Learning"
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.CourseNamePlaceholder, string.Empty, null, currentCourse, null, null, null, null, "en-US");
            Assert.Equal("Test Learning", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_CourseCompletionDate_Success()
        {
            LearnerCourseCertificateProgress currentLearnerProgress = new LearnerCourseCertificateProgress()
            {
                ChangeDatetime = new DateTime(2021, 05, 02, 09, 22, 53, 413)
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.CourseCompletionDatePlaceholder, string.Empty, null, null, currentLearnerProgress, null, null, null, "en-US");
            Assert.Equal("May 02, 2021", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_LearningPathName_Success()
        {
            LocalizedData lpName = new LocalizedData
            {
                LanguageCode = "en-US",
                Value = "Dummy Learning Path"
            };
            List<LocalizedData> lpNames = new List<LocalizedData>();
            lpNames.Add(lpName);
            string localizedNames = JsonConvert.SerializeObject(lpNames);
            LearningPath currentLearningPath = new LearningPath()
            {
                LocalizedNames = localizedNames,
                Name = "Dummy Learning Path"
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.LearningPathNamePlaceholder, string.Empty, null, null, null, currentLearningPath, null, null, "en-US");
            Assert.Equal("Dummy Learning Path", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_LearningPathCompletionDate_Success()
        {
            LearningPathUserCertificate currentLearningPathUserProgress = new LearningPathUserCertificate()
            {
                ChangeDatetime = new DateTime(2000, 1, 1, 0, 0, 0, 0)
            };
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.LearningPathCompletionDatePlaceholder, string.Empty, null, null, null, null, currentLearningPathUserProgress, null, "en-US");
            Assert.Equal("January 01, 2000", fieldvalue);
        }

        [Fact]
        public void GetStandardFieldValue_InstanceName_Success()
        {
            var configMock = new Mock<IOrganizationConfig>();
            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);
            OrganizationSetting orgSetting = new OrganizationSetting() { AppTitle = "Dummy Platform" };

            var organizationModelMock = new Mock<OrganizationModel>();
            string fieldvalue = certificateServiceInternal.GetStandardFieldValue(Constants.InstanceNamePlaceholder, string.Empty, null, null, null, null, null, orgSetting, "ën-US");
            Assert.Equal("Dummy Platform", fieldvalue);
        }

        [Fact]
        public void GetAllTemplates_Valid_Success()
        {
            var MockCertificateTemplate = new Mock<ICertificateTemplate>();

            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(MockCertificateTemplate.Object);

            List<CertificateTemplate> CertificateTemplateList = certificateServiceInternal.GetAllTemplates();
            MockCertificateTemplate.Verify(m => m.GetAllTemplates(), Times.Once);
        }

        [Fact]
        public void GetTemplate_Valid_Success()
        {
            int templateId = 1;
            var MockCertificateTemplate = new Mock<ICertificateTemplate>();

            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(MockCertificateTemplate.Object);

            CertificateTemplate CertificateTemplate = certificateServiceInternal.GetTemplate(templateId);
            MockCertificateTemplate.Verify(m => m.GetTemplate(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public void AddTemplate_Valid_Success()
        {
            int userId = 1;
            var MockCertificateTemplate = new Mock<ICertificateTemplate>();

            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(MockCertificateTemplate.Object);

            int templateId = certificateServiceInternal.AddTemplate(templateDummyCourse, userId);
            MockCertificateTemplate.Verify(m => m.AddTemplate(It.IsAny<CertificateTemplate>()), Times.Once);
        }

        [Fact]
        public void UpdateTemplate_Valid_Success()
        {
            int templateId = 1;
            int userId = 1;
            var MockCertificateTemplate = new Mock<ICertificateTemplate>();

            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(MockCertificateTemplate.Object);

            certificateServiceInternal.UpdateTemplate(templateId, templateDummyCourse, userId);
            MockCertificateTemplate.Verify(m => m.UpdateTemplate(It.IsAny<int>(), It.IsAny<CertificateTemplate>()), Times.Once);
        }

        [Fact]
        public void DeleteTemplate_Valid_Success()
        {
            int templateId = 1;
            int userId = 1;
            var MockCertificateTemplate = new Mock<ICertificateTemplate>();

            dataAccessFactoryMock.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(MockCertificateTemplate.Object);

            certificateServiceInternal.DeleteTemplate(templateId, userId);
            MockCertificateTemplate.Verify(m => m.DeleteTemplate(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public void GetAllCertificatesAsync_Valid_Success()
        {
            string userContact = "DummyEmail@contosso.com";
            int courseId = 1;
            int userId = 1;
            var courseCertificateDTOListMock = new Mock<List<CourseCertificateDTO>>();
            var learningPathCertificateLocalizedDTOListMock = new Mock<List<LearningPathCertificateLocalizedDTO>>();
            var userMock = new Mock<IUser>();
            var configMock = new Mock<IOrganizationConfig>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(userDummy);
            userMock.Setup(mock => mock.GetUserBasedOnContactAsync(userContact)).Returns(Task.FromResult(userDummy));

            var courseMock = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(courseId)).Returns(courseDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL).GetAllCourseCertificatesAsync(userId)).ReturnsAsync(courseCertificateDTOListMock.Object);
            dataAccessFactoryMock.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), DatabaseType.MSSQL).GetAllLearningPathCertificatesAsync(userId)).ReturnsAsync(learningPathCertificateLocalizedDTOListMock.Object);

            var result = certificateServiceInternal.GetAllCertificatesAsync(userId, It.IsAny<string>());
        }

        [Fact]
        public void GetCustomProfileFieldValue_Valid_Success()
        {
            int courseId = 1;
            int userId = 1;
            var courseCertificateDTOListMock = new Mock<List<CourseCertificateDTO>>();
            var learningPathCertificateLocalizedDTOListMock = new Mock<List<LearningPathCertificateLocalizedDTO>>();
            var userMock = new Mock<IUser>();
            var configMock = new Mock<IOrganizationConfig>();

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            var courseMock = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(courseId)).Returns(courseDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL).GetAllCourseCertificatesAsync(userId)).ReturnsAsync(courseCertificateDTOListMock.Object);
            dataAccessFactoryMock.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), DatabaseType.MSSQL).GetAllLearningPathCertificatesAsync(userId)).ReturnsAsync(learningPathCertificateLocalizedDTOListMock.Object);

            var result = certificateServiceInternal.GetCustomProfileFieldValue("Hidden", userDummy, CreateAndPopulateCustomProfileField());
        }

        [Fact]
        public void GetCustomProfileFieldsList_ForPreview()
        {
            var configMock = new Mock<IOrganizationConfig>();
            var mockCPFs = CreateAndPopulateCustomProfileField();
            var cpfNames = CreateAndPopulateCustomProfileFieldNames();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            var result = certificateServiceInternal.GetCustomProfileFieldsList();
            Assert.True(result.Count > 0);
        }

        [Fact]
        public void CreateDefaultTemplateString_ValidData()
        {
            CertificateDetailsModel certificate = new CertificateDetailsModel
            {
                CertificateDate = DateTime.Now.ToString("MMMM dd yyyy"),
                OrganizationLogo = @"dummyProfilePic.png",
                OrganizationName = TestConstants.TestOrganizationName,
                UserName = TestConstants.TestLearner.FirstName,
                CertificateName = "Test Certificate",
                Score = 98
            };

            var result = certificateServiceInternal.CreateDefaultTemplateString(certificate, DummyCertificateTextString);
            
            Assert.IsType<string>(result);
            Assert.Contains(TestConstants.TestLearner.FirstName, result);
            Assert.Contains(TestConstants.TestOrganizationName, result);
            Assert.Contains("Test Certificate", result);
        }

        [Fact]
        public void GetPlaceholderReplacement_Success()
        {
            var userMock = new Mock<IUser>();
            var configMock = new Mock<IOrganizationConfig>();
            var configNewMock = new Mock<IOrganizationConfigNew>();
            var orgMock = new Mock<IOrganization>();
            string customFieldName = "Multi non editable FIELD";
            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            OrganizationModel organizationModelDummy = new OrganizationModel()
            {
                OrganizationSetting = organizationSettingDummy
            };

            LearnerCourseCertificateProgress certificateProgressDummy = new LearnerCourseCertificateProgress()
            {
                AverageExamScore = 75,
                MaximumExamScore = 100
            };

            List<string> customProfileFieldNames = new List<string>();
            customProfileFieldNames.Add(customFieldName);

            var mockOrgId = 1;
            var mockCPFs = CreateAndPopulateCustomProfileField();
            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(configNewMock.Object);
            configNewMock.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(configMock.Object);
            configMock.Setup(mock => mock.GetOrganization()).Returns(organizationModelDummy);
            configMock.Setup(mock => mock.GetOrganizationConfig()).Returns(organizationConfigDummy);

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            var result = certificateServiceInternal.GetPlaceholderReplacement(TemplateStringValidField, "en-US", userDummy, courseDummy, certificateProgressDummy, learningPathDummy, learningPathUserCertificateDummy, null, customProfileFieldNames, null, true, It.IsAny<string>());
            Assert.IsType<string>(result);
            Assert.Equal(result, customFieldName);
        }

        [Fact]
        public void CheckValidPlaceholderAndGetSampleValue_Success()
        {
            var orgMock = new Mock<IOrganization>();

            string customFieldName = "Multi non editable FIELD";
            List<string> customProfileFieldNames = new List<string>();
            customProfileFieldNames.Add(customFieldName);

            OrganizationSetting organizationSettingDummy = new OrganizationSetting()
            {
                AppTitle = "Dummy Platform"
            };

            dataAccessFactoryMock.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingDummy);

            var result = certificateServiceInternal.CheckValidPlaceholderAndGetSampleValue(TemplateStringValidField, "en-US", customProfileFieldNames);
            Assert.IsType<string>(result);
            Assert.Equal(result, customFieldName);
        }

        private List<ProfileField> CreateAndPopulateCustomProfileField()
        {
            var json = FileTestHelper.LoadFile(FilePath("CustomProfileFields.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<string> CreateAndPopulateCustomProfileFieldNames()
        {
            var json = FileTestHelper.LoadFile(FilePath("CustomProfileFieldsNames.json"));
            return JsonConvert.DeserializeObject<List<string>>(json);
        }

        private string FilePath(string fileName)
        {
            return "TestData" + Path.DirectorySeparatorChar + "Certificate" + Path.DirectorySeparatorChar + fileName;
        }
    }
}
