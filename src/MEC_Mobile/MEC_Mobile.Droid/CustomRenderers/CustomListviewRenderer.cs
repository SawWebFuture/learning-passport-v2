// ***********************************************************************
// <copyright file="CustomListviewRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(Xamarin.Forms.ListView), typeof(MEC_Mobile.Droid.CustomRenderers.CustomListviewRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using Android.Content;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /*
     * Reference from below place
     * https://stackoverflow.com/questions/53497612/crash-when-restoring-android-state-abssavedstate-cannot-be-cast/53895270#53895270
     * https://github.com/xamarin/Xamarin.Forms/issues/2571 
     *
    */

    /// <summary>
    /// Defines the <see cref="CustomListviewRenderer" />
    /// </summary>
    internal class CustomListviewRenderer : ListViewRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomListviewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public CustomListviewRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{ListView}"/></param>
        protected override void OnElementChanged(ElementChangedEventArgs<ListView> e)
        {
            base.OnElementChanged(e);

            if (this.Control != null)
            {
                this.Control.Id = -1;
                this.Control.SaveEnabled = false;
            }
        }
    }
}