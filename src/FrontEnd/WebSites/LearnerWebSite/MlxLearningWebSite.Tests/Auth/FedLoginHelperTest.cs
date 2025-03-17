// <copyright file="FedLoginHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Security.Claims;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;

    public class FedLoginHelperTest
    {
        private readonly FedLoginHelper fedLoginHelper;

        private readonly Mock<HttpContext> currentHttpContextMock;

        private readonly Dictionary<string, string> claimMappings;

        public FedLoginHelperTest()
        {
            currentHttpContextMock = new Mock<HttpContext>();
            claimMappings = IdpConstants.AzureADB2CClaimMappings;
            fedLoginHelper = new FedLoginHelper(new Mock<ILogger>().Object, currentHttpContextMock.Object, AuthenticationIdentity.Email);
        }

        [Fact]
        public void ClaimContainsUserName()
        {
            List<Claim> claims = PrepareClaimsWithUserName();
            FederatedUser federatedUser = fedLoginHelper.PrepareFedUser(claims);

            Assert.Equal("user001", federatedUser.Email);
        }

        [Fact]
        public void ClaimContainsOnlyEmail()
        {
            List<Claim> claims = PrepareClaimsWithEmail();
            FederatedUser federatedUser = fedLoginHelper.PrepareFedUser(claims);

            Assert.Equal("user@microsoft.com", federatedUser.Email);
        }

        [Fact]
        public void ClaimDoesNotContainsEmailOrUserName()
        {
            List<Claim> claims = PrepareClaimsWithOnlyId();
            FederatedUser federatedUser = fedLoginHelper.PrepareFedUser(claims);

            Assert.Equal("a5cfb584-bded-400c-8a0e-d95f921dfa49", federatedUser.Email);
        }

        [Fact]
        public void ClaimDoesNotContainsEmailOrUserNameOrId()
        {
            List<Claim> claims = PrepareClaims();
            var ex = Assert.Throws<IdentityConfigurationException>(() => fedLoginHelper.PrepareFedUser(claims));

            Assert.Equal("Contact identifier cannot be null and it is required element", ex.Message);
            Assert.Equal("PrepareFedUser", ex.Method);
            Assert.Equal("Email", ex.ConfigElement);
            Assert.Equal(10001, ex.MessageID);
        }

        [Fact]
        public void SelectPhoneNumberInMultiAuthWhenRequestFromPhoneAuth()
        {
            string phoneNumber = "+91 1048523706";
            string email = "testuser@testdomain.com";
            List<Claim> claims = PrepareClaims();
            claims.Add(new Claim(claimMappings[IdpConstants.IdentityProvider], ConfigHelper.PhoneAuthenticationIdpEndpoint));
            claims.Add(new Claim(claimMappings[IdpConstants.Name], phoneNumber));
            claims.Add(new Claim(claimMappings[IdpConstants.Email], email));

            FederatedUser federatedUser = fedLoginHelper.PrepareFedUser(claims);

            Assert.Equal(phoneNumber, federatedUser.Email);
        }

        private List<Claim> PrepareClaimsWithUserName()
        {
            List<Claim> claims = PrepareClaimsWithEmail();
            claims.Add(new Claim("username", "user001"));
            return claims;
        }

        private List<Claim> PrepareClaimsWithEmail()
        {
            List<Claim> claims = PrepareClaimsWithOnlyId();
            claims.Add(new Claim("emails", "user@microsoft.com"));
            return claims;
        }

        private List<Claim> PrepareClaimsWithOnlyId()
        {
            List<Claim> claims = PrepareClaims();
            claims.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", "a5cfb584-bded-400c-8a0e-d95f921dfa49"));
            return claims;
        }

        private List<Claim> PrepareClaims()
        {
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("auth_time", DateTime.UtcNow.ToLongTimeString()));
            return claims;
        }
    }
}
