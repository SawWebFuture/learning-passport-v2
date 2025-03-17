// ***********************************************************************
// <copyright file="CustomEntryRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(Xamarin.Forms.Entry), typeof(MEC_Mobile.Droid.CustomRenderers.CustomEntryRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using Android.Content;
    using Android.Runtime;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /*
     * Reference from above place
     * https://forums.xamarin.com/discussion/96991/how-to-remove-underline-in-entry 
     * https://gist.github.com/dkudelko/42f2d5bc1c8b3aba1d3d 
     *
    */
    /// <summary>
    /// Defines the <see cref="CustomEntryRenderer" />
    /// </summary>
    internal class CustomEntryRenderer : EntryRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEntryRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public CustomEntryRenderer(Context context)
            : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEntryRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public CustomEntryRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{Entry}"/></param>
        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);

            if (this.Control != null)
            {
                this.Control?.SetBackgroundColor(Android.Graphics.Color.Transparent);                
                this.Control.ImeOptions = (Android.Views.InputMethods.ImeAction)Android.Views.InputMethods.ImeFlags.NoExtractUi;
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
