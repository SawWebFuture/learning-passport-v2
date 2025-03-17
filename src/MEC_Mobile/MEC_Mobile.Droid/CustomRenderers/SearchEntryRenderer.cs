// ***********************************************************************
// <copyright file="SearchEntryRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

using MEC_Mobile.Controls;

[assembly: Xamarin.Forms.ExportRenderer(typeof(SearchEntry), typeof(MEC_Mobile.Droid.CustomRenderers.SearchEntryRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using Android.Content;
    using Android.OS;
    using Android.Runtime;
    using Android.Widget;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Defines the <see cref="CustomEntryRenderer" />
    /// </summary>
    internal class SearchEntryRenderer : EntryRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SearchEntryRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public SearchEntryRenderer(Context context)
            : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchEntryRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public SearchEntryRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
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
                this.Control?.SetPadding(0, 5, 0, 5);
                if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
                {
                    this.Control?.SetTextCursorDrawable(Droid.Resource.Drawable.white_cursor);
                }
                else
                {
                    IntPtr IntPtrtextViewClass = JNIEnv.FindClass(typeof(TextView));
                    IntPtr mCursorDrawableResProperty = JNIEnv.GetFieldID(IntPtrtextViewClass, "mCursorDrawableRes", "I");

                    // whiteCursor is the xml file name which we defined above
                    JNIEnv.SetField(Control.Handle, mCursorDrawableResProperty, MEC_Mobile.Droid.Resource.Drawable.white_cursor);
                }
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
