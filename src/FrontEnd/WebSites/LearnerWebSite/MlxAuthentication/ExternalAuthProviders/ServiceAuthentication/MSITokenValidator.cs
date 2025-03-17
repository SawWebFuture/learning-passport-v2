// ***********************************************************************
// <copyright file="MSITokenValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using Microsoft.IdentityModel.Tokens;

    /// <summary>
    /// Class Managed Identity <!--Auth--> Token Validator
    /// </summary>
    public class MSITokenValidator : JwtSecurityTokenHandler
    {
        /// <summary>
        /// Service auth helper
        /// </summary>
        private ServiceAuthHelper ServiceAuthHelper { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MSITokenValidator"/> class.
        /// </summary>
        /// <param name="serviceAuthHelper">Service auth helper</param>
        public MSITokenValidator(ServiceAuthHelper serviceAuthHelper)
        {
            this.ServiceAuthHelper = serviceAuthHelper;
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
                
            if (principal.Claims.Any(c => c.Type == ClaimTypes.NameIdentifier && ServiceAuthHelper.IsValidServiceObjectId(c.Value)))
            {
                return principal;
            }
            else
            {
                throw new SecurityTokenException("Unable to validate service object ID");
            }
        }
    }
}
