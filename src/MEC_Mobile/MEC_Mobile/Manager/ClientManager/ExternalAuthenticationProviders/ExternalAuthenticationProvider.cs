// ***********************************************************************
// <copyright file="ExternalAuthenticationProvider.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;   
    using Xamarin.Auth;
    using Xamarin.Forms;

    /// <summary>
    /// Class External Authentication Provider
    /// </summary>
    public abstract class ExternalAuthenticationProvider : IClientLoginManager
    {
        /// <summary>
        /// Task completion source
        /// </summary>
        public TaskCompletionSource<string> TaskCompletionSource;

        /// <summary>
        /// Defines the semaphoreWaitTimeoutMilliSeconds
        /// </summary>
        protected const int semaphoreWaitTimeoutMilliSeconds = 10000;

        // Instantiate a Singleton of the Semaphore with a value of 1. This means that only 1 thread can be granted access at a time.
        /// <summary>
        /// Defines the semaphoreSlim
        /// </summary>
        protected static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1, 1);

        /// <summary>
        /// Defines the RefreshToken last updated date time.
        /// </summary>
        protected static DateTime? RefreshTokenUpdateTime = null;

        /// <summary>
        /// Account store
        /// </summary>
        protected AccountStore store;

        /// <summary>
        /// Checks if the token is valid
        /// </summary>
        /// <returns>Boolean value defining if the token is valid</returns>
        public abstract bool IsTokenValid();

        /// <summary>
        /// Refresh the token in case the current token becomes invalid
        /// </summary>
        /// <returns>Task which updates the current account</returns>
        public abstract Task RefreshToken();

        /// <summary>
        /// Acquire login token without user input
        /// </summary>
        /// <returns>Task which updates the current account store</returns>
        public async Task AcquireLoginTokenWithoutUserInput()
        {
            if (Settings.AuthData == null)
            {
                return;
            }
            else if (this.IsTokenValid())
            {
                return;
            }
            else
            {
                await this.RefreshToken();
            }
        }

        /// <summary>
        /// Checks if the token refresh is required based on current token status
        /// </summary>
        /// <param name="ex">Exception Parameter</param>
        /// <returns>Boolean value determining token status</returns>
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

        /// <summary>
        /// Initialize login
        /// </summary>
        public void InitializeLogin()
        {
            this.store = AccountStoreHelper.GetAccountStoreHelper().GetAccountStore();
        }

        /// <summary>
        /// Get login endpoint
        /// </summary>
        /// <returns>Login endpoint</returns>
        public string GetLoginEndpoint()
        {
            return string.Format(StringConstants.LoginEndpoint, DeploymentConstants.BaseUrl);
        }

        /// <summary>
        /// Get Redirect url
        /// </summary>
        /// <returns>Get the redirect url</returns>
        public string GetRedirectUrl()
        {
            return string.Format(StringConstants.RedirectUrl, DeploymentConstants.BaseUrl);
        }

        /// <summary>
        /// Initiate the login flow
        /// </summary>
        /// <param name="additionalParameters">Object Parameter</param>
        /// <param name="languageCode">Language Code</param>
        /// <returns>String value of the new token</returns>
        public virtual Task<string> Login(object additionalParameters,string languageCode)
        {
            this.TaskCompletionSource = new TaskCompletionSource<string>();

            string authURL = this.GetLoginEndpoint() + languageCode;
            string redirectURL = this.GetRedirectUrl();

            // WebRedirectAuthenticator starts the webview with the first parameter here, and keeps on opening
            // web pages until the url specified by the second parameter is reached
            WebRedirectAuthenticator authenticator = DependencyService.Get<IWebRedirectAuthenicator>().GetAuthenticator(new Uri(authURL), new Uri(redirectURL));

            authenticator.Completed += this.OnAuthCompleted;
            authenticator.Error += this.OnAuthError;
            authenticator.ShowErrors = false;
            authenticator.ClearCookiesBeforeLogin = false;
            Xamarin.Auth.Presenters.OAuthLoginPresenter presenter = new Xamarin.Auth.Presenters.OAuthLoginPresenter();

            presenter.Login(authenticator);
            return this.TaskCompletionSource.Task;
        }

        /// <summary>
        /// Event called when the authentication flow is complete
        /// </summary>
        /// <param name="sender">Sender object</param>
        /// <param name="e">Flow completed arguments</param>
        public void OnAuthCompleted(object sender, AuthenticatorCompletedEventArgs e)
        {
            try
            {
                Account account = this.store.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();

                if (sender is WebRedirectAuthenticator authenticator)
                {
                    authenticator.Completed -= this.OnAuthCompleted;
                    authenticator.Error -= this.OnAuthError;
                }

                if (e.IsAuthenticated)
                {
                    System.Collections.Generic.Dictionary<string, string> values = e.Account.Properties;
                    string access_token = values["access_token"];
                    string refresh_token = values["refresh_token"];
                    if (account != null)
                    {
                        this.store.Delete(account, DeploymentConstants.AppTitle);
                    }

                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(access_token, refresh_token);

                    if (!this.TaskCompletionSource.Task.IsCompleted)
                    {
                        this.TaskCompletionSource.SetResult(access_token);
                    }
                }
                else if (!this.TaskCompletionSource.Task.IsCompleted)
                {
                    this.TaskCompletionSource.SetResult(null);
                }
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error on ExternalAuthenticationProvider.OnAuthCompleted ", ex);
            }
        }

        /// <summary>
        /// Event called when an error occurs in authentication flow
        /// </summary>
        /// <param name="sender">Sender object</param>
        /// <param name="e">Authentication flow error arguments</param>
        public void OnAuthError(object sender, AuthenticatorErrorEventArgs e)
        {
            if (sender is WebRedirectAuthenticator authenticator)
            {
                authenticator.Completed -= this.OnAuthCompleted;
                authenticator.Error -= this.OnAuthError;
                authenticator.OnCancelled();
            }

            if (!this.TaskCompletionSource.Task.IsCompleted)
            {
                if (e != null)
                {
                    if (e.Message.Equals(StringConstants.BackPressed))
                    {
                        this.TaskCompletionSource.SetResult(StringConstants.BackPressed);
                    }
                    else if (e.Message.Contains(StringConstants.UserIdNotWhiteListedErrorCode))
                    {
                        this.TaskCompletionSource.SetResult(StringConstants.UserIdNotWhiteListedErrorCode);
                    }
                }
                else
                {
                    this.TaskCompletionSource.SetResult(e?.Message);
                }
            }

            ErrorManager.ExceptionHandler.HandleException("On ExternalAuthenticationProvider.OnAuthError ", new Exception(e?.Message));
        }
    }
}
