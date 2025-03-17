// ***********************************************************************
// <copyright file="ProgressRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(Xamarin.Forms.ProgressBar), typeof(MEC_Mobile.Droid.CustomRenderers.ProgressRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using Android.Content;
    using Android.Graphics;
    using Android.Runtime;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Defines the <see cref="ProgressRenderer" />
    /// </summary>
    internal class ProgressRenderer : ProgressBarRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProgressRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public ProgressRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProgressRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public ProgressRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{ProgressBar}"/></param>
        protected override void OnElementChanged(ElementChangedEventArgs<ProgressBar> e)
        {
            base.OnElementChanged(e);
            if (e.NewElement == null)
                return;

            if (this.Control != null)
            {
                this.UpdateBarColor();
            }
        }

        /// <summary>
        /// The UpdateBarColor
        /// </summary>
        private void UpdateBarColor()
        {
            ProgressBar element = this.Element as ProgressBar;
            this.Control.IndeterminateDrawable.SetColorFilter(Android.Graphics.Color.Gray, PorterDuff.Mode.SrcIn);
            this.Control.ProgressDrawable.SetColorFilter(Android.Graphics.Color.Gray, PorterDuff.Mode.SrcIn);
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
