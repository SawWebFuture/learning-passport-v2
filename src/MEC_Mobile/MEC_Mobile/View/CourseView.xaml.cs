// ***********************************************************************
// <copyright file="CourseView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using Rg.Plugins.Popup.Extensions;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// CourseView used to show the list of courses
    /// </summary>
    public partial class CourseView : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// The i client configuration manager
        /// </summary>
        private IClientConfigurationManager clientConfigurationManager;

        /// <summary>
        /// The width
        /// </summary>
        private double width = 0;

        /// <summary>
        /// The height
        /// </summary>
        private double height = 0;

        /// <summary>
        /// The portrait template of Course List on phone
        /// </summary>
        private DataTemplate portraitTemplate;

        /// <summary>
        /// The landscape template of Course List on phone
        /// </summary>
        private DataTemplate landscapeTemplate;

        /// <summary>
        /// The is refresh course list
        /// </summary>
        public static bool IsRefreshCourseList = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseView"/> class.
        /// </summary>
        public CourseView()
        {
            this.InitializeComponent();

            // Use Collection view on tablet and ListView on phones
            if (Device.Idiom == TargetIdiom.Phone)
            {
                this.portraitTemplate = new DataTemplate(typeof(CourseViewCell));
                this.landscapeTemplate = new DataTemplate(typeof(CourseViewCellLandscape));
                this.CourseListView.ItemTemplate = this.portraitTemplate;
                this.CourseListView.ItemTapped += this.CourseListView_ItemTapped;
            }

            this.clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            CoursesViewModelLocator.CoursesViewModel.IsCoursesAvailableUpdate += this.UpdateCourseAvailableStatus;
            CoursesViewModelLocator.CoursesViewModel.ShowLoginViewOnTokenFailure += this.ShowLoginView;
            Task.Run(async () => await CoursesViewModelLocator.CoursesViewModel.ShowCourses());
            Task.Run(async () => await this.CheckForNewMandatoryFields());
            if (Device.Idiom == TargetIdiom.Tablet)
            {
                CoursesViewModelLocator.CoursesViewModel.ScrollTo = this.ScrollTo;
            }
        }

        /// <summary>
        /// Handles the ItemTapped event of the CourseListView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ItemTappedEventArgs"/> instance containing the event data.</param>
        private void CourseListView_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            try
            {
                if (e.Item == null)
                {
                    return;
                }

                if (sender is ListView lv)
                {
                    CoursesViewModelLocator.CoursesViewModel.CourseClicked(lv.SelectedItem);

                    // Pause a bit to allow the preselect hint.
                    Task.Delay(500);

                    // Deselect the item.
                    lv.SelectedItem = null;
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on CourseView.CourseListView_ItemTapped ", ex);
            }
        }

        /// <summary>
        /// Launches the find more course.
        /// </summary>
        /// <param name="s">The s.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public async void LaunchFindMoreCourse(object s, EventArgs e)
        {
            if (Device.Idiom == TargetIdiom.Phone)
            {
                await this.Navigation.PushAsync(new UnRegisteredCoursesView(this));
            }
            else
            {
                await this.Navigation.PushAsync(new UnRegisteredTabletCoursesView(this));
            }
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
        /// Called when the <see cref="T:Xamarin.Forms.Page" />'s <see cref="P:Xamarin.Forms.Element.Parent" /> property has changed.
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                CoursesViewModelLocator.CoursesViewModel.IsCoursesAvailableUpdate -= this.UpdateCourseAvailableStatus;
                CoursesViewModelLocator.CoursesViewModel.ShowLoginViewOnTokenFailure -= this.ShowLoginView;
            }
        }

        /// <summary>
        /// Called when [disappearing].
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            CoursesViewModelLocator.CoursesViewModel.OnViewDisappear();
        }

        /// <summary>
        /// Called when [appearing].
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            DependencyService.Get<IOfflineScheduler>().OfflineJobScheduler();
            if (this.DiffTime > StringConstants.ApiWaitingDuration && this.callTime != null)
            {
                bool getCoursesResponse = await CoursesViewModelLocator.CoursesViewModel.ShowCourses();
            }

            if (IsRefreshCourseList)
            {
                IsRefreshCourseList = false;
                bool getCoursesResponse = await this.ShowLocalCourses();
            }
        }

        /// <summary>
        /// Checks for new mandatory fields.
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task CheckForNewMandatoryFields()
        {
            if (CrossConnectivity.Current.IsConnected)
            {
                this.clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();
                var currentUserFieldsDetails = await this.clientConfigurationManager.GetUserProfileDetailsFromService();
                if (currentUserFieldsDetails.Item1 != null && currentUserFieldsDetails.Item1.Any())
                {
                    // Update UserName as we have updated details.
                    this.UpdateUserFirstName(currentUserFieldsDetails.Item1);

                    List<UserProfileItem> newMandatoryFields = currentUserFieldsDetails.Item1.Where(x => x.Mandatory == true && UtilityHelper.ProfileFieldTypeHelper(x)).ToList();
                    if (newMandatoryFields != null && newMandatoryFields.Any())
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            this.Navigation.PushPopupAsync(new MandatoryProfileFieldsPopupView(currentUserFieldsDetails.Item1));
                        });
                    }
                }
            }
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
                if (width > 0 && height > 0)
                {
                    if (width != this.width || height != this.height)
                    {
                        this.width = width;
                        this.height = height;

                        Course.ProgressStackWidth = Application.Current.MainPage.Width - (StringConstants.PhoneTileLeftMargin * 2);

                        if (Device.Idiom == TargetIdiom.Phone)
                        {
                            this.CourseListView.ItemTemplate = width > height ? this.landscapeTemplate : this.portraitTemplate;
                        }
                        else
                        {
                            // Using collection view on tablet
                            CollectionView courseCollectionView = new CollectionView
                            {
                                ItemSizingStrategy = ItemSizingStrategy.MeasureFirstItem,
                                ItemTemplate = new DataTemplate(typeof(CourseItemTablet)),
                                SelectionMode = SelectionMode.Single,
                                BackgroundColor = Color.Transparent
                            };

                            courseCollectionView.SelectionChanged += this.CourseCollectionView_SelectionChanged;
                            courseCollectionView.SetBinding(CollectionView.ItemsSourceProperty, nameof(CoursesViewModelLocator.CoursesViewModel.SelectedCategoryCourses));

                            int availableWidth = (int)(width * 0.75);

                            int span = (int)(availableWidth / StringConstants.TabletTileSize);

                            // Make sure there is space for margin between items.
                            while (availableWidth - (span * StringConstants.TabletTileSize) < (span * StringConstants.CourseTileHorizontalMargin))
                            {
                                span = span - 1;
                            }

                            int leftOverSpace = (int)(availableWidth - (StringConstants.TabletTileSize * span)) - (span * StringConstants.CourseTileHorizontalMargin);
                            this.CoursesStack.Padding = new Thickness(leftOverSpace / 2, 0);

                            // The ItemsLayout property binding from Xaml is not working as there is an Open bug on collection view
                            courseCollectionView.ItemsLayout = new GridItemsLayout(span, ItemsLayoutOrientation.Vertical);
                            this.CoursesStack.Children.Clear();
                            this.CoursesStack.Children.Add(courseCollectionView);
                        }

                        if (CoursesViewModelLocator.CoursesViewModel != null)
                        {
                            CoursesViewModelLocator.CoursesViewModel.DeviceWidth = width;
                            CoursesViewModelLocator.CoursesViewModel.DeviceHeight = height;
                            CoursesViewModelLocator.CoursesViewModel.SetGridParameters();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in CourseView.OnSizeAllocated(): ", ex);
            }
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
                CoursesViewModelLocator.CoursesViewModel.CourseClicked(courseCollectionView.SelectedItem);
                courseCollectionView.SelectedItem = null;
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
        /// Handles the Activated event of the FindCoursesItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FindCoursesItem_Activated(object sender, EventArgs e)
        {
            this.LaunchFindMoreCourse(sender, e);
        }

        /// <summary>
        /// Handles the Activated event of the NotificationsItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void NotificationsItem_Activated(object sender, EventArgs e)
        {
            ToolbarItem item = (ToolbarItem)sender;
            item.Icon = IconConstantsHelper.BellIcon;
            await this.Navigation.PushAsync(new NotificationsView());
        }

        /// <summary>
        /// Shows the local courses.
        /// </summary>
        /// <returns> returns the status of the service result whether it has courses or not </returns>
        private async Task<bool> ShowLocalCourses()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                CoursesViewModelLocator.CoursesViewModel.IsLoading = true;
                CoursesViewModelLocator.CoursesViewModel.IsFindMoreCourseVisible = false;
            });
            return await this.clientConfigurationManager.GetRegisteredLocalCourses(CoursesViewModelLocator.CoursesViewModel.OnCoursesResult);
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
        /// Updates the course available status.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            Task.Run(async () => await CoursesViewModelLocator.CoursesViewModel.ShowCourses());
        }

        /// <summary>
        /// Updates the course available status.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="eventArgs">The <see cref="ViewEventArgs{string}"/> instance containing the event data.</param>
        private void UpdateCourseAvailableStatus(object sender, ViewEventArgs<string> eventArgs)
        {
            if (eventArgs.Status == Status.Success)
            {
                this.callTime = DateTime.Now;
            }
        }

        /// <summary>
        /// Updates the first name of the user.
        /// </summary>
        /// <param name="updatedProfileFields">The updated profile fields.</param>
        private void UpdateUserFirstName(List<UserProfileItem> updatedProfileFields)
        {
            // Update user first name in home page if the updated field is First Name
            string profileElement = updatedProfileFields.Where(x => x.MappingId == (int)ProfileFields.FirstName)?.FirstOrDefault()?.Value?.ToString();
            if (!string.IsNullOrEmpty(profileElement))
            {
                string userFirstName = string.Format(CultureInfo.InvariantCulture, "{0} {1}!", AppResource.Hi, profileElement);

                CoursesViewModelLocator.CoursesViewModel.SetUserFirstName(userFirstName);
                MessagingCenter.Send(this, StringConstants.MessageAuthToken, userFirstName);
                MasterView masterDetailsView = (MasterView)((MasterDetailsView)App.Current.MainPage).Master;
                if (masterDetailsView != null)
                {
                    masterDetailsView.SetProfileData();
                    masterDetailsView.UpdateUserName(userFirstName);
                }
            }
        }

        /// <summary>
        /// Scrolls the collection view to index.
        /// </summary>
        /// <param name="index">The index.</param>
        private void ScrollTo(double x, double y, bool animate = true)
        {
            this.CourseScrollView.ScrollToAsync(x, y, animate);
        }
    }
}
