// ***********************************************************************
// <copyright file="CoursesViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// CoursesViewModel updates the course view with respective course results and notification status
    /// </summary>
    internal class CoursesViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The user name
        /// </summary>
        private string userName;

        /// <summary>
        /// The error message visible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// The is empty state visible
        /// </summary>
        private bool isEmptyStateVisible;

        /// <summary>
        /// The empty state welcome text
        /// </summary>
        private string emptyStateWelcomeText;

        /// <summary>
        /// The error message
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// The no course image source
        /// </summary>
        private string noCourseImgSrc = string.Empty;

        /// <summary>
        /// The is find more course visible
        /// </summary>
        private bool isFindMoreCourseVisible;

        /// <summary>
        /// The notifications status icon
        /// </summary>
        private string notificationsStatusIcon;

        /// <summary>
        /// The announcement status icon
        /// </summary>
        private string announcementStatusIcon;

        /// <summary>
        /// The grid row2 height
        /// </summary>
        private GridLength gridRow2Height;

        /// <summary>
        /// The grid row3 height
        /// </summary>
        private GridLength gridRow3Height;

        /// <summary>
        /// The activity indicator vertical options
        /// </summary>
        private LayoutOptions activityIndicatorVerticalOptions;

        /// <summary>
        /// The activity indicator horizontal options
        /// </summary>
        private LayoutOptions activityIndicatorHorizontalOptions;

        /// <summary>
        /// The user name vertical options
        /// </summary>
        private LayoutOptions userNameVerticalOptions;

        /// <summary>
        /// The padding scroll view
        /// </summary>
        private Thickness paddingScrollView;

        /// <summary>
        /// The padding left
        /// </summary>
        private Thickness paddingLeft;

        /// <summary>
        /// The title font size
        /// </summary>
        private double titleFontSize;

        /// <summary>
        /// The activity indicator row
        /// </summary>
        private int activityIndicatorRow;

        /// <summary>
        /// The tile size
        /// </summary>
        private double tileSize;

        /// <summary>
        /// The scroll view column
        /// </summary>
        private int scrollViewColumn;

        /// <summary>
        /// The scroll view column span
        /// </summary>
        private int scrollViewColumnSpan;

        /// <summary>
        /// The scroll view row span
        /// </summary>
        private int scrollViewRowSpan;

        /// <summary>
        /// The error stack row
        /// </summary>
        private int errorStackRow;

        /// <summary>
        /// The scroll view row
        /// </summary>
        private int scrollViewRow;

        /// <summary>
        /// The is enable flex
        /// </summary>
        private bool isEnableFlex;

        /// <summary>
        /// The selected category
        /// </summary>
        private Category selectedCategory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoursesViewModel"/> class.
        /// </summary>
        public CoursesViewModel()
        {
            this.ErrorMessageVisible = false;
            this.IsEmptyStateVisible = false;
            this.IsFindMoreCourseVisible = false;
            this.IsLoading = true;
            this.EmptyStateWelcomeText = string.Format(AppResource.WelcomeTo, DeploymentConstants.AppTitle);
            this.DeviceHeight = Application.Current.MainPage.Height;
            this.DeviceWidth = Application.Current.MainPage.Width;
            this.CoursesData = new ObservableCollectionExtended<Course>();
            this.RegisteredCategories = new ObservableCollectionExtended<Category>();
            this.ItemClicked = new Command(this.CourseClicked);
            this.CategoryClicked = new Command(this.OnCategoryClicked);
            this.OnRefreshCommand = new Command(this.OnCourseListPullToRefresh);
            this.NoCourseImgSrc = IconConstantsHelper.EmptyState;
            this.SetGridParameters();
            this.ClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.announcementStatusIcon = IconConstantsHelper.NoticeBoardIcon;
            this.NotificationsStatusIcon = IconConstantsHelper.BellIcon;
            this.ClientConfigurationManager.GetUnreadNotificationsStatus(this.OnUnreadNotificationsStatusResult);
            this.ClientConfigurationManager.GetUnreadAnnouncementsStatus(this.OnUnreadAnnouncementsStatusResult);

            // Trigger the Sync Adapter to check and start downloading if any
            DependencyService.Get<ISyncManager>().PerformSync();
        }

        /// <summary>
        /// Gets courses on refresh.
        /// </summary>
        /// <param name="obj">The object.</param>
        private async void OnCourseListPullToRefresh(object obj)
        {
            try
            {
                this.IsRefreshing = true;
                await this.ShowCourses();
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in CourseViewModel.OnCourseListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// IsCoursesAvailableUpdateListener used to refresh the course list
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="eventArgs">The <see cref="ViewEventArgs{string}"/> instance containing the event data.</param> 
        public delegate void IsCoursesAvailableUpdateListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// ShowLoginView used to show the login page when the token expires
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public delegate void ShowLoginView(object sender, bool showLoginView);

        /// <summary>
        /// Occurs when [show login view on token failure].
        /// </summary>
        public event ShowLoginView ShowLoginViewOnTokenFailure;

        /// <summary>
        /// Occurs when [is courses available update].
        /// </summary>
        public event IsCoursesAvailableUpdateListener IsCoursesAvailableUpdate;

        /// <summary>
        /// Gets or sets the clicked course.
        /// </summary>
        public static Course ClickedCourse { get; set; }

        /// <summary>
        /// The scroll to
        /// </summary>
        public Action<double, double, bool> ScrollTo;

        /// <summary>
        /// Defines the coursesData
        /// </summary>
        private ObservableCollectionExtended<Course> coursesData;

        /// <summary>
        /// Gets or sets the courses data.
        /// </summary>
        public ObservableCollectionExtended<Course> CoursesData
        {
            get => this.coursesData;
            set
            {
                this.coursesData = value;
                this.RaisePropertyChanged("CoursesData");
            }
        }

        /// <summary>
        /// The selected category courses
        /// </summary>
        private ObservableCollectionExtended<Course> selectedCategoryCourses;

        /// <summary>
        /// Gets or sets the selected category courses.
        /// </summary>
        public ObservableCollectionExtended<Course> SelectedCategoryCourses
        {
            get => this.selectedCategoryCourses;

            set
            {
                this.selectedCategoryCourses = value;
                this.RaisePropertyChanged("SelectedCategoryCourses");
                this.SelectedCategoryName = this.selectedCategory != null ? this.selectedCategory.Name : AppResource.AllCourses;
            }
        }

        /// <summary>
        /// Defines the RegisteredCategories
        /// </summary>
        private ObservableCollection<Category> registeredCategories;

        /// <summary>
        /// Gets or sets the registered categories.
        /// </summary>
        public ObservableCollection<Category> RegisteredCategories
        {
            get => this.registeredCategories;

            set
            {
                this.registeredCategories = value;
                this.RaisePropertyChanged("RegisteredCategories");
            }
        }

        /// <summary>
        /// The selected category name
        /// </summary>
        private string selectedCategoryName;

        /// <summary>
        /// Gets or sets the name of the selected category.
        /// </summary>
        public string SelectedCategoryName
        {
            get => this.selectedCategoryName;

            set
            {
                this.selectedCategoryName = value;
                this.RaisePropertyChanged("SelectedCategoryName");
            }
        }

        /// <summary>
        /// The is refreshing
        /// </summary>
        private bool isRefreshing;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is refreshing.
        /// </summary>
        public bool IsRefreshing
        {
            get => this.isRefreshing;
            set
            {
                this.isRefreshing = value;
                this.RaisePropertyChanged("IsRefreshing");
            }
        }

        /// <summary>
        /// Gets or sets the notifications item.
        /// </summary>
        public ToolbarItem NotificationsItem { get; set; }

        /// <summary>
        /// Gets the item clicked.
        /// </summary>
        public ICommand ItemClicked { get; private set; }

        /// <summary>
        /// Gets the category clicked.
        /// </summary>
        public ICommand CategoryClicked { get; private set; }

        /// <summary>
        /// Gets the on refresh command.
        /// </summary>
        public ICommand OnRefreshCommand { get; private set; }

        /// <summary>
        /// Gets or sets the width of the device.
        /// </summary>
        public double DeviceWidth { get; set; }

        /// <summary>
        /// Gets or sets the height of the device.
        /// </summary>
        public double DeviceHeight { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        public string UserName
        {
            get => this.userName;

            set
            {
                this.userName = value;
                this.RaisePropertyChanged("UserName");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [error message visible].
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                this.RaisePropertyChanged("ErrorMessageVisible");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is empty state visible.
        /// </summary>
        public bool IsEmptyStateVisible
        {
            get => this.isEmptyStateVisible;

            set
            {
                this.isEmptyStateVisible = value;
                this.RaisePropertyChanged("IsEmptyStateVisible");
            }
        }

        /// <summary>
        /// Gets or sets the empty state welcome text.
        /// </summary>
        public string EmptyStateWelcomeText
        {
            get => this.emptyStateWelcomeText;

            set
            {
                this.emptyStateWelcomeText = value;
                this.RaisePropertyChanged("EmptyStateWelcomeText");
            }
        }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        public string ErrorMessage
        {
            get => this.errorMessage;

            set
            {
                this.errorMessage = value;
                this.RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// Gets or sets the no course image source.
        /// </summary>
        public string NoCourseImgSrc
        {
            get => this.noCourseImgSrc;

            set
            {
                this.noCourseImgSrc = value;
                this.RaisePropertyChanged("NoCourseImgSrc");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is find more course visible.
        /// </summary>
        public bool IsFindMoreCourseVisible
        {
            get => this.isFindMoreCourseVisible;

            set
            {
                this.isFindMoreCourseVisible = value;
                this.RaisePropertyChanged("IsFindMoreCourseVisible");
            }
        }

        /// <summary>
        /// Gets or sets the notifications status icon.
        /// </summary>
        public string NotificationsStatusIcon
        {
            get => this.notificationsStatusIcon;

            set
            {
                this.notificationsStatusIcon = value;
                this.RaisePropertyChanged("NotificationsStatusIcon");
            }
        }

        /// <summary>
        /// Gets or sets the announcement status icon.
        /// </summary>
        public string AnnouncementStatusIcon
        {
            get => this.announcementStatusIcon;

            set
            {
                this.announcementStatusIcon = value;
                this.RaisePropertyChanged("AnnouncementStatusIcon");
            }
        }

        /// <summary>
        /// Gets or sets the flex maximum columns.
        /// </summary>
        public int FlexMaxColumns { get; set; }

        /// <summary>
        /// Gets or sets the scroll view row.
        /// </summary>
        public int ScrollViewRow
        {
            get => this.scrollViewRow;

            set
            {
                this.scrollViewRow = value;
                this.RaisePropertyChanged("ScrollViewRow");
            }
        }

        /// <summary>
        /// Gets or sets the size of the tile.
        /// </summary>
        public double TileSize
        {
            get => this.tileSize;

            set
            {
                this.tileSize = value;
                this.RaisePropertyChanged("TileSize");
            }
        }

        /// <summary>
        /// Gets the find more course row.
        /// </summary>
        public int FindMoreCourseRow => this.scrollViewRow + 1;

        /// <summary>
        /// Gets or sets the scroll view column.
        /// </summary>
        public int ScrollViewColumn
        {
            get => this.scrollViewColumn;

            set
            {
                this.scrollViewColumn = value;
                this.RaisePropertyChanged("ScrollViewColumn");
            }
        }

        /// <summary>
        /// Gets or sets the scroll view column span.
        /// </summary>
        public int ScrollViewColumnSpan
        {
            get => this.scrollViewColumnSpan;

            set
            {
                this.scrollViewColumnSpan = value;
                this.RaisePropertyChanged("ScrollViewColumnSpan");
            }
        }

        /// <summary>
        /// Gets or sets the scroll view row span.
        /// </summary>
        public int ScrollViewRowSpan
        {
            get => this.scrollViewRowSpan;

            set
            {
                this.scrollViewRowSpan = value;
                this.RaisePropertyChanged("ScrollViewRowSpan");
            }
        }

        /// <summary>
        /// Gets or sets the error stack row.
        /// </summary>
        public int ErrorStackRow
        {
            get => this.errorStackRow;

            set
            {
                this.errorStackRow = value;
                this.RaisePropertyChanged("ErrorStackRow");
            }
        }

        /// <summary>
        /// Gets or sets the activity indicator row.
        /// </summary>
        public int ActivityIndicatorRow
        {
            get => this.activityIndicatorRow;

            set
            {
                this.activityIndicatorRow = value;
                this.RaisePropertyChanged("ActivityIndicatorRow");
            }
        }

        /// <summary>
        /// Gets or sets the size of the title font.
        /// </summary>
        public double TitleFontSize
        {
            get => this.titleFontSize;

            set
            {
                this.titleFontSize = value;
                this.RaisePropertyChanged("TitleFontSize");
            }
        }

        /// <summary>
        /// Gets or sets the padding left.
        /// </summary>
        public Thickness PaddingLeft
        {
            get => this.paddingLeft;

            set
            {
                this.paddingLeft = value;
                this.RaisePropertyChanged("PaddingLeft");
            }
        }

        /// <summary>
        /// Gets or sets the padding scroll view.
        /// </summary>
        public Thickness PaddingScrollView
        {
            get => this.paddingScrollView;

            set
            {
                this.paddingScrollView = value;
                this.RaisePropertyChanged("PaddingScrollView");
            }
        }

        /// <summary>
        /// Gets or sets the user name vertical options.
        /// </summary>
        public LayoutOptions UserNameVerticalOptions
        {
            get => this.userNameVerticalOptions;

            set
            {
                this.userNameVerticalOptions = value;
                this.RaisePropertyChanged("UserNameVerticalOptions");
            }
        }

        /// <summary>
        /// Gets or sets the activity indicator horizontal options.
        /// </summary> 
        public LayoutOptions ActivityIndicatorHorizontalOptions
        {
            get => this.activityIndicatorHorizontalOptions;

            set
            {
                this.activityIndicatorHorizontalOptions = value;
                this.RaisePropertyChanged("ActivityIndicatorHorizontalOptions");
            }
        }

        /// <summary>
        /// Gets or sets the activity indicator vertical options.
        /// </summary>
        public LayoutOptions ActivityIndicatorVerticalOptions
        {
            get => this.activityIndicatorVerticalOptions;

            set
            {
                this.activityIndicatorVerticalOptions = value;
                this.RaisePropertyChanged("ActivityIndicatorVerticalOptions");
            }
        }

        /// <summary>
        /// Gets or sets the flex view padding.
        /// </summary>
        public int FlexviewPadding { get; set; }

        /// <summary>
        /// Gets or sets the height of the grid row2.
        /// </summary>
        public GridLength GridRow2Height
        {
            get => this.gridRow2Height;

            set
            {
                this.gridRow2Height = value;
                this.RaisePropertyChanged("GridRow2Height");
            }
        }

        /// <summary>
        /// Gets or sets the height of the grid row3.
        /// </summary>
        public GridLength GridRow3Height
        {
            get => this.gridRow3Height;

            set
            {
                this.gridRow3Height = value;
                this.RaisePropertyChanged("GridRow3Height");
            }
        }

        /// <summary>
        /// Gets or sets the i client configuration manager.
        /// </summary>
        private IClientConfigurationManager ClientConfigurationManager { get; set; }

        /// <summary>
        /// Called when [courses result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewEventArgs">The <see cref="ViewEventArgs{Course}"/> instance containing the event data.</param>
        public void OnCoursesResult(object sender, ViewEventArgs<Course> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    this.IsRefreshing = false;
                    bool sortRequired = false;
                    if (viewEventArgs.Status == Status.Success)
                    {
                        if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                        {
                            this.RegisteredCategories.Clear();

                            viewEventArgs.Result.Select(course => course.CategoryName)
                            .Distinct()
                            .ToList()
                            .ForEach(categoryname =>
                            {
                                string categoryDisplayName = categoryname;
                                if (categoryDisplayName.Length > StringConstants.CategoryMaxDisplayLength)
                                {
                                    categoryDisplayName = string.Format("{0}{1}", categoryDisplayName.Substring(0, StringConstants.CategoryMaxDisplayLength), "...");
                                }

                                this.RegisteredCategories.Add(new Category { DisplayName = categoryDisplayName, Name = categoryname });
                            });

                            // sort the category by name
                            this.RegisteredCategories = new ObservableCollection<Category>(this.RegisteredCategories.OrderBy(c => c.Name));

                            // check and add all couses category
                            Category allCategory = this.RegisteredCategories.FirstOrDefault(c => c.Name.Equals(AppResource.AllCourses));
                            if (this.RegisteredCategories != null && allCategory == null)
                            {
                                allCategory = new Category() { DisplayName = AppResource.AllCourses, Name = AppResource.AllCourses, IsSelected = true };
                                this.RegisteredCategories.Insert(0, allCategory);
                            }
                            else
                            {
                                allCategory.IsSelected = true;
                                this.RegisteredCategories.Move(this.RegisteredCategories.IndexOf(allCategory), 0);
                            }

                            // select the All Courses category
                            this.selectedCategory = allCategory;
                            this.selectedCategory.IsSelected = true;
                            this.SelectedCategoryName = this.selectedCategory.Name;

                            ////if CourseData already has DB values then do comparision with server list and check
                            if (this.CoursesData.Count > 0)
                            {
                                foreach (Course course in viewEventArgs.Result)
                                {
                                    ////insert operation
                                    if (this.CoursesData.Any(p => p.Id == course.Id) == false)
                                    {
                                        this.CoursesData.Add(course);
                                        sortRequired = true;
                                    }
                                    ////update operation
                                    else
                                    {
                                        Course dbCourse = this.CoursesData.FirstOrDefault(p => p.Id == course.Id);
                                        if (!dbCourse.Compare(course))
                                        {
                                            int index = this.CoursesData.IndexOf(this.CoursesData.First(p => p.Id == course.Id));
                                            this.CoursesData[index] = course;
                                            sortRequired = true;
                                        }
                                    }
                                }

                                ////delete operation
                                foreach (Course course in this.CoursesData.ToList())
                                {
                                    if (viewEventArgs.Result.Any(p => p.Id == course.Id) == false)
                                    {
                                        this.CoursesData.Remove(course);
                                    }
                                }
                            }
                            ////CourseData is blank so directly add the results from vieweventargs to the list. No need to compare.
                            else
                            {
                                this.CoursesData.AddRange(viewEventArgs.Result);
                                sortRequired = true;
                            }
                            //// Catch thread marshalling exception:
                            try
                            {
                                //// Build horizontal layout for a desktop.

                                this.UpdateCourseAvailableStatus();
                            }
                            catch (Exception ex)
                            {
                                Manager.ErrorManager.ExceptionHandler.HandleException("Error on CoursesViewModel.UpdateCourseAvailableStatus: ", ex);
                            }

                            this.IsEmptyStateVisible = false;
                            this.ErrorMessageVisible = false;

                            //// Since this updates an ObservableCollection which is binded to the UI, avoiding unnecessary calls to it
                            if (sortRequired)
                            {
                                // Sort courses by name
                                this.CoursesData = new ObservableCollectionExtended<Course>(this.CoursesData.OrderBy(c => c.Name));
                            }

                            this.SelectedCategoryCourses = new ObservableCollectionExtended<Course>(this.CoursesData);
                        }
                        else
                        {
                            if (this.CoursesData.Count == 0)
                            {
                                this.IsEmptyStateVisible = true;
                                this.ErrorMessage = string.Format(AppResource.CoursesNotFound, ApiConstants.BaseUrl);
                            }
                        }
                    }
                    else if (viewEventArgs.Status == Status.RefreshTokenFailure)
                    {
                        if (ShowLoginViewOnTokenFailure != null)
                        {
                            this.ShowLoginViewOnTokenFailure.Invoke(this, true);
                        }

                        this.ErrorMessageVisible = true;
                        this.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        this.ErrorMessageVisible = true;
                        this.IsEmptyStateVisible = viewEventArgs.NoConent;
                        this.ErrorMessage = viewEventArgs.ErrorText;
                    }

                    this.IsLoading = false;
                    this.IsFindMoreCourseVisible = true;
                }
                catch (Exception ex)
                {
                    ExceptionHandler.HandleException("Error in CoursesViewModel.OnCoursesResult: ", ex);
                }

                if (viewEventArgs.BroadcastCoursesPresent)
                {
                    MessagingCenter.Send(this, StringConstants.CoursesFetchComplete);
                }
            });
        }

        /// <summary>
        /// Shows the courses.
        /// </summary>
        /// <returns> returns the status of the service result whether it has courses or not </returns>
        internal async Task<bool> ShowCourses()
        {
            this.IsLoading = !this.isRefreshing;

            MessagingCenter.Subscribe<CoursesViewModel>(this, StringConstants.CoursesFetchComplete, (sender) =>
            {
                MessagingCenter.Unsubscribe<CoursesViewModel>(this, StringConstants.CoursesFetchComplete);
                this.UpdateNotificationStatus();
            });

            return await this.ClientConfigurationManager.GetRegisteredCourses(CoursesViewModelLocator.CoursesViewModel.OnCoursesResult);
        }

        /// <summary>
        /// Updates the notification status.
        /// </summary>
        public void UpdateNotificationStatus()
        {
            this.ClientConfigurationManager.GetNewAnnouncements(this.OnUnreadAnnouncementsStatusResult);
            this.ClientConfigurationManager.GetNewNotifications(this.OnUnreadNotificationsStatusResult);
        }

        /// <summary>
        /// Courses the clicked.
        /// </summary>
        /// <param name="course">The course.</param>
        public async void CourseClicked(object course)
        {
            if (Device.Idiom == TargetIdiom.Phone)
            {
                if (App.NavRootpage is MasterDetailsView masterDetailsView)
                {
                    Course selectedCourse = (Course)course;
                    ClickedCourse = selectedCourse;
                    await masterDetailsView.Detail.Navigation.PushAsync(new LessonsView(selectedCourse));
                }
            }
            else
            {
                if (!this.isEnableFlex)
                {
                    this.IsLoading = false;
                    Course selectedCourse = (Course)course;
                    ClickedCourse = selectedCourse;
                    this.isEnableFlex = true;

                    if (App.NavRootpage is MasterDetailsView masterDetailsView && masterDetailsView.Detail != null
                        && masterDetailsView.Detail.Navigation != null)
                    {
                        await masterDetailsView.Detail.Navigation.PushAsync(new LessonsView(selectedCourse));
                    }

                    await Task.Run(async () =>
                    {
                        await Task.Delay(500);
                        this.isEnableFlex = false;
                    });
                }
            }
        }


        /// <summary>
        /// Categories the clicked.
        /// </summary>
        /// <param name="data">The data.</param>
        public void OnCategoryClicked(object data)
        {
            try
            {
                if (data is Category)
                {
                    this.IsLoading = true;

                    this.selectedCategory = data as Category;
                    this.RegisteredCategories.All(c => { c.IsSelected = false; return true; });
                    this.selectedCategory.IsSelected = true;

                    IEnumerable<Course> selectedCourses = this.selectedCategory.Name.Equals(AppResource.AllCourses) ? this.CoursesData :
                       this.CoursesData.Where(c => c.CategoryName.Equals(this.selectedCategory.Name));
                    this.SelectedCategoryCourses = new ObservableCollectionExtended<Course>(selectedCourses);
                    this.IsLoading = false;

                    if (Device.Idiom == TargetIdiom.Tablet)
                    {
                        ScrollTo?.Invoke(0, 0, true);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in CoursesViewModel.OnCategoryClicked: ", ex);
            }
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
            this.ClientConfigurationManager.UnRegisterCourseListener(CoursesViewModelLocator.CoursesViewModel.OnCoursesResult);
        }

        /// <summary>
        /// Sets the profile data.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        public void SetUserFirstName(string userName)
        {
            if (!string.IsNullOrEmpty(userName))
            {
                this.UserName = userName;
            }
            else
            {
                this.UserName = AppResource.BlankUsername;
            }
        }

        /// <summary>
        /// Sets the grid parameters.
        /// </summary>
        public void SetGridParameters()
        {
            if (StringConstants.IsPhone)
            {
                if (this.DeviceWidth > this.DeviceHeight)
                {
                    this.ScrollViewRow = 2;
                    this.ScrollViewRowSpan = 3;
                }
                else
                {
                    this.ScrollViewRow = 2;
                    this.ScrollViewRowSpan = 3;
                }

                this.FlexMaxColumns = 2;
                this.PaddingScrollView = new Thickness(25, 0, 25, 0);
                this.ScrollViewColumnSpan = 2;
                this.ErrorStackRow = 1;
                this.PaddingLeft = new Thickness(25, 0, -1, 10);
                this.FlexviewPadding = 132; // Update the padding variable according to the scrollview padding.
                this.TileSize = ((int)this.DeviceWidth - this.FlexviewPadding) / this.FlexMaxColumns;
                this.TitleFontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label));
                this.UserNameVerticalOptions = LayoutOptions.Start;
                this.ActivityIndicatorRow = 3;
                this.ActivityIndicatorHorizontalOptions = LayoutOptions.CenterAndExpand;
                this.ActivityIndicatorVerticalOptions = LayoutOptions.CenterAndExpand;
                this.GridRow2Height = new GridLength(1.8, GridUnitType.Star);
                this.GridRow3Height = new GridLength(6, GridUnitType.Star);
            }
            else if (!StringConstants.IsPhone && (this.DeviceHeight > this.DeviceWidth))
            {
                ////Potrait on Tablet
                this.GridRow2Height = new GridLength(1, GridUnitType.Star);
                this.GridRow3Height = new GridLength(10, GridUnitType.Star);
                this.FlexMaxColumns = 4;
                this.ScrollViewRow = 2;
                this.ScrollViewRowSpan = 3;
                this.ScrollViewColumnSpan = 2;
                this.ErrorStackRow = 3;
                this.PaddingLeft = new Thickness(25, 0, 10, 10);
                this.PaddingScrollView = new Thickness(50, 25, 50, 0);
                this.FlexviewPadding = 100; // Update the padding variable according to the scrollview padding.
                this.TileSize = ((int)this.DeviceWidth - this.FlexviewPadding) / StringConstants.TabletTileSize;
                this.TitleFontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label));
                this.UserNameVerticalOptions = LayoutOptions.CenterAndExpand;
                this.ActivityIndicatorRow = 3;
                this.ActivityIndicatorHorizontalOptions = LayoutOptions.FillAndExpand;
                this.ActivityIndicatorVerticalOptions = LayoutOptions.StartAndExpand;
            }
            else if (!StringConstants.IsPhone && (this.DeviceWidth > this.DeviceHeight))
            {
                ////Landscape On Tablet
                this.GridRow2Height = new GridLength(1, GridUnitType.Star);
                this.GridRow3Height = new GridLength(6, GridUnitType.Star);
                this.FlexMaxColumns = 4;
                this.ScrollViewRow = 2;
                this.ScrollViewRowSpan = 3;
                this.ScrollViewColumnSpan = 2;
                this.ErrorStackRow = 3;
                this.PaddingLeft = new Thickness(25, 0, 10, 10);
                this.PaddingScrollView = new Thickness(50, 25, 50, 0);
                this.FlexviewPadding = 100; // Update the padding variable according to the scrollview padding.
                this.TileSize = ((int)this.DeviceWidth - this.FlexviewPadding) / StringConstants.TabletTileSize;
                this.TitleFontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label));
                this.UserNameVerticalOptions = LayoutOptions.CenterAndExpand;
                this.ActivityIndicatorRow = 3;
                this.ActivityIndicatorHorizontalOptions = LayoutOptions.FillAndExpand;
                this.ActivityIndicatorVerticalOptions = LayoutOptions.StartAndExpand;
            }
            else
            {
                // Setting default values as phone view values.
                this.FlexMaxColumns = 2;
                this.ScrollViewRow = 0;
                this.ScrollViewRowSpan = 4;
                this.ScrollViewColumnSpan = 2;
                this.ErrorStackRow = 1;
                this.PaddingLeft = new Thickness(25, 0, 0, 10);
                this.PaddingScrollView = new Thickness(50, 25, 50, 0);
                this.TitleFontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label));
                this.UserNameVerticalOptions = LayoutOptions.Start;
                this.ActivityIndicatorRow = 3;
                this.ActivityIndicatorHorizontalOptions = LayoutOptions.CenterAndExpand;
                this.ActivityIndicatorVerticalOptions = LayoutOptions.CenterAndExpand;
                this.GridRow2Height = new GridLength(1.8, GridUnitType.Star);
                this.GridRow3Height = new GridLength(6, GridUnitType.Star);
            }
        }

        /// <summary>
        /// Updates the course available status.
        /// </summary>
        private void UpdateCourseAvailableStatus()
        {
            if (this.IsCoursesAvailableUpdate != null)
            {
                ViewEventArgs<string> viewerEventArgs = new ViewEventArgs<string>
                {
                    Status = Status.Success
                };

                this.IsCoursesAvailableUpdate?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// Called when [unread announcements status result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="statusArgs">The status arguments.</param>
        private void OnUnreadAnnouncementsStatusResult(object sender, ViewStatusArgs statusArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.AnnouncementStatusIcon = statusArgs.CurrentStatus ? NoticeBoardUnreadIcon : NoticeBoardIcon;
                MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                NavigationPage navPage = masterDetailsView?.Detail as NavigationPage;
                TabbedView tabView = navPage?.RootPage as TabbedView;
                if (tabView != null)
                {
                    tabView.NoticeBoardICon = this.AnnouncementStatusIcon;

                    // we have new announcements in notice board so reload them on appear of noticeboard view.
                    if (statusArgs.CurrentStatus && tabView.Children?.Count > 1 && tabView.Children[1] is NoticeBoardView noticeBoard)
                    {
                        noticeBoard.RefreshData = true;
                    }
                }
            });
        }

        /// <summary>
        /// Called when [unread notifications status result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="statusArgs">The status arguments.</param>
        private void OnUnreadNotificationsStatusResult(object sender, ViewStatusArgs statusArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.NotificationsStatusIcon = statusArgs.CurrentStatus ? BellUnreadIcon : BellIcon;
            });
        }
    }
}
