// ***********************************************************************
// <copyright file="UnRegisteredTabletCoursesView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// UnRegisteredTabletCoursesView to show all registered and unregistered courses to register the unregister courses
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UnRegisteredTabletCoursesView : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// The other courses model
        /// </summary>
        private UnRegisteredCoursesModel unRegisteredCoursesModel;

        /// <summary>
        /// The listener view
        /// </summary>
        private CourseView listenerView;

        /// <summary>
        /// Defines the width
        /// </summary>
        private double width;

        /// <summary>
        /// Defines the height
        /// </summary>
        private double height;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnRegisteredTabletCoursesView"/> class.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public UnRegisteredTabletCoursesView(CourseView parentView)
        {
            this.InitializeComponent();
            this.listenerView = parentView;
            this.Title = AppResource.FindMoreCourses;
            this.unRegisteredCoursesModel = new UnRegisteredCoursesModel(parentView);
            this.unRegisteredCoursesModel.showLoginViewOnTokenFailure += ShowLoginView;
            this.BindingContext = this.unRegisteredCoursesModel;
        }

        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        public void NavigateViewHandling(string token)
        {
        }

        /// <summary>
        /// Shows the login view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public async void ShowLoginView(object sender, bool showLoginView)
        {
            this.SetViewUpdateListener(this);
            this.SubscribeForAuthToken();
            await this.Navigation.PushModalAsync(new WelcomeView(this));
        }

        /// <summary>
        /// The Category_ItemSelected
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="SelectedItemChangedEventArgs"/></param>
        public void Category_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            ListView listView = (ListView)sender;
            ((ListView)sender).SelectedItem = null;
        }

        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            this.unRegisteredCoursesModel.GetUnregisteredCategoriesDataFromService();
        }

        /// <summary>
        /// Indicates that the <see cref="T:Xamarin.Forms.Page" /> has been assigned a size.
        /// </summary>
        /// <param name="width">The width allocated to the <see cref="T:Xamarin.Forms.Page" />.</param>
        /// <param name="height">The height allocated to the <see cref="T:Xamarin.Forms.Page" />.</param>
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);

            try
            {
                if (width != this.width || height != this.height)
                {
                    this.width = width;
                    this.height = height;
                    Course.ProgressStackWidth = Application.Current.MainPage.Width - (StringConstants.PhoneTileLeftMargin * 2);
                    if (Device.Idiom == TargetIdiom.Tablet)
                    {
                        // Using collection view on tablet
                        CollectionView courseCollectionView = new CollectionView
                        {
                            ItemSizingStrategy = ItemSizingStrategy.MeasureFirstItem,
                            BackgroundColor = Color.White,
                            ItemTemplate = new DataTemplate(typeof(CategoryUnregisteredCourseTemplate)),
                            SelectionMode = SelectionMode.Single
                        };

                        courseCollectionView.SelectionChanged += this.CourseCollectionView_SelectionChanged;
                        courseCollectionView.SetBinding(CollectionView.ItemsSourceProperty, nameof(this.unRegisteredCoursesModel.SelectedCategoryCourses));

                        int availableWidth = (int)width;
                        if (this.unRegisteredCoursesModel.CategorySectionVisible)
                        {
                            availableWidth = (int)(width * 0.75);
                        }

                        int span = (int)(availableWidth / StringConstants.TabletTileSize);

                        // Make sure there is space for margin between items.
                        while (availableWidth - (span * StringConstants.TabletTileSize) < (span * StringConstants.CourseTileHorizontalMargin))
                        {
                            span = span - 1;
                        }

                        int leftOverSpace = (int)(availableWidth - (StringConstants.TabletTileSize * span)) - (span * StringConstants.CourseTileHorizontalMargin);
                        this.CoursesStack.Padding = new Thickness(leftOverSpace / 2, 0);

                        // The ItemsLayout property binding is not working as there is an Open bug on collection view
                        courseCollectionView.ItemsLayout = new GridItemsLayout(span, ItemsLayoutOrientation.Vertical);
                        this.CoursesStack.Children.Clear();
                        this.CoursesStack.Children.Add(courseCollectionView);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in UnRegisteredTabletCoursesView.OnSizeAllocated(): ", ex);
            }
        }        

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
            {
                UtilityHelper.SetAccessibilityFocusToControl(this.CourseSearchBar);
            }
        }

        /// <summary>
        /// Application developers can override this method to provide behavior when the back button is pressed.
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            return base.OnBackButtonPressed();
        }

        /// <summary>
        /// Called when [disappearing].
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.unRegisteredCoursesModel.OnViewDisappear();
        }

        /// <summary>
        /// Handles the SelectionChanged event of the CourseCollectionView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void CourseCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CollectionView courseCollectionView = sender as CollectionView;
            if (courseCollectionView.SelectedItem != null)
            {
                this.unRegisteredCoursesModel.CourseClicked(courseCollectionView.SelectedItem);
                courseCollectionView.SelectedItem = null;
            }
        }

        /// <summary>
        /// Handles the Clicked event of the Registration Button control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void RegistrationBtn_Clicked(object sender, EventArgs e)
        {
            Button applyBtn = (Button)sender;
            Course selectedCourse = (Course)applyBtn.CommandParameter;

            Status result = await this.unRegisteredCoursesModel.RegisterCourse(selectedCourse);
            if (result != Status.Success)
            {
                await App.Current.MainPage.DisplayAlert(selectedCourse.Name, AppResource.CourseRegisterFailure, AppResource.OKTitle);
            }
            else
            {
                /**
                 * Update course list of courseView
                 */
                CourseView.IsRefreshCourseList = true;
            }
        }        
    }
}
