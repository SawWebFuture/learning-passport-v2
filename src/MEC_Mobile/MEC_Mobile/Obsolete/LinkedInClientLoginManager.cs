using MEC_Mobile.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Auth;

namespace MEC_Mobile.Manager.ClientManager
{
    class LinkedInClientLoginManager : LoginManager
    {
        private AccountStore store;
        private TaskCompletionSource<String> taskCompletionSource;
        public override async Task AcquireLoginTokenWithoutUserInput()
        {
            await Task.Run(() =>
            {
                return;
            });
        }



        public override void InitializeLogin()
        {
            store = AccountStoreHelper.GetAccountStoreHelper().GetAccountStore();
            // taskCompletionSource = new TaskCompletionSource<String>();
        }

        public override Task<string> Login(object additionalParameters)
        {
            taskCompletionSource = new TaskCompletionSource<String>();
            var authenticator = new OAuth2Authenticator(
               StringConstants.LinkedInClientId,
               StringConstants.ClientSecret,
               StringConstants.Scope,
               new Uri(StringConstants.AuthorizeUrl),
               new Uri(StringConstants.LinkedInRedirectUrl),
               new Uri(StringConstants.AccessTokenUrl));

            authenticator.Completed += OnAuthCompleted;
            authenticator.Error += OnAuthError;
            authenticator.ShowErrors = false;
            authenticator.ClearCookiesBeforeLogin = false;
            var presenter = new Xamarin.Auth.Presenters.OAuthLoginPresenter();

            presenter.Login(authenticator);
            return taskCompletionSource.Task;
        }

        void OnAuthCompleted(object sender, AuthenticatorCompletedEventArgs e)
        {
            Account account = store.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
            var authenticator = sender as OAuth2Authenticator;

            if (authenticator != null)
            {
                authenticator.Completed -= OnAuthCompleted;
                authenticator.Error -= OnAuthError;
            }

            if (e.IsAuthenticated)
            {
                var values = e.Account.Properties;
                var access_token = values["access_token"];
                if (account != null)
                {
                    store.Delete(account, DeploymentConstants.AppTitle);
                }
                store.Save(account = e.Account, DeploymentConstants.AppTitle);

                taskCompletionSource.SetResult(access_token);

            }
            else
            {
                taskCompletionSource.SetResult(null);

            }
        }


        void OnAuthError(object sender, AuthenticatorErrorEventArgs e)
        {
            var authenticator = sender as OAuth2Authenticator;

            if (authenticator != null)
            {
                authenticator.Completed -= OnAuthCompleted;
                authenticator.Error -= OnAuthError;
                authenticator.OnCancelled();
            }
            taskCompletionSource.SetResult(null);

            Debug.WriteLine("Authentication error: " + e.Message);

        }




    }
}
