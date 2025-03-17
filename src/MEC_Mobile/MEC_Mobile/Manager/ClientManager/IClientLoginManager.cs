// ***********************************************************************
// <copyright file="IClientLoginManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="IClientLoginManager" />
    /// </summary>
    public interface IClientLoginManager
    {
        /// <summary>
        /// The InitializeLogin
        /// </summary>
        void InitializeLogin();

        /// <summary>
        /// The AcquireLoginTokenWithoutUserInput
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        Task AcquireLoginTokenWithoutUserInput();

        /// <summary>
        /// The Login
        /// </summary>
        /// <param name="additionalParameters">The additionalParameters<see cref="object"/></param>
        /// <param name="languageCode">Language Code</param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> Login(object additionalParameters, string languageCode);        

        /// <summary>
        /// This method tries to handle the error occured, and if not possible returns false
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        bool TokenRefreshRequired(Exception ex);

        /// <summary>
        /// Refresh the token
        /// </summary>
        /// <returns>Task to refresh the token</returns>
        Task RefreshToken();
    }
}
