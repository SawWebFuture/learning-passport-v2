// ***********************************************************************
// <copyright file="AuthenticationProvider.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders
{
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// The Class for AuthenticationProvider
    /// </summary>
    public class AuthenticationProvider
    {
        /// <summary>
        /// Gets the login object.
        /// </summary>
        /// <param name="identityProvider">The identity provider.</param>
        /// <returns>The <see cref="ExternalAuthenticationProvider"/></returns>
        public ExternalAuthenticationProvider GetLoginObject(IdentityProvider identityProvider)
        {
            ExternalAuthenticationProvider provider = null;

            switch (identityProvider)
            {
                case IdentityProvider.LINKEDIN:
                    provider = new LinkedInAuthenticationProvider();
                    break;

                case IdentityProvider.AADHAAR:
                    provider = new AadhaarAuthenticationProvider();
                    break;

                case IdentityProvider.PHONE:
                    provider = new PhoneAuthenticationProvider();
                    break;

                case IdentityProvider.EMAIL:
                    provider = new EmailAuthenticationProvider();
                    break;

                case IdentityProvider.AZUREAD:
                    provider = new AzureADAuthenticationProvider();
                    break;

                default:
                    provider = new KaizalaAuthenticationProvider();
                    break;
            }

            return provider;
        }
    }
}
