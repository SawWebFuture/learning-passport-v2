using System;
using Android.Content;
using Android.OS;
using Android.Views.Accessibility;
using MEC_Mobile.Droid.CustomEffects;

using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportEffect(typeof(ListViewAccessibilityEffect), "ListViewAccessibilityEffect")]
namespace MEC_Mobile.Droid.CustomEffects
{
    /// <summary>
    /// FocusEffect for accessibility focus on a control
    /// </summary>
    /// <seealso cref="Xamarin.Forms.Platform.Android.PlatformEffect" />
    public class ListViewAccessibilityEffect : PlatformEffect
    {
        /// <summary>
        /// Method that is called after the effect is attached and made valid.
        /// </summary>
        /// <remarks>
        /// To be added.
        /// </remarks>
        protected override void OnAttached()
        {
            if (Control != null)
            {
                try
                {
                    this.Control.ImportantForAccessibility = Android.Views.ImportantForAccessibility.No;
                    this.Control.Focusable = true;
                }
                catch (Exception ex)
                {
                    Util.AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
            }
        }

        protected override void OnDetached()
        {
        }
    }
}