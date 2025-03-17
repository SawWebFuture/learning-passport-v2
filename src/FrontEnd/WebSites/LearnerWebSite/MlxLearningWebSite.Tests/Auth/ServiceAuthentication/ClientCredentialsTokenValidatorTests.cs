// ***********************************************************************
// <copyright file="ClientCredentialsTokenValidatorTests.cs" company="Microsoft Corporation">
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

    public class ClientCredentialsTokenValidatorTests
    {
        private IConfiguration config;

        private RsaSecurityKey RSAKey;

        private JwtSecurityTokenHandler jwtTokenHandler;

        private TokenValidationParameters tokenValidationParameters;

        private ClientCredentialsTokenValidator clientCredentialsTokenValidator;

        public ClientCredentialsTokenValidatorTests()
        {
            config = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            config["ServiceApplicationIds"] = AuthTestConstants.ValidApplicationId;
            config["ServiceAuthIssuer"] = AuthTestConstants.ValidIssuer;
            config["ServiceAuthRole"] = AuthTestConstants.ValidRole;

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
            clientCredentialsTokenValidator = new ClientCredentialsTokenValidator(serviceAuthHelper, config);
        }

        [Fact]
        public void ValidTokenReturnsPrincipal()
        {
            JwtSecurityToken securityToken = new JwtSecurityToken(
                AuthTestConstants.ValidIssuer,
                AuthTestConstants.ValidAudience,
                new List<Claim>() 
                { 
                    new Claim("appid", AuthTestConstants.ValidApplicationId),
                    new Claim(ClaimTypes.Role, AuthTestConstants.ValidRole) 
                },
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                new SigningCredentials(RSAKey, SecurityAlgorithms.RsaSha256Signature));

            string token = jwtTokenHandler.WriteToken(securityToken);

            Assert.IsType<ClaimsPrincipal>(clientCredentialsTokenValidator.ValidateToken(token, tokenValidationParameters, out SecurityToken secToken));
        }

        [Fact]
        public void InvalidApplicationIdThrowsException()
        {
            JwtSecurityToken securityToken = new JwtSecurityToken(
                AuthTestConstants.ValidIssuer,
                AuthTestConstants.ValidAudience,
                new List<Claim>()
                {
                    new Claim("appid", AuthTestConstants.ValidApplicationId + "test"),
                    new Claim(ClaimTypes.Role, AuthTestConstants.ValidRole)
                },
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                new SigningCredentials(RSAKey, SecurityAlgorithms.RsaSha256Signature));

            string token = jwtTokenHandler.WriteToken(securityToken);

            var ex = Assert.Throws<SecurityTokenException>(() => clientCredentialsTokenValidator.ValidateToken(token, tokenValidationParameters, out SecurityToken secToken));

            Assert.Equal("Unable to validate service application ID", ex.Message);
        }

        [Fact]
        public void InvalidRoleThrowsException()
        {
            JwtSecurityToken securityToken = new JwtSecurityToken(
                AuthTestConstants.ValidIssuer,
                AuthTestConstants.ValidAudience,
                new List<Claim>()
                {
                    new Claim("appid", AuthTestConstants.ValidApplicationId),
                    new Claim(ClaimTypes.Role, AuthTestConstants.ValidRole + "test")
                },
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                new SigningCredentials(RSAKey, SecurityAlgorithms.RsaSha256Signature));

            string token = string.Concat(jwtTokenHandler.WriteToken(securityToken));

            var ex = Assert.Throws<SecurityTokenException>(() => clientCredentialsTokenValidator.ValidateToken(token, tokenValidationParameters, out SecurityToken secToken));

            Assert.Equal("Unable to validate service authentication role", ex.Message);
        }
    }
}
