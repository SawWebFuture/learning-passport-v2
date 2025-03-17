// ***********************************************************************
// <copyright file="LinkedInAuthenticationProvider.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders
{
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Class LinkedIn Authentication Provider
    /// </summary>
    internal class LinkedInAuthenticationProvider : ExternalAuthenticationProvider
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
            string selectedLanguageCode = (StringConstants.localizationLanguagesAndCodes?.FirstOrDefault(x => x.Value.Equals(Settings.LocalizedLanguage)).Key);
            string newToken = await this.Login(null, selectedLanguageCode);


            //// LinkedIn Login already called SaveCredentials
            //// AccountStoreHelper.GetAccountStoreHelper().SaveCredentials(newToken, string.Empty);

            if (string.IsNullOrWhiteSpace(newToken))
            {
                //// RefreshToken() is called when the current token is invalid. Now if refresh token 
                //// also is unsuccessful, the current token is invalid. Thereby, removing it.
                AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
            }
        }
    }
}
