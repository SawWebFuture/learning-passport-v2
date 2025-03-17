using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Xamarin.Forms;
using MEC_Mobile.View;
using MEC_Mobile.Droid.CustomRenderers;
using Xamarin.Forms.Platform.Android;
using Microsoft.Identity.Client;

[assembly: ExportRenderer(typeof(WelcomeView), typeof(WelcomeViewRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    class WelcomeViewRenderer : PageRenderer
    {
        WelcomeView view;
        protected override void OnElementChanged(ElementChangedEventArgs<Page> e)
        {
            base.OnElementChanged(e);

            view = e.NewElement as WelcomeView;
            var activity = this.Context as Activity;
            view.PlatformParameters = new PlatformParameters(activity);
        }
    }
}