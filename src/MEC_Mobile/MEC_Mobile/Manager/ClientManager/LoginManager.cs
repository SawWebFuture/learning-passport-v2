// ***********************************************************************
// <copyright file="LoginManager.cs" 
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
    /// Class Login Manager
    /// </summary>
    public abstract class LoginManager : IClientLoginManager
    {
        /// <summary>
        /// Acquire login token without user input
        /// </summary>
        /// <returns>Task which updates the current account store</returns>
        public abstract Task AcquireLoginTokenWithoutUserInput();

        /// <summary>
        /// Initialize login
        /// </summary>
        public abstract void InitializeLogin();

        /// <summary>
        /// Initiate the login flow
        /// </summary>
        /// <param name="additionalParameters">The additionalParameters</param>
        /// <param name="languageCode">Language Code</param>
        /// <returns>String value of the new token</returns>
        public abstract Task<string> Login(object additionalParameters, string languageCode);        

        /// <summary>
        /// Refresh the current token
        /// </summary>
        /// <returns>Task to refresh the token</returns>
        public async Task RefreshToken()
        {
            await this.AcquireLoginTokenWithoutUserInput();
        }

        /// <summary>
        /// Checks if a token refresh is required based on the exception type
        /// </summary>
        /// <param name="ex">The serverCourseItemId<see cref="Exception"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool TokenRefreshRequired(Exception ex)
        {
            if (ex == null)
            {
                return false;
            }

            if (ex.GetType() == typeof(ErrorManager.ServiceManagerError))
            {
                if (ex.InnerException != null && ex.InnerException.GetType() == typeof(Refit.ApiException))
                {
                    Refit.ApiException apiException = (Refit.ApiException)ex.InnerException;
                    if (apiException.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
