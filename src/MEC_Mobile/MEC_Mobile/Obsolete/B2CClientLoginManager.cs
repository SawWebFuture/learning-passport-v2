namespace MEC_Mobile.Manager.ClientManager
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ErrorManager;
    using Microsoft.Identity.Client;
    using System;
    using System.Threading.Tasks;
    using static MEC_Mobile.Helpers.UtilityHelper;

    class B2CClientLoginManager : LoginManager
    {
        private static PublicClientApplication PCApplication { get; set; }

        public override void InitializeLogin()
        {
            try
            {
                string clientID = string.Empty;
                string[] scopes = GetProviderScope();

                if (scopes != null)
                {
                    clientID = scopes[0];
                }
                string authority = GetProviderAuthority();
                PCApplication = new PublicClientApplication(authority, clientID);
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in B2CClientLoginManager.InitializeLogin ", ex);
            }
        }

        public override async Task AcquireLoginTokenWithoutUserInput()
        {
            try
            {
                string[] scopes = GetProviderScope();
                string authority = GetProviderAuthority();
                string signInPolicy = StringConstants.Policy;


                AuthenticationResult AuthResult = await PCApplication.AcquireTokenSilentAsync(scopes, "", authority, signInPolicy, false);
                if (AuthResult != null)
                {
                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(AuthResult.Token);
                }
                else
                {
                    AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in B2CClientLoginManager.AcquireLoginTokenWithoutUserInput ", ex);
            }
        }

        public override async Task<string> Login(object additionalParameters)
        {
            try
            {
                IPlatformParameters platformParameters = additionalParameters as IPlatformParameters;
                PCApplication.PlatformParameters = platformParameters;

                string[] scopes = GetProviderScope();
                string authority = GetProviderAuthority();
                string signInPolicy = StringConstants.Policy;

                AuthenticationResult AuthResult = await PCApplication.AcquireTokenAsync(scopes, "", UiOptions.SelectAccount, string.Empty, null, authority, signInPolicy);
                if (AuthResult != null)
                {
                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(AuthResult.Token);
                    return AuthResult.Token;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in B2CClientLoginManager.Login ", ex);
                return null;
            }
        }
    }
}
