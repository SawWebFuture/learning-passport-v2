// ***********************************************************************
// <copyright file="TokenRefreshResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model.ExternalAuthentication
{
    /// <summary>
    /// Class Token Refresh Response
    /// </summary>
    public class TokenRefreshResponse
    {
        /// <summary>
        /// Gets or sets the value of access token
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the value of refresh token
        /// </summary>
        public string RefreshToken { get; set; }
    }
}
