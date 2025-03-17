// ***********************************************************************
// <copyright file="AccountStoreHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using MEC_Mobile.Manager.ErrorManager;
    using System;
    using System.Linq;
    using Xamarin.Auth;

    /// <summary>
    /// Account Store Helper Class
    /// </summary>
    public class AccountStoreHelper
    {
        /// <summary>
        /// Dictionary key of access token
        /// </summary>
        private static readonly string AccessTokenKey = "access_token";

        /// <summary>
        /// Dictionary key of refresh token
        /// </summary>
        private static readonly string RefreshTokenKey = "refresh_token";

        /// <summary>
        /// Single account store for app
        /// </summary>
        private static AccountStoreHelper accountStoreHelper;

        /// <summary>
        /// The account store
        /// </summary>
        private readonly AccountStore accountStore;

        /// <summary>
        /// Prevents a default instance of the <see cref="AccountStoreHelper"/> class from being created.
        /// </summary>
        private AccountStoreHelper()
        {
            this.accountStore = AccountStore.Create();
        }

        /// <summary>
        /// Gets the account store helper.
        /// </summary>
        /// <returns>Account Store Helper</returns>
        public static AccountStoreHelper GetAccountStoreHelper()
        {
            if (accountStoreHelper == null)
            {
                accountStoreHelper = new AccountStoreHelper();
            }

            return accountStoreHelper;
        }

        /// <summary>
        /// Gets the account store.
        /// </summary>
        /// <returns>Account Store</returns>
        public AccountStore GetAccountStore()
        {
            return this.accountStore;
        }

        /// <summary>
        /// Save user token information
        /// </summary>
        /// <param name="token">Access token</param>
        /// <param name="refreshToken">Token which can be used to obtain a new combination of access token + refresh token</param>
        public void SaveCredentials(string token, string refreshToken = "")
        {
            try
            {
                string userName = DeploymentConstants.AppTitle;
                Account prevAccount = this.accountStore.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
                if (prevAccount == null)
                {
                    this.CreateUserAccountAndSave(userName, token, refreshToken);
                }
                else
                {
                    if (prevAccount.Properties.ContainsKey(AccessTokenKey))
                    {
                        prevAccount.Properties.Remove(AccessTokenKey);
                    }

                    if (prevAccount.Properties.ContainsKey(RefreshTokenKey))
                    {
                        prevAccount.Properties.Remove(RefreshTokenKey);
                    }

                    prevAccount.Properties.Add(AccessTokenKey, token);
                    prevAccount.Properties.Add(RefreshTokenKey, refreshToken);                   
                    this.accountStore.Save(prevAccount, DeploymentConstants.AppTitle);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on AccountStoreHelper.SaveCredentials ", ex);
            }
        }

        /// <summary>
        /// Gets the user token from account.
        /// </summary>
        /// <returns>Access Token</returns>
        public string GetUserTokenFromAccount()
        {
            Account account = this.accountStore.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
            return (account != null && account.Properties.ContainsKey(AccessTokenKey)) ? account.Properties[AccessTokenKey] : null;
        }

        /// <summary>
        /// Get refresh token
        /// </summary>
        /// <returns>Refresh token</returns>
        public string GetUserRefreshTokenFromAccount()
        {
            string refreshToken = string.Empty;
            try
            {
                Account account = this.accountStore.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
                refreshToken = (account != null && account.Properties.ContainsKey(RefreshTokenKey)) ? account.Properties[RefreshTokenKey] : null;
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on AccountStoreHelper.RemoveUserTokenFromAccount ", ex);
            }

            return refreshToken;
        }

        /// <summary>
        /// Get token acquire time
        /// </summary>
        /// <returns>Token Acquire time</returns>
        public DateTime GetTokenAcquireTimeFromAccount()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the user token from account.
        /// </summary>
        public void RemoveUserTokenFromAccount()
        {
            try
            {
                Account account = this.accountStore.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
                if (account != null)
                {
                    account.Properties.Remove(AccessTokenKey);
                    this.accountStore.Delete(account, DeploymentConstants.AppTitle);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on AccountStoreHelper.RemoveUserTokenFromAccount ", ex);
            }
        }

        /// <summary>
        /// Creates the new user account.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <returns>Account Information</returns>
        private Account CreateNewUserAccount(string userName)
        {
            Account account = null;

            if (!string.IsNullOrWhiteSpace(userName))
            {
                account = new Account
                {
                    Username = userName
                };
            }

            return account;
        }

        /// <summary>
        /// Creates the user account and save.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="token">The token.</param>
        /// <param name="refreshToken">The refresh token.</param>
        private void CreateUserAccountAndSave(string userName, string token, string refreshToken)
        {
            try
            {
                Account account = this.CreateNewUserAccount(userName);

                if (account != null && !string.IsNullOrWhiteSpace(token))
                {
                    account.Properties.Add(AccessTokenKey, token);
                    account.Properties.Add(RefreshTokenKey, refreshToken);
                    this.accountStore.Save(account, DeploymentConstants.AppTitle);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on AccountStoreHelper.CreateUserAccountAndSave ", ex);
            }
        }
    }
}
