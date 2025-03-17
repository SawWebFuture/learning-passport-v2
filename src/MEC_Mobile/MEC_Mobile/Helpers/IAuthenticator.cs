// ***********************************************************************
// <copyright file="IAuthenticator.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{   
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Model.ExternalAuthentication;

    /// <summary>
    /// Defines the <see cref="IAuthenticator" />
    /// </summary>
    public interface IAuthenticator
    {
        /// <summary>
        /// The AuthenticateAsync
        /// </summary>
        /// <param name="initialUri">The initialUri<see cref="Uri"/></param>
        /// <param name="redirectUri">The redirectUri<see cref="Uri"/></param>
        /// <returns>The <see cref="Task{AuthResult}"/></returns>
        Task<AuthResult> AuthenticateAsync(Uri initialUri, Uri redirectUri);

        /// <summary>
        /// The IsChromeEnabled
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        bool IsChromeEnabled();
    }
}
