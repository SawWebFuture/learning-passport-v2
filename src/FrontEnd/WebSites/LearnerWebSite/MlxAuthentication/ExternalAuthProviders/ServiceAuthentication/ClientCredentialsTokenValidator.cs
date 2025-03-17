// ***********************************************************************
// <copyright file="ClientCredentialsTokenValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class ClientCredentialsTokenValidator
    /// </summary>
    public class ClientCredentialsTokenValidator : JwtSecurityTokenHandler
    {
        /// <summary>
        /// Service auth helper
        /// </summary>
        private ServiceAuthHelper ServiceAuthHelper { get; set; }

        /// <summary>
        /// Website configuration
        /// </summary>
        private IConfiguration Configuration { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientCredentialsTokenValidator"/> class.
        /// </summary>
        /// <param name="serviceAuthHelper">Service auth helper</param>
        /// <param name="configuration">Configuration instance</param>
        public ClientCredentialsTokenValidator(ServiceAuthHelper serviceAuthHelper, IConfiguration configuration)
        {
            this.ServiceAuthHelper = serviceAuthHelper;
            this.Configuration = configuration;
        }

        /// <summary>
        /// Validates the token
        /// </summary>
        /// <param name="securityToken">Security Token</param> 
        /// <param name="validationParameters">Validation parameters</param>
        /// <param name="validatedToken">Validation Token</param>
        /// <returns>Returns the claims</returns>
        public override ClaimsPrincipal ValidateToken(string securityToken, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
        {
            // base.ValidateToken() will validate the security token basis the tokenValidationParams
            // including Issuer, Audience, Lifetime and Issuer Signing Key
            ClaimsPrincipal principal = base.ValidateToken(securityToken, validationParameters, out validatedToken);

            if (!principal.Claims.Any(c =>
                    (c.Type == IdpConstants.ApplicationIdClaimName ||
                        (ConfigHelper.IdpSelection == (int)AuthenticationIdentity.Email && c.Type == IdpConstants.AzurePolicyClaimName))
                    && ServiceAuthHelper.IsValidServiceAppId(c.Value)))
            {
                throw new SecurityTokenException("Unable to validate service application ID");
            }

            if (!principal.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value.Equals(Configuration["ServiceAuthRole"])))
            {
                throw new SecurityTokenException("Unable to validate service authentication role");
            }

            return principal;
        }
    }
}
