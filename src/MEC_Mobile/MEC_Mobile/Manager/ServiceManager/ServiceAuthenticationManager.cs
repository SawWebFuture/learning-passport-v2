// ***********************************************************************
// <copyright file="ServiceAuthenticationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model.ExternalAuthentication;
    using Newtonsoft.Json.Linq;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Class Service Authentication Manager
    /// </summary>
    internal class ServiceAuthenticationManager : IServiceAuthenticationManager
    {
        /// <summary>
        /// Gets or sets the instance of ServiceAuthenticationProvider
        /// </summary>
        private readonly IdentityProvider identityProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAuthenticationManager"/> class.
        /// </summary>
        /// <param name="authenticationType">The authenticationType<see cref="IdentityProvider"/></param>
        public ServiceAuthenticationManager(IdentityProvider authenticationType)
        {
            this.identityProvider = authenticationType;
        }

        /// <summary>
        /// Refresh Token
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New token obtained</returns>
        public Task<TokenRefreshResponse> RefreshToken(string refreshToken)
        {
            return this.RefreshToken(refreshToken, this.identityProvider);
        }

        /// <summary>
        /// Refresh Phone or Aadhaar token
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <param name="identityProvider">The identityProvider<see cref="IdentityProvider"/></param>
        /// <returns></returns>
        private async Task<TokenRefreshResponse> RefreshToken(string refreshToken, IdentityProvider identityProvider)
        {
            TokenRefreshResponse tokenRefreshResponse;
            try
            {
                IServiceRefitApi refreshTokenApi = Refit.RestService.For<IServiceRefitApi>(ApiConstants.ApiUrl);

                JObject postBody = new JObject
                {
                    ["RefreshToken"] = refreshToken
                };

                System.Net.Http.HttpResponseMessage result = await refreshTokenApi.RefreshToken(ApiConstants.RefreshTokenUri, postBody.ToString(), identityProvider.ToString());

                if (result.StatusCode == System.Net.HttpStatusCode.OK)
                {

                    string responseText = await result.Content.ReadAsStringAsync();

                    JObject responseObject = JObject.Parse(responseText);

                    tokenRefreshResponse = new TokenRefreshResponse()
                    {
                        AccessToken = (string)responseObject["AccessToken"],
                        RefreshToken = (string)responseObject["RefreshToken"]
                    };

                    return tokenRefreshResponse;
                }
                else
                {
                    throw new ErrorManager.ServiceManagerError("Error refreshing token: Status code " + result.StatusCode);
                }

            }
            catch (Exception ex)
            {
                throw new ServiceManagerError(ex.Message, ex);
            }
        }
    }
}
