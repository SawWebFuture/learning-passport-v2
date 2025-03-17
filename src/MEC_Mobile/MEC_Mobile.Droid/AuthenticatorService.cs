// ***********************************************************************
// <copyright file="AuthenticatorService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using Android.App;
    using Android.Content;
    using Android.OS;

    [Service(Name = "mec_mobile.droid.AuthenticatorService")]
    [IntentFilter(new[] { "android.accounts.AccountAuthenticator" })]
    [MetaData("android.accounts.AccountAuthenticator", Resource = "@xml/authenticator")]
    /// <summary>
    /// Defines the <see cref="AuthenticatorService" />
    /// </summary>
    public class AuthenticatorService : Service
    {
        /// <summary>
        /// Defines the _authenticator
        /// </summary>
        private Authenticator _authenticator;

        /// <summary>
        /// The OnCreate
        /// </summary>
        public override void OnCreate()
        {
            base.OnCreate();
            this._authenticator = new Authenticator(this);
        }

        /// <summary>
        /// The OnBind
        /// </summary>
        /// <param name="intent">The intent<see cref="Intent"/></param>
        /// <returns>The <see cref="IBinder"/></returns>
        public override IBinder OnBind(Intent intent)
        {
            return this._authenticator.IBinder;
        }
    }
}
