// ***********************************************************************
// <copyright file="UnRegisteredCoursesModel.cs" 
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
    using System.ComponentModel;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.View;
    using MEC_Mobile.View.ContentViews;
    using Plugin.Connectivity;
    using Rg.Plugins.Popup.Extensions;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// UnRegisteredCoursesModel shows the registered and unregistered courses from where user can register the courses
    /// </summary>
    internal class UnRegisteredCoursesModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// ShowLoginView is used to call the login functionality once the token was expired
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public delegate void ShowLoginView(object sender, bool showLoginView);

        /// <summary>
        /// Occurs when [show login view on token failure].
        /// </summary>
        public event ShowLoginView showLoginViewOnTokenFailure;

        /// <summary>
        /// Gets or sets the i client configuration manager.
        /// </summary>
        private IClientConfigurationManager iClientConfigurationManager { get; set; }

        /// <summary>
        /// Defines the unRegisteredCategories
        /// </summary>
        private ObservableCollection<Category> unRegisteredCategories;

        /// <summary>
        /// Gets or sets the un registered categories.
        /// </summary>
        public ObservableCollection<Category> UnRegisteredCategories
        {
            get => this.unRegisteredCategories;

            set
            {
                this.unRegisteredCategories = value;
                this.RaisePropertyChanged("UnRegisteredCategories");
            }
        }

        /// <summary>
        /// Gets or sets the un registered courses.
        /// </summary>
        public ObservableCollection<Course> UnRegisteredCourses { get; set; }

        /// <summary>
        /// The un register banner visible
        /// </summary>
        private bool unRegisterBannerVisible;

        /// <summary>
        /// Gets or sets a value indicating whether [un register banner visible].
        /// </summary>
        public bool UnRegisterBannerVisible
        {
            get => this.unRegisterBannerVisible;
            set
            {
                this.unRegisterBannerVisible = value;
                this.RaisePropertyChanged("UnRegisterBannerVisible");
            }
        }

        /// <summary>
        /// The selected category courses
        /// </summary>
        private ObservableCollection<Course> selectedCategoryCourses;

        /// <summary>
        /// Gets or sets the selected category courses.
        /// </summary>
        public ObservableCollection<Course> SelectedCategoryCourses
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
        /// The search lessons list
        /// </summary>
        private ObservableCollection<Lesson> searchLessonsList;

        /// <summary>
        /// The search courses list
        /// </summary>
        private ObservableCollection<Course> searchCoursesList;



        /// <summary>
        /// The error message visible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether [error message visible].
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                if (value)
                {
                    this.CategorySectionVisible = false;
                    this.ShowSelectedCategoryLabel = false;
                }

                this.RaisePropertyChanged("ErrorMessageVisible");
                this.HandleUnRegisterBannerVisibility();
            }
        }

        /// <summary>
        /// The error message
        /// </summary>
        private string errorMessage;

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
        /// Gets the item clicked.
        /// </summary>
        public ICommand ItemClicked { get; private set; }

        /// <summary>
        /// Gets the course clicked command.
        /// </summary>
        public ICommand CourseClickedCommand { get; private set; }

        /// <summary>
        /// Gets or sets the search command.
        /// </summary>
        public ICommand SearchCommand { get; set; }

        /// <summary>
        /// Gets or sets the clear search text command.
        /// </summary>
        public ICommand ClearSearchTextCommand { get; set; }

        /// <summary>
        /// The selected category
        /// </summary>
        private Category selectedCategory;

        /// <summary>
        /// The search result
        /// </summary>
        private CKBSearchResponse searchResult;

        /// <summary>
        /// The search text/
        /// </summary>
        private string searchText;

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        public string SearchText
        {
            get => this.searchText;

            set
            {
                this.searchText = value;
                this.RaisePropertyChanged("SearchText");
            }
        }

        /// <summary>
        /// The search results title
        /// </summary>
        private string searchResultsTitle;

        /// <summary>
        /// Gets or sets the search results title.
        /// </summary>
        public string SearchResultsTitle
        {
            get => this.searchResultsTitle;

            set
            {
                this.searchResultsTitle = value;
                this.RaisePropertyChanged("SearchResultsTitle");
            }
        }

        /// <summary>
        /// The search icon source
        /// </summary>
        private string searchIconSource;

        /// <summary>
        /// Gets or sets the search icon source.
        /// </summary>
        public string SearchIconSource
        {
            get => this.searchIconSource;

            set
            {
                this.searchIconSource = value;
                this.RaisePropertyChanged("SearchIconSource");
            }
        }

        /// <summary>
        /// The search icon helpt text.
        /// </summary>
        private string searchIconHelpText;

        /// <summary>
        /// Gets or sets the search icon help text.
        /// </summary>
        public string SearchIconHelpText
        {
            get => this.searchIconHelpText;

            set
            {
                this.searchIconHelpText = value;
                this.RaisePropertyChanged("SearchIconHelpText");
            }
        }



        /// <summary>
        /// The category section visible
        /// </summary>
        private bool categorySectionVisible = true;

        /// <summary>
        /// Gets or sets a value indicating whether [category section visible].
        /// </summary>
        public bool CategorySectionVisible
        {
            get => this.categorySectionVisible;

            set
            {
                this.categorySectionVisible = value;
                this.CourseGridColSpan = this.categorySectionVisible ? 1 : 2;
                this.RaisePropertyChanged("CategorySectionVisible");
            }
        }

        /// <summary>
        /// Defines the showSelectedCategoryLabel
        /// </summary>
        private bool showSelectedCategoryLabel;

        /// <summary>
        /// Gets or sets a value indicating whether ShowSelectedCategoryLabel
        /// </summary>
        public bool ShowSelectedCategoryLabel
        {
            get => this.showSelectedCategoryLabel;
            set
            {
                this.showSelectedCategoryLabel = value;
                this.RaisePropertyChanged("ShowSelectedCategoryLabel");
            }
        }

        /// <summary>
        /// The course count text
        /// </summary>
        private string selectedCategoryName;

        /// <summary>
        /// Gets or sets the course count text.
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
        /// Gets the on refresh command.
        /// </summary>
        public ICommand OnRefreshCommand { get; private set; }

        /// <summary>
        /// Defines the SelectedCourse
        /// </summary>
        private Course SelectedCourse;

        /// <summary>
        /// Defines the status
        /// </summary>
        private Status status;

        /// <summary>
        /// Defines the masterDetailsView
        /// </summary>
        private readonly MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;

        /// <summary>
        /// The course grid col span
        /// </summary>
        private int courseGridColSpan = 1;

        /// <summary>
        /// Gets or sets the course grid col span.
        /// </summary>
        public int CourseGridColSpan
        {
            get => this.courseGridColSpan;

            set
            {
                this.courseGridColSpan = value;
                this.CourseGridColumn = this.courseGridColSpan == 1 ? 1 : 0;
                this.RaisePropertyChanged("CourseGridColSpan");
            }
        }

        /// <summary>
        /// The course grid column
        /// </summary>
        private int courseGridColumn = 1;

        /// <summary>
        /// Gets or sets the course grid column.
        /// </summary>
        /// <value>
        /// The course grid column.
        /// </value>
        public int CourseGridColumn
        {
            get => this.courseGridColumn;

            set
            {
                this.courseGridColumn = value;
                this.RaisePropertyChanged("CourseGridColumn");
            }
        }

        /// <summary>
        /// The courses text
        /// </summary>
        private string coursesText;

        /// <summary>
        /// Gets or sets the courses text.
        /// </summary>
        /// <value>
        /// The courses text.
        /// </value>
        public string CoursesText
        {
            get => this.coursesText;

            set
            {
                this.coursesText = value;
                this.RaisePropertyChanged("CoursesText");
            }
        }

        /// <summary>
        /// The lessons text
        /// </summary>
        private string lessonsText;

        /// <summary>
        /// Gets or sets the lessons text.
        /// </summary>
        /// <value>
        /// The lessons text.
        /// </value>
        public string LessonsText
        {
            get => this.lessonsText;

            set
            {
                this.lessonsText = value;
                this.RaisePropertyChanged("LessonsText");
            }
        }

        /// <summary>
        /// The listener view
        /// </summary>
        public CourseView listenerView;

        /// <summary>
        /// The course details popup view Ref
        /// </summary>
        private CourseDetailsPopupView courseDetailsPopupView;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnRegisteredCoursesModel"/> class.
        /// </summary>
        /// <param name="parentView">The parentView<see cref="CourseView"/></param>
        public UnRegisteredCoursesModel(CourseView parentView)
        {
            this.listenerView = parentView;
            this.SearchIconSource = IconConstantsHelper.SearchSVGIcon;
            this.SearchIconHelpText = StringConstants.SearchImageHelpText;
            this.UnRegisteredCategories = new ObservableCollection<Category>();
            this.UnRegisteredCourses = new ObservableCollection<Course>();
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.ShowCourses();
            this.ItemClicked = new Command(this.CategoryClicked);
            this.CourseClickedCommand = new Command(this.CourseClicked);
            this.SearchCommand = new Command<object>(this.OnCourseSearchCommand);
            this.OnRefreshCommand = new Command(this.OnCourseListPullToRefresh);
            this.ClearSearchTextCommand = new Command(this.OnClearSearchTextCommand);
            this.IsLoading = true;
        }

        /// <summary>
        /// Called when [clear search text command].
        /// </summary>
        /// <param name="obj">The object.</param>
        private void OnClearSearchTextCommand(object obj)
        {
            this.SearchText = string.Empty;
        }

        /// <summary>
        /// The OnRegisterButtonClick
        /// </summary>
        public async void OnRegisterButtonClick()
        {
            this.status = Status.Failure;
            if (CrossConnectivity.Current.IsConnected)
            {
                this.IsLoading = true;
                this.status = await this.iClientConfigurationManager.RegisterCourse(this.SelectedCourse, this.OnUnRegCoursesResult);
                this.IsLoading = false;
                if (this.SelectedCourse != null)
                {
                    if (this.status == Status.Success)
                    {
                        Course unregisteredCourse = this.UnRegisteredCourses.FirstOrDefault(c => c.Id == this.SelectedCourse.Id);
                        if (unregisteredCourse != null)
                        {
                            unregisteredCourse.RegistrationStatus = true;
                        }

                        this.SelectedCourse.RegistrationStatus = true;
                        if (this.masterDetailsView != null)
                        {
                            CourseView.IsRefreshCourseList = true;
                            await this.masterDetailsView.Detail.Navigation.PushAsync(new LessonsView((Course)this.SelectedCourse));
                        }
                    }
                    else if (this.status == Status.InternetConnection_Failure)
                    {
                        await App.Current.MainPage.DisplayAlert(this.SelectedCourse.Name, AppResource.ServiceNetworkFailureRetry, AppResource.OKTitle);
                    }
                    else if(this.status != Status.RefreshTokenFailure)
                    {
                        await App.Current.MainPage.DisplayAlert(this.SelectedCourse.Name, AppResource.CourseRegisterFailure, AppResource.OKTitle);
                    }
                }
            }
            else
            {
                this.IsLoading = false;
                await App.Current.MainPage.DisplayAlert(this.SelectedCourse.Name, AppResource.ServiceNetworkFailureRetry, AppResource.OKTitle);
            }
        }

        /// <summary>
        /// Gets courses on refresh.
        /// </summary>
        /// <param name="obj">The object.</param>
        private void OnCourseListPullToRefresh(object obj)
        {
            try
            {
                this.SearchText = string.Empty;
                this.IsRefreshing = true;
                this.ShowCourses();
                this.CategorySectionVisible = true;
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in UnRegisteredCoursesModel.OnCourseListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// Shows the courses.
        /// </summary>
        internal void ShowCourses()
        {
            this.IsLoading = !this.isRefreshing;
            this.iClientConfigurationManager.GetUnregisteredCategoriesData(this.OnUnRegCoursesResult);
        }

        /// <summary>
        /// Called when [course search command].
        /// </summary>
        /// <param name="searchText">The search text.</param>
        private async void OnCourseSearchCommand(object searchObject)
        {
            try
            {
                string searchText = string.Empty;
                bool apiSearch = false;
                string updatedResultText = string.Empty;
                // remove category selection as we are searching courses of all categories
                if (this.selectedCategory != null)
                {
                    this.selectedCategory.IsSelected = false;
                }

                if (searchObject != null && searchObject is TextChangedEventArgs e)
                {
                    // On text change
                    searchText = e.NewTextValue;
                    if (string.IsNullOrEmpty(searchText))
                    {
                        this.SearchIconSource = IconConstantsHelper.SearchSVGIcon;
                        this.SearchIconHelpText = StringConstants.SearchImageHelpText;
                    }
                    else
                    {
                        this.SearchIconSource = IconConstantsHelper.CloseIconWhite;
                        this.SearchIconHelpText = StringConstants.ClearSearchHelpText;
                    }
                }
                else
                {
                    // On Search button tap on keypad
                    searchText = searchObject?.ToString();
                    apiSearch = true;
                }

                SearchResultsTitle = string.Format(AppResource.SearchResults, searchText, CultureInfo.CurrentCulture);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    this.CategorySectionVisible = false;
                    this.ShowSelectedCategoryLabel = false;

                    if (!apiSearch)
                    {
                        // local search
                        List<Course> courses = this.UnRegisteredCourses.Where(c => c.Name.ToLower().Contains(searchText.ToLower())).ToList();
                        courses = courses.OrderByDescending(c => c.RegistrationStatus).ToList();
                        this.SelectedCategoryCourses = new ObservableCollection<Course>(courses);
                    }
                    else
                    {
                        // service call
                        this.searchResult = await this.iClientConfigurationManager.GetCKBSearchResults(searchText);
                        this.IsLoading = false;

                        this.searchCoursesList = new ObservableCollection<Course>();
                        this.searchLessonsList = new ObservableCollection<Lesson>();

                        foreach (CKBSearchResult lessonSearchResult in this.searchResult.LessonSearchResults.Results)
                        {
                            searchLessonsList.Add(new Lesson
                            {
                                ServerCourseId = int.Parse(lessonSearchResult.CourseId),
                                CourseItemId = int.Parse(lessonSearchResult.CourseItemId),
                                Description = lessonSearchResult.CourseDescription,
                                FileType = lessonSearchResult.FileType,
                                Id = lessonSearchResult.LessonId,
                                LessonName = lessonSearchResult.Title,
                                ThumbUrl = lessonSearchResult.LessonThumbnailUrl
                            });
                        }

                        List<Course> localCourses = this.iClientConfigurationManager.GetAllCoursesFromDB();

                        foreach (CKBSearchResult item in this.searchResult.CourseSearchResults.Results)
                        {
                            Course courseFromDb = localCourses.FirstOrDefault(c => c.Id == int.Parse(item.CourseId));
                            if (courseFromDb != null)
                            {
                                this.searchCoursesList.Add(courseFromDb);
                                localCourses.Remove(courseFromDb);
                            }
                        }

                        foreach (CKBSearchResult item in this.searchResult.LessonSearchResults.Results)
                        {
                            Course courseFromDb = localCourses.FirstOrDefault(c => c.Id == int.Parse(item.CourseId));
                            if (courseFromDb != null)
                            {
                                courseFromDb.LastLessonId = item.LessonId;
                                this.searchCoursesList.Add(courseFromDb);
                            }
                        }

                        // Sort courses registration status
                        this.searchCoursesList = new ObservableCollectionExtended<Course>(this.searchCoursesList.OrderByDescending(c => c.RegistrationStatus));
                        this.SelectedCategoryCourses = this.searchCoursesList;
                    }

                    if (this.SelectedCategoryCourses?.Count == 0)
                    {
                        this.ErrorMessage = updatedResultText = AppResource.FindMoreCoursesInvalidSearchMsg;
                        this.ErrorMessageVisible = true;
                        this.ShowSelectedCategoryLabel = true;
                    }
                    else
                    {
                        this.ErrorMessageVisible = false;
                        updatedResultText = string.Format(CultureInfo.CurrentCulture, AccessibilityResource.UpdatedResultsToastText, this.SelectedCategoryCourses?.Count);
                    }
                }
                else
                {
                    if (this.UnRegisteredCategories != null && this.UnRegisteredCategories.Any())
                    {
                        this.ErrorMessageVisible = false;
                        this.CategorySectionVisible = true;
                        this.ShowSelectedCategoryLabel = true;

                        // select the All Courses category
                        this.selectedCategory = this.UnRegisteredCategories[0];
                        this.selectedCategory.IsSelected = true;

                        this.SelectedCategoryCourses = this.UnRegisteredCourses;
                        updatedResultText = string.Format(CultureInfo.CurrentCulture, AccessibilityResource.UpdatedResultsToastText, this.SelectedCategoryCourses?.Count);
                    }
                    else
                    {
                        this.CategorySectionVisible = false;
                        this.ShowSelectedCategoryLabel = false;
                    }
                }

                if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled() && !string.IsNullOrWhiteSpace(updatedResultText))
                {
                    DependencyService.Get<IToastImpl>().ShowToast(updatedResultText);
                }
            }
            catch (Exception ex)
            {
                this.IsLoading = false;
                this.CategorySectionVisible = true;
                this.ShowSelectedCategoryLabel = true;
                ExceptionHandler.HandleException("Error in UnRegisteredCoursesModel.OnCourseSearchCommand: ", ex);
            }
        }

        /// <summary>
        /// Gets the unregistered content from service.
        /// </summary>
        public void GetUnregisteredCategoriesDataFromService()
        {
            this.iClientConfigurationManager.GetUnregisteredCategoriesData(this.OnUnRegCoursesResult);
            this.IsLoading = !this.isRefreshing;
        }

        /// <summary>
        /// Categories the clicked.
        /// </summary>
        /// <param name="data">The data.</param>
        public void CategoryClicked(object data)
        {
            try
            {
                if (data is Category)
                {
                    this.IsLoading = !this.isRefreshing;

                    if (!string.IsNullOrEmpty(this.SearchText))
                    {
                        this.SearchText = string.Empty;
                    }

                    this.selectedCategory = data as Category;
                    this.UnRegisteredCategories.All(c => { c.IsSelected = false; return true; });
                    this.selectedCategory.IsSelected = true;

                    IEnumerable<Course> selectedCourses = this.selectedCategory.Name.Equals(AppResource.AllCourses) ? this.UnRegisteredCourses :
                        this.UnRegisteredCourses.Where(c => c.CategoryName.Equals(this.selectedCategory.Name));
                    this.SelectedCategoryCourses = new ObservableCollection<Course>(selectedCourses);
                    this.IsLoading = false;
                    this.ShowSelectedCategoryLabel = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in UnRegisteredCoursesModel.CategoryClicked: ", ex);
            }
        }

        /// <summary>
        /// Courses the clicked.
        /// </summary>
        /// <param name="data">The data.</param>
        public async void CourseClicked(object data)
        {
            this.IsLoading = true;
            Course selectedCourse = (Course)data;
            Status result = await this.RegisterCourse(selectedCourse);

            if (result == Status.Success)
            {
                /**
                 * Update course list of courseView
                 */
                CourseView.IsRefreshCourseList = true;
            }

            this.IsLoading = false;
        }

        /// <summary>
        /// Called when [un reg courses result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewEventArgs">The <see cref="ViewEventArgs{Category}"/> instance containing the event data.</param>
        public void OnUnRegCoursesResult(object sender, ViewEventArgs<Category> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread((System.Action)(() =>
            {
                try
                {
                    this.IsRefreshing = false;

                    if (viewEventArgs.Status == Status.Success)
                    {
                        if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                        {
                            List<Course> serverUnregisteredCourseList = new List<Course>();
                            foreach (Category category in viewEventArgs.Result)
                            {
                                if (category.categoryCourses != null)
                                {
                                    foreach (CategoryCourse categoryCourse in category.categoryCourses)
                                    {
                                        Course course = categoryCourse.Course;
                                        serverUnregisteredCourseList.Add(course);
                                        course.CategoryName = category.Name;
                                        if (Enumerable.Any<Course>(this.UnRegisteredCourses, (Func<Course, bool>)(p => (bool)(p.Id == course.Id))) == false)
                                        {
                                            this.UnRegisteredCourses.Add(course);
                                        }
                                        else
                                        {
                                            Course dbCourse = Enumerable.FirstOrDefault<Course>(this.UnRegisteredCourses, (Func<Course, bool>)(p => (bool)(p.Id == course.Id)));
                                            if (!dbCourse.Compare(course) || !string.Equals(dbCourse.CategoryName, course.CategoryName, System.StringComparison.CurrentCultureIgnoreCase))
                                            {
                                                int index = this.UnRegisteredCourses.IndexOf(Enumerable.First<Course>(this.UnRegisteredCourses, (Func<Course, bool>)(p => (bool)(p.Id == course.Id))));
                                                this.UnRegisteredCourses[index] = course;
                                            }
                                        }
                                    }
                                }

                                if (this.UnRegisteredCategories.Any(p => p.Id == category.Id) == false)
                                {
                                    category.DisplayName = category.Name;
                                    this.UnRegisteredCategories.Add(category);
                                }
                                else
                                {
                                    Category dbCategory = this.UnRegisteredCategories.FirstOrDefault(p => p.Id == category.Id);
                                    if (!dbCategory.Compare(category))
                                    {
                                        int index = this.UnRegisteredCategories.IndexOf(this.UnRegisteredCategories.First(p => p.Id == category.Id));
                                        this.UnRegisteredCategories[index] = category;
                                    }
                                }
                            }

                            // delete operation
                            // delete local category not in server
                            foreach (Category catgry in this.UnRegisteredCategories.ToList())
                            {
                                if (viewEventArgs.Result.Any(p => p.Id == catgry.Id) == false)
                                {
                                    this.UnRegisteredCategories.Remove(catgry);
                                }
                            }

                            // delete local course not in server 
                            foreach (Course course in Enumerable.ToList<Course>(this.UnRegisteredCourses))
                            {
                                if (serverUnregisteredCourseList.Any(p => p.Id == course.Id) == false)
                                {
                                    this.UnRegisteredCourses.Remove(course);
                                }
                            }

                            this.IsLoading = false;
                            this.ErrorMessageVisible = false;

                            // Sort courses and categories by name
                            this.UnRegisteredCourses = new ObservableCollectionExtended<Course>(this.UnRegisteredCourses.OrderBy(c => c.Name));
                            this.UnRegisteredCategories = new ObservableCollectionExtended<Category>(this.UnRegisteredCategories.OrderBy(c => c.Name));

                            // deselect any selected category (pull to refresh)
                            this.UnRegisteredCategories.All(c => { c.IsSelected = false; return true; });

                            // check and add all couses category
                            Category allCategory = this.UnRegisteredCategories.FirstOrDefault(c => c.Name.Equals(AppResource.AllCourses));
                            if (this.UnRegisteredCategories != null && allCategory == null)
                            {
                                allCategory = new Category() { Name = AppResource.AllCourses, DisplayName = AppResource.AllCourses, IsSelected = true };
                                this.UnRegisteredCategories.Insert(0, allCategory);
                            }
                            else
                            {
                                allCategory.IsSelected = true;
                                this.UnRegisteredCategories.Move(this.UnRegisteredCategories.IndexOf(allCategory), 0);
                            }

                            UnRegisteredCategories.Where(category => category.Name.Length > StringConstants.CategoryMaxDisplayLength)
                            .ToList()
                            .ForEach(category =>
                            {
                                category.DisplayName = string.Format("{0}{1}", category.DisplayName.Substring(0, StringConstants.CategoryMaxDisplayLength), "...");
                            });

                            this.selectedCategory = allCategory;
                            this.SelectedCategoryCourses = this.UnRegisteredCourses;
                            this.ShowSelectedCategoryLabel = true;
                            this.CategorySectionVisible = true;
                        }
                        else
                        {
                            this.ErrorMessageVisible = true;
                            this.ShowSelectedCategoryLabel = false;
                            this.CategorySectionVisible = false;
                            this.ErrorMessage = string.Format(LocResources.AppResource.NoUnRegCoursesFound, ApiConstants.BaseUrl);
                        }
                    }
                    else if (viewEventArgs.Status == Status.RefreshTokenFailure)
                    {
                        if (showLoginViewOnTokenFailure != null)
                        {
                            showLoginViewOnTokenFailure.Invoke(this, true);
                        }

                        this.ErrorMessageVisible = true;
                        this.ShowSelectedCategoryLabel = false;
                        this.CategorySectionVisible = false;
                        this.ErrorMessage = string.Empty;
                    }
                    else
                    {
                        this.ErrorMessageVisible = true;
                        this.ShowSelectedCategoryLabel = false;
                        this.CategorySectionVisible = false;
                        this.ErrorMessage = viewEventArgs.ErrorText;
                    }

                    this.IsLoading = false;
                }
                catch (Exception ex)
                {
                    ExceptionHandler.HandleException("Error in OnUnRegCoursesResult: ", ex);
                }
            }));
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
            this.iClientConfigurationManager.UnregisterCategoriesListener(this.OnUnRegCoursesResult);
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns>Task<Status></returns>
        public async Task<Status> RegisterCourse(Course course)
        {
            this.SelectedCourse = course;
            this.status = Status.Failure;
            if (course.RegistrationStatus)
            {
                this.status = Status.Success;
                await this.masterDetailsView.Detail.Navigation.PushAsync(new LessonsView((Course)course));
            }
            else
            {
                // API REST call for course meta content service and to Display the Popup
                this.FetchCourseMetaDataAsync(course);
            }

            return this.status;
        }

        /// <summary>
        /// The FetchCourseMetaDataAsync
        /// </summary>
        /// <param name="course">The course.</param>
        public async void FetchCourseMetaDataAsync(Course course)
        {
            if (CrossConnectivity.Current.IsConnected)
            {
                if (this.iClientConfigurationManager != null)
                {
                    this.IsLoading = true;
                    CourseMetaContent SelectedMetaCourse = await this.iClientConfigurationManager.GetCourseMetaContent(course.Id);
                    this.IsLoading = false;
                    if (SelectedMetaCourse != null)
                    {
                        this.courseDetailsPopupView = new CourseDetailsPopupView(SelectedMetaCourse)
                        {
                            UnRegisteredCoursesModelRef = this
                        };
                        await Application.Current.MainPage.Navigation.PushPopupAsync(this.courseDetailsPopupView);
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(this.SelectedCourse.Name, AppResource.CourseRegisterFailure, AppResource.OKTitle);
                    }
                }
            }
            else
            {
                await App.Current.MainPage.DisplayAlert(this.SelectedCourse.Name, AppResource.ServiceNetworkFailureRetry, AppResource.OKTitle);
            }
        }

        /// <summary>
        /// Handles the un register banner visibility.
        /// </summary>
        private void HandleUnRegisterBannerVisibility()
        {
            this.UnRegisterBannerVisible = (this.ErrorMessageVisible || this.IsLoading) ? false : true;
        }

        /// <summary>
        /// Closes the registration popup.
        /// </summary>
        public void CloseRegisterationPopup()
        {
            if (this.courseDetailsPopupView != null)
            {
                this.courseDetailsPopupView.ClosePopup();
            }
        }
    }
}
