// <copyright file="ProfileServiceTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using FluentAssertions;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using rm.Trie;

    using Xunit;

    public class ProfileServiceTest
    {
        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<CommonTaskHelper> mockCommonTaskHelper;
        private readonly Mock<LearnerSmartGroupMembershipUpdateAsyncProcessor> mockLearnerSmartGroupMembershipUpdateAsyncProcessor;
        private readonly Mock<CourseNotificationGenerationAsyncProcessor> mockCourseNotificationGenerationAsyncProcessor;
        private readonly Mock<OrgSettingSyncAsyncProcess> orgSettingSyncMock;

        private readonly ProfileService profileService;

        public ProfileServiceTest()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            var cloudStorageHelperMock = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(cloudStorageHelperMock.Object, mockCacheBlobSas.Object);
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(cloudStorageHelperMock.Object);
            orgSettingSyncMock = new Mock<OrgSettingSyncAsyncProcess>(mockDataAccessFactory.Object, cloudStorageHelperMock.Object, mockSecureAccessHelper.Object);
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, new Mock<ConfigHelper>());
            mockCommonTaskHelper = new Mock<CommonTaskHelper>(mockDataAccessFactory.Object);

            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            mockLearnerSmartGroupMembershipUpdateAsyncProcessor = new Mock<LearnerSmartGroupMembershipUpdateAsyncProcessor>(new Mock<ILogger<LearnerSmartGroupMembershipUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            var mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
            mockCourseNotificationGenerationAsyncProcessor = new Mock<CourseNotificationGenerationAsyncProcessor>(new Mock<ILogger<CourseNotificationGenerationAsyncProcessor>>().Object, mockNotificationHelper.Object);
            var mockCertificateServiceInternal = new Mock<ICertificateServiceInternal>();

            profileService = new ProfileService(
                null,
                mockDataAccessFactory.Object,
                mockCommonTaskHelper.Object,
                mockSecureAccessHelper.Object,
                mockAsyncOperationOrchestrator.Object,
                mockLearnerSmartGroupMembershipUpdateAsyncProcessor.Object,
                mockCourseNotificationGenerationAsyncProcessor.Object,
                mockCertificateServiceInternal.Object,
                orgSettingSyncMock.Object);
        }

        #region Get User Profile Methods

        [Fact]
        public void CreateAndPopulateStandardProfileFieldUnits_ShouldWork()
        {
            // data setup
            var mockUser = CreateAndPopulateStandardProfileFieldUnits_MockUser();

            var mockOrgConfigDataAccessor = new Mock<IOrganizationConfig>();
            var orgMock = new Mock<IOrganization>();
            mockOrgConfigDataAccessor.Setup(x => x.GetOrganizationSetting()).
                Returns(CreateAndPopulateStandardProfileFieldUnits_MockOrganizationSetting());

            var mockSPFs = CreateAndPopulateStandardProfileFieldUnits_MockStandardProfileFieldUnits();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetStandardProfileFields("Phone Number")).Returns(mockSPFs);

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);
            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigDataAccessor.Object);

            var organizationSettingMock = new Mock<OrganizationSetting>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(orgMock.Object);
            orgMock.Setup(mock => mock.GetOrganizationSettings(It.IsAny<int>())).Returns(organizationSettingMock.Object);

            var actual = profileService.CreateAndPopulateStandardProfileFieldUnits(mockUser);
            Assert.Equal(5, actual.Count);
            actual = actual.OrderBy(x => x.MappingId).ToList();

            var mappingId = -5;
            foreach (var pf in actual)
            {
                Assert.Equal(mappingId, pf.MappingId);
                mappingId++;
            }
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldUnitsAsync_WithEmptyValuesShouldWorkAsync()
        {
            var mockOrgId = 1;
            var mockUser = CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithEmptyValuesInCustomProfileFields();
            var mockCPFs = CreateAndPopulateCustomProfileFieldUnitsAsync_MockProfileFeilds();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).ReturnsAsync(mockCPFs);

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actual = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(mockOrgId, mockUser);

            Assert.Equal(6, actual.Count);

            var textFieldOne = (TextfieldUnit)actual.Where(x => x.MappingId == 1).First();
            Assert.Equal("Hello!", textFieldOne.Value);

            var textFieldTwo = (TextfieldUnit)actual.Where(x => x.MappingId == 2).First();
            Assert.Null(textFieldTwo.Value);

            var dropdownOne = (DropdownUnit)actual.Where(x => x.MappingId == 3).First();
            Assert.Equal("Male", dropdownOne.Value);

            var dropdownTwo = (DropdownUnit)actual.Where(x => x.MappingId == 4).First();
            Assert.Null(dropdownTwo.Value);

            var multiSelectOne = (MultiselectUnit)actual.Where(x => x.MappingId == 5).First();
            multiSelectOne.Values.Should().Equal(new List<string> { "กรุงเทพมหานคร-Bangkok", "นนทบุรี-Nonthaburi" });

            var multiSelectTwo = (MultiselectUnit)actual.Where(x => x.MappingId == 6).First();
            Assert.Empty(multiSelectTwo.Values);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldUnitsAsync_WithMissingValuesShouldWorkAsync()
        {
            var mockOrgId = 1;
            var mockUser = CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserMissingValuesInCustomProfileFields();

            var mockCPFs = CreateAndPopulateCustomProfileFieldUnitsAsync_MockProfileFeilds();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).ReturnsAsync(mockCPFs);

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actual = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(mockOrgId, mockUser);

            Assert.Equal(6, actual.Count);

            var textFieldOne = (TextfieldUnit)actual.Where(x => x.MappingId == 1).First();
            Assert.Equal("Hello!", textFieldOne.Value);

            var textFieldTwo = (TextfieldUnit)actual.Where(x => x.MappingId == 2).First();
            Assert.Null(textFieldTwo.Value);

            var dropdownOne = (DropdownUnit)actual.Where(x => x.MappingId == 3).First();
            Assert.Equal("Male", dropdownOne.Value);

            var dropdownTwo = (DropdownUnit)actual.Where(x => x.MappingId == 4).First();
            Assert.Null(dropdownTwo.Value);

            var multiSelectOne = (MultiselectUnit)actual.Where(x => x.MappingId == 5).First();
            multiSelectOne.Values.Should().Equal(new List<string> { "กรุงเทพมหานคร-Bangkok", "นนทบุรี-Nonthaburi" });

            var multiSelectTwo = (MultiselectUnit)actual.Where(x => x.MappingId == 6).First();
            Assert.Null(multiSelectTwo.Values);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldUnitsAsync_WithNullValuesShouldWorkAsync()
        {
            var mockOrgId = 1;
            var mockUser = CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithNullValuesInCustomProfileFields();

            var mockCPFs = CreateAndPopulateCustomProfileFieldUnitsAsync_MockProfileFeilds();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).ReturnsAsync(mockCPFs);

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actual = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(mockOrgId, mockUser);

            Assert.Equal(6, actual.Count);

            var textFieldOne = (TextfieldUnit)actual.Where(x => x.MappingId == 1).First();
            Assert.Equal("Hello!", textFieldOne.Value);

            var textFieldTwo = (TextfieldUnit)actual.Where(x => x.MappingId == 2).First();
            Assert.Null(textFieldTwo.Value);

            var dropdownOne = (DropdownUnit)actual.Where(x => x.MappingId == 3).First();
            Assert.Equal("Male", dropdownOne.Value);

            var dropdownTwo = (DropdownUnit)actual.Where(x => x.MappingId == 4).First();
            Assert.Null(dropdownTwo.Value);

            var multiSelectOne = (MultiselectUnit)actual.Where(x => x.MappingId == 5).First();
            multiSelectOne.Values.Should().Equal(new List<string> { "กรุงเทพมหานคร-Bangkok", "นนทบุรี-Nonthaburi" });

            var multiSelectTwo = (MultiselectUnit)actual.Where(x => x.MappingId == 6).First();
            Assert.Null(multiSelectTwo.Values);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldUnitsAsync_WithValuesShouldWorkAsync()
        {
            var mockOrgId = 1;
            var mockUser = CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithValuesInCustomProfileFields();

            var mockCPFs = CreateAndPopulateCustomProfileFieldUnitsAsync_MockProfileFeilds();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).ReturnsAsync(mockCPFs);

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actual = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(mockOrgId, mockUser);

            Assert.Equal(6, actual.Count);

            var textFieldOne = (TextfieldUnit)actual.Where(x => x.MappingId == 1).First();
            Assert.Equal("Hello!", textFieldOne.Value);

            var textFieldTwo = (TextfieldUnit)actual.Where(x => x.MappingId == 2).First();
            Assert.Equal("placeholderPwd@123", textFieldTwo.Value);

            var dropdownOne = (DropdownUnit)actual.Where(x => x.MappingId == 3).First();
            Assert.Equal("Male", dropdownOne.Value);

            var dropdownTwo = (DropdownUnit)actual.Where(x => x.MappingId == 4).First();
            Assert.Equal("半田市-Handa", dropdownTwo.Value);

            var multiSelectOne = (MultiselectUnit)actual.Where(x => x.MappingId == 5).First();
            multiSelectOne.Values.Should().Equal(new List<string> { "กรุงเทพมหานคร-Bangkok", "นนทบุรี-Nonthaburi" });

            var multiSelectTwo = (MultiselectUnit)actual.Where(x => x.MappingId == 6).First();
            multiSelectTwo.Values.Should().Equal(new List<string> { "فبدلا" });
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldsAsync_MultiselectValuesUpdated_UserValuesEmpty_ShouldWorkAsync()
        {
            var mockUser = new MLXUser
            {
                UserID = 1,
                OrganizationID = 1,
                CustomProfileFields = "{\"323\":[\"india\"]}"
            };

            var multiSelectProfileField = new MultiselectType
            {
                Mandatory = true,
                MappingId = 323,
                PossibleValues = new List<Option>
                {
                    new Option { Value = "usa", AssociationValue = null },
                    new Option { Value = "australia", AssociationValue = null }
                },
                Name = new List<Name>
                {
                    new Name { IsDefault = true,  LanguageCode = "en-US", Value = "country"}
                }
            };

            // populate trie map
            multiSelectProfileField.OptionsTrieMap = GetSelectTypeOptionsTrieMap(multiSelectProfileField.PossibleValues);

            var mockOrgConfigNewDataObj = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataObj.Setup(m => m.GetCustomProfileFieldsAsync(1)).ReturnsAsync(new List<ProfileField> { multiSelectProfileField });
            mockDataAccessFactory.Setup(m => m.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrgConfigNewDataObj.Object);

            var result = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(1, mockUser);
            var multiselectUnit = (MultiselectUnit)result.FirstOrDefault();

            Assert.Single(result);            
            Assert.Empty(multiselectUnit.Values);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldsAsync_DropdownTypeValuesUpdated_UserValuesEmpty_ShouldWorkAsync()
        {
            var mockUser = new MLXUser
            {
                UserID = 1,
                OrganizationID = 1,
                CustomProfileFields = "{\"323\":\"india\"}"
            };

            var dropdownTypeProfileField = new DropdownType
            {
                Mandatory = true,
                MappingId = 323,
                PossibleValues = new List<Option>
                {
                    new Option { Value = "usa", AssociationValue = null },
                    new Option { Value = "australia", AssociationValue = null }
                },
                Name = new List<Name>
                {
                    new Name { IsDefault = true,  LanguageCode = "en-US", Value = "country"}
                }
            };

            // populate trie map
            dropdownTypeProfileField.OptionsTrieMap = GetSelectTypeOptionsTrieMap(dropdownTypeProfileField.PossibleValues);

            var mockOrgConfigNewDataObj = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataObj.Setup(m => m.GetCustomProfileFieldsAsync(1)).ReturnsAsync(new List<ProfileField> { dropdownTypeProfileField });
            mockDataAccessFactory.Setup(m => m.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrgConfigNewDataObj.Object);

            var result = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(1, mockUser);
            var dropdownTypeProfileUnit = (DropdownUnit)result.FirstOrDefault();

            Assert.Single(result);            
            Assert.Null(dropdownTypeProfileUnit.Value);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldsAsync_TextfieldTypeValuesUpdated_UserValuesEmpty_ShouldWorkAsync()
        {
            var mockUser = new MLXUser
            {
                UserID = 1,
                OrganizationID = 1,
                CustomProfileFields = "{\"323\":\"ABC\"}"
            };

            var dropdownTypeProfileField = new TextfieldType
            {
                Mandatory = true,
                MappingId = 323,
                ValidationLogic = new List<ValidationLogic>
                {
                    new ValidationLogic
                    {
                        Regex = "[A-Z]{5}[0-9]{4}[A-Z]{1}",
                        AssociationValue = null
                    }
                },
                Name = new List<Name>
                {
                    new Name { IsDefault = true,  LanguageCode = "en-US", Value = "PAN"}
                }
            };

            var mockOrgConfigNewDataObj = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataObj.Setup(m => m.GetCustomProfileFieldsAsync(1)).ReturnsAsync(new List<ProfileField> { dropdownTypeProfileField });
            mockDataAccessFactory.Setup(m => m.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrgConfigNewDataObj.Object);

            var result = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(1, mockUser);
            var textfieldProfileUnit = (TextfieldUnit)result.FirstOrDefault();

            Assert.Single(result);            
            Assert.Null(textfieldProfileUnit.Value);
        }

        [Fact]
        public async Task CreateAndPopulateCustomProfileFieldsAsync_MultiselectValuesUpdated_UserValuesReset_ShouldWorkAsync()
        {
            var mockUser = new MLXUser
            {
                UserID = 1,
                OrganizationID = 1,
                CustomProfileFields = "{\"323\":[\"india\", \"usa\"]}"
            };

            var multiSelectProfileField = new MultiselectType
            {
                Mandatory = true,
                MappingId = 323,
                PossibleValues = new List<Option>
                {
                    new Option { Value = "usa", AssociationValue = null },
                    new Option { Value = "australia", AssociationValue = null }
                },
                Name = new List<Name>
                {
                    new Name { IsDefault = true,  LanguageCode = "en-US", Value = "country"}
                }
            };

            // populate trie map
            multiSelectProfileField.OptionsTrieMap = GetSelectTypeOptionsTrieMap(multiSelectProfileField.PossibleValues);

            var mockOrgConfigNewDataObj = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataObj.Setup(m => m.GetCustomProfileFieldsAsync(1)).ReturnsAsync(new List<ProfileField> { multiSelectProfileField });
            mockDataAccessFactory.Setup(m => m.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrgConfigNewDataObj.Object);

            var result = await profileService.CreateAndPopulateCustomProfileFieldUnitsAsync(1, mockUser);
            var multiselectUnit = (MultiselectUnit)result.FirstOrDefault();

            Assert.Single(result);
            Assert.Single(multiselectUnit.Values);
            Assert.Contains("usa", multiselectUnit.Values);
        }

        #endregion

        #region Update User Profile Methods

        [Fact]
        public void PopulateUserStandardProfileFieldValues_ShouldWork()
        {
            var mockPFUs = PopulateUserStandardProfileFieldValues_MockProfileFieldUnits();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
           
            profileService.PopulateUserStandardProfileFields(mockPFUs, mockExistingUser, mockUpdatedUser);

            Assert.Equal("FirstName", mockUpdatedUser.FirstName);
            Assert.Equal("LastName", mockUpdatedUser.LastName);
            Assert.Equal("+1 2345678910", mockUpdatedUser.EmailAddress);
            Assert.Null(mockUpdatedUser.ProfilePicUrl);
        }

        [Fact]
        public void PopulateUserEmailAddress_ShouldFailForMissingEmailAddress()
        {
            var mockPFUs = PopulateUserEmailAddress_MockProfileFieldUnitsMissingEmailAddress();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            
            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserEmailAddress(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, ServiceHelper.GetUniqueIdName()), actualException.Message);
        }

        [Fact]
        public void PopulateUserEmailAddress_ShouldFailForEmptyEmailAddress()
        {
            var mockPFUs = PopulateUserEmailAddress_MockProfileFieldUnitsEmptyEmailAddress();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            
            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserEmailAddress(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, ServiceHelper.GetUniqueIdName()), actualException.Message);
        }

        [Fact]
        public void PopulateUserEmailAddress_ShouldFail()
        {
            var mockPFUs = PopulateUserStandardProfileFieldValues_MockProfileFieldUnitsWithUpdatedEmailAddress();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            
            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserEmailAddress(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFNonEditableProfileFieldUpdated, ServiceHelper.GetUniqueIdName()), actualException.Message);
        }

        [Fact]
        public void PopulateUserFirstName_ShouldFailForMissingFirstName()
        {
            var mockPFUs = PopulateUserFirstName_MockProfileFieldUnitsMissingFirstName();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();

            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserFirstName(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.FirstName), actualException.Message);
        }

        [Fact]
        public void PopulateUserFirstName_ShouldFailForEmptyFirstName()
        {
            var mockPFUs = PopulateUserFirstName_MockProfileFieldUnitsEmptyFirstName();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();

            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserFirstName(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.FirstName), actualException.Message);
        }

        [Fact]
        public void PopulateUserLastName_ShouldFailForMissingLastName()
        {
            var mockPFUs = PopulateUserLastName_MockProfileFieldUnitsEmptyLastName();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();

            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserLastName(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.LastName), actualException.Message);
        }

        [Fact]
        public void PopulateUserLastName_ShouldFailForEmptyLastName()
        {
            var mockPFUs = PopulateUserLastName_MockProfileFieldUnitsEmptyLastName();
            var mockUpdatedUser = PopulateUserStandardProfileFieldValues_MockUpdatedUser();
            var mockExistingUser = PopulateUserStandardProfileFieldValues_MockExistingUser();

            var actualException = Assert.Throws<HttpException>(() => profileService.PopulateUserLastName(mockPFUs, mockExistingUser, mockUpdatedUser));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.LastName), actualException.Message);
        }

        [Fact]
        public async Task PopulateUserCustomProfileFieldsAsync_ShouldWorkAsync()
        {
            var mockOrgId = 1;
            string mockLanguageCode = Constants.DefaultLanguage;
            var mockCPFUs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnits();
            var mockExistingUser = PopulateUserCustomProfileFieldsAsync_MockExistingUser();
            bool isAdmin = true;

            var mockCPFs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFields();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            (JObject actualUserCPFValues, JObject actualUserUpdatedCPFValues) = await profileService.PopulateUserCustomProfileFieldsAsync(mockOrgId, mockLanguageCode, mockCPFUs, mockExistingUser, isAdmin);
            Assert.Equal(6, actualUserCPFValues.Count);
            Assert.Equal(6, actualUserUpdatedCPFValues.Count);

            Assert.Equal("bonjour", actualUserCPFValues["1"]);
            Assert.Equal("bonjour", actualUserUpdatedCPFValues["1"]);

            Assert.Equal("placeholderPwd@123", actualUserCPFValues["2"]);
            Assert.Equal("placeholderPwd@123", actualUserUpdatedCPFValues["2"]);

            Assert.Equal("Other", actualUserCPFValues["3"]);
            Assert.Equal("Other", actualUserUpdatedCPFValues["3"]);

            Assert.Equal("一宮市-Ichinomiya", actualUserCPFValues["4"]);
            Assert.Equal("一宮市-Ichinomiya", actualUserUpdatedCPFValues["4"]);

            var expectedVal5 = JArray.FromObject(new List<string>() { "กรุงเทพมหานคร-Bangkok", "หาดใหญ่-Hat Yai", "ุดรธานี-Udon Thani" });
            Assert.True(JToken.DeepEquals(expectedVal5, actualUserCPFValues["5"] as JArray));
            Assert.True(JToken.DeepEquals(expectedVal5, actualUserUpdatedCPFValues["5"] as JArray));

            var expectedVal6 = JArray.FromObject(new List<string>() { "كالخطوات", "دراجونز", "النملاوية" });
            Assert.True(JToken.DeepEquals(expectedVal6, actualUserCPFValues["6"] as JArray));
            Assert.True(JToken.DeepEquals(expectedVal6, actualUserUpdatedCPFValues["6"] as JArray));
        }

        [Fact]
        public async Task PopulateUserCustomProfileFieldsAsync_ShouldFailForInvalidMappingIdAsync()
        {
            var mockOrgId = 1;
            string mockLanguageCode = Constants.DefaultLanguage;
            var mockCPFUs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnitsWithInvalidMappingId();
            var mockExistingUser = PopulateUserCustomProfileFieldsAsync_MockExistingUser();
            bool isAdmin = true;

            var mockCPFs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFields();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actualException = await Assert.ThrowsAsync<HttpException>(() => profileService.PopulateUserCustomProfileFieldsAsync(mockOrgId, mockLanguageCode, mockCPFUs, mockExistingUser, isAdmin));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMappingIdNotFound, 100), actualException.Message);
        }

        [Fact]
        public async Task PopulateUserCustomProfileFieldsAsync_ShouldFailForNonAdminUserUpdatingHiddenProfileFieldAsync()
        {
            var mockOrgId = 1;
            string mockLanguageCode = Constants.DefaultLanguage;
            var mockCPFUs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnitsWithHiddenProfileFields();
            var mockExistingUser = PopulateUserCustomProfileFieldsAsync_MockExistingUser();
            bool isAdmin = false;

            var mockCPFs = PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldsWithHiddenProfileFields();
            var mockOrgConfigNewDataAccessor = new Mock<IOrganizationConfigNew>();
            mockOrgConfigNewDataAccessor.Setup(x => x.GetCustomProfileFieldsAsync(mockOrgId)).Returns(Task.FromResult(mockCPFs));

            mockDataAccessFactory.
                Setup(x => x.GetOrganizationConfigNewInstance(It.IsAny<int?>())).
                Returns(mockOrgConfigNewDataAccessor.Object);

            var actualException = await Assert.ThrowsAsync<HttpException>(() => profileService.PopulateUserCustomProfileFieldsAsync(mockOrgId, mockLanguageCode, mockCPFUs, mockExistingUser, isAdmin));
            Assert.Equal(ErrorResource.ErrorCPFHiddenProfileFieldUpdated, actualException.Message);
        }

        #endregion

        #region CreateAndPopulateStandardProfileFieldUnits

        private MLXUser CreateAndPopulateStandardProfileFieldUnits_MockUser()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateStandardProfileFieldUnits", "User.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private OrganizationSetting CreateAndPopulateStandardProfileFieldUnits_MockOrganizationSetting()
        {
            return new OrganizationSetting()
            {
                PrivacyTerms = "PrivacyTerms",
            };
        }

        private List<ProfileField> CreateAndPopulateStandardProfileFieldUnits_MockStandardProfileFieldUnits()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateStandardProfileFieldUnits", "StandardProfileFieldUnits.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        #endregion

        #region CreateAndPopulateCustomProfileFieldUnitsAsync

        private List<ProfileField> CreateAndPopulateCustomProfileFieldUnitsAsync_MockProfileFeilds()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateCustomProfileFieldUnitsAsync", "CustomProfileFields.json"));
            var cpfs = JsonConvert.DeserializeObject<List<ProfileField>>(json);

            // Populate options TrieMap for all the SelectTypes.
            foreach (var cpf in cpfs)
            {
                if (cpf is SelectType selectTypeCPF)
                {
                    selectTypeCPF.OptionsTrieMap = GetSelectTypeOptionsTrieMap(selectTypeCPF.PossibleValues);
                }
            }

            return cpfs;
        }

        private MLXUser CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithEmptyValuesInCustomProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateCustomProfileFieldUnitsAsync", "UserWithEmptyValues.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private MLXUser CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserMissingValuesInCustomProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateCustomProfileFieldUnitsAsync", "UserWithMissingValues.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private MLXUser CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithNullValuesInCustomProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateCustomProfileFieldUnitsAsync", "UserWithNullValues.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private MLXUser CreateAndPopulateCustomProfileFieldUnitsAsync_MockUserWithValuesInCustomProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("CreateAndPopulateCustomProfileFieldUnitsAsync", "UserWithValues.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        #endregion

        #region PopulateUserStandardProfileFieldValues

        private List<ProfileField> PopulateUserStandardProfileFieldValues_MockProfileFieldUnits()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnits.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserStandardProfileFieldValues_MockProfileFieldUnitsWithUpdatedEmailAddress()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitUpdatedEmailAddress.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private MLXUser PopulateUserStandardProfileFieldValues_MockExistingUser()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ExistingUser.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private MlxUser PopulateUserStandardProfileFieldValues_MockUpdatedUser()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "UpdatedUser.json"));
            return JsonConvert.DeserializeObject<MlxUser>(json);
        }

        private List<ProfileField> PopulateUserEmailAddress_MockProfileFieldUnitsMissingEmailAddress()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitMissingEmailAddress.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserEmailAddress_MockProfileFieldUnitsEmptyEmailAddress()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitEmptyEmailAddress.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserFirstName_MockProfileFieldUnitsMissingFirstName()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitMissingFirstName.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserFirstName_MockProfileFieldUnitsEmptyFirstName()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitEmptyFirstName.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserLastName_MockProfileFieldUnitsMissingLastName()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitMissingLastName.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserLastName_MockProfileFieldUnitsEmptyLastName()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserStandardProfileFieldValues", "ProfileFieldUnitEmptyLastName.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }
        #endregion

        #region PopulateUserCustomProfileFieldsAsync

        private List<ProfileField> PopulateUserCustomProfileFieldsAsync_MockCustomProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "CustomProfileFields.json"));
            var cpfs = JsonConvert.DeserializeObject<List<ProfileField>>(json);

            // Populate options TrieMap for all the SelectTypes.
            foreach (var cpf in cpfs)
            {
                if (cpf is SelectType selectTypeCPF)
                {
                    selectTypeCPF.OptionsTrieMap = GetSelectTypeOptionsTrieMap(selectTypeCPF.PossibleValues);
                }
            }

            return cpfs;
        }

        // Populates TrieMap using options of a SelectType ProfileField.
        private ITrieMap<Option> GetSelectTypeOptionsTrieMap(List<Option> options)
        {
            var optionsTrieMap = new TrieMap<Option>();
            foreach (var option in options)
            {
                optionsTrieMap.Add(option.Value.ToLower(), option);
            }

            return optionsTrieMap;
        }

        private MLXUser PopulateUserCustomProfileFieldsAsync_MockExistingUser()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "ExistingUser.json"));
            return JsonConvert.DeserializeObject<MLXUser>(json);
        }

        private List<ProfileField> PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnits()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "CustomProfileFieldUnits.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnitsWithInvalidMappingId()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "CustomProfileFieldUnitsWithInvalidMappingId.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldsWithHiddenProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "CustomProfileFieldsWithHiddenProfileFields.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private List<ProfileField> PopulateUserCustomProfileFieldsAsync_MockCustomProfileFieldUnitsWithHiddenProfileFields()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "CustomProfileFieldUnitsWithHiddenProfileFields.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private ProfileField PopulateUserTextfieldTypeCustomProfileFieldValues_MockTextFieldTypeCustomProfileField()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "TextfieldTypeCustomProfileFieldTypeUpdate.json"));
            return JsonConvert.DeserializeObject<ProfileField>(json);
        }

        private TextfieldUnit PopulateUserTextfieldTypeCustomProfileFieldValues_MockCustomProfileFieldUnitsWithTextFieldTypeUpdate()
        {
            var json = FileTestHelper.LoadFile(FilePath("PopulateUserCustomProfileFieldsAsync", "TextfieldTypeCustomProfileFieldTypeUpdate.json"));
            return JsonConvert.DeserializeObject<TextfieldUnit>(json);
        }
        #endregion

        private string FilePath(string functionName, string fileName)
        {
            return "TestData" + Path.DirectorySeparatorChar + "ProfileFields" + Path.DirectorySeparatorChar + functionName + Path.DirectorySeparatorChar + fileName;
        }
    }
}
