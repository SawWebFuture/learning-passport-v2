// ***********************************************************************************
// <copyright file="SearchServiceInternalTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Azure.Storage.Blobs;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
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
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for EdgeDeviceServiceInternal class
    /// </summary>
    public class SearchServiceInternalTest
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly SearchServiceInternal searchServiceInternal;

        /// <summary>
        /// Instance of CourseDataProvider class.
        /// </summary>
        private readonly Mock<CourseDataProvider> mockCourseDataProvider;

        public SearchServiceInternalTest()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockICBlobSAS = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockICBlobSAS.Object);
            mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            searchServiceInternal = new SearchServiceInternal(mockDataAccessFactory.Object, mockCourseDataProvider.Object, mockSecureAccessHelper.Object);
        }

        [Fact]
        public async Task SearchCoursesAndLessons_Success_ValidData()
        {
            var mockUserDao = new Mock<IUser>();
            var mockCourseDao = new Mock<ICourse>();
            var mockILesson = new Mock<ILesson>();
            var listspSearchCourses_Result = new List<spSearchCourses_Result>(); 
            var listspSearchLessons_Result = new List<spSearchLessons_Result>();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            
            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);
            mockDataAccessFactory.Setup(m => m.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDao.Object);
            mockCourseDao.Setup(m => m.SearchCourses(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchCourses_Result);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.SearchLessons(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchLessons_Result);

            searchServiceInternal.SearchCoursesAndLessons(TestConstants.TestUserSearchTerm, -1);
            mockDataAccessFactory.Verify(m => m.GetCourseInstance(It.IsAny<int?>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetLessonInstance(), Times.Once);
            mockCourseDao.Verify(m => m.SearchCourses(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
            mockILesson.Verify(m => m.SearchLessons(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task SearchFromCKBIndex_Success_ValidData()
        {
            int userId = 2;
            var defaultContext = new DefaultHttpContext();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var mockUserDao = new Mock<IUser>();
            var mockCourseDao = new Mock<ICourse>();
            var mockILesson = new Mock<ILesson>();
            var mockICourseUser = new Mock<ICourseUser>();
            var listspSearchCourses_Result = new List<spSearchCourses_Result>();
            var listspSearchLessons_Result = new List<spSearchLessons_Result>();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);
            mockDataAccessFactory.Setup(m => m.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDao.Object);
            mockCourseDao.Setup(m => m.SearchCourses(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchCourses_Result);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.SearchLessons(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchLessons_Result);
            mockCourseDao.Setup(m => m.GetAutoEnrollPublishedCourseIds()).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockCourseDao.Setup(m => m.GetAdminManagedPublishedCourseIds()).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);
            mockDataAccessFactory.Setup(m => m.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockICourseUser.Object);
            mockICourseUser.Setup(m => m.GetCourseIdsForUser(It.IsAny<int>())).Returns(new List<int>() { 1, 2 } as IEnumerable<int>);

            var result = searchServiceInternal.SearchFromCKBIndex(TestConstants.TestUserSearchTerm, userId);
            mockDataAccessFactory.Verify(m => m.GetCourseInstance(It.IsAny<int?>()), Times.Once);
        }

        [Fact]
        public async Task SearchLessons_Success_ValidData()
        {
            var defaultContext = new DefaultHttpContext();
            var mockUserDao = new Mock<IUser>();
            var mockILesson = new Mock<ILesson>();
            var listspSearchLessons_Result = new List<spSearchLessons_Result>();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);           
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.SearchLessons(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchLessons_Result);

            searchServiceInternal.SearchLessons(TestConstants.TestUserSearchTerm, -1);
            mockDataAccessFactory.Verify(m => m.GetLessonInstance(), Times.Once);
            mockILesson.Verify(m => m.SearchLessons(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task SearchCourses_Success_ValidData()
        {
            var defaultContext = new DefaultHttpContext();
            var mockUserDao = new Mock<IUser>();
            var mockCourseDao = new Mock<ICourse>();
            var listspSearchCourses_Result = new List<spSearchCourses_Result>();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);
            mockDataAccessFactory.Setup(m => m.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDao.Object);
            mockCourseDao.Setup(m => m.SearchCourses(It.IsAny<string>(), It.IsAny<int>())).Returns(listspSearchCourses_Result);

            searchServiceInternal.SearchCourses(TestConstants.TestUserSearchTerm, -1);
            mockDataAccessFactory.Verify(m => m.GetCourseInstance(It.IsAny<int?>()), Times.Once);
            mockCourseDao.Verify(m => m.SearchCourses(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task TransformSearchResponse_Success_ValidData()
        {
            var searchResults = new SearchResults();

            var courseEntity = new CourseEntity();
            courseEntity.ProductId = 1;
            courseEntity.CourseName = TestConstants.Course1.CourseName;
            courseEntity.CourseDescription = TestConstants.Course1.Description;
            courseEntity.CompletionPercentage = (ulong)TestConstants.Course1.CompletionPercentage.Value;
            courseEntity.CourseItemCount = (int)TestConstants.Course1.CompletionPercentage.Value;

            var courseEntityList = new List<CourseEntity>();
            courseEntityList.Add(courseEntity);

            var lessonSearchModel = new LessonSearchModel();
            lessonSearchModel.CourseId = TestConstants.Course1.CourseID;
            lessonSearchModel.Description = TestConstants.Course1.Description;
            lessonSearchModel.ThumbnailUrl = TestConstants.Course1.CourseIconFileURL;

            var lessonSearchModelList = new List<LessonSearchModel>();
            lessonSearchModelList.Add(lessonSearchModel);

            searchResults.Courses = courseEntityList;
            searchResults.Lessons = lessonSearchModelList;

            var result = searchServiceInternal.TransformSearchResponse(searchResults);
            Assert.Equal(result.CourseSearchResults.Results[0].CourseName, TestConstants.Course1.CourseName);
            Assert.Equal(result.CourseSearchResults.Results[0].CourseDescription, TestConstants.Course1.Description);
            Assert.Equal(result.LessonSearchResults.Results[0].CourseId, TestConstants.Course1.CourseID.ToString());
        }
    }
}
