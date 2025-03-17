// <copyright file="LearningPathAdminServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="LearningPathAdminServiceInternal"/> class.
    /// </summary>
    public class LearningPathAdminServiceInternalTests
    {
        private readonly LearningPathAdminServiceInternal learningPathAdminService;

        private readonly Mock<UserDataImportHelper> mockUserDataImportHelper;

        private readonly Mock<IGroupServiceInternal> mockGroupService;

        private readonly Mock<IOrganizationServiceInternal> mockOrganizationService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly Mock<LearningPathCourseUserAdditionAsyncProcessor> mockLearningPathCourseUserAdditionAsyncProcessor;
        private readonly Mock<LearningPathCourseAssignmentAsyncProcessor> mockLearningPathCourseAssignmentAsyncProcessor;
        private readonly Mock<LearningPathCourseRemovalAsyncProcessor> mockLearningPathCourseRemovalAsyncProcessor;
        private readonly Mock<UserContentProgressDeletionAsyncProcessor> mockUserContentProgressDeletionAsyncProcessor;
        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;

        public LearningPathAdminServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockGroupService = new Mock<IGroupServiceInternal>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            mockOrganizationService = new Mock<IOrganizationServiceInternal>();

            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOperationOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);

            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
                        
            var mockEditCourseHelper = new Mock<EditCourseHelper>(
                mockDataAccessFactory.Object,
                mockUserDataImportHelper.Object,
                mockNotificationHelper.Object);
            mockLearningPathCourseUserAdditionAsyncProcessor = new Mock<LearningPathCourseUserAdditionAsyncProcessor>(new Mock<ILogger<LearningPathCourseUserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockEditCourseHelper.Object);
            mockLearningPathCourseAssignmentAsyncProcessor = new Mock<LearningPathCourseAssignmentAsyncProcessor>(new Mock<ILogger<LearningPathCourseAssignmentAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockLearningPathCourseRemovalAsyncProcessor = new Mock<LearningPathCourseRemovalAsyncProcessor>(new Mock<ILogger<LearningPathCourseRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockUserContentProgressDeletionAsyncProcessor = new Mock<UserContentProgressDeletionAsyncProcessor>(new Mock<ILogger<UserContentProgressDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            learningPathAdminService = new LearningPathAdminServiceInternal(
                mockDataAccessFactory.Object,
                mockGroupService.Object,
                mockOrganizationService.Object,
                mockAsyncOperationOrchestrator.Object,
                mockSecureAccessHelper.Object,
                mockConfigHelper.Object,
                mockMaskingHelper.Object,
                mockLearningPathCourseUserAdditionAsyncProcessor.Object,
                mockLearningPathCourseAssignmentAsyncProcessor.Object,
                mockLearningPathCourseRemovalAsyncProcessor.Object,
                mockUserContentProgressDeletionAsyncProcessor.Object);
        }

        [Fact]
        public void GetLearningPaths_Success_SuperAdmin()
        {
            List<LearningPathLocalizedMetadataResponseEntity> learningPaths = new List<LearningPathLocalizedMetadataResponseEntity>();
            for (int learningPathCount = 1; learningPathCount < 5; learningPathCount++)
            {
                string name = "Learning Path " + learningPathCount;
                LocalizedData lpName = new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = name
                };
                List<LocalizedData> lpNames = new List<LocalizedData>();
                lpNames.Add(lpName);
                string localizedNames = JsonConvert.SerializeObject(lpNames);
                LearningPathLocalizedMetadataResponseEntity learningPath = new LearningPathLocalizedMetadataResponseEntity()
                {
                    Id = learningPathCount,
                    Name = name,
                    LocalizedNames = localizedNames,
                    CertificateStatus = 0,
                    CertificateTemplateId = 1,
                    OrderRestrictionEnabled = false,
                    OrganizationId = TestConstants.DefaultOrganizationId,
                };

                learningPaths.Add(learningPath);
            }

            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockLearningPathDAO.Setup(m => m.GetAllLearningPaths()).Returns(learningPaths as IEnumerable<LearningPathLocalizedMetadataResponseEntity>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);

            var result = learningPathAdminService.GetLearningPaths(TestConstants.SuperAdmin, true);

            Assert.IsType<List<LearningPathMetadataResponseEntity>>(result);
            Assert.Equal(4, result.Count);
            for (int iteration = 1; iteration <= 4; iteration++)
            {
                Assert.Contains(result, item => item.Id == iteration && item.OrganizationId == TestConstants.DefaultOrganizationId);
            }
        }

        [Fact]
        public void GetLearningPaths_Success_LearningPathAdmin()
        {
            List<LearningPathLocalizedMetadataResponseEntity> learningPaths = new List<LearningPathLocalizedMetadataResponseEntity>();
            for (int learningPathCount = 1; learningPathCount < 5; learningPathCount++)
            {
                string name = "Learning Path " + learningPathCount;
                LocalizedData lpName = new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = name
                };
                List<LocalizedData> lpNames = new List<LocalizedData>();
                lpNames.Add(lpName);
                string localizedNames = JsonConvert.SerializeObject(lpNames);
                LearningPathLocalizedMetadataResponseEntity learningPath = new LearningPathLocalizedMetadataResponseEntity()
                {
                    Id = learningPathCount,
                    Name = name,
                    LocalizedDescriptions = localizedNames,
                    CertificateStatus = 0,
                    CertificateTemplateId = 1,
                    OrderRestrictionEnabled = false,
                    OrganizationId = TestConstants.DefaultOrganizationId,
                };

                learningPaths.Add(learningPath);
            }

            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockLearningPathDAO.Setup(m => m.GetAdministrableLearningPaths(It.IsAny<int>())).Returns(learningPaths as IEnumerable<LearningPathLocalizedMetadataResponseEntity>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);

            var result = learningPathAdminService.GetLearningPaths(TestConstants.LearningPathAdmin, false);

            Assert.IsType<List<LearningPathMetadataResponseEntity>>(result);
            Assert.Equal(4, result.Count);
            for (int iteration = 1; iteration <= 4; iteration++)
            {
                Assert.Contains(result, item => item.Id == iteration && item.OrganizationId == TestConstants.DefaultOrganizationId);
            }
        }

        [Fact]
        public void GetLearningPaths_Success_LearningPathAdmin_ForGlobalContent()
        {
            List<LearningPathLocalizedMetadataResponseEntity> learningPaths = new List<LearningPathLocalizedMetadataResponseEntity>();
            List<LearningPathLocalizedMetadataResponseEntity> globalContentLearningPaths = new List<LearningPathLocalizedMetadataResponseEntity>();

            // AdministrableLearningPaths
            for (int learningPathCount = 1; learningPathCount <= 3; learningPathCount++)
            {
                string name_ = string.Concat("Learning Path ", learningPathCount);
                LocalizedData lpName_ = new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = name_
                };
                List<LocalizedData> lpNames_ = new List<LocalizedData>();
                lpNames_.Add(lpName_);
                string localizedNames_ = JsonConvert.SerializeObject(lpNames_);
                LearningPathLocalizedMetadataResponseEntity learningPath = new LearningPathLocalizedMetadataResponseEntity()
                {
                    Id = learningPathCount,
                    Name = name_,
                    LocalizedNames = localizedNames_,
                    CertificateStatus = 0,
                    CertificateTemplateId = 1,
                    OrderRestrictionEnabled = false,
                    OrganizationId = 2,
                    HasEditAccess = true
                };

                learningPaths.Add(learningPath);
            }

            // AdministrableLearningPaths in default org
            string name = string.Concat("Learning Path ", 4);
            LocalizedData lpName = new LocalizedData
            {
                LanguageCode = "en-US",
                Value = name
            };
            List<LocalizedData> lpNames = new List<LocalizedData>();
            lpNames.Add(lpName);
            string localizedNames = JsonConvert.SerializeObject(lpNames);
            learningPaths.Add(
                new LearningPathLocalizedMetadataResponseEntity()
                {
                    Id = 4,
                    Name = name,
                    LocalizedNames = localizedNames,
                    CertificateStatus = 0,
                    CertificateTemplateId = 1,
                    OrderRestrictionEnabled = false,
                    OrganizationId = TestConstants.DefaultOrganizationId,
                    HasEditAccess = true
                });

            // Learning path from Default Org
            for (int learningPathCount = 5; learningPathCount <= 8; learningPathCount++)
            {
                string name_ = string.Concat("Learning Path ", learningPathCount);
                LocalizedData lpName_ = new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = name_
                };
                List<LocalizedData> lpNames_ = new List<LocalizedData>();
                lpNames_.Add(lpName_);
                string localizedNames_ = JsonConvert.SerializeObject(lpNames_);
                LearningPathLocalizedMetadataResponseEntity learningPath = new LearningPathLocalizedMetadataResponseEntity()
                {
                    Id = learningPathCount,
                    Name = name_,
                    LocalizedNames = localizedNames_,
                    CertificateStatus = 0,
                    CertificateTemplateId = 1,
                    OrderRestrictionEnabled = false,
                    OrganizationId = TestConstants.DefaultOrganizationId,
                    HasEditAccess = false
                };

                globalContentLearningPaths.Add(learningPath);
            }

            mockConfigHelper.Setup(mock => mock.GetGlobalContent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.GetMultiOrgDeployment()).Returns(true);
            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);
            mockLearningPathDAO.Setup(m => m.GetAdministrableLearningPaths(It.IsAny<int>())).Returns(learningPaths as IEnumerable<LearningPathLocalizedMetadataResponseEntity>);
            mockLearningPathDAO.Setup(m => m.GetAdministrableLearningPathsForDefaultOrg()).Returns(globalContentLearningPaths as IEnumerable<LearningPathLocalizedMetadataResponseEntity>);

            var result = learningPathAdminService.GetLearningPaths(TestConstants.LearningPathAdmin, false);

            Assert.IsType<List<LearningPathMetadataResponseEntity>>(result);
            Assert.Equal(8, result.Count);

            // AdministrableLearningPaths, has edit access
            for (int iteration = 1; iteration <= 3; iteration++)
            {
                Assert.Contains(result, item => item.Id == iteration && item.OrganizationId == 2);
                Assert.Contains(result, item => item.Id == iteration && item.HasEditAccess == true);
            }

            // AdministrableLearningPaths in default org, has edit access
            Assert.Contains(result, item => item.Id == 4 && item.OrganizationId == TestConstants.DefaultOrganizationId);
            Assert.Contains(result, item => item.Id == 4 && item.HasEditAccess == true);

            // Learning Paths in Default org, and doesnot have edit access
            for (int iteration = 5; iteration <= 8; iteration++)
            {
                Assert.Contains(result, item => item.Id == iteration && item.OrganizationId == TestConstants.DefaultOrganizationId);
                Assert.Contains(result, item => item.Id == iteration && item.HasEditAccess == false);
            }
        }

        [Fact]
        public void GetLearningPathAdministrators_Success_DataValidation()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            List<LearningPathAdministrator> learningPathAdmins = new List<LearningPathAdministrator>()
            {
                new LearningPathAdministrator()
                {
                    Id = 1,
                    Contact = "+91 1048523706",
                    AddedDateTime = DateTime.UtcNow,
                }
            };

            mockLearningPathAdminDAO.Setup(m => m.GetLearningPathAdministrators(It.IsAny<int>(),It.IsAny<string>())).Returns(learningPathAdmins as IEnumerable<LearningPathAdministrator>);
            var result = learningPathAdminService.GetLearningPathAdministrators(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId);

            Assert.IsType<List<LearningPathAdministrator>>(result);
            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
        }

        [Fact]
        public void GetLearningPathAdministratorsV2_Success_DataValidation()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            List<LearningPathAdministrator> learningPathAdmins = new List<LearningPathAdministrator>()
            {
                new LearningPathAdministrator()
                {
                    Id = 1,
                    Contact = "+91 1048523706",
                    AddedDateTime = DateTime.UtcNow,
                    RoleType = "7",
                    RoleName = "Instructor"
                }
            };

            mockLearningPathAdminDAO.Setup(m => m.GetLearningPathAdministrators(It.IsAny<int>(), It.IsAny<string>())).Returns(learningPathAdmins as IEnumerable<LearningPathAdministrator>);
            var result = learningPathAdminService.GetLearningPathAdministrators(TestConstants.LearningPathAdmin, 2);

            Assert.IsType<List<LearningPathAdministrator>>(result);
            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
            Assert.Equal("7", result[0].RoleType);
        }

        [Fact]
        public async Task AddLearningPathAdministrators_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            ContactsDataHolder contactsData = new ContactsDataHolder()
            {
                Contacts = new List<string>()
                {
                    "+91 1048523706"
                }
            };

            await learningPathAdminService.AddLearningPathAdministratorsAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, contactsData);
            mockLearningPathAdminDAO.Verify(m => m.AddLearningPathAdministratorsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<string>>()), Times.Once);
        }

        [Fact]
        public async Task RemoveLearningPathAdministrators_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            ContactsDataHolder contactsData = new ContactsDataHolder()
            {
                Contacts = new List<string>()
                {
                    "+91 1048523706"
                }
            };

            await learningPathAdminService.RemoveLearningPathAdministratorsAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, contactsData);
            mockLearningPathAdminDAO.Verify(m => m.DeleteLearningPathAdministratorsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<string>>()), Times.Once);
        }

        [Fact]
        public void UpdateLearningPathMetadata_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathMetadata learningpathMetaData = new LearningPathMetadata()
            {
                Name = string.Empty,
                CertificateStatus = 0,
                CertificateTemplateId = 1,
                OrderRestrictionEnabled = false,
                OrganizationId = TestConstants.DefaultOrganizationId,
            };

            LearningPathLocalizedMetadata learningpathLocalizedMetaData = new LearningPathLocalizedMetadata()
            {
                Name = learningpathMetaData.Name,
                CertificateStatus = learningpathMetaData.CertificateStatus,
                CertificateTemplateId = learningpathMetaData.CertificateTemplateId,
                OrderRestrictionEnabled = learningpathMetaData.OrderRestrictionEnabled,
                OrganizationId = learningpathMetaData.OrganizationId,
            };

            learningPathAdminService.UpdateLearningPathMetadata(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, learningpathMetaData);
            mockLearningPathDAO.Verify(m => m.UpdateLearningPath(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<LearningPathLocalizedMetadata>()), Times.Once);
        }

        [Fact]
        public void UpdateLearningPathMetadata_Success_ValidateData_OrgId0()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            MlxUser currentUser = TestConstants.LearningPathAdmin;
            LearningPathMetadata learningpathMetaData = new LearningPathMetadata()
            {
                Name = string.Empty,
                CertificateStatus = 0,
                CertificateTemplateId = 1,
                OrderRestrictionEnabled = false,
                OrganizationId = 0,
            };

            LearningPathLocalizedMetadata learningpathLocalizedMetaData = new LearningPathLocalizedMetadata()
            {
                Name = learningpathMetaData.Name,
                CertificateStatus = learningpathMetaData.CertificateStatus,
                CertificateTemplateId = learningpathMetaData.CertificateTemplateId,
                OrderRestrictionEnabled = learningpathMetaData.OrderRestrictionEnabled,
                OrganizationId = learningpathMetaData.OrganizationId,
            };

            learningPathAdminService.UpdateLearningPathMetadata(currentUser, TestConstants.TestLearningPathId, learningpathMetaData);
            mockLearningPathDAO.Verify(m => m.UpdateLearningPath(currentUser.OrganizationId, currentUser.Id, TestConstants.TestLearningPathId, It.Is<LearningPathLocalizedMetadata>(obj => obj.OrganizationId == currentUser.OrganizationId)), Times.Once);
        }

        [Fact]
        public void DeleteLearningPath_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            learningPathAdminService.DeleteLearningPath(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId);
            mockLearningPathDAO.Verify(m => m.DeleteLearningPath(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public void GetLearningPathCourses_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            List<LearningPathCourse> courses = new List<LearningPathCourse>();
            for (int iteration = 1; iteration < 5; iteration++)
            {
                courses.Add(new LearningPathCourse()
                {
                    MappingId = iteration,
                    CourseName = "Course " + iteration,
                    CategoryName = "Category " + iteration,
                    CourseId = iteration,
                    CategoryId = iteration,
                    DisplayOrder = iteration,
                });
            }

            mockLearningPathCourseDAO.Setup(m => m.GetLearningPathCourses(It.IsAny<int>())).Returns(courses as IEnumerable<LearningPathCourse>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            var result = learningPathAdminService.GetLearningPathCourses(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId);

            Assert.IsType<List<LearningPathCourse>>(result);
            Assert.Equal(4, result.Count);
            for (int iteration = 1; iteration < 5; iteration++)
            {
                Assert.Contains(result, item => item.CategoryId == iteration && item.CourseId == iteration);
            }
        }

        [Fact]
        public async Task GetAdministrableLearningPathCourses_Success_SuperAdminAsync()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockGroupAdminDAO = new Mock<IGroupAdmin>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            List<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper> courses = new List<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper>();
            for (int iteration = 1; iteration < 5; iteration++)
            {
                courses.Add(new LearningPathGroupAssignmentResponse.LearningPathCourseWrapper()
                {
                    MappingId = iteration,
                    CourseName = "Course " + iteration,
                    CategoryName = "Category " + iteration,
                    CourseId = iteration,
                    CategoryId = iteration,
                    DisplayOrder = iteration,
                });
            }

            mockLearningPathCourseDAO.Setup(m => m.GetAllLearningPathCourses(It.IsAny<int>(), It.IsAny<int>())).Returns(courses as IEnumerable<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper>);
            mockGroupAdminDAO.Setup(m => m.IsGroupAdmin(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new List<int>() { 1, 2, 3 });
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupAdminInstance(It.IsAny<DatabaseType>())).Returns(mockGroupAdminDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            var result = learningPathAdminService.GetAllAssignableAndAssignedLearningPathsForAGroup(TestConstants.GetDefaultOrganization(), TestConstants.TestGroupId);

            Assert.IsType<LearningPathGroupAssignmentResponse>(result);

            // validate Courses
            Assert.Equal(4, result.Courses.Count);
            for (int iteration = 1; iteration < 5; iteration++)
            {
                Assert.Contains(result.Courses, item => item.CategoryId == iteration && item.CourseId == iteration);
            }

            // Validate Learing Path Identifiers
            for (int iteration = 1; iteration < 3; iteration++)
            {
                Assert.Contains(result.AssignedLearningPathIds, item => item == iteration);
            }
        }

        [Fact]
        public async Task GetAdministrableLearningPathCourses_Success_LPAndGroupAdminAsync()
        {
            MlxUser currentUser = new MlxUser()
            {
                RoleBitmask = 25,
                FirstName = "Jane",
                LastName = "Doe",
                Id = 1,
                EmailAddress = "+91 1048523706",
            };
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockGroupAdminDAO = new Mock<IGroupAdmin>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            List<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper> courses = new List<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper>();
            for (int iteration = 1; iteration < 5; iteration++)
            {
                courses.Add(new LearningPathGroupAssignmentResponse.LearningPathCourseWrapper()
                {
                    MappingId = iteration,
                    CourseName = "Course " + iteration,
                    CategoryName = "Category " + iteration,
                    CourseId = iteration,
                    CategoryId = iteration,
                    DisplayOrder = iteration,
                });
            }

            mockLearningPathCourseDAO.Setup(m => m.GetAllLearningPathCourses(It.IsAny<int>(), It.IsAny<int>())).Returns(courses as IEnumerable<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper>);
            mockGroupAdminDAO.Setup(m => m.IsGroupAdmin(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new List<int>() { 1, 2, 3 });
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupAdminInstance(It.IsAny<DatabaseType>())).Returns(mockGroupAdminDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            var result = learningPathAdminService.GetAllAssignableAndAssignedLearningPathsForAGroup(TestConstants.GetDefaultOrganization(), TestConstants.TestGroupId);

            Assert.IsType<LearningPathGroupAssignmentResponse>(result);

            // validate Courses
            Assert.Equal(4, result.Courses.Count);
            for (int iteration = 1; iteration < 5; iteration++)
            {
                Assert.Contains(result.Courses, item => item.CategoryId == iteration && item.CourseId == iteration);
            }

            // Validate Learing Path Identifiers
            for (int iteration = 1; iteration < 3; iteration++)
            {
                Assert.Contains(result.AssignedLearningPathIds, item => item == iteration);
            }
        }

        [Fact]
        public async Task UpdateLearningPathCourses_Success_OnlyAdditionAsync()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathCourseUpdateRequest updateRequest = new LearningPathCourseUpdateRequest()
            {
                ReorderedCourses = new List<LearningPathCourse>(),
                RemovedCourseIds = new List<int>(),
                AddedCourses = new List<LearningPathCourseBase>()
                {
                    new LearningPathCourseBase()
                    {
                        CourseId = 5,
                        CategoryId = 5,
                        DisplayOrder = 5,
                    },
                    new LearningPathCourseBase()
                    {
                        CourseId = 6,
                        CategoryId = 6,
                        DisplayOrder = 6,
                    }
                },
            };

            mockLearningPathCourseDAO.Setup(m => m.DoesCourseMappingsExist(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);
            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            await learningPathAdminService.UpdateLearningPathCoursesAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, updateRequest);
            mockLearningPathCourseDAO.Verify(m => m.UpsertLearningPathCourses(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<LearningPathCourseBase>>(), It.IsAny<List<int>>(), It.IsAny<List<LearningPathCourse>>()), Times.Once);

            /* TODO: Add check after thread test
            mockLearningPathUserDAO.Verify(m => m.AddCourseMappingForLearningPathUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>()), Times.Once);
            mockGroupService.Verify(m => m.AddCoursesToGroup(It.IsAny<int>(), It.IsAny<List<CoursePriorityDataHolder>>()), Times.Exactly(2));
            mockGroupService.Verify(m => m.RemoveCoursesFromGroup(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(2));
            */
        }

        [Fact]
        public async Task UpdateLearningPathCourses_Success_RemoveAndReorderAsync()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathCourseUpdateRequest updateRequest = new LearningPathCourseUpdateRequest()
            {
                ReorderedCourses = new List<LearningPathCourse>()
                {
                    new LearningPathCourse()
                    {
                        CourseId = 1,
                        CategoryId = 1,
                        DisplayOrder = 1,
                        MappingId = 1,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    },
                    new LearningPathCourse()
                    {
                        CourseId = 2,
                        CategoryId = 2,
                        DisplayOrder = 2,
                        MappingId = 2,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    }
                },
                RemovedCourseIds = new List<int>() { 3, 4 },
                AddedCourses = new List<LearningPathCourseBase>(),
            };

            mockLearningPathCourseDAO.Setup(m => m.DoesCourseMappingsExist(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            await learningPathAdminService.UpdateLearningPathCoursesAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, updateRequest);
            mockLearningPathCourseDAO.Verify(m => m.UpsertLearningPathCourses(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<LearningPathCourseBase>>(), It.IsAny<List<int>>(), It.IsAny<List<LearningPathCourse>>()), Times.Once);

            /* TODO: Add check after thread test
            mockLearningPathUserDAO.Verify(m => m.AddCourseMappingForLearningPathUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>()), Times.Once);
            mockGroupService.Verify(m => m.AddCoursesToGroup(It.IsAny<int>(), It.IsAny<List<CoursePriorityDataHolder>>()), Times.Exactly(2));
            mockGroupService.Verify(m => m.RemoveCoursesFromGroup(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(2));
            */
        }

        [Fact]
        public async Task UpdateLearningPathCourses_Failure_OnlyAddition_MappingAlreadyExists()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathCourseUpdateRequest updateRequest = new LearningPathCourseUpdateRequest()
            {
                ReorderedCourses = new List<LearningPathCourse>(),
                RemovedCourseIds = new List<int>(),
                AddedCourses = new List<LearningPathCourseBase>()
                {
                    new LearningPathCourseBase()
                    {
                        CourseId = 5,
                        CategoryId = 5,
                        DisplayOrder = 5,
                    },
                    new LearningPathCourseBase()
                    {
                        CourseId = 6,
                        CategoryId = 6,
                        DisplayOrder = 6,
                    }
                },
            };

            mockLearningPathCourseDAO.Setup(m => m.DoesCourseMappingsExist(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminService.UpdateLearningPathCoursesAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, updateRequest));
            Assert.Equal(ex.Message, ErrorResource.ErrorLearningPathCourseMappingAlreadyExists);
            Assert.Equal(System.Net.HttpStatusCode.Conflict, ex.HttpStatus);
        }

        [Fact]
        public async Task UpdateLearningPathCourses_Failure_RemoveAndReorder_MappingNotFound()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathCourseUpdateRequest updateRequest = new LearningPathCourseUpdateRequest()
            {
                ReorderedCourses = new List<LearningPathCourse>()
                {
                    new LearningPathCourse()
                    {
                        CourseId = 1,
                        CategoryId = 1,
                        DisplayOrder = 1,
                        MappingId = 1,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    },
                    new LearningPathCourse()
                    {
                        CourseId = 2,
                        CategoryId = 2,
                        DisplayOrder = 2,
                        MappingId = 2,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    }
                },
                RemovedCourseIds = new List<int>() { 3, 4 },
                AddedCourses = new List<LearningPathCourseBase>(),
            };

            mockLearningPathCourseDAO.Setup(m => m.DoesCourseMappingsExist(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);
            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminService.UpdateLearningPathCoursesAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, updateRequest));
            Assert.Equal(ex.Message, ErrorResource.ErrorLearningPathCourseMappingDoesNotExists);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
        }

        [Fact]
        public async Task UpdateLearningPathCourses_Failure_DuplicateDisplayOrder()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            LearningPathCourseUpdateRequest updateRequest = new LearningPathCourseUpdateRequest()
            {
                ReorderedCourses = new List<LearningPathCourse>()
                {
                    new LearningPathCourse()
                    {
                        CourseId = 1,
                        CategoryId = 1,
                        DisplayOrder = 1,
                        MappingId = 1,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    },
                    new LearningPathCourse()
                    {
                        CourseId = 2,
                        CategoryId = 2,
                        DisplayOrder = 1,
                        MappingId = 2,
                        CourseName = "Course 1",
                        CategoryName = "Category 1",
                    }
                },
                RemovedCourseIds = new List<int>() { 3, 4 },
                AddedCourses = new List<LearningPathCourseBase>(),
            };

            mockLearningPathCourseDAO.Setup(m => m.DoesCourseMappingsExist(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminService.UpdateLearningPathCoursesAsync(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, updateRequest));
            Assert.Equal(ex.Message, ErrorResource.ErrorDuplicateDisplayOrder);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
        }

        [Fact]
        public void RemoveLearningPathUsers_Success_ValidateData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            learningPathAdminService.RemoveLearningPathUsers(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, new UserIdDataHolder()
            {
                Ids = new List<int>()
            });
            mockLearningPathUserDAO.Verify(m => m.RemoveLearningPathUsers(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Once);
        }

        [Fact]
        public void GetLearningPathUsers_Success_ValidateAllUsersData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            List<User> users = new List<User>();
            for (int iteration = 1; iteration < 5; iteration++)
            {
                users.Add(new User()
                {
                    Id = iteration,
                    FirstName = "First " + iteration,
                    LastName = "Last " + iteration,
                    EmailAddress = TestConstants.TestEmail1,
                });
            }

            mockLearningPathUserDAO.Setup(m => m.GetUsersCountInLearningPath(It.IsAny<int>())).Returns(3);
            mockLearningPathUserDAO.Setup(m => m.GetLearningPathUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(users as IEnumerable<User>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);

            var result = learningPathAdminService.GetLearningPathUsers(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, null, TestConstants.TestSkipPage, TestConstants.TestPageSize);

            Assert.IsType<UsersModel>(result);
            Assert.Equal(3, result.TotalUsers);
            Assert.Equal(4, result.Users.Count);

            for (int iteration = 1; iteration < 5; iteration++)
            {
                Assert.Contains(result.Users, item => item.Id == iteration && item.EmailAddress == TestConstants.TestEmail1);
            }
        }

        [Fact]
        public void GetLearningPathUsers_Success_ValidateSearchUsersData()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            List<User> users = new List<User>();
            for (int iteration = 1; iteration < 5; iteration++)
            {
                users.Add(new User()
                {
                    Id = iteration,
                    FirstName = "First " + iteration,
                    LastName = "Last " + iteration,
                    EmailAddress = TestConstants.TestEmail1,
                });
            }

            mockLearningPathUserDAO.Setup(m => m.GetUsersCountInLearningPath(It.IsAny<int>())).Returns(3);
            mockLearningPathUserDAO.Setup(m => m.SearchLearningPathUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(users as IEnumerable<User>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);

            var result = learningPathAdminService.GetLearningPathUsers(TestConstants.LearningPathAdmin, TestConstants.TestLearningPathId, TestConstants.TestUserSearchTerm, TestConstants.TestSkipPage, TestConstants.TestPageSize);

            Assert.IsType<UsersModel>(result);
            Assert.Equal(3, result.TotalUsers);
            Assert.Equal(4, result.Users.Count);

            for (int iteration = 1; iteration < 5; iteration++)
            {
                Assert.Contains(result.Users, item => item.Id == iteration && item.EmailAddress == TestConstants.TestEmail1);
            }
        }

        [Fact]
        public void AddLearningPath_Success_ValidData()
        {
            var currentUser = new MlxUser { Id = 2, RoleBitmask = 9 };
            var learningPathMetadata = new LearningPathMetadata { OrganizationId = 1 };

            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);

            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);

            var result = learningPathAdminService.AddLearningPath(currentUser, learningPathMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockLearningPathDAO.Verify(m => m.AddLearningPath(1, 2, It.IsAny<LearningPathLocalizedMetadata>()), Times.Once);
        }

        [Fact]
        public void AddLearningPath_Success_ValidData_OrgId0()
        {
            var currentUser = new MlxUser { Id = 2, RoleBitmask = 9, OrganizationId = 2 };
            var learningPathMetadata = new LearningPathMetadata { OrganizationId = 0 };

            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);

            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);

            var result = learningPathAdminService.AddLearningPath(currentUser, learningPathMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockLearningPathDAO.Verify(m => m.AddLearningPath(currentUser.OrganizationId, currentUser.Id, It.Is<LearningPathLocalizedMetadata>(obj => obj.OrganizationId == currentUser.OrganizationId)), Times.Once);
        }

        [Fact]
        public async Task GetLearingPathGroups_Success()
        {
            // setup
            int learningPathId = 1;
            var expected = new List<GroupInfo> { new GroupInfo { GroupId = 1, GroupName = "G" } };
            var mockLearningPathDAO = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);
            mockLearningPathDAO.Setup(dao => dao.GetLearningPathGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            // test method
            var actual = await learningPathAdminService.GetLearningPathGroupsAsync(learningPathId);

            // asserts
            Assert.IsType<List<GroupInfo>>(actual);
            mockDataAccessFactory.Verify(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
            mockLearningPathDAO.Verify(m => m.GetLearningPathGroupsAsync(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForLearningPath_Success_HappyFlowAsync()
        {
            HomeModelLocalized homeModel = TestConstants.PrepareHomeModelLocalized();
            OrganizationDTO defaultOrg = TestConstants.GetDefaultOrganization();

            Mock<IOrganizationConfig> mockIOrganizationConfig = new Mock<IOrganizationConfig>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();

            LearningPath lp = new LearningPath() { OrgId = 1 };
            var mockLPDao = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(Mock => Mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPDao.Object);
            mockLPDao.Setup(mock => mock.GetLearningPathByIdAsync(1)).ReturnsAsync(lp);
            mockOrganizationService.Setup(mock => mock.FindOrganizationById(1)).Returns(defaultOrg);

            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(mockIOrganizationConfig.Object);
            mockIOrganizationConfig.Setup(mock => mock.IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Disabled);

            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(defaultOrg, true)).ReturnsAsync(homeModel);

            var result = await learningPathAdminService.GetCategoriesAndCoursesAsync(1, "en-US");

            // Assert
            Assert.IsType<HomeModel>(result);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForLearningPath_AsAdministrator_SuccessAsync()
        {
            HomeModelLocalized homeModel = TestConstants.PrepareHomeModelLocalized();
            OrganizationDTO defaultOrg = TestConstants.GetDefaultOrganization();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);

            LearningPath lp = new LearningPath() { OrgId = 1 };
            var mockLPDao = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(Mock => Mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPDao.Object);
            mockLPDao.Setup(mock => mock.GetLearningPathByIdAsync(1)).ReturnsAsync(lp);
            mockOrganizationService.Setup(mock => mock.FindOrganizationById(1)).Returns(defaultOrg);
            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(defaultOrg, true)).ReturnsAsync(homeModel);

            var result = await learningPathAdminService.GetCategoriesAndCoursesAsync(1, "en-US");

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(2, result.Offers.Count);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForLearningPath_AsInstructor_SuccessAsync()
        {
            HomeModelLocalized homeModel = TestConstants.PrepareHomeModelLocalized();
            OrganizationDTO defaultOrg = TestConstants.GetDefaultOrganization();

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);

            LearningPath lp = new LearningPath() { OrgId = 1 };
            var mockLPDao = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(Mock => Mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPDao.Object);
            mockLPDao.Setup(mock => mock.GetLearningPathByIdAsync(1)).ReturnsAsync(lp);
            mockOrganizationService.Setup(mock => mock.FindOrganizationById(1)).Returns(defaultOrg);

            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(defaultOrg, true)).ReturnsAsync(homeModel);

            var result = await learningPathAdminService.GetCategoriesAndCoursesAsync(1, "en-US");

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(2, result.Offers.Count);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForLearningPath_AsLearningPathAdmin_SuccessAsync()
        {
            HomeModelLocalized homeModel = TestConstants.PrepareHomeModelLocalized();
            OrganizationDTO defaultOrg = TestConstants.GetDefaultOrganization();

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);

            LearningPath lp = new LearningPath() { OrgId = 1 };
            var mockLPDao = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(Mock => Mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPDao.Object);
            mockLPDao.Setup(mock => mock.GetLearningPathByIdAsync(1)).ReturnsAsync(lp);
            mockOrganizationService.Setup(mock => mock.FindOrganizationById(1)).Returns(defaultOrg);

            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(defaultOrg, true)).ReturnsAsync(homeModel);

            var result = await learningPathAdminService.GetCategoriesAndCoursesAsync(1, "en-US");

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(2, result.Offers.Count);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForLearningPath_WhenGlobalContentEnabled_SuccessAsync()
        {
            var defaultHomeModel = TestConstants.DefaultOrgHomeModel();
            var homeModel = TestConstants.PrepareHomeModelLocalized();
            var defaultOrg = TestConstants.GetDefaultOrganization();
            var testOrg = TestConstants.GetTestOrganization();

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();

            LearningPath lp = new LearningPath() { OrgId = 1 };
            var mockLPDao = new Mock<ILearningPath>();
            mockDataAccessFactory.Setup(Mock => Mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPDao.Object);
            mockLPDao.Setup(mock => mock.GetLearningPathByIdAsync(1)).ReturnsAsync(lp);
            mockOrganizationService.Setup(mock => mock.FindOrganizationById(1)).Returns(testOrg);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);

            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(testOrg, true)).ReturnsAsync(homeModel);
            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(It.Is<OrganizationDTO>(o => o.Id == TestConstants.DefaultOrganizationId), true)).ReturnsAsync(defaultHomeModel);

            mockConfigHelper.Setup(mock => mock.GetMultiOrgDeployment()).Returns(true);
            mockConfigHelper.Setup(mock => mock.GetGlobalContent()).Returns(true);

            var result = await learningPathAdminService.GetCategoriesAndCoursesAsync(1, "en-US");

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(3, result.Offers.Count);
            Assert.Equal(4, result.CourseItems.Count);
        }

        [Fact]
        public void GetNextPageLink_Success_ValidateAllUsersData()
        {
            var result = learningPathAdminService.GetNextPageLink(10, 1, 5, TestConstants.TestUserSearchTerm);
            Assert.Contains(TestConstants.TestUserSearchTerm, result);
        }

        [Fact]
        public async Task UpdateUserAssignmentForCourses_Success()
        {
            var mockLearningPathDAO = new Mock<ILearningPath>();
            var mockLearningPathAdminDAO = new Mock<ILearningPathAdmin>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockGroupDAO = new Mock<IGroup>();
            MockLearningPathAdminExistance(mockLearningPathDAO, mockLearningPathAdminDAO);

            mockLearningPathGroupDAO.Setup(m => m.GetGroupsForLearningPath(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockGroupDAO.Setup(m => m.GetAssignedCourses(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            int learningPathId = 1;
            var addingCourseIds = new List<int>();
            for (int i = 1; i <= 5; i++)
            {
                addingCourseIds.Add(i);
            }

            var deleteCourseIds = new List<int>();
            for (int i = 5; i >= 1; i--)
            {
                addingCourseIds.Add(i);
            }

            await learningPathAdminService.UpdateUserAssignmentForCoursesAsync(TestConstants.TestOrganization.Id, TestConstants.LearningPathAdmin, learningPathId, addingCourseIds, deleteCourseIds);
        }

        private void MockLearningPathAdminExistance(Mock<ILearningPath> mockLearningPathDAO, Mock<ILearningPathAdmin> mockLearningPathAdminDAO, bool isLearningPathAdmin = true)
        {
            mockDataAccessFactory.Setup(m => m.GetLearningPathInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathAdminInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathAdminDAO.Object);
            mockLearningPathDAO.Setup(m => m.DoesExistLearningPath(It.IsAny<int>())).Returns(true);
            mockLearningPathAdminDAO.Setup(m => m.IsLearningPathAdmin(It.IsAny<int>(), It.IsAny<int>())).Returns(isLearningPathAdmin);
        }
    }
}
