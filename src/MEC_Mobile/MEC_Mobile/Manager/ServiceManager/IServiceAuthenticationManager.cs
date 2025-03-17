// ***********************************************************************
// <copyright file="IServiceAuthenticationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Threading.Tasks;
    using MEC_Mobile.Model.ExternalAuthentication;

    /// <summary>
    /// Class IServiceAuthenticationManager
    /// </summary>
    public interface IServiceAuthenticationManager
    {
        /// <summary>
        /// Refresh token
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New token obtained</returns>
        Task<TokenRefreshResponse> RefreshToken(string refreshToken);
    }
}
