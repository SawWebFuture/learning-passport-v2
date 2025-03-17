// ***********************************************************************
// <copyright file="AzureADAuthenticationProvider.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;    
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Class Azure AD Authentication Provider
    /// </summary>
    internal class AzureADAuthenticationProvider : ExternalAuthenticationProvider
    {
        /// <summary>
        /// Checks if the token is valid
        /// </summary>
        /// <returns>Boolean value defining if the token is valid</returns>
        public override bool IsTokenValid()
        {
            return true;
        }

        /// <summary>
        /// Refresh the token in case the current token becomes invalid
        /// </summary>
        /// <returns>Task which updates the current account</returns>
        public override async Task RefreshToken()
        {
            // Asynchronously wait to enter the Semaphore. If no-one has been granted access to the Semaphore, code execution will proceed, 
            // otherwise this thread waits here until the semaphore is released 
            await semaphoreSlim.WaitAsync(semaphoreWaitTimeoutMilliSeconds);
            try
            {
                string refreshToken = AccountStoreHelper.GetAccountStoreHelper().GetUserRefreshTokenFromAccount();
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                    return;
                }

                // This check is to optimize the number of api calls for the refresh token.
                // returning all subsequent calls with in 10 seconds span from last updated time of refresh token
                // to ensure we won't make subsequent calls once we got the token.
                if (RefreshTokenUpdateTime != null && RefreshTokenUpdateTime > DateTime.Now.AddSeconds(-10))
                {
                    return;
                }

                Model.ExternalAuthentication.TokenRefreshResponse response = await ServiceAbstractionLayer.Instance().GetDefaultService().RefreshToken(IdentityProvider.AZUREAD, refreshToken);
                if (response != null && response.AccessToken != null && response.RefreshToken != null)
                {
                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(response.AccessToken, response.RefreshToken);
                    RefreshTokenUpdateTime = DateTime.Now;
                }
                else
                {
                    AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                }
            }
            catch (ErrorManager.ServiceManagerError)
            {
                AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
            }
            catch (Exception ex)
            {
                AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                ErrorManager.ExceptionHandler.HandleException("Error in AzureADAuthenticationProvider.RefreshToken: ", ex);
            }
            finally
            {
                // When the task is ready, release the semaphore. It is vital to ALWAYS release the semaphore when we are ready, or else we will end up with a Semaphore that is forever locked.
                // This is why it is important to do the Release within a try...finally clause; program execution may crash or take a different path, this way you are guaranteed execution
                semaphoreSlim.Release();
            }
        }
    }
}
