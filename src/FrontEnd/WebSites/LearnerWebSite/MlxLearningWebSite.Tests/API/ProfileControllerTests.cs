// ***********************************************************************************
// <copyright file="ProfileControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.API
{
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
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Net.Http.Headers;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="ProfileController"/> class.
    /// </summary>
    public class ProfileControllerTests
    {
        /// <summary>
        /// Instance of ProfileController.
        /// </summary>
        private readonly ProfileController profileController;

        /// <summary>
        /// Mock instance of ProfileServiceInternal.
        /// </summary>
        private readonly Mock<IProfileServiceInternal> mockProfileServiceInternal;

        /// <summary>
        /// Mock instance of ProfileService.
        /// </summary>
        private readonly Mock<IProfileService> mockProfileService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<CommonImageHelper> mockCommonImageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public ProfileControllerTests()
        {
            mockProfileServiceInternal = new Mock<IProfileServiceInternal>();
            mockProfileService = new Mock<IProfileService>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);

            profileController = new ProfileController(new Mock<ILogger<ProfileController>>().Object, mockProfileServiceInternal.Object, mockProfileService.Object, mockAuthorizationManager.Object, mockCommonImageHelper.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            profileController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetUserProfileV2Async_ForbiddenProfile_Failure()
        {
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanAccessUserProfile(2, TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await profileController.GetUserProfileV2Async(1, 2, 10));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on userId having value 2", ex.Message);
            mockProfileService.Verify(m => m.GetUserProfileAsync(1, 2, TestConstants.SuperAdmin, true, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetUserProfileV2Async_ValidProfile_Success()
        {
            var models = new List<ProfileField>();
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanAccessUserProfile(2, TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask)).Returns(true);
            mockProfileService.Setup(m => m.GetUserProfileAsync(1, 2, TestConstants.SuperAdmin, true, It.IsAny<string>())).ReturnsAsync(models);
            var result = (ObjectResult)(await profileController.GetUserProfileV2Async(1, 2, 10));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(models, result.Value);
            mockProfileService.Verify(m => m.GetUserProfileAsync(1, 2, TestConstants.SuperAdmin, true, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserProfileV2Async_ForbiddenProfile_Failure()
        {
            var profileFieldData = new List<UiProfileField>();
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanAccessUserProfile(2, TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await profileController.UpdateUserProfileV2Async(1, 2, profileFieldData, 10));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on userId having value 2", ex.Message);
            mockProfileService.Verify(m => m.UpdateUserProfileAsync(1, It.IsAny<string>(), 2, It.IsAny<List<ProfileField>>(), TestConstants.SuperAdmin, true), Times.Never);
        }


        [Fact]
        public async Task UpdateUserProfileV2Async_ValidProfile_Success()
        {
            var profileFieldData = new List<UiProfileField>();
            var models = new List<ProfileField>();
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            profileController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-Us";
            mockAuthorizationManager.Setup(m => m.CanAccessUserProfile(2, TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask)).Returns(true);
            mockProfileService.Setup(m => m.UpdateUserProfileAsync(1, It.IsAny<string>(), 2, It.IsAny<List<ProfileField>>(), TestConstants.SuperAdmin, true)).ReturnsAsync(models);
            var result = (ObjectResult)(await profileController.UpdateUserProfileV2Async(1, 2, profileFieldData, 10));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
        }

        [Fact]
        public async Task SearchCustomProfileFieldsOptionsAsync_InvalidSearchTerm_Failure()
        {
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await profileController.SearchCustomProfileFieldsOptionsAsync(1, 2, string.Empty, 10));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "searchTerm"), ex.Message);
            mockProfileService.Verify(m => m.SearchSelectTypeProfileFieldOptionsAsync(1, 1, It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SearchCustomProfileFieldsOptionsAsync_ValidData_Success()
        {
            var models = new List<string>();
            profileController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            profileController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-Us";

            mockProfileService.Setup(m => m.SearchSelectTypeProfileFieldOptionsAsync(1, 1, It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(models);
            var result = (ObjectResult)(await profileController.SearchCustomProfileFieldsOptionsAsync(1, 1, "abc", 10));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(models, result.Value);
        }
    }
}
