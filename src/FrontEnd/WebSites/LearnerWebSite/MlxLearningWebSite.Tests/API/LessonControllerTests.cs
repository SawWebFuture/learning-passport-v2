// <copyright file="LessonControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.API
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Net.Http.Headers;
    using Moq;
    
    using Xunit;
    
    using static System.Net.Mime.MediaTypeNames;

    /// <summary>
    /// Unit tests for lesson controller <see cref="LessonController"/>
    /// </summary>
    public class LessonControllerTests
    {
        private const string MediaContentKey = "9Qz2aGTkyBYH5ytkNB/OQQ==";

        private readonly LessonController lessonController;

        private readonly Mock<ILessonServiceInternal> mockLessonService;

        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonControllerTests"/> class.
        /// </summary>
        public LessonControllerTests()
        {
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);

            mockLessonService = new Mock<ILessonServiceInternal>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            lessonController = new LessonController(
                new Mock<ILogger<LessonController>>().Object,
                mockLessonService.Object,
                mockSecureAccessHelper.Object,
                mockAuthorizationManager.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Request.Headers[HeaderNames.Authorization] = string.Empty;
            lessonController.ControllerContext.HttpContext = defaultContext;
        }

        [Fact]
        public void GetValidBlobUrlV1_Success()
        {
            string blobUrl = "https://dummyUrl.com";
            BlobLink blobLink = new(blobUrl);
            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(blobUrl, false)).Returns(blobUrl);
            var result = (JsonResult)lessonController.GetValidBlobUrlV1(1, blobLink);

            Assert.IsType<JsonResult>(result);
            var blobLinkResponse = (BlobLink)(result.Value);
            Assert.Equal(blobLinkResponse.BlobUrl, blobUrl);
        }

        [Fact]
        public void GetValidBlobUrlV1_InvalidBlobUrl_Failure()
        {
            BlobLink blobLink = new(string.Empty);
            var ex = Assert.Throws<HttpException>(() => lessonController.GetValidBlobUrlV1(1, blobLink));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The BlobUrl attribute provided in request body is invalid or unprocessable.", ex.Message);
            mockSecureAccessHelper.Verify(m => m.GetBlobSasUri(It.IsAny<string>(), false), Times.Never);
        }

        [Fact]
        public async Task GetForumsV1Async_Forbidden_Failure()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => lessonController.GetForumsV1Async(lessonId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(lessonId), lessonId), ex.Message);
            mockLessonService.Verify(m => m.GetLessonForumsAsync(TestConstants.SuperAdmin.Id, lessonId), Times.Never);
        }

        [Fact]
        public async Task GetForumsV1Async_Success()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            var expected = new List<ForumPost>() { new ForumPost() { Id = "1" } };
            mockLessonService.Setup(m => m.GetLessonForumsAsync(TestConstants.SuperAdmin.Id, lessonId)).ReturnsAsync(expected);
            var res = (ObjectResult)await lessonController.GetForumsV1Async(lessonId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task SubmitForumPostV1Async_EmptyMessage_Failure()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;

            var ex = await Assert.ThrowsAsync<HttpException>(() => lessonController.SubmitForumPostV1Async(lessonId, new ForumComment()));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorForumMessageInvalid, ex.Message);
            mockLessonService.Verify(m => m.SubmitLessonForumPostAsync(It.IsAny<ForumComment>(), TestConstants.SuperAdmin, lessonId), Times.Never);
        }

        [Fact]
        public async Task SubmitForumPostV1Async_BigMessage_Failure()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(() => lessonController.SubmitForumPostV1Async(lessonId, new ForumComment() { PostMessage = CommonHelper.GenerateRandomString(2001) }));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorForumPostLengthTooLarge, Constants.MaxForumPostLength), ex.Message);
            mockLessonService.Verify(m => m.SubmitLessonForumPostAsync(It.IsAny<ForumComment>(), TestConstants.SuperAdmin, lessonId), Times.Never);
        }

        [Fact]
        public async Task SubmitForumPostV1Async_Forbidden_Failure()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => lessonController.SubmitForumPostV1Async(lessonId, new ForumComment() { PostMessage = CommonHelper.GenerateRandomString(200) }));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(lessonId), lessonId), ex.Message);
            mockLessonService.Verify(m => m.SubmitLessonForumPostAsync(It.IsAny<ForumComment>(), TestConstants.SuperAdmin, lessonId), Times.Never);
        }

        [Fact]
        public async Task SubmitForumPostV1Async_Success()
        {
            var lessonId = 1;
            lessonController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            var expected = new ForumPost() { AuthorId = 1 };
            mockLessonService.Setup(m => m.SubmitLessonForumPostAsync(It.IsAny<ForumComment>(), TestConstants.SuperAdmin, lessonId)).ReturnsAsync(expected);

            var res = (ObjectResult)await lessonController.SubmitForumPostV1Async(lessonId, new ForumComment() { PostMessage = CommonHelper.GenerateRandomString(200) });

            Assert.Equal(expected, res.Value);
        }
    }
}
