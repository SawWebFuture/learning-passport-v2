// ***********************************************************************************
// <copyright file="PhoneLoginHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Xunit;

    public class PhoneLoginHelperTests
    {
        private readonly PhoneLoginHelper phoneLoginHelper;

        private readonly Mock<HTTPRequestHelper> httpRequestHelper;

        public PhoneLoginHelperTests()
        {
            httpRequestHelper = new Mock<HTTPRequestHelper>();
            httpRequestHelper.Setup(r => r.PostRequestAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>())).Returns(Task.FromResult<string>("{ \"clientId\":\"TestClientId\", \"clientSecret\":\"TestClientSecret\" }"));
            phoneLoginHelper = new PhoneLoginHelper(httpRequestHelper.Object);
        }

        [Fact]
        public async Task InvalidPhoneBaseEndpointReturnsException()
        {
            IConfiguration configuration = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            configuration["idp:PhoneBaseEndpoint"] = string.Empty;
            configuration["WebsiteAddress"] = "test";

            var ex = await Assert.ThrowsAsync<SangamException>(async () => await phoneLoginHelper.CreateClientAsync(configuration));

            Assert.Equal(ErrorResource.ErrorPhoneClientCreationInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorPhoneClientCreationInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public async Task InvalidWebsiteAddressReturnsException()
        {
            IConfiguration configuration = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            configuration["idp:PhoneBaseEndpoint"] = "test";
            configuration["WebsiteAddress"] = string.Empty;

            var ex = await Assert.ThrowsAsync<SangamException>(async () => await phoneLoginHelper.CreateClientAsync(configuration));

            Assert.Equal(ErrorResource.ErrorPhoneClientCreationInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorPhoneClientCreationInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public async Task ValidValuesDoNotReturnSangamException()
        {
            IConfiguration configuration = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            configuration["idp:PhoneBaseEndpoint"] = "test";
            configuration["WebsiteAddress"] = "test";

            Assert.Equal(("TestClientId", "TestClientSecret"), await phoneLoginHelper.CreateClientAsync(configuration));
        }
    }
}
