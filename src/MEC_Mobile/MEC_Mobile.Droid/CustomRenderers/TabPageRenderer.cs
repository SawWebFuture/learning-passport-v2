// ***********************************************************************
// <copyright file="TabPageRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.TabbedView), typeof(MEC_Mobile.Droid.CustomRenderers.TabPageRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using Android.Content;
    using Android.Runtime;
    using Android.Views;
    using BottomNavigationBar;
    using BottomNavigationBar.Listeners;
    using MEC_Mobile.View;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;
    using Color = Android.Graphics.Color;

    /// <summary>
    /// Defines the <see cref="TabPageRenderer" />
    /// </summary>
    internal class TabPageRenderer : VisualElementRenderer<TabbedView>, IOnTabClickListener
    {
        /// <summary>
        /// Defines the _bottomBar
        /// </summary>
        private BottomBar _bottomBar;

        /// <summary>
        /// Defines the _currentPage
        /// </summary>
        private Page _currentPage;

        /// <summary>
        /// Defines the _lastSelectedTabIndex
        /// </summary>
        private int _lastSelectedTabIndex = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="TabPageRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public TabPageRenderer(Context context) : base(context)
        {
            // Required to say packager to not to add child pages automatically
            this.AutoPackage = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TabPageRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public TabPageRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
            // Required to say packager to not to add child pages automatically
            this.AutoPackage = false;
        }

        /// <summary>
        /// The OnTabSelected
        /// </summary>
        /// <param name="position">The position<see cref="int"/></param>
        public void OnTabSelected(int position)
        {
            this.LoadPageContent(position);
        }

        /// <summary>
        /// The OnTabReSelected
        /// </summary>
        /// <param name="position">The position<see cref="int"/></param>
        public void OnTabReSelected(int position)
        {
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{TabbedView}"/></param>
        protected override void OnElementChanged(ElementChangedEventArgs<TabbedView> e)
        {
            base.OnElementChanged(e);

            if (e.OldElement != null)
            {
                this.ClearElement(e.OldElement);
            }

            if (e.NewElement != null)
            {
                this.InitializeElement(e.NewElement);
            }
        }

        /// <summary>
        /// The OnElementPropertyChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PropertyChangedEventArgs"/></param>
        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("CurrentPage"))
            {
                if (this._bottomBar != null)
                {
                    if (sender is TabbedView tabview)
                    {
                        IList<Page> tabChildren = tabview.Children;
                        int index = tabChildren.IndexOf(tabview.CurrentPage);
                        this._bottomBar.SelectTabAtPosition(index, true);
                    }
                }
            }

            if (e.PropertyName.Equals("NoticeBoardICon"))
            {
                if (this._bottomBar != null)
                {
                    TabbedView tabview = sender as TabbedView;
                    Page noticeBoardView = tabview.Children.LastOrDefault();
                    if (noticeBoardView != null)
                    {
                        noticeBoardView.Icon = tabview.NoticeBoardICon;
                        this.PopulateBottomBarItems(this._bottomBar, tabview.Children);
                    }
                }
            }
        }

        /// <summary>
        /// The Dispose
        /// </summary>
        /// <param name="disposing">The disposing<see cref="bool"/></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.ClearElement(this.Element);
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// The OnLayout
        /// </summary>
        /// <param name="changed">The changed<see cref="bool"/></param>
        /// <param name="l">The l<see cref="int"/></param>
        /// <param name="t">The t<see cref="int"/></param>
        /// <param name="r">The r<see cref="int"/></param>
        /// <param name="b">The b<see cref="int"/></param>
        protected override void OnLayout(bool changed, int l, int t, int r, int b)
        {
            if (this.Element == null)
            {
                return;
            }

            int width = r - l;
            int height = b - t;

            this._bottomBar.Measure(
                MeasureSpec.MakeMeasureSpec(width, MeasureSpecMode.Exactly),
                MeasureSpec.MakeMeasureSpec(height, MeasureSpecMode.AtMost));

            // We need to call measure one more time with measured sizes 
            // in order to layout the bottom bar properly
            this._bottomBar.Measure(
                MeasureSpec.MakeMeasureSpec(width, MeasureSpecMode.Exactly),
                MeasureSpec.MakeMeasureSpec(this._bottomBar.ItemContainer.MeasuredHeight, MeasureSpecMode.Exactly));

            int barHeight = this._bottomBar.ItemContainer.MeasuredHeight;

            this._bottomBar.Layout(0, b - barHeight, width, b);

            float density = Android.Content.Res.Resources.System.DisplayMetrics.Density;

            double contentWidthConstraint = width / density;
            double contentHeightConstraint = (height - barHeight) / density;

            if (this._currentPage != null)
            {
                IVisualElementRenderer renderer = Platform.GetRenderer(this._currentPage);

                renderer.Element.Measure(contentWidthConstraint, contentHeightConstraint);
                renderer.Element.Layout(new Rectangle(0, 0, contentWidthConstraint, contentHeightConstraint));

                renderer.UpdateLayout();
            }
        }

        /// <summary>
        /// The InitializeElement
        /// </summary>
        /// <param name="element">The element<see cref="TabbedView"/></param>
        private void InitializeElement(TabbedView element)
        {
            this.PopulateChildren(element);
        }

        /// <summary>
        /// The PopulateChildren
        /// </summary>
        /// <param name="element">The element<see cref="TabbedView"/></param>
        private void PopulateChildren(TabbedView element)
        {
            // Unfortunately bottom bar can not be reused so we have to
            // remove it and create the new instance
            this._bottomBar?.RemoveFromParent();

            this._bottomBar = this.CreateBottomBar(element.Children);
            this.AddView(this._bottomBar);

            this.LoadPageContent(0);
        }

        /// <summary>
        /// The ClearElement
        /// </summary>
        /// <param name="element">The element<see cref="TabbedView"/></param>
        private void ClearElement(TabbedView element)
        {
            if (this._currentPage != null)
            {
                IVisualElementRenderer renderer = Platform.GetRenderer(this._currentPage);

                if (renderer != null)
                {
                    renderer.View.RemoveFromParent();
                    renderer.View.Dispose();
                    renderer.Dispose();

                    this._currentPage = null;
                }

                if (this._bottomBar != null)
                {
                    this._bottomBar.RemoveFromParent();
                    this._bottomBar.Dispose();
                    this._bottomBar = null;
                }
            }
        }

        /// <summary>
        /// The CreateBottomBar
        /// </summary>
        /// <param name="pageIntents">The pageIntents<see cref="IEnumerable{Page}"/></param>
        /// <returns>The <see cref="BottomBar"/></returns>
        private BottomBar CreateBottomBar(IEnumerable<Page> pageIntents)
        {
            BottomBar bar = new BottomBar(this.Context);

            // TODO: Configure the bottom bar here according to your needs

            bar.SetOnTabClickListener(this);
            bar.UseFixedMode();
            bar.NoTabletGoodness();

            this.PopulateBottomBarItems(bar, pageIntents);

            bar.ItemContainer.SetBackgroundColor(Color.White);

            return bar;
        }

        /// <summary>
        /// The PopulateBottomBarItems
        /// </summary>
        /// <param name="bar">The bar<see cref="BottomBar"/></param>
        /// <param name="pages">The pages<see cref="IEnumerable{Page}"/></param>
        private void PopulateBottomBarItems(BottomBar bar, IEnumerable<Page> pages)
        {
            IEnumerable<BottomBarTab> barItems = pages.Select(x => new BottomBarTab(this.Resources.GetDrawable(x.Icon), x.Title));

            bar.SetItems(barItems.ToArray());
        }

        /// <summary>
        /// The LoadPageContent
        /// </summary>
        /// <param name="position">The position<see cref="int"/></param>
        private void LoadPageContent(int position)
        {
            this.ShowPage(position);
        }

        /// <summary>
        /// The ShowPage
        /// </summary>
        /// <param name="position">The position<see cref="int"/></param>
        private void ShowPage(int position)
        {
            if (position != this._lastSelectedTabIndex)
            {
                this.Element.CurrentPage = this.Element.Children[position];

                if (this.Element.CurrentPage != null)
                {
                    this.LoadPageContent(this.Element.CurrentPage);
                }
            }

            this._lastSelectedTabIndex = position;
        }

        /// <summary>
        /// The LoadPageContent
        /// </summary>
        /// <param name="page">The page<see cref="Page"/></param>
        private void LoadPageContent(Page page)
        {
            this.UnloadCurrentPage();

            this._currentPage = page;

            this.LoadCurrentPage();

            this.Element.CurrentPage = this._currentPage;
        }

        /// <summary>
        /// The LoadCurrentPage
        /// </summary>
        private void LoadCurrentPage()
        {
            IVisualElementRenderer renderer = Platform.GetRenderer(this._currentPage);

            if (renderer == null)
            {
                renderer = Platform.CreateRendererWithContext(this._currentPage, MainActivity.Instance);
                Platform.SetRenderer(this._currentPage, renderer);

                this.AddView(renderer.View);
            }
            else
            {
                // As we show and hide pages manually OnAppearing and OnDisappearing
                // workflow methods won't be called by the framework. Calling them manually...
                BaseContentView basePage = this._currentPage as BaseContentView;
                basePage?.SendAppearing();
            }

            renderer.View.Visibility = ViewStates.Visible;
        }

        /// <summary>
        /// The UnloadCurrentPage
        /// </summary>
        private void UnloadCurrentPage()
        {
            if (this._currentPage != null)
            {
                BaseContentView basePage = this._currentPage as BaseContentView;
                basePage?.SendDisappearing();

                IVisualElementRenderer renderer = Platform.GetRenderer(this._currentPage);

                if (renderer != null)
                {
                    renderer.View.Visibility = ViewStates.Invisible;
                }
            }
        }
    }
}
