// ***********************************************************************
// <copyright file="SplashActivity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using Android.App;
    using Android.OS;

    /// <summary>
    /// Defines the <see cref="SplashActivity" />
    /// </summary>
    [Activity(Theme = "@style/splashscreen", MainLauncher = true, NoHistory = true)]

    public class SplashActivity : Activity
    {
        /// <summary>
        /// The OnCreate
        /// </summary>
        /// <param name="savedInstanceState">The savedInstanceState<see cref="Bundle"/></param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            this.StartActivity(typeof(MainActivity));
        }
    }
}
