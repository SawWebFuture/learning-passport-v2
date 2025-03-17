// ***********************************************************************
// <copyright file="MSITokenValidatorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Auth.ServiceAuthentication
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Security.Cryptography;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication;
    using Xunit;

    public class MSITokenValidatorTests
    {
        private IConfiguration config;

        private RsaSecurityKey RSAKey;

        private JwtSecurityTokenHandler jwtTokenHandler;

        private TokenValidationParameters tokenValidationParameters;

        private MSITokenValidator msiTokenValidator;

        public MSITokenValidatorTests()
        {
            config = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            config["ServiceObjectIds"] = AuthTestConstants.ValidObjectId;
            config["ServiceAuthIssuer"] = AuthTestConstants.ValidIssuer;

            jwtTokenHandler = new JwtSecurityTokenHandler();

            RSAKey = new RsaSecurityKey(RSA.Create());
            RSAKey.KeyId = Guid.NewGuid().ToString();

            tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true,
                ValidAudience = AuthTestConstants.ValidAudience,
                ValidateIssuer = true,
                ValidIssuer = AuthTestConstants.ValidIssuer,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                IssuerSigningKey = RSAKey
            };

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);
            msiTokenValidator = new MSITokenValidator(serviceAuthHelper);
        }

        [Fact]
        public void ValidTokenReturnsPrincipal()
        {
            JwtSecurityToken securityToken = new JwtSecurityToken(
                AuthTestConstants.ValidIssuer,
                AuthTestConstants.ValidAudience,
                new List<Claim>() { new Claim(ClaimTypes.NameIdentifier, AuthTestConstants.ValidObjectId) },
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                new SigningCredentials(RSAKey, SecurityAlgorithms.RsaSha256Signature));

            string token = jwtTokenHandler.WriteToken(securityToken);

            Assert.IsType<ClaimsPrincipal>(msiTokenValidator.ValidateToken(token, tokenValidationParameters, out SecurityToken secToken));
        }

        [Fact]
        public void InvalidObjectIdThrowsException()
        {
            JwtSecurityToken securityToken = new JwtSecurityToken(
                AuthTestConstants.ValidIssuer,
                AuthTestConstants.ValidAudience,
                new List<Claim>() { new Claim(ClaimTypes.NameIdentifier, string.Concat(AuthTestConstants.ValidObjectId, "test")) },
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                new SigningCredentials(RSAKey, SecurityAlgorithms.RsaSha256Signature));

            string token = jwtTokenHandler.WriteToken(securityToken);

            var ex = Assert.Throws<SecurityTokenException>(() => msiTokenValidator.ValidateToken(token, tokenValidationParameters, out SecurityToken secToken));

            Assert.Equal("Unable to validate service object ID", ex.Message);
        }
    }
}
