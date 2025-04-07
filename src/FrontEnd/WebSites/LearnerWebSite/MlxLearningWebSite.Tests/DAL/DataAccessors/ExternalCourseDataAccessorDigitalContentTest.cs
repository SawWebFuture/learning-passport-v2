// <copyright file="ExternalCourseDataAccessorDigitalContentTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;

    public class ExternalCourseDataAccessorDigitalContentTest
    {
        private readonly Mock<ExternalContentStorageTableContext> externalContentStorageTableContextMock;

        private readonly Mock<IExternalCourseContentCache> externalCourseCacheMock;

        private readonly int contentProviderId;

        private readonly IExternalCourse externalCourse;

        public ExternalCourseDataAccessorDigitalContentTest()
        {
            Mock<Uri> mockURI = new Mock<Uri>("https://microsoft.com");
            StorageUri storageUri = new StorageUri(mockURI.Object);
            Mock<CloudTableClient> mockCloudTableClient = new Mock<CloudTableClient>(storageUri, null);
            this.externalContentStorageTableContextMock = new Mock<ExternalContentStorageTableContext>(mockCloudTableClient.Object);
            this.externalCourseCacheMock = new Mock<IExternalCourseContentCache>();
            this.contentProviderId = 2;

            externalCourse = new ExternalCourseDataAccessorDigitalContent(new Mock<ILogger<ExternalCourseDataAccessorDigitalContent>>().Object, externalContentStorageTableContextMock.Object, externalCourseCacheMock.Object);
        }
        
        [Fact]
        public async Task GetExternalCoursesAsync_WhenNoCacheAsync()
        {
            // Arrange
            externalCourseCacheMock.Setup(x => x.Get(contentProviderId)).Returns(null as List<ExternalContentCourseModel>);
            externalContentStorageTableContextMock.Setup(x => x.GetContentCoursesByProviderId(contentProviderId)).Returns(GetExternalContentCourseModels());
            externalCourseCacheMock.Setup(x => x.Set(It.IsAny<List<ExternalContentCourseModel>>(), contentProviderId)).Verifiable();
            int pageSize = 3;
            int skip = 0;

            // Act
            ExternalDigitalContentPaginatedResponse result = await externalCourse.GetExternalCoursesAsync(contentProviderId, pageSize, skip);

            // Assert
            externalCourseCacheMock.Verify(x => x.Get(contentProviderId), Times.Once);
            externalContentStorageTableContextMock.Verify(x => x.GetContentCoursesByProviderId(contentProviderId), Times.Once);
            externalCourseCacheMock.Verify(x => x.Set(It.IsAny<List<ExternalContentCourseModel>>(), contentProviderId), Times.Once);
            Assert.Equal(3, result.totalCourses);
        }

        [Fact]
        public async Task GetExternalCoursesAsync_WhenCacheAsync()
        {   
            // Arrange
            externalCourseCacheMock.Setup(x => x.Get(contentProviderId)).Returns(GetExternalContentCourseModels);

            // Act
            ExternalDigitalContentPaginatedResponse result = await externalCourse.GetExternalCoursesAsync(contentProviderId, 3, 0);

            // Assert
            externalCourseCacheMock.Verify(x => x.Get(contentProviderId), Times.Once);
            externalContentStorageTableContextMock.Verify(x => x.GetContentCoursesByProviderId(contentProviderId), Times.Never);
            externalCourseCacheMock.Verify(x => x.Set(It.IsAny<List<ExternalContentCourseModel>>(), contentProviderId), Times.Never);
            Assert.Equal(3, result.totalCourses);
        }

        [Fact]
        public async Task SearchExternalCoursesAsync_SuccessAsync()
        {
            // Arrange
            externalCourseCacheMock.Setup(x => x.Get(contentProviderId)).Returns(GetExternalContentCourseModels);

            // Act
            ExternalDigitalContentPaginatedResponse result = await externalCourse.SearchExternalCoursesAsync(contentProviderId, "course 1", 3, 0);

            // Assert
            externalCourseCacheMock.Verify(x => x.Get(contentProviderId), Times.Once);
            externalContentStorageTableContextMock.Verify(x => x.GetContentCoursesByProviderId(contentProviderId), Times.Never);
            externalCourseCacheMock.Verify(x => x.Set(It.IsAny<List<ExternalContentCourseModel>>(), contentProviderId), Times.Never);
            Assert.Equal(1, result.totalCourses);
        }

        private List<ExternalContentCourseModel> GetExternalContentCourseModels()
        {
            List<ExternalContentCourseModel> externalCourse = new List<ExternalContentCourseModel>();
            externalCourse.Add(GetExternalContentCourseModel("Sample course 1"));
            externalCourse.Add(GetExternalContentCourseModel("Sample course 2"));
            externalCourse.Add(GetExternalContentCourseModel("Sample course 3"));
            return externalCourse;
        }

        private ExternalContentCourseModel GetExternalContentCourseModel(string courseName)
        {
            ExternalContentCourseModel externalContentCourseModel = new ExternalContentCourseModel();
            externalContentCourseModel.ContentProviderId = (int)ImportContentType.MsDigitalContent;
            externalContentCourseModel.CourseDescription = "Description of the course.";
            externalContentCourseModel.CourseName = courseName;
            externalContentCourseModel.CourseURL = "https://mslearn.com/samplecourseURL";
            externalContentCourseModel.CourseDuration = 100;
            return externalContentCourseModel;
        }
    }
}
