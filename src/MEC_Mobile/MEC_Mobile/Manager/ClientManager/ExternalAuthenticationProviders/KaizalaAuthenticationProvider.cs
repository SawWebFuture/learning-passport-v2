// ***********************************************************************
// <copyright file="KaizalaAuthenticationProvider.cs" 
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
    /// Class Kaizala Authentication Provider
    /// </summary>
    internal class KaizalaAuthenticationProvider : ExternalAuthenticationProvider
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
            string refreshToken = AccountStoreHelper.GetAccountStoreHelper().GetUserRefreshTokenFromAccount();

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                return;
            }

            try
            {
                Model.ExternalAuthentication.TokenRefreshResponse response = await ServiceAbstractionLayer.Instance().GetDefaultService().RefreshToken(IdentityProvider.KAIZALA, refreshToken);

                if (response != null && response.AccessToken != null && response.RefreshToken != null)
                {
                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(response.AccessToken, response.RefreshToken);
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
                ErrorManager.ExceptionHandler.HandleException("Error in KaizalaAuthenticationProvider.RefreshToken", ex);
            }
        }
    }
}
