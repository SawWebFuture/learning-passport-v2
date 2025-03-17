// ***********************************************************************
// <copyright file="RtlFixScrollViewRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(Xamarin.Forms.ScrollView), typeof(MEC_Mobile.Droid.CustomRenderers.RtlFixScrollViewRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using Android.Content;
    using Android.Views;
    using Android.Widget;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Defines the <see cref="RtlFixScrollViewRenderer" />
    /// </summary>
    public class RtlFixScrollViewRenderer : ScrollViewRenderer
    {
        /// <summary>
        /// Defines the currentDirection
        /// </summary>
        internal LayoutDirection currentDirection;

        /// <summary>
        /// Initializes a new instance of the <see cref="RtlFixScrollViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public RtlFixScrollViewRenderer(Context context) : base(context)
        {
            this.currentDirection = this.LayoutDirection;
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="VisualElementChangedEventArgs"/></param>
        protected override void OnElementChanged(VisualElementChangedEventArgs e)
        {
            base.OnElementChanged(e);

            this.UpdateFlowDirection();

            if (e.OldElement != null)
            {
                e.OldElement.PropertyChanged -= this.OnElementPropertyChanged;
            }

            if (e.NewElement != null)
            {
                e.NewElement.PropertyChanged += this.OnElementPropertyChanged;
            }
        }

        /// <summary>
        /// The OnElementPropertyChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="System.ComponentModel.PropertyChangedEventArgs"/></param>
        private void OnElementPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == VisualElement.FlowDirectionProperty.PropertyName)
            {
                this.UpdateFlowDirection();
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

        /// <summary>
        /// The UpdateFlowDirection
        /// </summary>
        internal void UpdateFlowDirection()
        {
            if (this.Element is IVisualElementController controller)
            {
                this.LayoutDirection = controller.EffectiveFlowDirection.IsLeftToRight()
                    ? LayoutDirection.Ltr
                    : LayoutDirection.Rtl;
            }
        }

        /// <summary>
        /// The OnLayout
        /// </summary>
        /// <param name="changed">The changed<see cref="bool"/></param>
        /// <param name="left">The left<see cref="int"/></param>
        /// <param name="top">The top<see cref="int"/></param>
        /// <param name="right">The right<see cref="int"/></param>
        /// <param name="bottom">The bottom<see cref="int"/></param>
        protected override void OnLayout(bool changed, int left, int top, int right, int bottom)
        {
            base.OnLayout(changed, left, top, right, bottom);

            if (this.Element is Xamarin.Forms.ScrollView scrollView && (scrollView.Orientation == ScrollOrientation.Horizontal || scrollView.Orientation == ScrollOrientation.Both))
            {
                HorizontalScrollView horizontal = (HorizontalScrollView)this.GetChildAt(0);
                ViewGroup container = (ViewGroup)horizontal.GetChildAt(0);

                if (this.LayoutDirection == LayoutDirection.Rtl)
                {
                    if (container.ChildCount == 1)
                    {
                        ViewGroup content = (ViewGroup)container.GetChildAt(0);
                        int desiredWidth = content.Width;

                        container.Layout(0, 0, content.Width, content.Height);
                        content.Layout(0, 0, desiredWidth, content.Height);
                    }
                }

                if (this.LayoutDirection != this.currentDirection)
                {
                    this.currentDirection = this.LayoutDirection;

                    horizontal.ScrollX = this.LayoutDirection == LayoutDirection.Ltr
                        ? 0
                        : container.Right;
                }
            }
        }
    }
}
