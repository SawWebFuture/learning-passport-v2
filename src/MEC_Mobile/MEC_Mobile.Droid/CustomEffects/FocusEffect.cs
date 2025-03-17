using Android.Content;
using Android.OS;
using Android.Views.Accessibility;
using MEC_Mobile.Droid.CustomEffects;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ResolutionGroupName("Effects")]
[assembly: ExportEffect(typeof(FocusEffect), "FocusEffect")]
namespace MEC_Mobile.Droid.CustomEffects
{
    /// <summary>
    /// FocusEffect for accessibility focus on a control
    /// </summary>
    /// <seealso cref="Xamarin.Forms.Platform.Android.PlatformEffect" />
    public class FocusEffect : PlatformEffect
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
                    AccessibilityEvent e = AccessibilityEvent.Obtain();
                    e.SetSource(Control);
                    e.EventType = EventTypes.ViewFocused;
                    e.ClassName = nameof(AccessibilityEvent);
                    e.PackageName = Android.App.Application.Context.PackageName;
                    var parent = Control.Parent;
                    parent.RequestSendAccessibilityEvent(Control, e);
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