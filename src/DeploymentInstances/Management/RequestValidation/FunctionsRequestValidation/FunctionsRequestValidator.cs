// ***********************************************************************
// <copyright file="FunctionsRequestValidator.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation.FunctionsRequestValidation
{
    using System;
    using System.Globalization;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.IdentityModel.Protocols;
    using Microsoft.IdentityModel.Protocols.OpenIdConnect;
    using Microsoft.IdentityModel.Tokens;

    /// <summary>
    /// Class FunctionsRequestValidator for validating request from Azure functions
    /// </summary>
    public class FunctionsRequestValidator : IFunctionsRequestValidator
    {
        /// <summary>
        /// Check token validity
        /// </summary>
        /// <param name="token">Input token</param>
        /// <param name="tenantId">Tenant ID</param>
        /// <param name="objectId">Object ID</param>
        /// <returns>Boolean value defining whether the token is valid</returns>
        public async Task<bool> IsTokenValid(string token, string tenantId, string objectId)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(objectId))
            {
                return false;
            }

            ConfigurationManager<OpenIdConnectConfiguration> configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.Authority, tenantId),
                new OpenIdConnectConfigurationRetriever());
            OpenIdConnectConfiguration configuration = await configurationManager.GetConfigurationAsync();

            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            TokenValidationParameters tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true,
                ValidAudience = Environment.GetEnvironmentVariable(Constants.SiteRoot),
                ValidateIssuer = true,
                ValidIssuer = string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.Issuer, tenantId),
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = configuration.SigningKeys
            };

            var validatedUser = jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
            bool? isAuthenticated = validatedUser?.Identities?.FirstOrDefault()?.IsAuthenticated;
            if (!isAuthenticated.HasValue || !isAuthenticated.Value)
            {
                return false;
            }

            var nameIdentifierClaim = validatedUser.Claims.Where(claim => claim.Type.Equals(ClaimTypes.NameIdentifier)).FirstOrDefault();
            if (nameIdentifierClaim == null || string.IsNullOrWhiteSpace(nameIdentifierClaim.Value) || !nameIdentifierClaim.Value.Equals(objectId))
            {
                return false;
            }

            return true;
        }
    }
}
