// ***********************************************************************
// <copyright file="WelcomeViewRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.WelcomeView), typeof(MEC_Mobile.Droid.CustomRenderers.WelcomeViewRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using Android.App;
    using Android.Content;
    using Android.Runtime;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.View;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Defines the <see cref="WelcomeViewRenderer" />
    /// </summary>
    internal class WelcomeViewRenderer : PageRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WelcomeViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public WelcomeViewRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WelcomeViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public WelcomeViewRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// Defines the view
        /// </summary>
        private WelcomeView view;

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{Page}"/></param>
        protected override void OnElementChanged(ElementChangedEventArgs<Page> e)
        {
            base.OnElementChanged(e);

            this.view = e.NewElement as WelcomeView;
            Activity activity = this.Context as Activity;
            if (this.view != null && activity != null)
            {
                this.view.PlatformParameters = LoginHelper.GetPlatformParameters(activity);
            }
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
               base.Dispose(disposing);
        }
    }
}
