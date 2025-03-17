// ***********************************************************************
// <copyright file="LessonsViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.T;
    using MEC_Mobile.View;
    using MEC_Mobile.View.ContentViews;
    using Plugin.Connectivity;
    using Plugin.Permissions.Abstractions;
    using Rg.Plugins.Popup.Extensions;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Timers;
    using System.Windows.Input;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.IconConstantsHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="LessonsViewModel" />
    /// </summary>
    internal class LessonsViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The IsLessonAvailableUpdateListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{string}"/></param>
        public delegate void IsLessonAvailableUpdateListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// Defines the IsLessonAvailableUpdate
        /// </summary>
        public event IsLessonAvailableUpdateListener IsLessonAvailableUpdate;

        /// <summary>
        /// EventListener to notify View class for showing PDF view page.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="eventArgs">The <see cref="ViewEventArgs{string}"/> instance containing the event data.</param>
        public delegate void IsShowPdfListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// Defines the IsShowPdf
        /// </summary>
        public event IsShowPdfListener IsShowPdf;

        /// <summary>
        /// Gets or sets the DownloadCommand
        /// </summary>
        public ICommand DownloadCommand { get; set; }

        /// <summary>
        /// Gets the FullScreenClicked
        /// </summary>
        public Command FullScreenClicked { get; private set; }

        /// <summary>
        /// Gets the ResizeCommand
        /// </summary>
        public Command ResizeCommand { get; private set; }

        /// <summary>
        /// Gets or sets the next lesson continue command.
        /// </summary>
        public ICommand NextLessonContinueCommand { get; set; }

        /// <summary>
        /// Gets or sets the OpenPdfCommand
        /// </summary>
        public ICommand OpenPdfCommand { get; set; }

        /// <summary>
        /// Gets or sets the download course command.
        /// </summary>
        public ICommand DownloadCourseCommand { get; set; }

        /// <summary>
        /// Gets the cancel download command.
        /// </summary>
        public Command CancelDownloadCommand { get; private set; }

        /// <summary>
        /// Gets the retry download command.
        /// </summary>
        /// <value>
        /// The retry download command.
        /// </value>
        public Command RetryDownloadCommand { get; private set; }

        /// <summary>
        /// Gets the clear success MSG command.
        /// </summary>
        /// <value>
        /// The clear success MSG command.
        /// </value>
        public Command ClearSuccessMsgCommand { get; private set; }

        /// <summary>
        /// Gets or sets the IClientConfigurationManager
        /// </summary>
        private IClientConfigurationManager IClientConfigurationManager { get; set; }

        /// <summary>
        /// Gets or sets the CourseItem
        /// </summary>
        public CourseItem CourseItem { get; set; }

        /// <summary>
        /// Gets or sets the DeleteCommand
        /// </summary>
        public ICommand DeleteCommand { get; set; }

        /// <summary>
        /// Defines the maximizeIconSource
        /// </summary>
        private string maximizeIconSource;

        /// <summary>
        /// Gets or sets the MaximizeIconSource
        /// </summary>
        public string MaximizeIconSource
        {
            get => this.maximizeIconSource;
            set
            {
                this.maximizeIconSource = value;
                this.RaisePropertyChanged("MaximizeIconSource");
            }
        }

        /// <summary>
        /// Defines the learningFlowType
        /// </summary>
        private bool learningFlowType;

        /// <summary>
        /// Gets or sets a value indicating whether LearningFlowType
        /// Gets or sets the LearningFlowType
        /// </summary>
        public bool LearningFlowType
        {
            get => this.learningFlowType;
            set
            {
                this.learningFlowType = value;
                this.RaisePropertyChanged("LearningFlowType");
            }
        }

        /// <summary>
        /// Defines the lastDispIndex
        /// </summary>
        private int lastDispIndex;

        /// <summary>
        /// Gets or sets the last updated completed index
        /// </summary>
        public int LastDispIndex
        {
            get => this.lastDispIndex;
            set
            {
                this.lastDispIndex = value;
                this.RaisePropertyChanged("LastDispIndex");
            }
        }

        /// <summary>
        /// The swipe up icon source
        /// </summary>
        private string swipeUpIconSource;

        /// <summary>
        /// Gets or sets the swipe up icon source.
        /// </summary>
        /// <value>
        /// The swipe up icon source.
        /// </value>
        public string SwipeUpIconSource
        {
            get => this.swipeUpIconSource;
            set
            {
                this.swipeUpIconSource = value;
                this.RaisePropertyChanged("SwipeUpIconSource");
            }
        }

        /// <summary>
        /// Defines the showMaximizeButton
        /// </summary>
        private bool showMaximizeButton;

        /// <summary>
        /// Gets or sets a value indicating whether ShowMaximizeButton
        /// </summary>
        public bool ShowMaximizeButton
        {
            get => this.showMaximizeButton;
            set
            {
                this.showMaximizeButton = value;
                this.RaisePropertyChanged("ShowMaximizeButton");
            }
        }

        /// <summary>
        /// Defines the showSwipeUpButton
        /// </summary>
        private bool showSwipeUpButton;

        /// <summary>
        /// Gets or sets a value indicating whether ShowSwipeUpButton
        /// </summary>
        public bool ShowSwipeUpButton
        {
            get => this.showSwipeUpButton;
            set
            {
                this.showSwipeUpButton = value;
                this.RaisePropertyChanged("ShowSwipeUpButton");
            }
        }

        /// <summary>
        /// Gets or sets the CombinedItems
        /// </summary>
        public ObservableCollectionExtended<CourseItem> CombinedItems { get; set; }

        /// <summary>
        /// The LessonDataOnLoad
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="isLessonDataLoaded">The isLessonDataLoaded<see cref="bool"/></param>
        public delegate void LessonDataOnLoad(object sender, bool isLessonDataLoaded);

        /// <summary>
        /// Defines the lessonViewDataListener
        /// </summary>
        public event LessonDataOnLoad lessonViewDataListener;

        /// <summary>
        /// The ShowLoginView
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="showLoginView">The showLoginView<see cref="bool"/></param>
        public delegate void ShowLoginView(object sender, bool showLoginView);

        /// <summary>
        /// Defines the ShowLoginViewOnTokenFailure
        /// </summary>
        public event ShowLoginView ShowLoginViewOnTokenFailure;

        /// <summary>
        /// Gets or sets the DeviceWidth
        /// </summary>
        public double DeviceWidth { get; set; }

        /// <summary>
        /// Gets or sets the DeviceHeight
        /// </summary>
        public double DeviceHeight { get; set; }

        /// <summary>
        /// Gets or sets the SelectedCourse
        /// </summary>
        public Course SelectedCourse { get; set; }

        /// <summary>
        /// Defines the isLessonDataLoaded
        /// </summary>
        private bool isLessonDataLoaded;

        /// <summary>
        /// Defines the secureTokenRequestSent
        /// </summary>
        private bool secureTokenRequestSent = false;

        /// <summary>
        /// Defines the currentCourseItem
        /// </summary>
        private readonly CourseItem currentCourseItem;

        /// <summary>
        /// The download button
        /// </summary>
        private View downloadButton;

        /// <summary>
        /// The title
        /// </summary>
        private string title;

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        public string Title
        {
            get => this.title;
            set
            {
                this.title = value;
                this.RaisePropertyChanged("Title");
            }
        }

        /// <summary>
        /// Defines the showDownloadSnackbar
        /// </summary>
        private bool showDownloadSnackbar;

        /// <summary>
        /// Gets or sets a value indicating whether ShowDownloadSnackbar
        /// </summary>
        public bool ShowDownloadSnackbar
        {
            get => this.showDownloadSnackbar;
            set
            {
                this.showDownloadSnackbar = value;
                this.RaisePropertyChanged("ShowDownloadSnackbar");
            }
        }

        /// <summary>
        /// Boolen flag represents if comments are enabled for course.
        /// </summary>
        private bool _showCommentStack;

        /// <summary>
        /// Boolen flag represents if comments are enabled for course.
        /// </summary>
        public bool ShowCommentStack
        {
            get => this._showCommentStack;
            set
            {
                this._showCommentStack = value;
                this.RaisePropertyChanged("ShowCommentStack");
            }
        }

        /// <summary>
        /// Defines the showErrorSnackbar
        /// </summary>
        private bool showErrorSnackbar;

        /// <summary>
        /// Gets or sets a value indicating whether ShowErrorSnackbar
        /// </summary>
        public bool ShowErrorSnackbar
        {
            get => this.showErrorSnackbar;
            set
            {
                this.showErrorSnackbar = value;
                this.RaisePropertyChanged("ShowErrorSnackbar");
            }
        }

        /// <summary>
        /// The show success snackbar
        /// </summary>
        private bool showSuccessSnackbar;

        /// <summary>
        /// Gets or sets a value indicating whether [show success snackbar].
        /// </summary>
        public bool ShowSuccessSnackbar
        {
            get => this.showSuccessSnackbar;
            set
            {
                this.showSuccessSnackbar = value;
                this.RaisePropertyChanged("ShowSuccessSnackbar");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonsViewModel"/> class.
        /// </summary>
        /// <param name="lessonsView">The lessonsView<see cref="LessonsView"/></param>
        /// <param name="navigation">The navigation<see cref="INavigation"/></param>
        /// <param name="courseObj">The course object.</param>
        /// <param name="courseItem">The courseItem<see cref="Model.CourseItem"/></param>
        public LessonsViewModel(LessonsView lessonsView, INavigation navigation, Course courseObj, CourseItem courseItem = null)
        {
            this.MaximizeIconSource = IconConstantsHelper.MaximizeImage;
            this.Navigation = navigation;
            this.LessonsViewInstance = lessonsView;
            this.SwipeUpIconSource = IconConstantsHelper.SwipeUpImage;
            this.IsDownloadingLoader = false;
            this.IsEnabled = true;
            this.ErrorMessageVisible = false;
            this.SelectedCourse = courseObj;
            this.currentCourseItem = courseItem;
            this.CombinedItems = new ObservableCollectionExtended<CourseItem>();
            this.LastDispIndex = -1;
            this.LearningFlowType = false;
            this.FullScreenClicked = new Command(() => this.Full_Screen_clicked());
            this.ResizeCommand = new Command(() => this.Resize_Screen_clicked());
            this.DownloadCommand = new Command<object>(this.Download_clicked);
            this.OpenPdfCommand = new Command(() => this.OpenPdf_Clicked());
            this.NextLessonContinueCommand = new Command(() => this.NextLessonContinueClicked());
            this.DownloadCourseCommand = new Command(() => this.DownloadCourseClicked());
            this.CancelDownloadCommand = new Command(() => this.CancelCourseDownloadClicked());
            this.RetryDownloadCommand = new Command(() => this.RetryCourseDownloadClicked());
            this.ClearSuccessMsgCommand = new Command(() => this.ClearSuccessSnackbarClicked());
            this.SetLayoutParams();
            this.IsLoading = true;
            this.ShowDownloadSnackbar = false;
            this.ShowErrorSnackbar = false;
            this.ShowSuccessSnackbar = false;
            this.ShowCommentStack = !DeploymentConstants.IsCommentDisabled;

            this.NoInternetImageHeight = Device.Idiom == TargetIdiom.Phone ? 100 : 200;
        }

        /// <summary>
        /// Defines the _lessonList
        /// </summary>
        private bool _lessonList;

        /// <summary>
        /// Gets or sets a value indicating whether ShowLessonsList
        /// </summary>
        public bool ShowLessonsList
        {
            get => this._lessonList;
            set
            {
                this._lessonList = value;
                this.RaisePropertyChanged("ShowLessonsList");
            }
        }

        /// <summary>
        /// Defines the noInternetImageHeight
        /// </summary>
        private int noInternetImageHeight;

        /// <summary>
        /// Gets or sets the NoInternetImageHeight
        /// </summary>
        public int NoInternetImageHeight
        {
            get => this.noInternetImageHeight;
            set
            {
                this.noInternetImageHeight = value;
                this.RaisePropertyChanged("NoInternetImageHeight");
            }
        }

        /// <summary>
        /// The Full_Screen_clicked
        /// </summary>
        private void Full_Screen_clicked()
        {
            this.ShowLessonsList = false;
            this.ShowMaximizeButton = false;
            this.ShowSwipeUpButton = true;
            double fullScreenHeight = this.DeviceHeight - 60;
            double height = CalculateHeightAsPerAspectRatio(this.DeviceWidth, this.DeviceHeight, this.DeviceWidth, fullScreenHeight, out double padding);
            this.FirstRowHeight = new GridLength(height);
        }

        /// <summary>
        /// The Resize_Screen_clicked
        /// </summary>
        private void Resize_Screen_clicked()
        {
            if (!this.IsLandscapeMode)
            {
                this.ShowLessonsList = true;
                this.ShowMaximizeButton = true;
                this.ShowSwipeUpButton = false;
                double height = CalculateHeightAsPerAspectRatio(this.DeviceWidth, this.DeviceHeight, StringConstants.AzureMediaPlayerWidthSegment, StringConstants.AzureMediaPlayerHeightSegment, out double padding);
                this.FirstRowHeight = new GridLength(height);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonsViewModel"/> class.
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="Model.CourseItem"/></param>
        public LessonsViewModel(CourseItem courseItem = null)
        {
            this.MaximizeIconSource = IconConstantsHelper.MaximizeImage;
            this.SwipeUpIconSource = IconConstantsHelper.SwipeUpImage;
            this.CombinedItems = new ObservableCollectionExtended<CourseItem>();
            this.IsLoading = true;
            this.downloadView = true;
            this.ShowDownloadSnackbar = false;
            this.ShowErrorSnackbar = false;
            this.OpenPdfCommand = new Command(() => this.OpenPdf_Clicked());
            this.FullScreenClicked = new Command(() => this.Full_Screen_clicked());
            this.ResizeCommand = new Command(() => this.Resize_Screen_clicked());
            this.DeleteCommand = new Command(this.DeleteLessonClicked);
            this.IClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.ShowCommentStack = !DeploymentConstants.IsCommentDisabled;

            if (courseItem != null)
            {
                // Navigated here from downloades page on phone view
                this.CombinedItems.Add(courseItem);
                this.ShowLessonsList = true;
                this.isLessonDataLoaded = true;
            }
            else
            {
                this.IClientConfigurationManager.GetAllDownloadedCourseItems(this.OnCourseContentResult);
            }

            this.SetLayoutParams();
            this.NoInternetImageHeight = Device.Idiom == TargetIdiom.Phone ? 100 : 200;
            this.ShowCourseDownloadView();
        }

        /// <summary>
        /// The DeleteLessonClicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        private void DeleteLessonClicked(object sender)
        {
            CourseItem courseItem = (CourseItem)sender;
            Device.BeginInvokeOnMainThread(async () =>
            {
                bool answer = await App.Current.MainPage.DisplayAlert(courseItem.Title, AppResource.DeleteDownloadLessonAlertMessage, AppResource.YesTitle, AppResource.NoTitle);
                if (answer)
                {
                    this.DeleteDownloadedLesson(courseItem.LessonData);
                }
            });
        }

        /// <summary>
        /// Gets the course information.
        /// </summary>
        public void GetCourseInfo()
        {
            this.IClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            if (string.IsNullOrWhiteSpace(this.SelectedCourse.Name))
            {
                this.SelectedCourse = this.IClientConfigurationManager.GetCourseDetails(this.SelectedCourse.Id);
            }

            this.IClientConfigurationManager.GetCourseContentFromService(this.SelectedCourse, this.OnCourseContentResult);
        }

        /// <summary>
        /// Gets the course content from service.
        /// </summary>
        public void GetCourseContentFromService()
        {
            this.IClientConfigurationManager.GetCourseContentFromService(this.SelectedCourse, this.OnCourseContentResult);
            if (this.CombinedItems.Count == 0)
            {
                this.IsLoading = true;
            }
        }

        /// <summary>
        /// The UpdateIsLockedProperty
        /// </summary>
        public void UpdateIsLockedProperty()
        {
            int lastCompletedLessonIndex = -1;
            bool isExamLocked = false;
            foreach (var lessonItem in this.CombinedItems)
            {
                bool isExam = (lessonItem.ItemType == (int)CourseItemType.Quiz) ? (lessonItem.QuizData.QuizType == (int)QuizType.Exam) ?
                               true : false
                               : false;
                if (lessonItem.CompletionPercentage != 100)
                {
                    if (!isExam)
                    {
                        isExamLocked = true;
                        if (this.LearningFlowType == true)
                        {
                            break;
                        }
                    }
                }

                if (isExam)
                {
                    lessonItem.IsLockedItem = isExamLocked;
                }
            }

            if (this.LearningFlowType == true)
            {
                foreach (var lessonItem in this.CombinedItems)
                {
                    int index = this.CombinedItems.IndexOf(lessonItem);
                    if (lessonItem.CompletionPercentage != 100)
                    {
                        lastCompletedLessonIndex = index;
                        break;
                    }
                }

                if (lastCompletedLessonIndex == -1)
                {
                    this.LastDispIndex = int.MaxValue;
                }
                else
                {
                    this.LastDispIndex = lastCompletedLessonIndex;
                }

                foreach (var lessonItem in this.CombinedItems)
                {
                    bool isExam = (lessonItem.ItemType == (int)CourseItemType.Quiz) ? (lessonItem.QuizData.QuizType == (int)QuizType.Exam) ?
                               true : false
                               : false;
                    int index = this.CombinedItems.IndexOf(lessonItem);
                    lessonItem.IsLockedItem = isExam ? isExamLocked :
                            ((this.LearningFlowType == true) ?
                            ((index > this.LastDispIndex) ? true : false)
                            : false);
                    lessonItem.QuizSelectionColor = this.UpdateQuizSelectionColor(lessonItem, index);
                }
            }
        }

        /// <summary>
        /// Called when [course content result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewEventArgs">The <see cref="ViewEventArgs{CourseItem}"/> instance containing the event data.</param>
        public void OnCourseContentResult(object sender, ViewEventArgs<CourseItem> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.IsLoading = false;
                if (viewEventArgs.Status == Status.Success)
                {
                    this.ShowLessonsList = true;
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        if (this.downloadView)
                        {
                            this.EmptyDownloadedCourseItems = false;
                        }

                        ModelUtil.PrepareCourseItemList(this.CombinedItems, viewEventArgs.Result);
                        bool isExamLocked = false;
                        foreach (var lessonItem in this.CombinedItems)
                        {
                            bool isExam = (lessonItem.ItemType == (int)CourseItemType.Quiz) ? (lessonItem.QuizData.QuizType == (int)QuizType.Exam) ?
                               true : false
                               : false;
                            if (lessonItem.CompletionPercentage != 100)
                            {
                                if (!isExam)
                                {
                                    isExamLocked = true;
                                    break;
                                }
                            }
                        }

                        if (viewEventArgs.LearningFlowType == true)
                        {
                            this.LearningFlowType = true;
                            foreach (var lessonItem in this.CombinedItems)
                            {
                                int index = this.CombinedItems.IndexOf(lessonItem);
                                if (lessonItem.CompletionPercentage != 100)
                                {
                                    this.LastDispIndex = index;
                                    break;
                                }
                            }

                            if (this.LastDispIndex == -1)
                            {
                                this.LastDispIndex = int.MaxValue;
                            }
                        }

                        foreach (var lessonItem in this.CombinedItems)
                        {
                            int index = this.CombinedItems.IndexOf(lessonItem);
                            bool isExam = (lessonItem.ItemType == (int)CourseItemType.Quiz) ? (lessonItem.QuizData.QuizType == (int)QuizType.Exam) ?
                                true : false
                                : false;
                            lessonItem.IsLockedItem = isExam ? isExamLocked :
                                    ((viewEventArgs.LearningFlowType == true) ?
                                    ((index > this.LastDispIndex) ? true : false)
                                    : false);
                            lessonItem.QuizSelectionColor = this.UpdateQuizSelectionColor(lessonItem, index);
                        }

                        this.ErrorMessageVisible = false;
                        this.UpdateCertificateStatus();
                        if (lessonViewDataListener != null)
                        {
                            lessonViewDataListener?.Invoke(this, this.isLessonDataLoaded);
                            this.isLessonDataLoaded = true;
                        }

                        this.ShowCourseDownloadView();
                        this.UpdateLessonAvailableStatus();
                    }
                    else
                    {
                        if (this.downloadView)
                        {
                            this.EmptyDownloadedCourseItems = true;
                        }

                        this.ErrorMessageVisible = true;
                        this.ErrorMessage = AppResource.LessonsNotFound;
                    }
                }
                else if (viewEventArgs.Status == Status.RefreshTokenFailure)
                {
                    if (ShowLoginViewOnTokenFailure != null)
                    {
                        ShowLoginViewOnTokenFailure.Invoke(this, true);
                    }

                    this.ErrorMessageVisible = true;
                    this.ErrorMessage = string.Empty;
                }
                else
                {
                    this.ErrorMessageVisible = true;
                    this.ErrorMessage = viewEventArgs.ErrorText;
                }
            });
        }

        /// <summary>
        /// Returns the practice quiz label's background color.
        /// </summary>
        /// <param name="lessonItem">The lesson item.</param>
        /// <param name="index">The index of the lesson in the list of lessons.</param>
        /// <returns>Color of the practice quiz label</returns>
        private Color UpdateQuizSelectionColor(CourseItem lessonItem, int index)
        {
            if (this.learningFlowType == true && lessonItem.ItemType == (int)CourseItemType.Quiz)
            {
                if (lessonItem.QuizData.QuizType == (int)QuizType.Exam)
                {
                    return UtilityHelper.GetColorFromKey("QuizLabelBackgroundColor");
                }
                else if (index > this.LastDispIndex)
                {
                    return UtilityHelper.GetColorFromKey("QuizLockedColor");
                }
            }

            return UtilityHelper.GetColorFromKey("QuizLabelBackgroundColor");
        }

        /// <summary>
        /// Updates the certificate status.
        /// </summary>
        private void UpdateCertificateStatus()
        {
            try
            {
                if (this.SelectedCourse != null && this.CombinedItems != null)
                {
                    CourseItem courseItem = this.CombinedItems.FirstOrDefault(ci => ci.QuizData?.QuizType == ConvertValue<int>(QuizType.Exam));
                    int incompleteLessons = this.CombinedItems.Where(ci => (ci.ItemType == ConvertValue<int>(CourseItemType.Lesson) || (ci.ItemType == ConvertValue<int>(CourseItemType.Quiz) && ci.QuizData.QuizType == 0)) && ci.CompletionPercentage < 100).Count();

                    if (courseItem != null)
                    {
                        this.CourseCompleted = false;
                        if (incompleteLessons == 0 && courseItem.QuizData.Score >= courseItem.QuizData.PassPercentage)
                        {
                            this.CourseCompleted = true;
                        }
                    }
                    else
                    {
                        this.CourseCompleted = (incompleteLessons == 0) ? true : false;
                    }

                    this.CertificateAvailable = this.SelectedCourse.CertificateAvailable == 0 ? false : true;
                    this.CertificateTileHeight = this.CertificateAvailable ? StringConstants.CertificateTileHeight : 0;
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
        }

        /// <summary>
        /// Deletes the temporary user images for exam.
        /// </summary>
        internal void DeleteTempUserImagesForExam()
        {
            try
            {
                this.IClientConfigurationManager.DeleteTempUserImagesForExam();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Updates the layout.
        /// </summary>
        /// <param name="courseItem">The course item.</param>
        internal void UpdateLayout(CourseItem courseItem)
        {
            this.CourseItem = courseItem;
            Lesson lesson = courseItem.LessonData;
            lesson.Id = courseItem.Id;
            if (lesson.isLocal == ConvertValue<int>(LessonStatus.Local))
            {
                this.DownloadImgSource = DownloadedIcon;
                this.DownloadStatusText = AppResource.Downloaded;
                this.ShowProgress = false;
                this.IsDownloadingLoader = false;
            }
            else if (lesson.isLocal == ConvertValue<int>(LessonStatus.Downloading))
            {
                /**
                 * Checks the internal cache to check if app got killed once downloaded started 
                 */
                if (this.IClientConfigurationManager.IsLessonDownloading(lesson.Id))
                {
                    //// this.DownloadImgSource = DownloadingIcon;
                    this.DownloadStatusText = AppResource.Downloading;
                    this.ShowProgress = true;
                    this.IsEnabled = true;

                    this.IsDownloadingLoader = false;
                    this.IClientConfigurationManager.RegisterDownloadListener(this.DownloadLesson); //To avoid scenario of multiple times updating UI we are first unregistering ViewDownloadListener and then registering it again
                    this.IClientConfigurationManager.RegisterDownloadProgressListener(this.DownloadProgressListener);
                }
                else
                {
                    /**
                     * App got launched after kill
                     */
                    this.DownloadImgSource = DownloadIcon;
                    this.DownloadStatusText = AppResource.DownloadString;
                    this.ShowProgress = false;
                    this.IsDownloadingLoader = false;
                    this.IsEnabled = true;
                    lesson.isLocal = ConvertValue<int>(LessonStatus.Online);
                    List<Lesson> lessonList = new List<Lesson>
                    {
                        lesson
                    };
                    this.IClientConfigurationManager.SetLessonDetails(lessonList, lesson.Id);

                    /**
                     * Downloading file got terminated, file partial downloaded, deleting file.
                     */
                    this.DeleteDownloadedLesson(lesson);
                }
            }
            else
            {
                this.DownloadImgSource = DownloadIcon;
                this.DownloadStatusText = AppResource.DownloadString;
                this.ShowProgress = false;
                this.IsDownloadingLoader = false;
                this.IsEnabled = true;
            }

            this.LessonName = lesson.Name;
            this.DownloadCommand = new Command<object>(this.Download_clicked);
            this.OpenPdfCommand = new Command(() => this.OpenPdf_Clicked());
        }

        /// <summary>
        /// Updates the lesson available status.
        /// </summary>
        private void UpdateLessonAvailableStatus()
        {
            if (null != IsLessonAvailableUpdate)
            {
                ViewEventArgs<string> viewerEventArgs = new ViewEventArgs<string>
                {
                    Status = Status.Success
                };

                IsLessonAvailableUpdate?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// The certificate available
        /// </summary>
        private bool certificateAvailable;

        /// <summary>
        /// Gets or sets a value indicating whether [certificate available].
        /// </summary>
        public bool CertificateAvailable
        {
            get => this.certificateAvailable;
            set
            {
                this.certificateAvailable = value;
                this.RaisePropertyChanged("CertificateAvailable");
            }
        }

        /// <summary>
        /// The certificate tile height
        /// </summary>
        private int certificateTileHeight;

        /// <summary>
        /// Gets or sets the CertificateTileHeight
        /// Gets or sets a value indicating whether [certificate tile height].
        /// </summary>
        public int CertificateTileHeight
        {
            get => this.certificateTileHeight;
            set
            {
                this.certificateTileHeight = value;
                this.RaisePropertyChanged("CertificateTileHeight");
            }
        }

        /// <summary>
        /// The course completed
        /// </summary>
        private bool courseCompleted;

        /// <summary>
        /// Gets or sets a value indicating whether [course completed].
        /// </summary>
        public bool CourseCompleted
        {
            get => this.courseCompleted;
            set
            {
                this.courseCompleted = value;
                this.RaisePropertyChanged("CourseCompleted");
            }
        }

        /// <summary>
        /// The lesson name
        /// </summary>
        private string lessonName;

        /// <summary>
        /// Gets or sets the name of the lesson.
        /// </summary>
        public string LessonName
        {
            get => this.lessonName;
            set
            {
                this.lessonName = value;
                this.RaisePropertyChanged("LessonName");
            }
        }

        /// <summary>
        /// The download image source
        /// </summary>
        private string downloadImgSource;

        /// <summary>
        /// Gets or sets the download image source.
        /// </summary>
        public string DownloadImgSource
        {
            get => this.downloadImgSource;
            set
            {
                this.downloadImgSource = value;
                this.RaisePropertyChanged("DownloadImgSource");
                this.RaisePropertyChanged("DownloadButtonName");
                this.RaisePropertyChanged("DownloadButtonHelpText");
            }
        }

        /// <summary>
        /// Gets the name of the download button.
        /// </summary>
        /// <value>
        /// The name of the download button.
        /// </value>
        public string DownloadButtonName => this.DownloadImgSource == DownloadedIcon ? AccessibilityResource.LessonDownloadedName : AccessibilityResource.DownloadName;

        /// <summary>
        /// Gets the download button help text.
        /// </summary>
        /// <value>
        /// The download button help text.
        /// </value>
        public string DownloadButtonHelpText => this.DownloadImgSource == DownloadedIcon ? string.Empty : AccessibilityResource.DoubleTapToActivateHelpText;

        /// <summary>
        /// The is loading
        /// </summary>
        private bool isLoading;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is loading.
        /// </summary>
        public new bool IsLoading
        {
            get => this.isLoading;

            set
            {
                this.isLoading = value;
                this.RaisePropertyChanged("IsLoading");
                this.HandleDownloadStackVisibilty();
            }
        }

        /// <summary>
        /// The error message visible
        /// </summary>
        private bool inLineErrorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether [in line error message visible].
        /// </summary>
        public bool InLineErrorMessageVisible
        {
            get => this.inLineErrorMessageVisible;

            set
            {
                this.inLineErrorMessageVisible = value;
                this.RaisePropertyChanged("InLineErrorMessageVisible");
            }
        }

        /// <summary>
        /// The locked item error message visible
        /// </summary>
        private bool lockedItemErrorMessage;

        /// <summary>
        /// Gets or sets a value indicating whether [in line locked item error message visible].
        /// </summary>
        public bool LockedItemErrorMessage
        {
            get => this.lockedItemErrorMessage;

            set
            {
                this.lockedItemErrorMessage = value;
                this.RaisePropertyChanged("LockedItemErrorMessage");
            }
        }

        /// <summary>
        /// The view lesson visible
        /// </summary>
        private bool viewLessonVisible;

        /// <summary>
        /// Gets or sets a value indicating whether [view lesson visible].
        /// </summary>
        public bool ViewLessonVisible
        {
            get => this.viewLessonVisible;

            set
            {
                this.viewLessonVisible = value;
                this.RaisePropertyChanged("ViewLessonVisible");
            }
        }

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
                this.RaisePropertyChanged("ErrorMessageVisible");
                this.HandleDownloadStackVisibilty();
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
        /// Gets or sets the download status text.
        /// </summary>
        public string DownloadStatusText
        {
            get => this.downloadStatusText;
            set
            {
                this.downloadStatusText = value;
                this.RaisePropertyChanged("DownloadStatusText");
            }
        }

        /// <summary>
        /// Gets the left margin.
        /// </summary>
        public Thickness LeftMargin => new Thickness(0, 20, 10, 20);

        /// <summary>
        /// The left top margin
        /// </summary>
        private Thickness leftTopMargin = new Thickness(0, 0, 0, 0);

        /// <summary>
        /// Gets or sets the left top margin.
        /// </summary>
        public Thickness LeftTopMargin
        {
            get => this.leftTopMargin;
            set
            {
                this.leftTopMargin = value;
                this.RaisePropertyChanged("LeftTopMargin");
            }
        }

        /// <summary>
        /// Handles the download stack visibility.
        /// </summary>
        private void HandleDownloadStackVisibilty()
        {
            if (this.IsLandscapeMode || this.ErrorMessageVisible || this.IsLoading)
            {
                this.ShowDownloadStack = false;
            }
            else
            {
                this.ShowDownloadStack = true;
            }

            if (this.ErrorMessageVisible || this.IsLoading)
            {
                this.ShowPdfWebViewStack = false;
            }
            else
            {
                this.ShowPdfWebViewStack = true;
            }
        }

        /// <summary>
        /// Shows the active bar indicator.
        /// </summary>
        public void ShowActiveBarIndicator()
        {
            Lesson lesson = this.CourseItem.LessonData;
            lesson.Id = this.CourseItem.Id;
            if (lesson.isLocal != ConvertValue<int>(LessonStatus.Local))
            {
                //// this.DownloadImgSource = DownloadingIcon;
                this.DownloadStatusText = AppResource.Downloading;
                this.ShowProgress = true;
                lesson.isLocal = ConvertValue<int>(LessonStatus.Downloading);
                this.CourseItem.LessonData.isLocal = ConvertValue<int>(LessonStatus.Downloading);
                this.IClientConfigurationManager.AddToDownloadingCache(lesson.Id);
                List<Lesson> lessonList = new List<Lesson>
                {
                    lesson
                };
                this.IClientConfigurationManager.SetLessonDetails(lessonList, lesson.Id);
            }
        }

        /// <summary>
        /// Resets the active bar indicator.
        /// </summary>
        public void ResetActiveBarIndicator()
        {
            this.IsEnabled = true;
            Lesson lesson = this.CourseItem.LessonData;
            lesson.Id = this.CourseItem.Id;
            if (lesson.isLocal != ConvertValue<int>(LessonStatus.Local))
            {
                this.DownloadImgSource = DownloadIcon;
                this.DownloadStatusText = AppResource.DownloadString;
                this.ShowProgress = false;
                lesson.isLocal = ConvertValue<int>(LessonStatus.Online);
                this.IClientConfigurationManager.RemoveFromDownloadingCache(lesson.Id);
                List<Lesson> lessonList = new List<Lesson>
                {
                    lesson
                };
                this.IClientConfigurationManager.SetLessonDetails(lessonList, lesson.Id);
            }
        }

        /// <summary>
        /// Downloads the lesson.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewerEventArgs">The <see cref="ViewerEventArgs"/> instance containing the event data.</param>
        public void DownloadLesson(object sender, ViewerEventArgs viewerEventArgs)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Lesson lesson = this.CourseItem.LessonData;
                    lesson.Id = this.CourseItem.Id;
                    if (viewerEventArgs.Id != lesson.Id)
                    {
                        this.IClientConfigurationManager.RegisterDownloadListener(this.DownloadLesson);
                        this.IClientConfigurationManager.RegisterDownloadProgressListener(this.DownloadProgressListener);
                        return;
                    }

                    this.IsDownloadingLoader = false;
                    this.ShowProgress = false;
                    string lessonUrl = viewerEventArgs.LocalFilePath;
                    string subtitletrack = viewerEventArgs.TextTracksLocalFilepath;
                    if (lessonUrl == null)
                    {
                        this.DownloadImgSource = DownloadIcon;
                        this.DownloadStatusText = AppResource.DownloadString;
                        this.IsEnabled = true;
                        await ShowErrorAlert(AppResource.DownloadFailedTitle, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.DownloadLesson, (ErrorHelper.StatusCodes)viewerEventArgs.StatusCode), AppResource.OKTitle);
                    }
                    else
                    {
                        this.DownloadImgSource = DownloadedIcon;
                        this.DownloadStatusText = AppResource.Downloaded;
                        lesson.isLocal = ConvertValue<int>(LessonStatus.Local);
                        lesson.LocalPath = lessonUrl;
                        lesson.TextTracksLocal = subtitletrack;
                        this.CombinedItems.FirstOrDefault(x => x.Id == this.CourseItem.Id).LessonData = lesson;

                        // update the course download view
                        this.ShowCourseDownloadView();
                        if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                        {
                            // have to delay to set the accessibility focus
                            if (this.downloadButton != null)
                            {
                                await Task.Delay(500);
                                UtilityHelper.SetAccessibilityFocusToControl(this.downloadButton);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Manager.ErrorManager.ExceptionHandler.HandleException("Error in LessonsViewModel.DownloadLesson", ex);
                }
            });
        }

        /// <summary>
        /// Downloads the clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        private async void Download_clicked(object sender)
        {
            if (this.CourseItem.LessonData.isLocal == (int)LessonStatus.Online)
            {
                this.downloadButton = (sender as FFImageLoading.Svg.Forms.SvgCachedImage);
                Lesson lesson = this.CourseItem.LessonData;
                lesson.Id = this.CourseItem.Id;
                bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
                if (storagePermission)
                {
                    this.ShowActiveBarIndicator();
                    IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                    bool result = iClientConfigurationManager.DownloadLesson(lesson, this.CourseItem.CourseId, this.CourseItem.Title, this.DownloadLesson, this.DownloadProgressListener);
                    if (!result)
                    {
                        this.ResetActiveBarIndicator();
                        iClientConfigurationManager.UnregisterDownloadListener(this.DownloadLesson);
                        iClientConfigurationManager.UnregisterDownloadProgressListener(this.DownloadProgressListener);
                        await ShowErrorAlert(AppResource.DownloadFailedTitle, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.DownloadLesson, ErrorHelper.StatusCodes.Data_Fetch_Error), AppResource.OKTitle);
                    }
                }
            }
        }

        /// <summary>
        /// The NextLessonContinueClicked
        /// </summary>
        private void NextLessonContinueClicked()
        {
            this.ShowingNextLessonLoader = false;
            this.StopTimer();
            this.InvokeLessonData();
        }

        /// <summary>
        /// The DownloadProgressListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        private void DownloadProgressListener(object sender, ViewerEventArgs eventArgs)
        {
            if (sender != null && eventArgs != null)
            {
                int lessonId = eventArgs.Id;
                int progress = eventArgs.Progress;
                if (lessonId == this.CourseItem.Id)
                {
                    double prog = progress / 100.0;
                    this.DownloadProgress = prog;
                    this.ShowProgress = prog < 1 ? true : false;
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether ShowProgress
        /// </summary>
        public bool ShowProgress
        {
            get => this.showProgress;

            set
            {
                this.showProgress = value;
                this.RaisePropertyChanged("ShowProgress");
            }
        }

        /// <summary>
        /// Gets or sets the DownloadProgress
        /// </summary>
        public double DownloadProgress
        {
            get => this.downloadProgress;

            set
            {
                this.downloadProgress = value;
                this.RaisePropertyChanged("DownloadProgress");
            }
        }

        /// <summary>
        /// Defines the courseDownloadProgress
        /// </summary>
        private double courseDownloadProgress;

        /// <summary>
        /// Gets or sets the CourseDownloadProgress
        /// </summary>
        public double CourseDownloadProgress
        {
            get => this.courseDownloadProgress;
            set
            {
                this.courseDownloadProgress = value;
                this.RaisePropertyChanged("CourseDownloadProgress");
            }
        }

        /// <summary>
        /// Gets or sets the ShowNextLessonProgress
        /// Gets or sets a value indicating whether ShowProgress
        /// </summary>
        public double ShowNextLessonProgress
        {
            get => this.nextLessonProgress;

            set
            {
                this.nextLessonProgress = value;
                this.RaisePropertyChanged("ShowNextLessonProgress");
            }
        }

        /// <summary>
        /// Opens the PDF.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewerEventArgs">The <see cref="ViewerEventArgs"/> instance containing the event data.</param>
        public void OpenPdf(object sender, ViewerEventArgs viewerEventArgs)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                this.IsDownloadingLoader = false;
                /**
                 * Current lesson data
                 */
                Lesson lesson = this.CourseItem.LessonData;
                lesson.Id = this.CourseItem.Id;
                string lessonUrl = null;

                if (viewerEventArgs.LocalFilePath != null)
                {
                    lessonUrl = viewerEventArgs.LocalFilePath;
                }
                else if (CrossConnectivity.Current.IsConnected)
                {
                    lessonUrl = lesson.LessonContentUrl;
                }

                /**
                 * Check if current lesson is in focus
                 */
                if (viewerEventArgs.Id != lesson.Id)
                {
                    return;
                }

                if (lessonUrl == null)
                {
                    /**
                     * Update UI
                     */
                    this.ShowProgress = false;
                    this.DownloadImgSource = DownloadIcon;
                    this.DownloadStatusText = AppResource.DownloadString;
                    this.IsEnabled = true;  // If in anycase open pdf action gets failed, we need to re-enable download button so that download pdf scenario will work.
                    await ShowErrorAlert(AppResource.OpenFailed, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.DownloadLesson, (ErrorHelper.StatusCodes)viewerEventArgs.StatusCode), AppResource.OKTitle);
                }
                else
                {
                    /**
                     * Update UI
                     */
                    if (!viewerEventArgs.IsLocal)
                    {
                        this.ShowProgress = false;
                        this.IsEnabled = true;
                        this.DownloadStatusText = AppResource.DownloadString;
                        this.DownloadImgSource = DownloadIcon;
                    }

                    string filename = GetFilename(lesson.LessonName ?? lesson.LessonContentUrl);
                    string fileType = filename.Substring(filename.LastIndexOf(".") + 1);
                    switch (Device.RuntimePlatform)
                    {
                        case Device.Android:
                            if (fileType != null)
                            {
                                if (GetFileTypeForLesson(fileType) != FileType.epub)
                                {
                                    if (!string.IsNullOrWhiteSpace(lesson.LocalPath))
                                    {
                                        if (GetFileTypeForLesson(fileType) == FileType.pdf)
                                        {
                                            this.ShowInlinePdfView(lesson.LocalPath, lesson.Id);
                                        }
                                        else
                                        {
                                            this.ShowDefaultView(lesson.LocalPath, viewerEventArgs.FileType, lesson.Id);
                                        }
                                    }
                                    else
                                    {
                                        this.ShowInlinePdfView(lesson.LessonContentUrl, lesson.Id);
                                    }
                                }
                                else
                                {
                                    lesson.LocalPath = lessonUrl;
                                    this.ShowDefaultView(lesson.LocalPath, viewerEventArgs.FileType, lesson.Id);
                                }
                            }

                            break;
                        case Device.UWP:
                            this.ShowDefaultView(lesson.LocalPath, viewerEventArgs.FileType, lesson.Id);
                            break;
                        default:
                            break;
                    }
                }
            });
        }

        /// <summary>
        /// Shows the PDF view.
        /// </summary>
        /// <param name="localPath">The local path.</param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        private void ShowInlinePdfView(string localPath, int lessonId)
        {
            if (IsShowPdf != null)
            {
                ViewEventArgs<string> viewerEventArgsPdf = new ViewEventArgs<string>
                {
                    Status = Status.Success,
                    Result = new ObservableCollection<string>()
                };

                viewerEventArgsPdf.Result.Add(localPath);
                IsShowPdf?.Invoke(this, viewerEventArgsPdf);

                //// Update lesson completed status
                Task.Run(async () =>
                {
                    await this.UpdateLessonCompletedStatus(lessonId);
                });
            }
        }

        /// <summary>
        /// Shows the Default view for files.
        /// </summary>
        /// <param name="localPath">The local path.</param>
        /// <param name="fileType">Type of the file.</param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        private async void ShowDefaultView(string localPath, string fileType, int lessonId)
        {
            // Converting viewFile operation to async:
            bool viewFileData = await DependencyService.Get<IOpenUrl>().ViewFile(localPath, fileType);
            if (viewFileData)
            {
                await this.UpdateLessonCompletedStatus(lessonId);
            }
            else
            {
                await App.Current.MainPage.DisplayAlert(AppResource.ErrorTitle, AppResource.NoAppToOpenFileMsg, AppResource.OKTitle);
            }
        }

        /// <summary>
        /// Opens the PDF clicked.
        /// </summary>
        public async void OpenPdf_Clicked()
        {
            bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
            if (storagePermission)
            {
                try
                {
                    if (this.CourseItem != null && this.CourseItem.LessonData != null)
                    {
                        this.IClientConfigurationManager.UnregisterLessonPlayerListener(this.OpenPdf);
                        if (this.CourseItem.LessonData.FileType != null && GetFileTypeForLesson(this.CourseItem.LessonData.FileType) == FileType.epub)
                        {
                            DependencyService.Get<IOpenUrl>().DeleteTempFiles();
                        }

                        this.IsDownloadingLoader = true;
                        Lesson lesson = this.CourseItem.LessonData;
                        lesson.Id = this.CourseItem.Id;
                        bool result = await this.IClientConfigurationManager.OpenLesson(lesson.Id, lesson.LessonContentUrl, this.CourseItem.CourseId, this.CourseItem.Title, this.OpenPdf);
                        if (!result)
                        {
                            this.IsDownloadingLoader = false;
                            this.ResetActiveBarIndicator();
                            this.IClientConfigurationManager.UnregisterLessonPlayerListener(this.OpenPdf);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Manager.ErrorManager.ExceptionHandler.HandleException("Error in LessonsViewModel.OpenPdf_clicked", ex);
                }
            }
        }

        /// <summary>
        /// Retries the specified course identifier.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        public void Retry(int courseId)
        {
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
            IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            iClientConfigurationManager.UnRegisterCourseItemListener(this.OnCourseContentResult);
            iClientConfigurationManager.UnregisterDownloadListener(this.DownloadLesson);
            iClientConfigurationManager.UnregisterDownloadProgressListener(this.DownloadProgressListener);
        }

        /// <summary>
        /// The course content selected item
        /// </summary>
        private CourseItem courseContentSelectedItem;

        /// <summary>
        /// Gets or sets the course content selected item.
        /// </summary>
        public CourseItem CourseContentSelectedItem
        {
            get => this.courseContentSelectedItem;

            set
            {
                this.courseContentSelectedItem = value;
                this.RaisePropertyChanged("CourseContentSelectedItem");
            }
        }

        /// <summary>
        /// The lesson type of selected item
        /// </summary>
        private int selectedItemType;

        /// <summary>
        /// Gets or sets the lesson type of selected item.
        /// </summary>
        public int SelectedItemType
        {
            get => this.selectedItemType;

            set
            {
                this.selectedItemType = value;
                this.RaisePropertyChanged("SelectedItemType");
            }
        }

        /// <summary>
        /// The is downloading loader
        /// </summary>
        private bool isDownloadingLoader;

        /// <summary>
        /// Gets the Navigation
        /// </summary>
        public INavigation Navigation { get; private set; }

        /// <summary>
        /// Gets the lessons view.
        /// </summary>
        /// <value>
        /// The lessons view.
        /// </value>
        public LessonsView LessonsViewInstance { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is downloading loader.
        /// </summary>
        public bool IsDownloadingLoader
        {
            get => this.isDownloadingLoader;
            set
            {
                this.isDownloadingLoader = value;
                this.RaisePropertyChanged("IsDownloadingLoader");
            }
        }

        /// <summary>
        /// The is landscape mode
        /// </summary>
        private bool isLandscapeMode;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is landscape mode.
        /// </summary>
        public bool IsLandscapeMode
        {
            get => this.isLandscapeMode;
            set
            {
                this.isLandscapeMode = value;
                this.RaisePropertyChanged("IsLandscapeMode");
                this.HandleDownloadStackVisibilty();
            }
        }

        /// <summary>
        /// The show download stack
        /// </summary>
        private bool _ShowDownloadStack;

        /// <summary>
        /// Gets or sets a value indicating whether [show download stack].
        /// </summary>
        public bool ShowDownloadStack
        {
            get => this._ShowDownloadStack;
            set
            {
                this._ShowDownloadStack = value;
                this.RaisePropertyChanged("ShowDownloadStack");
            }
        }

        /// <summary>
        /// The show download stack
        /// </summary>
        private string _LessonTitle;

        /// <summary>
        /// Gets or sets the LessonTitle
        /// </summary>
        public string LessonTitle
        {
            get => this._LessonTitle;
            set
            {
                this._LessonTitle = value;
                this.RaisePropertyChanged("LessonTitle");
            }
        }

        /// <summary>
        /// Defines the showingNextLessonLoader
        /// </summary>
        private bool showingNextLessonLoader;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is downloading loader.
        /// </summary>
        public bool ShowingNextLessonLoader
        {
            get => this.showingNextLessonLoader;
            set
            {
                this.showingNextLessonLoader = value;
                this.RaisePropertyChanged("ShowingNextLessonLoader");
            }
        }

        /// <summary>
        /// The lesson number text
        /// </summary>
        private string lessonNumberText;

        /// <summary>
        /// Gets or sets the lesson number text.
        /// </summary>
        public string LessonNumberText
        {
            get => this.lessonNumberText;
            set
            {
                this.lessonNumberText = value;
                this.RaisePropertyChanged("LessonNumberText");
            }
        }

        /// <summary>
        /// The show download stack
        /// </summary>
        private bool _ShowExternalWebView;

        /// <summary>
        /// Gets or sets a value indicating whether [show download stack].
        /// </summary>
        public bool ShowExternalWebView
        {
            get => this._ShowExternalWebView;
            set
            {
                this._ShowExternalWebView = value;
                this.RaisePropertyChanged("ShowExternalWebView");
            }
        }

        /// <summary>
        /// The show download stack
        /// </summary>
        private string _SourceUrl;

        /// <summary>
        /// Gets or sets the SourceUrl
        /// </summary>
        public string SourceUrl
        {
            get => this._SourceUrl;
            set
            {
                this._SourceUrl = value;
                this.RaisePropertyChanged("SourceUrl");
            }
        }

        /// <summary>
        /// The show PDF web view stack
        /// </summary>
        private bool _ShowPdfWebViewStack;

        /// <summary>
        /// Gets or sets a value indicating whether [show PDF web view stack].
        /// </summary>
        public bool ShowPdfWebViewStack
        {
            get => this._ShowPdfWebViewStack;
            set
            {
                this._ShowPdfWebViewStack = value;
                this.RaisePropertyChanged("ShowPdfWebViewStack");
            }
        }

        /// <summary>
        /// Defines the _SelectedQuiz
        /// </summary>
        private Quiz _SelectedQuiz;

        /// <summary>
        /// Gets or sets the SelectedQuiz
        /// </summary>
        public Quiz SelectedQuiz
        {
            get => this._SelectedQuiz;
            set
            {
                this._SelectedQuiz = value;
                this.RaisePropertyChanged("SelectedQuiz");
            }
        }

        /// <summary>
        /// The first row height
        /// </summary>
        private GridLength firstRowHeight;

        /// <summary>
        /// Defines the showProgress
        /// </summary>
        private bool showProgress;

        /// <summary>
        /// The show next lesson progress
        /// </summary>
        private double nextLessonProgress;

        /// <summary>
        /// Defines the downloadProgress
        /// </summary>
        private double downloadProgress;

        /// <summary>
        /// Defines the downloadStatusText
        /// </summary>
        private string downloadStatusText;

        /// <summary>
        /// Defines the lessonsListRow
        /// </summary>
        private int lessonsListRow;

        /// <summary>
        /// Defines the SnackbarRow
        /// </summary>
        private int snackbarRow;

        /// <summary>
        /// Defines the topViewColumn
        /// </summary>
        private int topViewColumn;

        /// <summary>
        /// Defines the lessonsListColSpan
        /// </summary>
        private int lessonsListColSpan;

        /// <summary>
        /// Defines the lessonsListRowSpan
        /// </summary>
        private int lessonsListRowSpan;

        /// <summary>
        /// Defines the topViewColSpan
        /// </summary>
        private int topViewColSpan;

        /// <summary>
        /// Defines the topViewRowSpan
        /// </summary>
        private int topViewRowSpan;

        /// <summary>
        /// Defines the downloadsLayoutColumn
        /// </summary>
        private int downloadsLayoutColumn;

        /// <summary>
        /// Defines the downloadsLayoutRow
        /// </summary>
        private int downloadsLayoutRow;

        /// <summary>
        /// Defines the downloadsLayoutColSpan
        /// </summary>
        private int downloadsLayoutColSpan;

        /// <summary>
        /// Defines the downloadView
        /// </summary>
        private readonly bool downloadView;

        /// <summary>
        /// Gets or sets the height row00.
        /// </summary>
        public GridLength FirstRowHeight
        {
            get => this.firstRowHeight;
            set
            {
                this.firstRowHeight = value;
                this.RaisePropertyChanged("FirstRowHeight");
            }
        }

        /// <summary>
        /// Gets or sets the LessonsListRow
        /// </summary>
        public int LessonsListRow
        {
            get => this.lessonsListRow;
            set
            {
                this.lessonsListRow = value;
                this.RaisePropertyChanged("LessonsListRow");
            }
        }

        /// <summary>
        /// Gets or sets the SnackbarRow
        /// </summary>
        public int SnackbarRow
        {
            get => this.snackbarRow;
            set
            {
                this.snackbarRow = value;
                this.RaisePropertyChanged("SnackbarRow");
            }
        }

        /// <summary>
        /// Gets or sets the LessonsListColSpan
        /// </summary>
        public int LessonsListColSpan
        {
            get => this.lessonsListColSpan;
            set
            {
                this.lessonsListColSpan = value;
                this.RaisePropertyChanged("LessonsListColSpan");
            }
        }

        /// <summary>
        /// Gets or sets the LessonsListRowSpan
        /// </summary>
        public int LessonsListRowSpan
        {
            get => this.lessonsListRowSpan;
            set
            {
                this.lessonsListRowSpan = value;
                this.RaisePropertyChanged("LessonsListRowSpan");
            }
        }

        /// <summary>
        /// Gets or sets the DownloadsLayoutColumn
        /// </summary>
        public int DownloadsLayoutColumn
        {
            get => this.downloadsLayoutColumn;
            set
            {
                this.downloadsLayoutColumn = value;
                this.RaisePropertyChanged("DownloadsLayoutColumn");
            }
        }

        /// <summary>
        /// Gets or sets the DownloadsLayoutRow
        /// </summary>
        public int DownloadsLayoutRow
        {
            get => this.downloadsLayoutRow;
            set
            {
                this.downloadsLayoutRow = value;
                this.RaisePropertyChanged("DownloadsLayoutRow");
            }
        }

        /// <summary>
        /// Gets or sets the DownloadsLayoutColSpan
        /// </summary>
        public int DownloadsLayoutColSpan
        {
            get => this.downloadsLayoutColSpan;
            set
            {
                this.downloadsLayoutColSpan = value;
                this.RaisePropertyChanged("DownloadsLayoutColSpan");
            }
        }

        /// <summary>
        /// Gets or sets the TopViewColumn
        /// </summary>
        public int TopViewColumn
        {
            get => this.topViewColumn;
            set
            {
                this.topViewColumn = value;
                this.RaisePropertyChanged("TopViewColumn");
            }
        }

        /// <summary>
        /// Gets or sets the TopViewColSpan
        /// </summary>
        public int TopViewColSpan
        {
            get => this.topViewColSpan;
            set
            {
                this.topViewColSpan = value;
                this.RaisePropertyChanged("TopViewColSpan");
            }
        }

        /// <summary>
        /// Gets or sets the TopViewRowSpan
        /// </summary>
        public int TopViewRowSpan
        {
            get => this.topViewRowSpan;
            set
            {
                this.topViewRowSpan = value;
                this.RaisePropertyChanged("TopViewRowSpan");
            }
        }

        /// <summary>
        /// Defines the _courseObj
        /// </summary>
        private Course _courseObj;

        /// <summary>
        /// Gets or sets the CourseObj
        /// </summary>
        public Course CourseObj
        {
            get => this._courseObj;
            set
            {
                this._courseObj = value;
                this.RaisePropertyChanged("CourseObj");
            }
        }

        /// <summary>
        /// The course content selected item
        /// </summary>
        private CourseItem _courseContentNextLessonItem;

        /// <summary>
        /// Gets or sets the course content selected item.
        /// </summary>
        public CourseItem CourseContentNextLessonItem
        {
            get => this._courseContentNextLessonItem;
            set
            {
                this._courseContentNextLessonItem = value;
                this.RaisePropertyChanged("CourseContentNextLessonItem");
            }
        }

        /// <summary>
        /// The course content selected item
        /// </summary>
        private string _courseContentNextLessonTitle;

        /// <summary>
        /// Gets or sets the course content selected item.
        /// </summary>
        public string CourseContentNextLessonTitle
        {
            get => this._courseContentNextLessonTitle;
            set
            {
                this._courseContentNextLessonTitle = value;
                this.RaisePropertyChanged("CourseContentNextLessonTitle");
            }
        }

        /// <summary>
        /// Defines the emptydownloadedCourseItems
        /// </summary>
        private bool emptydownloadedCourseItems;

        /// <summary>
        /// Defines the timer
        /// </summary>
        public Timer timer;

        /// <summary>
        /// Defines the count
        /// </summary>
        private int count = 0;

        /// <summary>
        /// Gets or sets a value indicating whether EmptyDownloadedCourseItems
        /// </summary>
        public bool EmptyDownloadedCourseItems
        {
            get => this.emptydownloadedCourseItems;

            set
            {
                this.emptydownloadedCourseItems = value;
                this.RaisePropertyChanged("EmptyDownloadedCourseItems");
            }
        }

        /// <summary>
        /// Sets the layout parameters.
        /// </summary>
        public void SetLayoutParams()
        {
            double height = CalculateHeightAsPerAspectRatio(this.DeviceWidth, this.DeviceHeight, StringConstants.AzureMediaPlayerWidthSegment, StringConstants.AzureMediaPlayerHeightSegment, out double padding);
            this.FirstRowHeight = new GridLength(height);
            this.LeftTopMargin = new Thickness(padding, 0, padding, 0);

            this.TopViewColumn = 0;
            this.TopViewColSpan = 2;
            this.TopViewRowSpan = 1;
            this.LessonsListRow = 2;
            this.snackbarRow = 3;
            this.LessonsListColSpan = 2;
            this.LessonsListRowSpan = 2;
            this.DownloadsLayoutColumn = 0;
            this.DownloadsLayoutRow = 1;
            this.DownloadsLayoutColSpan = 2;
        }

        /// <summary>
        /// Sets the horizontal layout parameters.
        /// </summary>
        public void SetHorizontalLayoutParams()
        {
            double height = CalculateHeightAsPerAspectRatio(this.DeviceWidth, this.DeviceHeight, StringConstants.AzureMediaPlayerWidthSegment, StringConstants.AzureMediaPlayerHeightSegment, out double padding);

            if (Device.Idiom == TargetIdiom.Phone)
            {
                this.FirstRowHeight = new GridLength(height);
                this.LeftTopMargin = new Thickness(padding, 0, padding, 0);
            }
            else
            {
                this.FirstRowHeight = new GridLength(this.DeviceHeight - 60);
                this.LeftTopMargin = new Thickness(0, 0, 0, 0);

                this.TopViewColumn = 1;
                this.TopViewColSpan = 1;
                this.TopViewRowSpan = 3;
                this.LessonsListRow = 0;
                this.snackbarRow = 3;
                this.LessonsListColSpan = 1;
                this.LessonsListRowSpan = 4;
                this.DownloadsLayoutColumn = 1;
                this.DownloadsLayoutRow = 3;
                this.DownloadsLayoutColSpan = 1;
            }
        }

        /// <summary>
        /// Deletes the downloaded lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        public void DeleteDownloadedLesson(Lesson lesson)
        {
            this.IClientConfigurationManager.DeleteDownloadedLesson(lesson, (sender, e) =>
            {
                Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
                {
                    if (e.Status == Status.Success)
                    {
                        this.IClientConfigurationManager.GetAllDownloadedCourseItems(this.OnCourseContentResult);
                    }
                });
            });
        }

        /// <summary>
        /// Tracks the video analytics.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        public void TrackVideoAnalytics(string data, string lessonName)
        {
            //// Track fullscreen event and resize webview. (Fired only for UWP.)
            if (data == StringConstants.VideoFullScreen)
            {
                this.GoFullScreen(true);
            }
            if (data == StringConstants.VideoExitFullScreen)
            {
                this.GoFullScreen(false);
            }
        }

        /// <summary>
        /// Updates the lesson completed status.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="autoSelectNextLesson">The autoSelectNextLesson<see cref="bool"/></param>
        /// <returns></returns>
        public async Task UpdateLessonCompletedStatus(int lessonId, bool autoSelectNextLesson = true)
        {
            try
            {
                CourseItem courseItem = this.CombinedItems.FirstOrDefault(p => (p.Id == lessonId));
                if (courseItem != null)
                {
                    if (courseItem.CompletionPercentage < StringConstants.courseCompletedPercentage)
                    {
                        Model.T.CourseModule cm = new Model.T.CourseModule
                        {
                            id = lessonId,
                            status = "completed"
                        };

                        ModulesList list = new ModulesList
                        {
                            courseModuleStatus = new List<Model.T.CourseModule>()
                        };

                        list.courseModuleStatus.Add(cm);

                        CourseCompletionPercentageResponse responseList = await this.IClientConfigurationManager.UpdateCourseModuleStatus(list);

                        if (responseList != null)
                        {
                            CourseModuleResponse response = responseList.courseResponse.courseModuleResponseList.FirstOrDefault();

                            if (response != null && response.status == StringConstants.courseCompletedStatus)
                            {
                                courseItem.CompletionPercentage = StringConstants.courseCompletedPercentage;
                            }

                            this.UpdateCourseCompletionPercentage();
                        }

                        // Refresh course list of courseView
                        CourseView.IsRefreshCourseList = true;
                    }
                    else if (autoSelectNextLesson)
                    {
                        // As the lesson is already completed just navigate to next lesson
                        this.SelectAndShowNextLessonLoader(this.CourseItem.LessonData.FileType, lessonId);
                    }
                }
                this.UpdateIsLockedProperty();
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsViewModel.UpdateLessonCompletedStatus ", ex);
            }
        }

        /// <summary>
        /// Selects the and show next lesson loader.
        /// </summary>
        /// <param name="fileType">The fileType<see cref="string"/></param>
        /// <param name="lessonId">The lesson identifier.</param>
        private void SelectAndShowNextLessonLoader(string fileType, int lessonId)
        {
            // If lesson is other than video then dont select the next lesson
            if (!CheckFileFormat(fileType) && fileType != StringConstants.ExternalLink)
            {
                CourseItem completedLesson = this.CombinedItems.FirstOrDefault(p => (p.Id == lessonId));
                int selectedLesson = this.CombinedItems.IndexOf(completedLesson);
                selectedLesson++;
                if (selectedLesson >= 0 && selectedLesson < this.CombinedItems.Count)
                {
                    this.CourseContentNextLessonItem = this.CombinedItems[selectedLesson];
                    this.CourseContentNextLessonTitle = this.CourseContentNextLessonItem?.Title;
                    this.LessonNumberText = AppResource.LessonsTitle + " " + this.CourseContentNextLessonItem.DisplayOrder;
                    this.ShowPdfWebViewStack = false;
                    this.ShowingNextLessonLoader = true;
                    this.StartTimer(lessonId, selectedLesson);
                    this.UpdateLastLessonStatus(this.CombinedItems[selectedLesson].Id);
                }
                else
                {
                    selectedLesson--;
                    this.CombinedItems[selectedLesson].IsHighlightSelectedItem = true;
                }
            }
        }

        /// <summary>
        /// Starts the timer.
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="selectedLesson">The selectedLesson<see cref="int"/></param>
        private void StartTimer(int lessonId, int selectedLesson)
        {
            CourseItem completedLesson = this.CombinedItems.FirstOrDefault(p => (p.Id == lessonId));
            this.timer = new Timer
            {
                Interval = 40,
                AutoReset = true
            };
            this.timer.Elapsed += delegate { this.OnTimerEvent(completedLesson, selectedLesson); };
            this.timer.Enabled = true;
        }

        /// <summary>
        /// Stops the Auto Play timer.
        /// </summary>
        public void StopTimer()
        {
            if (this.timer != null && this.timer.Enabled)
            {
                this.timer.Enabled = false;
            }
        }

        /// <summary>
        /// Called when [timer event].
        /// </summary>
        /// <param name="completedLesson">The completed lesson.</param>
        /// <param name="selectedLesson">The selected lesson.</param>
        private void OnTimerEvent(CourseItem completedLesson, int selectedLesson)
        {
            this.ShowNextLessonProgress = Convert.ToDouble(this.count / 100.0);
            this.count++;
            if (this.ShowNextLessonProgress == 1)
            {
                this.ShowingNextLessonLoader = false;
                completedLesson.IsHighlightSelectedItem = false;
                this.CombinedItems[selectedLesson].IsHighlightSelectedItem = true;
                this.InvokeLessonData();
                this.StopTimer();
                this.count = 0;
            }
        }

        /// <summary>
        /// Updates the last lesson status.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        public void UpdateLastLessonStatus(int lessonId)
        {
            CourseItem courseItem = this.CombinedItems.FirstOrDefault(p => (p.Id == lessonId));
            //// currently only supporting lessons as on web

            if (courseItem.ItemType == ConvertValue<int>(CourseItemType.Quiz))
            {
                return;
            }

            string currentCompletionStatus = (courseItem.CompletionPercentage < 100) ? nameof(EnumHelper.CourseModuleStatus.notCompleted) : nameof(EnumHelper.CourseModuleStatus.completed);
            Model.T.CourseModule cm = new Model.T.CourseModule
            {
                id = lessonId,
                status = currentCompletionStatus
            };
            ModulesList list = new ModulesList
            {
                courseModuleStatus = new List<Model.T.CourseModule> { cm }
            };
            this.IClientConfigurationManager.UpdateCourseModuleStatus(list);
        }

        /// <summary>
        /// Updates the course completion percentage.
        /// </summary>
        public void UpdateCourseCompletionPercentage()
        {
            try
            {
                ObservableCollectionExtended<CourseItem> courseItems = this.CombinedItems;
                IEnumerable<CourseItem> matchedCourseItems = courseItems.Where(CI => CI.CompletionPercentage == StringConstants.courseCompletedPercentage);
                int completedLessons = matchedCourseItems.Count();
                double courseCompletedPercentage = ((double)completedLessons / courseItems.Count) * 100;
                this.SelectedCourse.CompletionPercentage = courseCompletedPercentage;

                Device.BeginInvokeOnMainThread(() =>
               {
                   this.UpdateCertificateStatus();
               });
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// The InvokeLessonData
        /// </summary>
        private void InvokeLessonData()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                if (lessonViewDataListener != null)
                {
                    lessonViewDataListener?.Invoke(this, this.isLessonDataLoaded);
                    this.isLessonDataLoaded = true;
                }
            });
        }

        /// <summary>
        /// Gets the video secure token.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public async Task<string> GetVideoSecureToken(int courseId)
        {
            string result = string.Empty;

            if (!this.secureTokenRequestSent && this.SelectedCourse != null && this.SelectedCourse.Id == courseId)
            {
                if (IsValidCourseVideoLessonToken(this.SelectedCourse.TokenValidTime))
                {
                    //// check if token expired time elapsed
                    //// if one hour time elapsed or one hour timeout reached get new token
                    if (this.IClientConfigurationManager != null)
                    {
                        this.secureTokenRequestSent = true;
                        await this.IClientConfigurationManager.GetVideoLessonCourseToken(this.SelectedCourse);
                        this.secureTokenRequestSent = false;
                        result = this.SelectedCourse.VideoLessonToken;
                    }
                }
                else
                {
                    result = this.SelectedCourse.VideoLessonToken;
                }
            }

            return result;
        }

        /// <summary>
        /// The ShowDataView
        /// </summary>
        /// <param name="selectedCourseItem">The selectedCourseItem<see cref="CourseItem"/></param>
        private void ShowDataView(CourseItem selectedCourseItem)
        {
            if (lessonViewDataListener != null)
            {
                lessonViewDataListener?.Invoke(this, this.isLessonDataLoaded);
                this.isLessonDataLoaded = true;
            }
        }

        /// <summary>
        /// The loadQuiz
        /// </summary>
        /// <param name="data">The data<see cref="CourseItem"/></param>
        private void loadQuiz(CourseItem data)
        {
            this.SelectedQuiz = data.QuizData;
            this.SelectedQuiz.Id = data.Id;
            if (this.SelectedQuiz != null)
            {

                //if (this.SelectedQuiz.QuizType == ConvertValue<int>(QuizType.Practice))
                //{
                //    this.QuizStartMessage = AppResource.QuizStartMessage;
                //    this.StartQuizText = AppResource.StartQuizBtnTxt;
                //}
                //else
                //{
                //    this.QuizStartMessage = AppResource.ExamQuizStartMessage;
                //    this.StartQuizText = AppResource.StartExamQuizTxt;
                //}

                this.SelectedQuiz.ServerCourseId = data.ServerCourseId;
                data.QuizData.Title = data.Title;
                this.LessonTitle = data.Title;
            }
        }

        /// <summary>
        /// Goes the full screen.
        /// </summary>
        /// <param name="isFullScreen">if set to <c>true</c> [is full screen].</param>
        private void GoFullScreen(bool isFullScreen)
        {
        }

        /// <summary>
        /// Computes the maximize button visibility.
        /// </summary>
        public void ComputeMaximizeButtonVisibility()
        {
            string type = this.CourseItem?.LessonData?.FileType;
            if (type != null && (CheckFileFormat(type) || type == StringConstants.ExternalLink))
            {
                this.ShowMaximizeButton = !this.IsLandscapeMode;
                if (this.IsLandscapeMode)
                {
                    this.ShowSwipeUpButton = false;
                }
                else
                {
                    this.ShowSwipeUpButton = !this.ShowMaximizeButton;
                }
            }
            else
            {
                this.ShowMaximizeButton = false;
                this.ShowSwipeUpButton = false;
            }
        }

        /// <summary>
        /// Shows the course download view.
        /// </summary>
        public void ShowCourseDownloadView()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                // if from download view
                if (this.downloadView)
                {
                    this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.DownloadCompleteToolbarItem);
                    return;
                }

                // from Course view
                if (this.SelectedCourse != null)
                {
                    List<CourseItem> lessonlist = this.CombinedItems.Where(x => x.ItemType == ConvertValue<int>(CourseItemType.Lesson) && x.LessonData.FileType != StringConstants.ExternalLink).ToList();
                    int localLessonsCount = lessonlist.Where(x => x.LessonData?.isLocal == ConvertValue<int>(LessonStatus.Local) && x.LessonData.FileType != StringConstants.ExternalLink).Count();

                    if (lessonlist.Count == 0)
                    {
                        // There are no lessons for download so hide the menu
                        this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.HideToolbarItem);
                    }
                    else if (localLessonsCount == lessonlist.Count())
                    {
                        this.ShowDownloadSnackbar = false;
                        this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.DownloadCompleteToolbarItem);
                    }
                    else
                    {
                        // Check if this course is added in download queue if yes show downloading else download all
                        IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                        int courseId = iClientConfigurationManager.CheckShouldAllowDownloadCourseFromDB();

                        if (courseId == this.SelectedCourse.Id)
                        {
                            if (CrossConnectivity.Current.IsConnected)
                            {
                                this.ShowDownloadSnackbar = true;
                                this.ShowErrorSnackbar = false;
                            }
                            else
                            {
                                this.ShowDownloadSnackbar = false;
                                this.ShowErrorSnackbar = true;
                            }

                            this.ShowSuccessSnackbar = false;
                            this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.HideToolbarItem);
                        }
                        else
                        {
                            this.ShowDownloadSnackbar = false;
                            this.ShowSuccessSnackbar = false;
                            this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.DownloadCourseToolbarItem);
                        }
                    }
                }
            });
        }

        /// <summary>
        /// Downloads the course clicked.
        /// </summary>
        private async void DownloadCourseClicked()
        {
            bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
            if (storagePermission)
            {
                if (CrossConnectivity.Current.IsConnected)
                {
                    // Check if there is any course in download queue, 
                    // if yes, show alert to try later only one course can be downloaded in background.
                    // if no, then show the confirmation dialog.
                    IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                    int courseId = iClientConfigurationManager.CheckShouldAllowDownloadCourseFromDB();

                    // -1 means no course in queue
                    if (courseId == -1)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            this.Navigation.PushPopupAsync(new DoubleActionCustomPopUp(DoubleActionDialogEnum.StartCourseDownload, this.SelectedCourse.Id));
                        });
                    }
                    else
                    {
                        await ShowErrorAlert(AppResource.Oops, AppResource.CannotDownloadCourseMsg, AppResource.OKTitle);
                    }
                }
                else
                {
                    await ShowErrorAlert(AppResource.DownloadFailedTitle, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.DownloadLesson, ErrorHelper.StatusCodes.No_Internet_Connectivity), AppResource.OKTitle);
                }
            }
        }

        /// <summary>
        /// Cancels the download clicked.
        /// </summary>
        private void CancelCourseDownloadClicked()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                this.Navigation.PushPopupAsync(new DoubleActionCustomPopUp(DoubleActionDialogEnum.CancelCourseDownload, this.SelectedCourse.Id));
            });
        }

        /// <summary>
        /// Computes the course download progress.
        /// </summary>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        public void ComputeCourseDownloadProgress(ViewerEventArgs eventArgs)
        {
            if (eventArgs != null)
            {
                int lessonId = eventArgs.Id;
                int progress = eventArgs.Progress;
                double prog = progress / 100.0;
                this.CourseDownloadProgress = prog;
            }
        }

        /// <summary>
        /// Subscribes the events.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void SubscribeEvents()
        {
            try
            {
                // To Show downloading snackbar
                MessagingCenter.Subscribe<string>(this, StringConstants.AddCourseForDownload, (showState) =>
                {
                    this.UpdateCourseDownloadingView(showState);
                });

                // to update the UI on lesson download.
                MessagingCenter.Subscribe<ViewerEventArgs>(this, StringConstants.CourseDownloadCompleted, sender =>
                {
                    CourseItem courseItem = this.CombinedItems.FirstOrDefault(x => x.Id == sender.Id);
                    if (courseItem != null)
                    {
                        Lesson lesson = courseItem.LessonData;
                        lesson.isLocal = ConvertValue<int>(LessonStatus.Local);
                        lesson.LocalPath = sender.LocalFilePath;
                        lesson.TextTracksLocal = sender.TextTracksLocalFilepath;
                        this.CombinedItems.FirstOrDefault(x => x.Id == sender.Id).LessonData = lesson;

                        // update the download icon if the lesson is selected.
                        if (courseItem.IsHighlightSelectedItem)
                        {
                            this.DownloadImgSource = DownloadedIcon;
                            this.DownloadStatusText = AppResource.Downloaded;
                            this.ShowProgress = false;
                            this.IsDownloadingLoader = false;
                        }
                    }

                    this.ShowCourseDownloadView();
                });

                // To Show downloading snackbar
                MessagingCenter.Subscribe<ViewerEventArgs>(this, StringConstants.CourseProgressLessonWise, (eventArgs) =>
                {
                    this.ComputeCourseDownloadProgress(eventArgs);
                });
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in LessonsViewModel.SubscribeEvents", ex);
            }
        }

        /// <summary>
        /// Uns the subscribe events.
        /// </summary>
        public void UnSubscribeEvents()
        {
            MessagingCenter.Unsubscribe<string>(this, StringConstants.AddCourseForDownload);
            MessagingCenter.Unsubscribe<string>(this, StringConstants.CourseDownloadCompleted);
            MessagingCenter.Unsubscribe<string>(this, StringConstants.CourseProgressLessonWise);
        }

        /// <summary>
        /// Updates the course downloading view.
        /// </summary>
        /// <param name="showState">The showState<see cref="string"/></param>
        private void UpdateCourseDownloadingView(string showState)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                int courseId = iClientConfigurationManager.CheckShouldAllowDownloadCourseFromDB();

                if (showState.Equals(StringConstants.ShowDowloadSnackBar))
                {
                    if (courseId == this.SelectedCourse.Id)
                    {
                        Task.Delay(2000);

                        // Show the snack bar showing downloading status.
                        this.ShowDownloadSnackbar = true;
                        this.ShowErrorSnackbar = false;
                        this.ShowSuccessSnackbar = false;
                        this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.HideToolbarItem);
                    }
                }
                else if (showState.Equals(StringConstants.HideDownloadSnackBar))
                {
                    // Hide the snack bar showing downloading status.
                    this.ShowDownloadSnackbar = false;
                    this.ShowErrorSnackbar = false;
                    this.ShowCourseDownloadView();
                }
                else if (showState.Equals(StringConstants.ShowErrorSnackBar))
                {
                    if (courseId == this.SelectedCourse.Id)
                    {
                        this.ShowDownloadSnackbar = false;
                        this.ShowErrorSnackbar = true;
                        this.ShowSuccessSnackbar = false;
                        this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.DownloadCourseToolbarItem);
                    }
                }
                else if (showState.Equals(StringConstants.ShowSuccessMsgSnackBar))
                {
                    if (courseId == this.SelectedCourse.Id)
                    {
                        this.ShowDownloadSnackbar = false;
                        this.ShowErrorSnackbar = false;
                        this.ShowSuccessSnackbar = true;
                        this.LessonsViewInstance.ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum.DownloadCompleteToolbarItem);
                    }
                }
            });
        }

        /// <summary>
        /// Retries the course download clicked.
        /// </summary>
        private async void RetryCourseDownloadClicked()
        {
            bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
            if (storagePermission)
            {
                if (CrossConnectivity.Current.IsConnected)
                {
                    IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                    int courseId = iClientConfigurationManager.CheckShouldAllowDownloadCourseFromDB();
                    if (courseId != -1)
                    {
                        // Trigger the Sync Adapter to start downloading                       
                        await SyncManager.StartBackgroundTask();

                        this.UpdateCourseDownloadingView(StringConstants.ShowDowloadSnackBar);
                    }
                    else
                    {
                        this.UpdateCourseDownloadingView(StringConstants.HideDownloadSnackBar);
                    }
                }
                else
                {
                    await ShowErrorAlert(AppResource.DownloadFailedTitle, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.DownloadLesson, ErrorHelper.StatusCodes.No_Internet_Connectivity), AppResource.OKTitle);
                }
            }
        }

        /// <summary>
        /// Clears the success snackbar clicked.
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        private void ClearSuccessSnackbarClicked()
        {
            this.ShowSuccessSnackbar = false;
        }
    }
}
