// ***********************************************************************
// <copyright file="LoginHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Helpers
{
    using Android.App;
    using Android.Content;
    using MEC_Mobile.Helpers;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="LoginHelper" />
    /// </summary>
    internal static class LoginHelper
    {
        /// <summary>
        /// The GetPlatformParameters
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        /// <returns>The <see cref="object"/></returns>
        public static object GetPlatformParameters(Activity activity)
        {
            if (StringConstants.loginFlowType == LoginFlowType.AzureAD)
            {
                return new Microsoft.IdentityModel.Clients.ActiveDirectory.PlatformParameters(activity);
            }
            else
            {
                return new Microsoft.Identity.Client.PlatformParameters(activity);
            }
        }

        /// <summary>
        /// The SetAuthenticationAgentContinuationEventArgs
        /// </summary>
        /// <param name="requestCode">The requestCode<see cref="int"/></param>
        /// <param name="resultCode">The resultCode<see cref="Result"/></param>
        /// <param name="data">The data<see cref="Intent"/></param>
        public static void SetAuthenticationAgentContinuationEventArgs(int requestCode, Result resultCode, Intent data)
        {
            if (StringConstants.loginFlowType == LoginFlowType.AzureAD)
            {
                Microsoft.IdentityModel.Clients.ActiveDirectory.AuthenticationAgentContinuationHelper.SetAuthenticationAgentContinuationEventArgs(requestCode, resultCode, data);
            }
            else
            {
                Microsoft.Identity.Client.AuthenticationAgentContinuationHelper.SetAuthenticationAgentContinuationEventArgs(requestCode, resultCode, data);
            }
        }
    }
}
