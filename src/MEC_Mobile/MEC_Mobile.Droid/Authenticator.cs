// ***********************************************************************
// <copyright file="Authenticator.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using Android.Accounts;
    using Android.Content;
    using Android.OS;

    /// <summary>
    /// Defines the <see cref="Authenticator" />
    /// </summary>
    public class Authenticator : AbstractAccountAuthenticator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Authenticator"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public Authenticator(Context context) : base(context)
        {
        }

        /// <summary>
        /// The EditProperties
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="accountType">The accountType<see cref="string"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle EditProperties(AccountAuthenticatorResponse response, string accountType)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The AddAccount
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="accountType">The accountType<see cref="string"/></param>
        /// <param name="authTokenType">The authTokenType<see cref="string"/></param>
        /// <param name="requiredFeatures">The requiredFeatures<see cref="string[]"/></param>
        /// <param name="options">The options<see cref="Bundle"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle AddAccount(AccountAuthenticatorResponse response, string accountType, string authTokenType, string[] requiredFeatures, Bundle options)
        {
            return null;
        }

        /// <summary>
        /// The ConfirmCredentials
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="account">The account<see cref="Account"/></param>
        /// <param name="options">The options<see cref="Bundle"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle ConfirmCredentials(AccountAuthenticatorResponse response, Account account, Bundle options)
        {
            return null;
        }

        /// <summary>
        /// The GetAuthToken
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="account">The account<see cref="Account"/></param>
        /// <param name="authTokenType">The authTokenType<see cref="string"/></param>
        /// <param name="options">The options<see cref="Bundle"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle GetAuthToken(AccountAuthenticatorResponse response, Account account, string authTokenType, Bundle options)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The GetAuthTokenLabel
        /// </summary>
        /// <param name="authTokenType">The authTokenType<see cref="string"/></param>
        /// <returns>The <see cref="string"/></returns>
        public override string GetAuthTokenLabel(string authTokenType)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The UpdateCredentials
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="account">The account<see cref="Account"/></param>
        /// <param name="authTokenType">The authTokenType<see cref="string"/></param>
        /// <param name="options">The options<see cref="Bundle"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle UpdateCredentials(AccountAuthenticatorResponse response, Account account, string authTokenType, Bundle options)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The HasFeatures
        /// </summary>
        /// <param name="response">The response<see cref="AccountAuthenticatorResponse"/></param>
        /// <param name="account">The account<see cref="Account"/></param>
        /// <param name="features">The features<see cref="string[]"/></param>
        /// <returns>The <see cref="Bundle"/></returns>
        public override Bundle HasFeatures(AccountAuthenticatorResponse response, Account account, string[] features)
        {
            throw new NotImplementedException();
        }
    }
}
