// ***********************************************************************
// <copyright file="NotificationsRequestValidator.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation.NotificationsRequestValidation
{
    using System;
    using System.Globalization;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Threading.Tasks;
    using Management.Models.Notifications;
    using Microsoft.IdentityModel.Protocols;
    using Microsoft.IdentityModel.Protocols.OpenIdConnect;
    using Microsoft.IdentityModel.Tokens;

    /// <summary>
    /// Class NotificationsRequestValidator
    /// </summary>
    public class NotificationsRequestValidator : INotificationsRequestValidator
    {
        /// <summary>
        /// List of valid Publisher names to authorize
        /// </summary>
        private static readonly string[] ValidPublisherNames = Environment.GetEnvironmentVariable(NotificationsRequestConstants.ValidPublisherSettingName).Split(";").Select(x => x.Trim()).ToArray();

        /// <summary>
        /// List of valid Product names to authorize
        /// </summary>            
        private static readonly string[] ValidProductNames = Environment.GetEnvironmentVariable(NotificationsRequestConstants.ValidProductSettingName).Split(";").Select(x => x.Trim()).ToArray();

        /// <summary>
        /// Check token validity
        /// </summary>
        /// <param name="token">Request token</param>
        /// <returns>Boolean value defining whether the token is valid</returns>
        public async Task<bool> IsTokenValid(string token)
        {
            ConfigurationManager<OpenIdConnectConfiguration> configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.Authority, NotificationsRequestConstants.CommonTenantName),
                new OpenIdConnectConfigurationRetriever());
            OpenIdConnectConfiguration configuration = await configurationManager.GetConfigurationAsync();

            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            TokenValidationParameters tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true,
                ValidAudience = NotificationsRequestConstants.NotificationsTokenAppId,
                ValidateIssuer = true,
                ValidIssuer = string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.Issuer, NotificationsRequestConstants.NotificationsTokenTenant),
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = configuration.SigningKeys
            };

            var validatedUser = jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
            if (validatedUser == null ||
                !validatedUser.Identities.FirstOrDefault().IsAuthenticated ||
                validatedUser.Claims.Where(claim => claim.Type.Equals("appid")).FirstOrDefault() == null ||
                !validatedUser.Claims.Where(claim => claim.Type.Equals("appid")).FirstOrDefault().Value.Equals(NotificationsRequestConstants.NotificationsTokenAppId))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate application plan
        /// </summary>
        /// <param name="applicationPlan">Application plan</param>
        /// <returns>Boolean value defining whether the application plan is valid</returns>
        public bool IsApplicationPlanValid(ApplicationPlan applicationPlan)
        {
            if (applicationPlan == null ||
                string.IsNullOrWhiteSpace(applicationPlan.Publisher) || 
                !ValidPublisherNames.Contains(applicationPlan.Publisher) ||
                string.IsNullOrWhiteSpace(applicationPlan.Product) ||
                !ValidProductNames.Contains(applicationPlan.Product))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate request signature
        /// </summary>
        /// <param name="signature">Request signature</param>
        /// <returns>Boolean value defining whether the signature is valid</returns>
        public bool IsSignatureValid(string signature)
        {
            if (string.IsNullOrWhiteSpace(signature) || !signature.Equals(Environment.GetEnvironmentVariable(NotificationsRequestConstants.NotificationsSignatureValue)))
            {
                return false;
            }

            return true;
        }
    }
}
