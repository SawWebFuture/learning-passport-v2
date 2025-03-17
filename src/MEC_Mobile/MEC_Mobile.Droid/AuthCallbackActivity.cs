// ***********************************************************************
// <copyright file="AuthCallbackActivity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace mec_mobile.droid
{
    using Android.App;
    using Android.Content.PM;
    using Android.OS;
    using MEC_Mobile.Droid.Util;

    /// <summary>
    /// Defines the <see cref="AuthCallbackActivity" />
    /// </summary>
    [Activity(NoHistory = true, LaunchMode = LaunchMode.SingleTop)]
    public class AuthCallbackActivity : Activity
    {
        /// <summary>
        /// The OnCreate
        /// </summary>
        /// <param name="savedInstanceState">The savedInstanceState<see cref="Bundle"/></param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Platform.OnResume(this.Intent);
            this.Finish();
        }
    }
}
