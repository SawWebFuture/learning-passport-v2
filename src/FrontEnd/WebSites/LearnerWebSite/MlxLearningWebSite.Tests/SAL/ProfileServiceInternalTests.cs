// <copyright file="ProfileServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.API;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;

    using Moq;

    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="ProfileServiceInternal"/> class.
    /// </summary>
    public class ProfileServiceInternalTests
    {
        private readonly ProfileServiceInternal profileService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<CommonImageHelper> mockCommonImageHelper;

        public ProfileServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockAPIAccessFactory = new Mock<APIAccessFactory>(mockDataAccessFactory.Object);
            mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);

            profileService = new ProfileServiceInternal(
                mockDataAccessFactory.Object,
                mockAPIAccessFactory.Object,
                mockCommonImageHelper.Object,
                mockSecureAccessHelper.Object);
        }

        [Fact]
        public async Task UpdateProfilePicture_ValidPicture_Success()
        {
            //// mock
            IFormFile file = new FormFile(new MemoryStream(Encoding.UTF8.GetBytes("This is a dummy file")), 0, 100, "Data", "dummy.pdf")
            {
                Headers = new HeaderDictionary()
            };
            file.Headers.Add("Content-Type", "text/plain");
            var mockUserDAO = new Mock<IUser>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            //// setup
            mockUserDAO.Setup(m => m.Get(It.IsAny<int>())).Returns(TestConstants.TestLearner);
            mockCommonImageHelper.Setup(m => m.IsValidPictureForUpload(It.IsAny<IFormFile>())).Returns(true);
            mockCommonImageHelper.Setup(m => m.CompressImageAndUpload(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Returns("profile pic url");
            mockUserDAO.Setup(m => m.Update(It.IsAny<MlxUser>())).Returns(true);

            //// verify
            profileService.UpdateProfilePicture(currentLoggedInUser, file);
            mockUserDAO.Verify(m => m.Update(currentLoggedInUser), Times.Once);
        }
    }
}
