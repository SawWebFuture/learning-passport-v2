// <copyright file="ExternalContentServiceTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for ExternalContentServiceTests class.
    /// </summary>
    public class ExternalContentServiceTests
    {
        private readonly Mock<ExternalContentStorageTableContext> mockExternalContentStorageTableContext;

        private readonly Mock<ExternalCourseDataAccessorMSLearn> mockExternalCourseDataAccessorMSLearn;

        private readonly Mock<ExternalCourseDataAccessorDigitalContent> mockExternalCourseDataAccessorDigitalContent;

        private readonly Mock<ExternalContentMsLearnAPIContext> mockExternalContentMsLearnAPIContext;
        
        private readonly Mock<IExternalCourseContentCache> externalCourseCacheMock;

        private readonly ExternalContentService externalContentService;

        public ExternalContentServiceTests()
        {
            Mock<Uri> mockURI = new Mock<Uri>("https://microsoft.com");
            StorageUri storageUri = new StorageUri(mockURI.Object);
            
            // Mock<StorageCredentials> mockStorageCredentials = new Mock<StorageCredentials>();
            Mock<CloudTableClient> mockCloudTableClient = new Mock<CloudTableClient>(storageUri, null); 
            this.mockExternalContentMsLearnAPIContext = new Mock<ExternalContentMsLearnAPIContext>();
            this.externalCourseCacheMock = new Mock<IExternalCourseContentCache>();
            this.mockExternalContentStorageTableContext = new Mock<ExternalContentStorageTableContext>(mockCloudTableClient.Object);
            this.mockExternalCourseDataAccessorDigitalContent = new Mock<ExternalCourseDataAccessorDigitalContent>(new Mock<ILogger<ExternalCourseDataAccessorDigitalContent>>().Object, mockExternalContentStorageTableContext.Object, externalCourseCacheMock.Object);
            this.mockExternalCourseDataAccessorMSLearn = new Mock<ExternalCourseDataAccessorMSLearn>(new Mock<ILogger<ExternalCourseDataAccessorMSLearn>>().Object, mockExternalContentMsLearnAPIContext.Object, externalCourseCacheMock.Object);
            externalContentService = new ExternalContentService(mockExternalContentStorageTableContext.Object, mockExternalCourseDataAccessorMSLearn.Object, mockExternalCourseDataAccessorDigitalContent.Object);
        }

        [Fact]
        public async Task GetExternalContentProvidersAsync_Success_MSDigitalContentSuccessAsync()
        {
            int contentProviderId = 2; // MsDigitalContent
            int pageSize = 1;
            int skip = 0;

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = GetExternalDigitalContentPaginatedResponse(contentProviderId);
            this.mockExternalCourseDataAccessorDigitalContent.Setup(mock => mock.GetExternalCoursesAsync(contentProviderId, pageSize, skip)).ReturnsAsync(externalDigitalContentPaginatedResponse);

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponseActual = await externalContentService.GetExternalContentProvidersAsync(contentProviderId, pageSize, skip);

            Assert.Equal(externalDigitalContentPaginatedResponse.courseList.Count, externalDigitalContentPaginatedResponseActual.courseList.Count);
            Assert.Equal(contentProviderId, externalDigitalContentPaginatedResponseActual.courseList[0].ContentProviderId);
            mockExternalCourseDataAccessorMSLearn.Verify(mock => mock.GetExternalCoursesAsync(contentProviderId, pageSize, skip), Times.Never);
        }

        [Fact]
        public async Task GetExternalContentProvidersAsync_Success_MSLearnContentSuccessAsync()
        {
            int contentProviderId = 1; // Mslearn
            int pageSize = 1;
            int skip = 0;

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = GetExternalDigitalContentPaginatedResponse(contentProviderId);
            this.mockExternalCourseDataAccessorMSLearn.Setup(mock => mock.GetExternalCoursesAsync(contentProviderId, pageSize, skip)).ReturnsAsync(externalDigitalContentPaginatedResponse);

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponseActual = await externalContentService.GetExternalContentProvidersAsync(contentProviderId, pageSize, skip);

            Assert.Equal(externalDigitalContentPaginatedResponse.courseList.Count, externalDigitalContentPaginatedResponseActual.courseList.Count);
            Assert.Equal(contentProviderId, externalDigitalContentPaginatedResponseActual.courseList[0].ContentProviderId);
            mockExternalCourseDataAccessorDigitalContent.Verify(mock => mock.GetExternalCoursesAsync(contentProviderId, pageSize, skip), Times.Never);
        }
        
        [Fact]
        public async Task SearchExternalContentProvidersAsync_Success_MSDigitalContentSuccessAsync()
        {
            int contentProviderId = 2; // MsDigitalContent
            int pageSize = 1;
            int skip = 0;
            string searchTerm = "course";

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = GetExternalDigitalContentPaginatedResponse(contentProviderId);
            this.mockExternalCourseDataAccessorDigitalContent.Setup(mock => mock.SearchExternalCoursesAsync(contentProviderId, searchTerm, pageSize, skip)).ReturnsAsync(externalDigitalContentPaginatedResponse);

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponseActual = await externalContentService.SearchExternalContentProvidersAsync(searchTerm, contentProviderId, pageSize, skip);

            Assert.Equal(externalDigitalContentPaginatedResponse.courseList.Count, externalDigitalContentPaginatedResponseActual.courseList.Count);
            Assert.Equal(contentProviderId, externalDigitalContentPaginatedResponseActual.courseList[0].ContentProviderId);
            mockExternalCourseDataAccessorDigitalContent.Verify(mock => mock.SearchExternalCoursesAsync(contentProviderId, searchTerm, pageSize, skip), Times.Once);
        }
        
        [Fact]
        public async Task SearchExternalContentProvidersAsync_Success_MSLearnContentSuccessAsync()
        {
            int contentProviderId = 1; // Mslearn
            int pageSize = 1;
            int skip = 0;
            string searchTerm = "course";

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = GetExternalDigitalContentPaginatedResponse(contentProviderId);
            this.mockExternalCourseDataAccessorMSLearn.Setup(mock => mock.SearchExternalCoursesAsync(contentProviderId, searchTerm, pageSize, skip)).ReturnsAsync(externalDigitalContentPaginatedResponse);

            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponseActual = await externalContentService.SearchExternalContentProvidersAsync(searchTerm, contentProviderId, pageSize, skip);

            Assert.Equal(externalDigitalContentPaginatedResponse.courseList.Count, externalDigitalContentPaginatedResponseActual.courseList.Count);
            Assert.Equal(contentProviderId, externalDigitalContentPaginatedResponseActual.courseList[0].ContentProviderId);
            mockExternalCourseDataAccessorMSLearn.Verify(mock => mock.SearchExternalCoursesAsync(contentProviderId, searchTerm, pageSize, skip), Times.Once);
        }

        private ExternalDigitalContentPaginatedResponse GetExternalDigitalContentPaginatedResponse(int contentProviderId)
        {
            ExternalDigitalContentPaginatedResponse externalDigitalContentPaginatedResponse = new ExternalDigitalContentPaginatedResponse();
            externalDigitalContentPaginatedResponse.courseList = new List<ExternalContentCourseModel>();
            ExternalContentCourseModel externalContentCourseModel = new ExternalContentCourseModel();
            externalContentCourseModel.ContentProviderId = contentProviderId;
            externalContentCourseModel.CourseDescription = "Description of the course.";
            externalContentCourseModel.CourseName = "Sample course 1";
            externalContentCourseModel.CourseURL = "https://mslearn.com/samplecourseURL";
            externalContentCourseModel.CourseDuration = 100;
            externalDigitalContentPaginatedResponse.courseList.Add(externalContentCourseModel);
            externalDigitalContentPaginatedResponse.totalCourses = 1;
            return externalDigitalContentPaginatedResponse;
        }
    }
}
