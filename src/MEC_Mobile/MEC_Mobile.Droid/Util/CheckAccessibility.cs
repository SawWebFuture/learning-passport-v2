// ***********************************************************************
// <copyright file="CheckAccessibility.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

using Android.AccessibilityServices;
using Android.Content;
using Android.Views.Accessibility;
using MEC_Mobile.Helpers;
using System;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.CheckAccessibility))]
namespace MEC_Mobile.Droid.Util
{
    /// <summary>
    /// Check Accessibility implementation
    /// </summary>
    public class CheckAccessibility : ICheckAccessibility
    {
        /// <summary>
        /// Determines whether [is accessibility enabled].
        /// </summary>
        /// <returns>
        /// <c>true</c> if [is accessibility enabled]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessibilityEnabled()
        {
            try
            {
                AccessibilityManager am = (AccessibilityManager)Android.App.Application.Context.GetSystemService(Context.AccessibilityService);

                // am.IsEnabled value is true for hign end devices even though the accessibility is disabled so GetEnabledAccessibilityServiceList with FeedbackFlags.Spoken
                // helps in fetching accessibility services which are screen readers.
                return am?.GetEnabledAccessibilityServiceList(FeedbackFlags.Spoken)?.Count > 0;
            }
            catch (Exception ex)
            {
                Util.AppCenterSDK_Android.Instance.TrackCustomException(ex);
                return false;
            }

        }
    }
}