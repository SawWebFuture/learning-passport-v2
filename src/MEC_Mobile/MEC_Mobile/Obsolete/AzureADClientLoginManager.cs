using System;
using System.Threading.Tasks;
using MEC_Mobile.Helpers;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using static MEC_Mobile.Helpers.UtilityHelper;

namespace MEC_Mobile.Manager.ClientManager
{
    /// <summary>
    /// The AzureADClientLoginManager class handles user login for Azure AD
    /// </summary>
    class AzureADClientLoginManager : LoginManager
    {
        private static AuthenticationContext authenticationContext;
        private string azureADResourceAppClientID = StringConstants.AzureADResourceAppClientID;
        private string clientId = StringConstants.ClientId;

        /// <summary>
        /// Acquire token silently if present in cache
        /// </summary>
        public override async Task AcquireLoginTokenWithoutUserInput()
        {
            AuthenticationResult authenticationResult = null;
            authenticationResult = await authenticationContext.AcquireTokenSilentAsync(azureADResourceAppClientID, clientId);
            if (authenticationResult != null)
            {
                AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(authenticationResult.AccessToken);
            }
            else
            {
                AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
            }
        }

        /// <summary>
        /// Initializes Authentication Context for Azure AD Login
        /// </summary>
        public override void InitializeLogin()
        {
            string authority = GetProviderAuthority();
            authenticationContext = new AuthenticationContext(authority);
        }

        /// <summary>
        /// Login the user against Azure AD
        /// </summary>
        /// <param name="additionalParameters"></param>
        /// <returns></returns>
        public override async Task<string> Login(object additionalParameters)
        {
            IPlatformParameters platformParameters = additionalParameters as IPlatformParameters;
            Uri redirectUri = new Uri(StringConstants.AzureADResourceAppRedirectUri);
            AuthenticationResult authenticationResult = null;
            try
            {
                authenticationResult = await authenticationContext.AcquireTokenAsync(azureADResourceAppClientID, clientId, redirectUri, platformParameters);
                if (authenticationResult != null)
                {
                    AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(authenticationResult.AccessToken);
                    return authenticationResult.AccessToken;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
