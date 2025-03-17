// ***********************************************************************************
// <copyright file="CategoryServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Net.Sockets;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;

    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for CategoryServiceInternal class.
    /// </summary>
    public class CategoryServiceInternalTests
    {
        private readonly CategoryServiceInternal categoryServiceInternal;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<IEditCourseServiceInternal> mockIEditCourseService;

        private readonly Mock<ContentExchangeHelper> mockContentExchangeHelper;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly Mock<MsLearnContentImportService> mockImportServiceMsLearn;

        private readonly Mock<MsDigitalContentImportService> mockImportServiceMsDigitalContent;

        private readonly Mock<UpdateCategoryOrganizationAsyncProcessor> mockUpdateCategoryOrganizationAsyncProcessor;

        public CategoryServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();

            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);
            var mockFileExtensionContentTypeProvider = new Mock<FileExtensionContentTypeProvider>();

            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);

            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            var mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);
            var mockScormHelper = new Mock<ScormHelper>();

            mockContentExchangeHelper = new Mock<ContentExchangeHelper>(mockBlobStore.Object, mockCommonImageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockScormHelper.Object, mockCloudStorageHelper.Object);
            mockIEditCourseService = new Mock<IEditCourseServiceInternal>();
            mockImportServiceMsLearn = new Mock<MsLearnContentImportService>(mockDataAccessFactory.Object, mockIEditCourseService.Object);
            mockImportServiceMsDigitalContent = new Mock<MsDigitalContentImportService>(mockContentExchangeHelper.Object, mockIEditCourseService.Object, mockDataAccessFactory.Object);
            mockUpdateCategoryOrganizationAsyncProcessor = new Mock<UpdateCategoryOrganizationAsyncProcessor>(new Mock<ILogger<UpdateCategoryOrganizationAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            categoryServiceInternal = new CategoryServiceInternal(
                new Mock<ILogger<CategoryServiceInternal>>().Object,
                mockIEditCourseService.Object,
                mockDataAccessFactory.Object,
                mockCloudStorageHelper.Object,
                mockContentExchangeHelper.Object,
                mockMaskingHelper.Object,
                mockImportServiceMsLearn.Object,
                mockImportServiceMsDigitalContent.Object,
                mockAsyncOrchestrator.Object,
                mockUpdateCategoryOrganizationAsyncProcessor.Object);
        }

        [Fact]
        public void AddCategory_Success_ValidData_OrgId0()
        {
            var categoryMetadata = new CategoryMetadata
            {
                CategoryName = "SampleCategoryName",
                LogoUrl = "SampleLogoUrl",
                OrganizationId = TestConstants.SuperAdmin.OrganizationId
            };

            var mockCategoryDAO = new Mock<ICategory>();
            mockDataAccessFactory.Setup(m => m.GetCategoryInstance()).Returns(mockCategoryDAO.Object);
            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);

            var result = categoryServiceInternal.AddCategory(TestConstants.SuperAdmin, categoryMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockCategoryDAO.Verify(m => m.AddCategory(TestConstants.SuperAdmin, It.Is<CategoryLocalizedMetadata>(obj => obj.OrganizationId == TestConstants.SuperAdmin.OrganizationId)), Times.Once);
        }

        [Fact]
        public void AddCategory_Success_ValidData()
        {
            var categoryMetadata = new CategoryMetadata
            {
                CategoryName = "SampleCategoryName",
                LogoUrl = "SampleLogoUrl",
                OrganizationId = 1
            };

            var mockCategoryDAO = new Mock<ICategory>();
            mockDataAccessFactory.Setup(m => m.GetCategoryInstance()).Returns(mockCategoryDAO.Object);
            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);

            var result = categoryServiceInternal.AddCategory(TestConstants.SuperAdmin, categoryMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockCategoryDAO.Verify(m => m.AddCategory(TestConstants.SuperAdmin, It.IsAny<CategoryLocalizedMetadata>()));
        }

        [Fact]
        public void AddCategoryV2_Success_ValidData()
        {
            LocalizedData localizedName = new LocalizedData { LanguageCode = "en-US", Value = "SampleCategoryName" };
            List<LocalizedData> localizedNamesList = new List<LocalizedData>();
            localizedNamesList.Add(localizedName);

            var categoryMetadata = new CategoryLocalizedUIMetadata
            {
                CategoryNames = localizedNamesList,
                DefaultLanguageCode = "en-US",
                LogoUrl = "SampleLogoUrl",
                OrganizationId = 1
            };

            var mockCategoryDAO = new Mock<ICategory>();
            mockDataAccessFactory.Setup(m => m.GetCategoryInstance()).Returns(mockCategoryDAO.Object);
            Mock<IOrganizationConfig> mockIOrganizationConfig = new Mock<IOrganizationConfig>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(mockIOrganizationConfig.Object);

            var result = categoryServiceInternal.AddCategoryV2(TestConstants.SuperAdmin, categoryMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockCategoryDAO.Verify(m => m.AddCategory(TestConstants.SuperAdmin, It.IsAny<CategoryLocalizedMetadata>()));
        }

        [Fact]
        public void AddCategoryV2_Success_ValidData_OrgId0()
        {
            LocalizedData localizedName = new LocalizedData { LanguageCode = "en-US", Value = "SampleCategoryName" };
            List<LocalizedData> localizedNamesList = new List<LocalizedData>();
            localizedNamesList.Add(localizedName);

            var categoryUIMetadata = new CategoryLocalizedUIMetadata
            {
                CategoryNames = localizedNamesList,
                DefaultLanguageCode = "en-US",
                LogoUrl = "SampleLogoUrl",
                OrganizationId = TestConstants.SuperAdmin.OrganizationId
            };

            var mockCategoryDAO = new Mock<ICategory>();
            mockDataAccessFactory.Setup(m => m.GetCategoryInstance()).Returns(mockCategoryDAO.Object);

            var result = categoryServiceInternal.AddCategoryV2(TestConstants.SuperAdmin, categoryUIMetadata);

            // assertions
            Assert.IsType<int>(result);
            mockCategoryDAO.Verify(m => m.AddCategory(TestConstants.SuperAdmin, It.Is<CategoryLocalizedMetadata>(obj => obj.OrganizationId == TestConstants.SuperAdmin.OrganizationId)));
        }

        [Fact]
        public void UpdateCategory_Success_ValidData()
        {
            var mockCategoryMetadata = new Mock<CategoryMetadata>();
            int categoryId = 1;
            int userId = 1;
            var mockCategoryInstance = new Mock<ICategory>();
            mockDataAccessFactory.Setup(k => k.GetCategoryInstance()).Returns(mockCategoryInstance.Object);
            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            Mock<IOrganization> mockIOrganization = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationInstance()).Returns(mockIOrganization.Object);
            categoryServiceInternal.UpdateCategory(categoryId, userId, mockCategoryMetadata.Object);

            // Assert
            mockCategoryInstance.Verify(mock => mock.UpdateCategory(categoryId, userId, It.IsAny<CategoryLocalizedMetadata>()));
        }

        [Fact]
        public void UpdateCategoryV2_Success_ValidData()
        {
            var mockCategoryMetadata = new Mock<CategoryLocalizedUIMetadata>();
            int categoryId = 1;
            int userId = 1;
            var mockCategoryInstance = new Mock<ICategory>();
            mockDataAccessFactory.Setup(k => k.GetCategoryInstance()).Returns(mockCategoryInstance.Object);
            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            Mock<IOrganizationConfig> mockIOrganizationConfig = new Mock<IOrganizationConfig>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(mockIOrganizationConfig.Object);
            categoryServiceInternal.UpdateCategoryV2(categoryId, userId, mockCategoryMetadata.Object);

            // Assert
            mockCategoryInstance.Verify(mock => mock.UpdateCategory(categoryId, userId, It.IsAny<CategoryLocalizedMetadata>()));
        }

        [Fact]
        public void DeleteCategory_Success_WhenValidInput()
        {
            int categoryId = 1;
            int userId = 1;
            var mockCategoryInstance = new Mock<ICategory>();
            var mockLessonInstance = new Mock<ILesson>();
            mockDataAccessFactory.Setup(k => k.GetLessonInstance()).Returns(mockLessonInstance.Object);
            mockDataAccessFactory.Setup(k => k.GetCategoryInstance()).Returns(mockCategoryInstance.Object);
            mockLessonInstance.Setup(m => m.GetPublishedLessonsInCategory(categoryId)).Returns(new List<int>() { 1, 2 });
            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            categoryServiceInternal.DeleteCategory(categoryId, userId);

            // Assertions
            mockCategoryInstance.Verify(mock => mock.DeleteCategory(categoryId, userId));
        }

        [Fact]
        public void AddCategoryAdmins_Success_ForValidAdminContacts()
        {
            string contact1 = "+911234567890";
            string contact2 = "+911234567899";

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            categoryServiceInternal.AddCategoryAdmins(1, new List<string>() { contact1, contact2 }, 1);

            // verify
            mockDataAccessFactory.Verify(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
            mockOfferAdmin.Verify(mock => mock.AddCategoryAdmin(It.IsAny<string>(), 1, 1), Times.Exactly(2));
        }

        [Fact]
        public void RemoveCategoryAdmins_Success_ForValidAdminContacts()
        {
            string contact1 = "+911234567890";
            string contact2 = "+911234567899";

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            categoryServiceInternal.RemoveCategoryAdmins(1, new List<string>() { contact1, contact2 }, 1);

            // verify
            mockDataAccessFactory.Verify(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
            mockOfferAdmin.Verify(mock => mock.RemoveCategoryAdmin(It.IsAny<string>(), 1, 1), Times.Exactly(2));
        }

        [Fact]
        public void AddCourse_Success_ForParentCourseCreation()
        {
            int categoryId = 1;
            int userId = 10;
            var courseId = 11;
            var courseMetadata = GetCourseMetadata();

            // mock setup
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(mock => mock.AddCourse(categoryId, userId, courseMetadata)).Returns(courseId);

            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            categoryServiceInternal.AddCourse(categoryId, userId, courseMetadata);

            // verify interactions
            mockCourse.Verify(mc => mc.AddCourse(categoryId, userId, courseMetadata), Times.Once);
        }

        [Fact]
        public void AddCourse_Throws_IfInputParentCourseIsChildCourse()
        {
            int categoryId = 1;
            int userId = 10;
            var parentCourseId = 10;
            var courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = parentCourseId;

            var parentCourse = GetCourse(parentCourseId);
            parentCourse.CourseRegistrationFlow = 2;
            parentCourse.ParentCourseId = 12; // not a parent course.

            // mock setup
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(mock => mock.Get(parentCourseId)).Returns(parentCourse);
            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            var ex = Assert.Throws<HttpException>(() => categoryServiceInternal.AddCourse(categoryId, userId, courseMetadata));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "parentCourseId"), ex.Message);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);

            // verify interactions
            mockCourse.Verify(mc => mc.AddCourse(categoryId, userId, courseMetadata), Times.Never);
        }

        [Fact]
        public void AddCourse_Throws_IfInputParentCourseProvidedNotInDB()
        {
            int categoryId = 1;
            int userId = 10;
            var parentCourseId = 10;
            var courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = parentCourseId;

            // mock setup
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(mock => mock.Get(parentCourseId)).Returns((Microsoft.Learning.Mlx.Models.CourseDTO)null);
            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            var ex = Assert.Throws<HttpException>(() => categoryServiceInternal.AddCourse(categoryId, userId, courseMetadata));
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "ParentCourseId"), ex.Message);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);

            // verify interactions
            mockCourse.Verify(mc => mc.AddCourse(categoryId, userId, courseMetadata), Times.Never);
        }

        [Fact]
        public void AddCourse_Throws_IfInputParentCourseIsAutoEnrolled()
        {
            int categoryId = 1;
            int userId = 10;
            var parentCourseId = 10;
            var courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = parentCourseId;

            var parentCourse = GetCourse(parentCourseId);
            parentCourse.CourseRegistrationFlow = 1; // auto enrolled course.

            // mock setup
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(mock => mock.Get(parentCourseId)).Returns(parentCourse);
            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            // assertions
            var ex = Assert.Throws<HttpException>(() => categoryServiceInternal.AddCourse(categoryId, userId, courseMetadata));
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "ParentCourseId"), ex.Message);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);

            // verify interactions
            mockCourse.Verify(mc => mc.AddCourse(categoryId, userId, courseMetadata), Times.Never);
        }

        [Fact]
        public void AddCourse_CreatesChildCourseWithMetadataOfParentCourse()
        {
            int categoryId = 1;
            int userId = 10;
            var parentCourseId = 10;
            var courseId = 11;
            var courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = 10;

            var parentCourse = GetCourse(parentCourseId);

            // mock setup
            CourseMetadata actualMetada = null;
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(mock => mock.Get(parentCourseId)).Returns(parentCourse);
            mockCourse.Setup(mock => mock.AddCourse(categoryId, userId, It.IsAny<CourseMetadata>())).
                Callback<int, int, CourseMetadata>((a, b, r) => actualMetada = r).Returns(courseId);

            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            categoryServiceInternal.AddCourse(categoryId, userId, courseMetadata);

            // Assert 
            Assert.Equal((LearningFlowType)parentCourse.LearningFlowType, actualMetada.LearningFlowType);
            Assert.Equal(parentCourse.RegCode, actualMetada.RegCode);
            Assert.Equal(parentCourse.OrgId, actualMetada.OrganizationId);
            Assert.Equal(parentCourse.FeedbackFormURL, actualMetada.FeedbackFormUrl);

            // verify interactions
            mockCourse.Verify(mc => mc.AddCourse(categoryId, userId, It.IsAny<CourseMetadata>()), Times.Once);
        }

        [Fact]
        public async Task BootstrapCourses_ThrowsAggregateExceptions_IfAnyCourseFails()
        {
            int courseId = 3;
            string courseImg1 = "courseImg1";
            string courseImg2 = "courseImg2";
            var courseBulk1 = new CourseBulk() { ImgUrl = courseImg1, ParentCourseId = 0, ContentLanguage = "en-US", CourseName = string.Empty };
            var courseBulk2 = new CourseBulk() { ImgUrl = courseImg2, ParentCourseId = 0, ContentLanguage = "en-US", CourseName = string.Empty };

            CategoryBulk categoryBulk = new CategoryBulk();
            categoryBulk.Courses.Add(courseBulk1);
            categoryBulk.Courses.Add(courseBulk2);

            // mocks required for AddCourse call.
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(k => k.AddCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CourseMetadata>())).Returns(courseId);
            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            var mockContentUrls = new Mock<ContentUrls>();

            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(courseImg1, string.Empty, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SourceType>(), It.IsAny<bool>())).ReturnsAsync(mockContentUrls.Object);
            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(courseImg2, string.Empty, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SourceType>(), It.IsAny<bool>())).Throws(new SocketException());

            var ex = await Assert.ThrowsAsync<AggregateException>(() => categoryServiceInternal.AddUpdateCoursesAsync(1, 1, categoryBulk));

            // verify interactions.
            mockIEditCourseService.Verify(mock => mock.AddUpdateLessonsAsync(courseId, 1, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk1.ToJsonString()), It.IsAny<int>(), It.IsAny<bool>()), Times.Once());
            mockIEditCourseService.Verify(mock => mock.AddUpdateKCsAsync(courseId, 1, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk1.ToJsonString()), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task BootstrapCourses_Success_IfAllCoursesEditSucceeds()
        {
            int courseId1 = 3;
            int courseId2 = 4;

            var courseBulk1 = new CourseBulk() { ParentCourseId = 0, ContentLanguage = "en-US", CourseName = string.Empty };
            var courseBulk2 = new CourseBulk() { ParentCourseId = 0, ContentLanguage = "en-US", CourseName = string.Empty };
            CategoryBulk categoryBulk = new CategoryBulk();
            categoryBulk.Courses.Add(courseBulk1);
            categoryBulk.Courses.Add(courseBulk2);

            // mocks required for AddCourse call.
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(k => k.AddCourse(It.IsAny<int>(), It.IsAny<int>(), courseBulk1)).Returns(courseId1);
            mockCourse.Setup(k => k.AddCourse(It.IsAny<int>(), It.IsAny<int>(), courseBulk2)).Returns(courseId2);

            var mockOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOfferAdmin.Object);
            mockOfferAdmin.Setup(mock => mock.CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockContentUrls = new Mock<ContentUrls>();
            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SourceType>(), It.IsAny<bool>()))
                .ReturnsAsync(mockContentUrls.Object);

            int userId = 1;
            await categoryServiceInternal.AddUpdateCoursesAsync(1, userId, categoryBulk);

            // verify all course edit interactions completed.
            mockIEditCourseService.Verify(mock => mock.AddUpdateLessonsAsync(courseId1, userId, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk1.ToJsonString()), It.IsAny<int>(), It.IsAny<bool>()), Times.Once());
            mockIEditCourseService.Verify(mock => mock.AddUpdateKCsAsync(courseId1, userId, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk1.ToJsonString()), It.IsAny<int>()), Times.Once());
            mockIEditCourseService.Verify(mock => mock.AddUpdateLessonsAsync(courseId2, userId, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk2.ToJsonString()), It.IsAny<int>(), It.IsAny<bool>()), Times.Once());
            mockIEditCourseService.Verify(mock => mock.AddUpdateKCsAsync(courseId2, userId, It.Is<CourseBulk>(course => course.ToJsonString() == courseBulk2.ToJsonString()), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public void GetCategoryAdmins_Success()
        {
            int userId = 10;
            int organizationId = TestConstants.DefaultOrganizationId;

            // mock setup
            mockDataAccessFactory.Setup(m => m.GetCategoryInstance().GetCategoryAdmins(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new CategoryOfferEntity());

            // verify interactions
            categoryServiceInternal.GetCategoryAdmins(userId, 1, 1, organizationId);
            mockDataAccessFactory.Verify(m => m.GetCategoryInstance().GetCategoryAdmins(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        private Microsoft.Learning.Mlx.Models.CourseDTO GetCourse(int courseId)
        {
            return new Microsoft.Learning.Mlx.Models.CourseDTO
            {
                CourseID = courseId,
                ParentCourseId = courseId,
                CourseRegistrationFlow = 2,
                CertificateStatus = 0,
                CourseName = "DB Course",
                FeedbackFormURL = "feedback form",
                LearningFlowType = 1,
                RegCode = "RegCode",
                OrgId = 2
            };
        }

        private CourseMetadata GetCourseMetadata()
        {
            return new CourseMetadata
            {
                ContentLanguage = "en-US",
                ParentCourseId = 0,
                CourseName = "Course Name",
                CourseDesc = "Course Desc",
                CourseRegistrationFlow = CourseRegistrationFlow.AdminManaged,
                CertificateStatus = CertificateStatus.NotApplicable,
                OrganizationId = TestConstants.DefaultOrganizationId,
            };
        }
    }
}
