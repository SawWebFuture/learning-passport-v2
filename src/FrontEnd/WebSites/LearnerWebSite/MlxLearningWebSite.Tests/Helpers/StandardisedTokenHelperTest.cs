// ***********************************************************************************
// <copyright file="StandardisedTokenHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Xunit;

    public class StandardisedTokenHelperTest
    {
        private readonly StandardisedTokenHelper standardisedTokenHelper;

        private readonly Mock<VideoCertificateHelper> videoCertificateHelper;

        private readonly Mock<VideoCertificateRetrievalHelper> mockVideoCertificateRetrievalHelper;

        public StandardisedTokenHelperTest()
        {
            Mock<IDataAccessFactory> dataAccessFactoryMock = new Mock<IDataAccessFactory>();
            mockVideoCertificateRetrievalHelper = new Mock<VideoCertificateRetrievalHelper>(new Mock<ILogger<VideoCertificateRetrievalHelper>>().Object);
            videoCertificateHelper = new Mock<VideoCertificateHelper>(dataAccessFactoryMock.Object, mockVideoCertificateRetrievalHelper.Object);
            standardisedTokenHelper = new StandardisedTokenHelper(new Mock<ILogger<StandardisedTokenHelper>>().Object, videoCertificateHelper.Object);
            Secrets.SetCertificateThumbprint("dummy thumbprint");
        }

        [Fact]
        public async Task CreateToken_InvokesKeyVault_IfCourseKeyMissing()
        {
            // setup mock
            string mockedResult = "resultToken";
            videoCertificateHelper.Setup(v => v.SignUsingKeyVaultAsync(It.IsAny<string>())).Returns(Task.FromResult(mockedResult));

            int courseId = 1;
            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow);

            // verify
            videoCertificateHelper.Verify(mock => mock.SignUsingKeyVaultAsync(It.IsAny<string>()), Times.Once());
        }

        [Fact]
        public async Task CreateToken_ReusesCachedResult_IfTokenNotExpired()
        {
            // setup mock
            string mockedResult = "resultToken";
            videoCertificateHelper.Setup(v => v.SignUsingKeyVaultAsync(It.IsAny<string>())).Returns(Task.FromResult(mockedResult));

            int courseId = 2;
            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow);

            // second call with the same key
            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow);

            // verify
            videoCertificateHelper.Verify(mock => mock.SignUsingKeyVaultAsync(It.IsAny<string>()), Times.Once());
        }

        [Fact]
        public async Task CreateToken_FetchesFromKeyVault_IfTokenExpired()
        {
            // setup mock
            string mockedResult = "resultToken";
            videoCertificateHelper.Setup(v => v.SignUsingKeyVaultAsync(It.IsAny<string>())).Returns(Task.FromResult(mockedResult));

            int courseId = 3;
            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow.AddSeconds(-1 * Constants.SASTokenExpiryDuration));

            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow);

            int courseId2 = 4;

            // this will create token with a epoch little less than TokenExpiryDuration - MediaTokenExpiryBuffer, which should trigger a token refresh.
            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId2, DateTime.UtcNow.AddSeconds((-1 * Constants.SASTokenExpiryDuration) + Constants.MediaTokenExpiryBuffer - 60));

            await standardisedTokenHelper.CreateTokenWithCourseIdClaimAsync(courseId2, DateTime.UtcNow);

            // verify key-vault sign api invoked twice.
            videoCertificateHelper.Verify(mock => mock.SignUsingKeyVaultAsync(It.IsAny<string>()), Times.Exactly(4));
        }
    }
}
