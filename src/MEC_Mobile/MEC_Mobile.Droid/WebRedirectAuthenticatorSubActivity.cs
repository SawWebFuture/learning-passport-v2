// ***********************************************************************
// <copyright file="WebRedirectAuthenticatorSubActivity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System.Threading.Tasks;
    using Android.App;
    using Android.OS;
    using Android.Webkit;
    using MEC_Mobile.Droid.Util;
    using MEC_Mobile.Helpers;
    using Xamarin.Auth;
    using Xamarin.Utilities.Android;

    /// <summary>
    /// Defines the <see cref="WebRedirectAuthenticatorSubActivity" />
    /// </summary>
    [Activity(Theme = "@style/splashscreen", Label = "Web Authenticator")]
    public partial class WebRedirectAuthenticatorSubActivity : global::Android.Accounts.AccountAuthenticatorActivity
    {
        /// <summary>
        /// Defines the webView
        /// </summary>
        internal WebView webView;

        /// <summary>
        /// Defines the <see cref="State" />
        /// </summary>
        internal class State : Java.Lang.Object
        {
            /// <summary>
            /// Defines the Authenticator
            /// </summary>
            public Xamarin.Auth.WebAuthenticator Authenticator;
        }

        /// <summary>
        /// Defines the StateRepo
        /// </summary>
        internal static readonly ActivityStateRepository<State> StateRepo = new ActivityStateRepository<State>();

        /// <summary>
        /// Defines the state
        /// </summary>
        internal State state;

        /// <summary>
        /// The OnCreate
        /// </summary>
        /// <param name="savedInstanceState">The savedInstanceState<see cref="Bundle"/></param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Load the state either from a configuration change or from the intent.
            this.state = this.LastNonConfigurationInstance as State;
            if (this.state == null && this.Intent.HasExtra(StringConstants.StateKey))
            {
                string stateKey = this.Intent.GetStringExtra(StringConstants.StateKey);
                this.state = StateRepo.Remove(stateKey);
            }
            if (this.state == null)
            {
                this.Finish();
                return;
            }

            this.Title = this.state.Authenticator.Title;

            // Watch for completion
            this.state.Authenticator.Completed +=
                (s, e) =>
                {
                    this.SetResult(e.IsAuthenticated ? Result.Ok : Result.Canceled);

                    ///-------------------------------------------------------------------------------------------------
                    if (e.IsAuthenticated)
                    {
                        if (this.state.Authenticator.GetAccountResult != null)
                        {
                            AccountResult accountResult = this.state.Authenticator.GetAccountResult(e.Account);

                            Bundle result = new Bundle();
                            result.PutString(global::Android.Accounts.AccountManager.KeyAccountType, accountResult.AccountType);
                            result.PutString(global::Android.Accounts.AccountManager.KeyAccountName, accountResult.Name);
                            result.PutString(global::Android.Accounts.AccountManager.KeyAuthtoken, accountResult.Token);
                            result.PutString(global::Android.Accounts.AccountManager.KeyAccountAuthenticatorResponse, e.Account.Serialize());

                            this.SetAccountAuthenticatorResult(result);
                        }
                    }
                    ///-------------------------------------------------------------------------------------------------

                    this.Finish();
                };

            this.state.Authenticator.Error +=
            (s, e) =>
            {
                if (e != null && e.Message.Equals(StringConstants.BackPressed))
                {
                    this.SetResult(Result.Canceled);
                    this.Finish();
                }
                else
                {
                    if (!this.state.Authenticator.ShowErrors)
                        return;

                    if (e.Exception != null)
                    {
                        this.ShowError(StringConstants.AuthError, e.Exception);
                    }
                    else
                    {
                        this.ShowError(StringConstants.AuthError, e.Message);
                    }

                    this.BeginLoadingInitialUrl();
                }
            };

            // Build the UI
            this.webView = new WebView(this);
            this.webView.Settings.UserAgentString = WebViewConfiguration.Android.UserAgent;
            Client web_view_client = new Client(this);  // UserAgent set in the class

            this.webView.Settings.JavaScriptEnabled = true;
            this.webView.SetWebViewClient(web_view_client);
            this.webView.AddJavascriptInterface(new JavaScriptBridge(null), StringConstants.JSInterface);
            this.SetContentView(this.webView);

            // Restore the UI state or start over
            if (savedInstanceState != null)
            {
                this.webView.RestoreState(savedInstanceState);
            }
            else
            {
                if (this.Intent.GetBooleanExtra(StringConstants.ClearCookies, true))
                    Xamarin.Auth.WebAuthenticator.ClearCookies();

                this.BeginLoadingInitialUrl();
            }

            return;
        }

        /// <summary>
        /// The OnResume
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();
            if (this.state.Authenticator.AllowCancel && this.state.Authenticator.IsAuthenticated())
            {
                this.state.Authenticator.OnCancelled();
            }
        }

        /// <summary>
        /// The BeginLoadingInitialUrl
        /// </summary>
        internal void BeginLoadingInitialUrl()
        {
            this.state.Authenticator.GetInitialUrlAsync().ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    if (!this.state.Authenticator.ShowErrors)
                        return;
                    this.ShowError(StringConstants.AuthError, t.Exception);
                }
                else
                {
                    this.webView.LoadUrl(t.Result.AbsoluteUri);
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        /// <summary>
        /// The OnBackPressed
        /// </summary>
        public override void OnBackPressed()
        {
            this.state.Authenticator.OnError(StringConstants.BackPressed);
            Xamarin.Forms.MessagingCenter.Send(string.Empty, StringConstants.ExitAppMsg);
        }

        /// <summary>
        /// The OnRetainNonConfigurationInstance
        /// </summary>
        /// <returns>The <see cref="Java.Lang.Object"/></returns>
        public override Java.Lang.Object OnRetainNonConfigurationInstance()
        {
            return this.state;
        }

        /// <summary>
        /// The OnSaveInstanceState
        /// </summary>
        /// <param name="outState">The outState<see cref="Bundle"/></param>
        protected override void OnSaveInstanceState(Bundle outState)
        {
            base.OnSaveInstanceState(outState);
            this.webView.SaveState(outState);
        }

        /// <summary>
        /// The BeginProgress
        /// </summary>
        /// <param name="message">The message<see cref="string"/></param>
        internal void BeginProgress(string message)
        {
            this.webView.Enabled = false;
        }

        /// <summary>
        /// The EndProgress
        /// </summary>
        internal void EndProgress()
        {
            this.webView.Enabled = true;
        }
    }
}
