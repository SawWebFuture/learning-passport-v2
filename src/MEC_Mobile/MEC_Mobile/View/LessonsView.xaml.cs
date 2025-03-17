// ***********************************************************************
// <copyright file="LessonsView.xaml.cs" 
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
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.ViewModel;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Services;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.AzureMediaPlayer;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="LessonsView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LessonsView : BaseContentView, ITrackEventListener, IViewUpdateListener
    {
        /// <summary>
        /// Defines the CourseId
        /// </summary>
        private int CourseId;

        /// <summary>
        /// Defines the SelectedQuiz
        /// </summary>
        private Quiz SelectedQuiz;

        /// <summary>
        /// Defines the CurrentServerCourseItemId
        /// </summary>
        private int CurrentServerCourseItemId;

        /// <summary>
        /// Defines the lessonsViewModel
        /// </summary>
        private LessonsViewModel lessonsViewModel;

        /// <summary>
        /// Defines the SelectedItemIndex
        /// </summary>
        private int SelectedItemIndex = 0;

        /// <summary>
        /// Defines the lastLessonIndex
        /// </summary>
        private int lastLessonIndex = -1;

        /// <summary>
        /// Defines the courseItemId
        /// </summary>
        private int courseItemId;

        /// <summary>
        /// Defines the pageEventName
        /// </summary>
        private string pageEventName;

        /// <summary>
        /// Defines the firstApiCall
        /// </summary>
        private bool firstApiCall;

        /// <summary>
        /// Defines the height
        /// </summary>
        private double height;

        /// <summary>
        /// Defines the width
        /// </summary>
        private double width;

        /// <summary>
        /// Defines the isDownloadsView
        /// </summary>
        private bool isDownloadsView;

        /// <summary>
        /// Defines the isNaviagtedtoForumsView
        /// </summary>
        private bool isNaviagtedtoForumsView;

        /// <summary>
        /// Defines the isExternalWebView
        /// </summary>
        private bool isExternalWebView;

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonsView"/> class.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        /// <param name="courseItem">The course item.</param>
        public LessonsView(Course courseObj, CourseItem courseItem = null)
        {
            this.InitializeComponent();

            this.DownloadsFrame.IsVisible = false;
            this.lessonsViewModel = new LessonsViewModel(this, this.Navigation, courseObj, courseItem);
            this.BindingContext = this.lessonsViewModel;

            if (this.lessonsViewModel.SelectedCourse != null)
            {
                courseObj = this.lessonsViewModel.SelectedCourse;
            }

            this.CourseId = courseObj.Id;
            this.lessonsViewModel.CourseObj = courseObj;
            this.DownloadsFrame.IsVisible = false;
            this.lessonsViewModel.IsLoading = true;

            this.RegisterEvents();

            // Certificate tap gesture
            TapGestureRecognizer certificateTapGestureRecognizer = new TapGestureRecognizer();
            certificateTapGestureRecognizer.Tapped += this.ShowCertificate_clicked;
            this.CertificateStack.GestureRecognizers.Add(certificateTapGestureRecognizer);

            if (courseObj.Name != null)
            {
                this.lessonsViewModel.Title = courseObj.Name;
            }

            this.firstApiCall = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonsView"/> class.
        /// </summary>
        /// <param name="courseItem">The course item.</param>
        public LessonsView(CourseItem courseItem = null)
        {
            this.InitializeComponent();
            this.lessonsViewModel = new LessonsViewModel(courseItem);
            this.BindingContext = this.lessonsViewModel;
            this.RegisterEvents();
            this.isDownloadsView = true;
            this.lessonsViewModel.Title = AppResource.DownloadsMenuTitle;

            // course item is not null if the navigation is from my downloads.
            // So load lessons view with one lesson.
            if (courseItem != null)
            {
                this.OnLessonsLoaded(null, true);
            }
        }

        /// <summary>
        /// Registers the events.
        /// </summary>
        public void RegisterEvents()
        {
            this.ExternalWebViewStackLayout.IsVisible = false;

            this.StartQuizBtn.Clicked += this.StartQuizBtn_Clicked;

            this.QuizStack.IsVisible = false;
            this.listView.ItemTapped += (sender, e) =>
            {
                this.LessonTitle.LineBreakMode = LineBreakMode.TailTruncation;
                this.lessonsViewModel.StopTimer();
                this.lessonsViewModel.ShowingNextLessonLoader = false;
                foreach (CourseItem item in this.lessonsViewModel.CombinedItems)
                {
                    item.IsHighlightSelectedItem = false;
                }

                CourseItem SelectedObject = (CourseItem)e.Item;
                this.courseItemId = SelectedObject.Id;
                this.CurrentServerCourseItemId = SelectedObject.Id;
                this.SelectedItemIndex = this.lessonsViewModel.CombinedItems.IndexOf(SelectedObject);
                this.lessonsViewModel.SelectedItemType = SelectedObject.ItemType;

                if (this.SelectedItemIndex < this.lessonsViewModel.CombinedItems.Count)
                {
                    if (this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].ItemType == ConvertValue<int>(CourseItemType.Lesson))
                    {
                        this.lastLessonIndex = this.SelectedItemIndex;
                    }

                    this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].IsHighlightSelectedItem = true;
                }

                this.ShowDataView(SelectedObject, true);
                if (SelectedObject.ItemType == ConvertValue<int>(CourseModuleType.Lesson))
                {
                    this.pageEventName = StringConstants.LessonPageViewEvent;
                }
                else
                {
                    this.pageEventName = StringConstants.QuizPageViewEvent;
                }

                // On lesson or quiz change from list course item data view, we are tracking lesson or quiz view page event.
                this.TrackPageVisit();
            };

            this.lessonsViewModel.IsLessonAvailableUpdate += this.UpdateLessonAvailableStatus;
            this.lessonsViewModel.lessonViewDataListener += this.OnLessonsLoaded;
            this.lessonsViewModel.ShowLoginViewOnTokenFailure += this.ShowLoginView;

            TapGestureRecognizer commentTapGestureRecognizer = new TapGestureRecognizer();
            commentTapGestureRecognizer.Tapped += this.CommentTapGestureRecognizer_Tapped;
            this.commentBtn.GestureRecognizers.Add(commentTapGestureRecognizer);
            CrossConnectivity.Current.ConnectivityChanged += async (sender, args) =>
            {
                if (args.IsConnected)
                {
                    SyncManager.StartBackgroundTask();
                }
            };
        }

        /// <summary>
        /// Views the cell binding context changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ViewCellBindingContextChanged(object sender, EventArgs e)
        {
            if (this.isDownloadsView && Device.Idiom == TargetIdiom.Tablet)
            {
                MenuItem deleteAction = new MenuItem { Text = AppResource.Delete };
                deleteAction.SetBinding(MenuItem.CommandProperty, new Binding("BindingContext.DeleteCommand", source: this));
                deleteAction.SetBinding(MenuItem.CommandParameterProperty, new Binding("."));

                ViewCell viewcell = (ViewCell)sender;
                viewcell.ContextActions.Add(deleteAction);
            }
        }

        /// <summary>
        /// The CommentTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void CommentTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            try
            {
                if (this.SelectedItemIndex < this.lessonsViewModel.CombinedItems.Count())
                {
                    Lesson lesson = this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].LessonData;
                    if (lesson != null)
                    {
                        string lessonUrl = GetFilename(lesson.LessonContentUrl);
                        string fileType = lessonUrl.Substring(lessonUrl.LastIndexOf(".") + 1);
                        if (!CheckFileFormat(fileType))
                        {
                            DependencyService.Get<IOpenUrl>().PauseVideo();
                        }
                    }
                }

                this.Navigation.PushAsync(new ForumsView(this.lessonsViewModel.CourseItem));
                this.isNaviagtedtoForumsView = true;
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.CommentTapGestureRecognizer_Tapped ", ex);
            }
        }

        /// <summary>
        /// The StartQuizBtn_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void StartQuizBtn_Clicked(object sender, EventArgs e)
        {
            if (this.lessonsViewModel.CourseObj != null && this.SelectedQuiz != null && this.SelectedQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
            {
                // calculating the course completion percentage without exam quiz
                if (this.lessonsViewModel.CombinedItems != null)
                {
                    int incompleteLessons = this.lessonsViewModel.CombinedItems.Where(ci => (ci.ItemType == ConvertValue<int>(CourseItemType.Lesson) || (ci.ItemType == ConvertValue<int>(CourseItemType.Quiz) && ci.QuizData.QuizType == 0)) && ci.CompletionPercentage < 100).Count();

                    if (incompleteLessons != 0)
                    {
                        await ShowErrorAlert(string.Empty, AppResource.UnlockQuizMessage, AppResource.OKTitle);
                        return;
                    }
                    else if (this.SelectedQuiz.NumOfAllowedAttempts <= this.SelectedQuiz.NumOfUserAttempts)
                    {
                        string message = string.Format(AppResource.ExamPreviousAttemptScore, this.SelectedQuiz.Score, CultureInfo.CurrentCulture);
                        if (this.SelectedQuiz.Score < this.SelectedQuiz.PassPercentage)
                        {
                            // Not passed the exam                            
                            message += string.Format(AppResource.ExamPassingScoreText, this.SelectedQuiz.PassPercentage, CultureInfo.CurrentCulture);
                        }

                        await ShowErrorAlert(string.Empty, string.Format(AppResource.ExamQuizReattempt, this.SelectedQuiz.NumOfAllowedAttempts, CultureInfo.CurrentCulture) + Environment.NewLine + message, AppResource.OKTitle);
                        return;
                    }
                    else
                    {
                        if (!CrossConnectivity.Current.IsConnected)
                        {
                            await UtilityHelper.ShowErrorAlert(this.SelectedQuiz.Title, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.None, ErrorHelper.StatusCodes.No_Internet_Connectivity), AppResource.OKTitle);
                            return;
                        }

                        if (StringConstants.EnableExamAudit)
                        {
                            this.lessonsViewModel.DeleteTempUserImagesForExam();
                        }

                        ExamQuizStartView examStartView = new ExamQuizStartView(this.SelectedQuiz, this.CurrentServerCourseItemId, this.lessonsViewModel.CourseObj.Name, this.lessonsViewModel.CertificateAvailable)
                        {
                            UpdateQuizResultStatus = quizId => this.updateQuizCompletedStatus(quizId)
                        };

                        await this.Navigation.PushAsync(examStartView);
                        return;
                    }
                }
            }

            QuizDetailsView quizDetail = new QuizDetailsView(this.SelectedQuiz, this.CurrentServerCourseItemId)
            {
                UpdateQuizResultStatus = quizId => this.updateQuizCompletedStatus(quizId)
            };

            await this.Navigation.PushAsync(quizDetail);
        }

        /// <summary>
        /// The updateQuizCompletedStatus
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        private void updateQuizCompletedStatus(int quizId)
        {
            try
            {
                CourseItem courseItem = this.lessonsViewModel.CombinedItems.FirstOrDefault(p => p.Id == quizId & p.ItemType == ConvertValue<int>(CourseItemType.Quiz));
                if (courseItem != null)
                {
                    courseItem.CompletionPercentage = StringConstants.courseCompletedPercentage;
                    this.lessonsViewModel.UpdateIsLockedProperty();
                    this.lessonsViewModel.UpdateCourseCompletionPercentage();
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.updateQuizCompletedStatus ", ex);
            }
        }

        /// <summary>
        /// The OnLessonsLoaded
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="isLessonDataLoaded">The isLessonDataLoaded<see cref="bool"/></param>
        public void OnLessonsLoaded(object sender, bool isLessonDataLoaded)
        {
            try
            {
                bool autoplay = false;
                if (this.lessonsViewModel.CombinedItems.FirstOrDefault() != null)
                {
                    CourseItem firstObject = this.lessonsViewModel.CombinedItems.FirstOrDefault();

                    if (this.lessonsViewModel.CourseObj != null && this.lessonsViewModel.CourseObj.LastLessonId != null)
                    {
                        firstObject = this.lessonsViewModel.CombinedItems.FirstOrDefault(x => x.Id == this.lessonsViewModel.CourseObj.LastLessonId);
                        if (firstObject == null)
                        {
                            firstObject = this.lessonsViewModel.CombinedItems.FirstOrDefault();
                        }
                    }

                    this.lessonsViewModel.ShowingNextLessonLoader = false;
                    if (this.lessonsViewModel.CourseContentNextLessonItem != null)
                    {
                        firstObject = this.lessonsViewModel.CourseContentNextLessonItem;
                        this.lessonsViewModel.ShowPdfWebViewStack = false;
                        this.WebViewStackLayout.IsVisible = false;
                        autoplay = true;
                    }

                    this.lessonsViewModel.IsLoading = false;
                    this.DownloadsFrame.IsVisible = true;
                    this.courseItemId = firstObject.Id;
                    this.SelectedItemIndex = Math.Max(this.lessonsViewModel.CombinedItems.IndexOf(firstObject), 0);
                    if (firstObject.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                    {
                        this.lastLessonIndex = this.SelectedItemIndex;
                    }

                    if (this.lessonsViewModel.CombinedItems.FirstOrDefault() != firstObject)
                    {
                        this.listView.ScrollTo(firstObject, ScrollToPosition.Center, false);
                    }

                    this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].IsHighlightSelectedItem = true;
                    this.lessonsViewModel.CourseContentSelectedItem = firstObject;

                    this.CurrentServerCourseItemId = firstObject.Id;

                    if (firstObject.ItemType == ConvertValue<int>(CourseModuleType.Lesson))
                    {
                        this.ExternalWebViewStackLayout.IsVisible = true;
                        this.QuizStack.IsVisible = false;
                        this.downloadStack.IsVisible = true;
                        this.lessonsViewModel.IsLoading = false;
                        if (firstObject.LessonData.isLocal == ConvertValue<int>(LessonStatus.Downloading))
                        {
                            this.lessonsViewModel.ShowProgress = true;
                            this.lessonsViewModel.DownloadStatusText = AppResource.Downloading;
                        }
                        else
                        {
                            this.lessonsViewModel.ShowProgress = false;
                        }

                        this.commentStack.IsVisible = true;
                        this.ShowDataView(firstObject, autoplay);
                        this.pageEventName = StringConstants.LessonPageViewEvent;
                    }
                    else
                    {
                        this.WebViewStackLayout.IsVisible = false;
                        this.QuizStack.IsVisible = true;
                        this.downloadStack.IsVisible = false;
                        this.commentStack.IsVisible = false;
                        this.LoadQuiz((CourseItem)firstObject);
                        this.pageEventName = StringConstants.QuizPageViewEvent;
                    }

                    if (!isLessonDataLoaded)
                    {
                        this.TrackPageVisit();   // When first time lessonview page loads..by default we are opening first item from list(whether its lesson or quiz). Added track event for first opened item in list on LessonView page.
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.OnLessonsLoaded ", ex);
            }
        }

        /// <summary>
        /// The LoadQuiz
        /// </summary>
        /// <param name="data">The data<see cref="CourseItem"/></param>
        private void LoadQuiz(CourseItem data)
        {
            this.SelectedQuiz = data.QuizData;
            this.SelectedQuiz.Id = data.Id;
            this.lessonsViewModel.ShowMaximizeButton = false;
            this.lessonsViewModel.ShowSwipeUpButton = false;
            this.lessonsViewModel.CourseItem = data;

            if (this.SelectedQuiz != null)
            {
                if (this.SelectedQuiz.QuizType == ConvertValue<int>(QuizType.Practice))
                {
                    this.QuizMessageLbl.Text = AppResource.QuizStartMessage;
                    this.QuizSupportMessageLbl.Text = AppResource.QuizStartSupportMessage;
                    this.StartQuizBtn.Text = AppResource.StartQuizBtnTxt;
                    this.StartQuizBGImage.Source = IconConstantsHelper.QuizBanner;
                }
                else
                {
                    this.QuizMessageLbl.Text = AppResource.ExamQuizStartMessage;
                    this.QuizSupportMessageLbl.Text = this.lessonsViewModel.CertificateAvailable ? AppResource.ExamQuizStartSupportMessage : AppResource.ExamQuizStartSupportMessage1;
                    this.StartQuizBtn.Text = AppResource.Proceed;
                    this.StartQuizBGImage.Source = IconConstantsHelper.ExamBanner;
                }

                this.SelectedQuiz.ServerCourseId = data.ServerCourseId;
                data.QuizData.Title = data.Title;
                this.SetLayout(data);
                if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                {
                    UtilityHelper.SetAccessibilityFocusToControl(this.StartQuizBtn);
                }
            }
        }

        /// <summary>
        /// The UpdateLessonAvailableStatus
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{string}"/></param>
        private void UpdateLessonAvailableStatus(object sender, ViewEventArgs<string> eventArgs)
        {
            if (eventArgs.Status == Status.Success)
            {

            }
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            if (PopupNavigation.Instance.PopupStack.Any())
            {
                Rg.Plugins.Popup.Pages.PopupPage popup = PopupNavigation.Instance.PopupStack.FirstOrDefault();
                if (popup is MandatoryProfileFieldsPopupView)
                {
                    return false;
                }
                else
                {
                    this.Navigation.PopPopupAsync();
                    return true;
                }
            }
            else
            {
                this.lessonsViewModel.OnViewDisappear();
                if (this.WebViewStackLayout != null && this.WebViewStackLayout.Children != null)
                {
                    this.WebViewStackLayout.Children.Clear();
                    this.webview = null;
                }

                return base.OnBackButtonPressed();
            }
        }

        /// <summary>
        /// The ShowDataView
        /// </summary>
        /// <param name="selectedObject">The selectedObject<see cref="CourseItem"/></param>
        private void ShowDataView(CourseItem selectedObject, bool autoPlay)
        {
            this.ExternalWebView = new PDFViewer
            {
                VerticalOptions = LayoutOptions.FillAndExpand
            };
            bool isExam = false;
            if (selectedObject.QuizData != null)
            {
                isExam = (selectedObject.QuizData.QuizType == ConvertValue<int>(QuizType.Exam));
            }
            if (selectedObject.IsLockedItem == true && !isExam)
            {
                this.ExternalWebViewStackLayout.IsVisible = false;
                this.RefreshExternalVideoView(this.ExternalWebView);
                this.lessonsViewModel.ViewLessonVisible = false;
                this.QuizStack.IsVisible = false;
                this.downloadStack.IsVisible = false;
                this.DownloadsFrame.IsVisible = false;
                this.lessonsViewModel.IsLoading = false;
                this.commentStack.IsVisible = false;
                this.lessonsViewModel.ShowProgress = false;
                this.lessonsViewModel.LockedItemErrorMessage = true;
                this.WebViewStackLayout.IsVisible = false;
                if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                {
                    UtilityHelper.SetAccessibilityFocusToControl(this.LockedText);
                }                
            }
            else
            {
                if (selectedObject.ItemType == ConvertValue<int>(CourseModuleType.Lesson))
                {

                    this.ExternalWebViewStackLayout.IsVisible = true;
                    this.RefreshExternalVideoView(this.ExternalWebView);

                    this.QuizStack.IsVisible = false;
                    this.downloadStack.IsVisible = true;
                    this.DownloadsFrame.IsVisible = true;
                    this.lessonsViewModel.IsLoading = false;
                    this.commentStack.IsVisible = true;
                    this.lessonsViewModel.LockedItemErrorMessage = false;
                    if (selectedObject.LessonData.isLocal == ConvertValue<int>(LessonStatus.Downloading))
                    {
                        this.lessonsViewModel.ShowProgress = true;
                        this.lessonsViewModel.DownloadStatusText = AppResource.Downloading;
                    }
                    else
                    {
                        this.lessonsViewModel.ShowProgress = false;
                    }

                    this.LoadLesson(selectedObject, autoPlay);
                }
                else
                {
                    this.WebViewStackLayout.IsVisible = false;
                    this.ExternalWebViewStackLayout.IsVisible = false;
                    this.lessonsViewModel.LockedItemErrorMessage = false;

                    this.webview = new JSEnabledWebView
                    {
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        VerticalOptions = LayoutOptions.FillAndExpand
                    };

                    // To remove playing video from layout, we need to remove existing video webview and re-add empty video view at same place. Same thing we are already doing for non-video lesson files.
                    this.RefreshAMPMediaView(this.webview);
                    this.RefreshExternalVideoView(this.ExternalWebView);
                    this.QuizStack.IsVisible = true;
                    this.downloadStack.IsVisible = false;
                    this.commentStack.IsVisible = false;
                    this.LoadQuiz((CourseItem)selectedObject);
                }
            }
        }

        /// <summary>
        /// The setLayout
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        private void SetLayout(CourseItem courseItem)
        {
            this.LessonTitle.Text = courseItem.Title;
        }

        /// <summary>
        /// The LoadLesson
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="autoPlay">The autoPlay<see cref="bool"/></param>
        public async void LoadLesson(CourseItem courseItem, bool autoPlay)
        {
            try
            {
                if (courseItem?.LessonData != null)
                {
                    Lesson lesson = courseItem.LessonData;
                    lesson.Id = courseItem.Id;
                    lesson.ThumbUrl = courseItem.ThumbUrl;
                    this.lessonsViewModel.CourseItem = courseItem;
                    lesson.isCompleted = courseItem.CompletionPercentage == 100;
                    this.SetLayout(courseItem);

                    this.lessonsViewModel.UpdateLayout(courseItem);
                    string fileType = lesson.LessonContentUrl.Substring(lesson.LessonContentUrl.LastIndexOf(".") + 1);
                    bool isExternal = !string.IsNullOrEmpty(lesson.FileType) && (lesson.FileType == ExternalLink);

                    // Content is an external link and is not a document (external video  link)
                    if (isExternal && !CheckFileFormat(fileType))
                    {
                        this.lessonsViewModel.ComputeMaximizeButtonVisibility();
                        this.downloadStack.IsVisible = false;
                        this.ExternalWebViewStackLayout.IsVisible = true;

                        this.webview.IsVisible = false;


                        this.ExternalWebView.IsVisible = true;
                        this.ExternalWebView.Source = lesson.LessonContentUrl;

                        this.RefreshExternalVideoView(this.ExternalWebView);

                        this.QuizStack.IsVisible = false;
                        await Task.Run(async () =>
                        {
                            await this.lessonsViewModel.UpdateLessonCompletedStatus(lesson.Id);
                        });
                        if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                        {
                            UtilityHelper.SetAccessibilityFocusToControl(this.ExternalWebView);
                        }
                    }
                    else
                    {
                        this.downloadStack.IsVisible = !isExternal;
                        if (lesson.isLocal == ConvertValue<int>(LessonStatus.Downloading))
                        {
                            this.lessonsViewModel.ShowProgress = true;
                            this.lessonsViewModel.DownloadStatusText = AppResource.Downloading;
                        }
                        else
                        {
                            this.lessonsViewModel.ShowProgress = false;
                        }

                        this.ExternalWebViewStackLayout.IsVisible = false;
                        this.WebViewStackLayout.IsVisible = true;

                        string secureToken = null;
                        if (CrossConnectivity.Current.IsConnected && !CheckFileFormat(fileType))
                        {
                            secureToken = await this.lessonsViewModel.GetVideoSecureToken(this.CourseId);
                            if (string.IsNullOrWhiteSpace(secureToken))
                            {
                                return;
                            }
                        }

                        this.webview = new JSEnabledWebView
                        {
                            HorizontalOptions = LayoutOptions.FillAndExpand,
                            VerticalOptions = LayoutOptions.FillAndExpand
                        };

                        this.webview.IsVisible = false;
                        this.lessonsViewModel.ComputeMaximizeButtonVisibility();
                        await this.SetWebViewSource(lesson, autoPlay, secureToken);

                        // On list item click, webview source video, download status icon and lesson name should be updated. 
                        // For update of webview source video, download status icon and lesson name, adding and removing respective views at same position to reflect UI changes.
                        this.RefreshAMPMediaView(this.webview);

                        // here cheking that DownloadbtnLayout has two children's or not before accessing that children
                        if (this.DownloadbtnLayout != null && this.DownloadbtnLayout.Children?.Count > 2)
                        {
                            View downloadImageIcon = this.DownloadbtnLayout.Children[2];
                            this.DownloadbtnLayout.Children.RemoveAt(2);
                            this.DownloadbtnLayout.Children.Insert(2, downloadImageIcon);
                        }
                    }
                    if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                    {
                        UtilityHelper.SetAccessibilityFocusToControl(this.isExternalWebView ? (View)this.ExternalWebView : this.webview);
                    }
                }

            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.LoadLesson ", ex);
            }
        }

        /// <summary>
        /// Refreshes the amp video view.
        /// </summary>
        /// <param name="jsEnabledWebView">The js enabled web view.</param>
        private void RefreshAMPMediaView(JSEnabledWebView jsEnabledWebView)
        {
            if (this.WebViewStackLayout != null && this.WebViewStackLayout.Children != null)
            {
                if (this.WebViewStackLayout.Children.Count > 0)
                {
                    this.WebViewStackLayout.Children.RemoveAt(0);
                }
                this.WebViewStackLayout.Children.Add(jsEnabledWebView);
            }
        }

        /// <summary>
        /// Refreshes the external video view.
        /// </summary>
        /// <param name="externalWebView">The external web view.</param>
        private void RefreshExternalVideoView(WebView externalWebView)
        {
            if (this.ExternalWebViewStackLayout != null && this.ExternalWebViewStackLayout.Children != null)
            {
                if (this.ExternalWebViewStackLayout.Children.Count > 0)
                {
                    this.ExternalWebViewStackLayout.Children.RemoveAt(0);
                }
                this.ExternalWebViewStackLayout.Children.Add(externalWebView);
            }
        }

        /// <summary>
        /// The setWebViewSource
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="autoPlay">The autoPlay<see cref="bool"/></param>
        /// <param name="secureToken">The secureToken<see cref="string"/></param>
        /// <returns>The <see cref="Task"/></returns>
        private async Task SetWebViewSource(Lesson lesson, bool autoPlay, string secureToken)
        {
            try
            {
                string lessonUrl = lesson.LessonContentUrl;
                string filename = GetFilename(lessonUrl);
                string fileType = filename.Substring(filename.LastIndexOf(".") + 1);
                this.webview.lessonID = lesson.Id;

                // Check if File type is Documents
                if (CheckFileFormat(fileType))
                {
                    this.lessonsViewModel.ComputeMaximizeButtonVisibility();

                    if (GetFileTypeForLesson(fileType) == FileType.epub)
                    {
                        if (CrossConnectivity.Current.IsConnected || lesson.isLocal == ConvertValue<int>(LessonStatus.Local))
                        {
                            // Show View Lesson button for other doc types.
                            this.ExternalWebViewStackLayout.IsVisible = false;
                            this.ExternalWebView.IsVisible = false;
                            this.lessonsViewModel.ViewLessonVisible = true;
                            lessonUrl = null;
                        }
                        else
                        {
                            this.lessonsViewModel.InLineErrorMessageVisible = true;
                            this.lessonsViewModel.ViewLessonVisible = false;
                            this.ExternalWebViewStackLayout.IsVisible = false;
                            this.ExternalWebView.IsVisible = false;
                        }
                        this.isExternalWebView = false;

                    }
                    else
                    {
                        this.lessonsViewModel.ViewLessonVisible = false;
                        this.ExternalWebViewStackLayout.IsVisible = true;

                        this.ExternalWebViewStackLayout.IsVisible = true;
                        this.isExternalWebView = true;
                        // Check if File is downloaded
                        if (lesson.isLocal == ConvertValue<int>(LessonStatus.Local))
                        {
                            if (GetFileTypeForLesson(fileType) == FileType.pdf || GetFileTypeForLesson(fileType) == FileType.html)
                            {
                                // Open in PDF Viewer
                                lessonUrl = lesson.LocalPath;
                            }
                            else
                            {
                                // Show View Lesson button for other doc types.
                                this.ExternalWebViewStackLayout.IsVisible = false;
                                this.ExternalWebView.IsVisible = false;
                                this.lessonsViewModel.ViewLessonVisible = true;
                                lessonUrl = null;
                                this.isExternalWebView = false;
                            }
                        }
                        else
                        {
                            if (!CrossConnectivity.Current.IsConnected)
                            {
                                this.lessonsViewModel.InLineErrorMessageVisible = true;
                                this.ExternalWebViewStackLayout.IsVisible = false;
                                this.ExternalWebView.IsVisible = false;
                                this.isExternalWebView = false;
                            }
                        }
                    }

                    this.ExternalWebView.Source = lessonUrl;
                    this.RefreshExternalVideoView(this.ExternalWebView);

                    if (CrossConnectivity.Current.IsConnected || lesson.isLocal == ConvertValue<int>(LessonStatus.Local))
                    {
                        await Task.Run(async () =>
                       {
                           await this.lessonsViewModel.UpdateLessonCompletedStatus(lesson.Id);
                       });
                    }
                }
                else
                {
                    this.isExternalWebView = false;
                    this.webview.IsVisible = true;
                    this.lessonsViewModel.ViewLessonVisible = false;
                    this.lessonsViewModel.InLineErrorMessageVisible = false;
                    this.lessonsViewModel.ComputeMaximizeButtonVisibility();

                    // setting height %-wise, instead of setting it explicitly.
                    this.webview.heightOfVideo = "100%";
                    this.webview.widthOfVideo = "100%";

                    string htmlSourceStr = AMPHtmlString;
                    htmlSourceStr = htmlSourceStr.Replace("{0}", AppResource.VideoQuizError);
                    string htmlSourceData = htmlSourceStr.Replace("{1}", AppResource.Oops);
                    htmlSourceData = htmlSourceData.Replace("{2}", AppResource.VideoLoadingError);
                    htmlSourceData = htmlSourceData.Replace("{3}", AppResource.VideoNetworkError);
                    htmlSourceData = htmlSourceData.Replace("{4}", AppResource.RetryBtnString);

                    this.webview.protectionType = StringConstants.VideoLessonProtectionType;
                    this.webview.Source = htmlSourceData;
                    this.webview.AutoPlay = autoPlay;
                    this.webview.posterUri = lesson.ThumbUrl;
                    this.webview.LessonCompleteStatus = lesson.isCompleted;
                    if (lesson.FileType == "Audio")
                    {
                        this.webview.posterUri = StringConstants.AudioPoster;
                    }
                    this.webview.IsVerticalVideo = IsVerticalVideo(lesson.LessonDownloadUrl);
                    string lessonSrcUrl = lessonUrl;

                    try
                    {
                        DependencyService.Get<IOpenUrl>().InitiateVideoViewMgr(htmlSourceData);
                    }
                    catch (Exception ex)
                    {
                        Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.setWebViewSource ", ex);
                    }

                    lessonSrcUrl = lessonUrl;
                    if (lesson.isLocal == ConvertValue<int>(LessonStatus.Local))
                    {
                        Uri fileUrl = new Uri(lesson.LocalPath);
                        lessonSrcUrl = fileUrl.AbsoluteUri;
                        fileType = lessonSrcUrl.Substring(lessonSrcUrl.LastIndexOf(".") + 1);
                        this.webview.playURL = fileUrl.AbsoluteUri;
                        this.webview.VideoTextTracks = lesson.TextTracksLocal?.Replace("\"", "\\\"");
                    }
                    else
                    {
                        // HtmlVideoString = HtmlVideoString.Replace("{1}", lessonUrl);
                        this.webview.playURL = lessonUrl;
                        if (lesson.VideoTextTracks != null)
                        {
                            this.webview.VideoTextTracks = JObject.Parse(lesson.VideoTextTracks)["textTracks"].ToString().Replace("\"", "\\\"");
                        }

                    }

                    // Azure media services file format for MPEG-DASH video
                    if (lessonSrcUrl.IndexOf(StringConstants.mpegDashFileFormat) > -1)
                    {
                        this.webview.typeOfVideo = "application/dash+xml";
                    }
                    else
                    {
                        if (fileType == "mkv" || fileType == "mov")
                        {
                            fileType = "webm";
                        }

                        this.webview.typeOfVideo = "video/" + fileType;
                    }

                    this.webview.secureToken = secureToken;
                    this.webview.RegisterAction(data => this.lessonsViewModel.TrackVideoAnalytics(data, lesson.Name));
                    this.webview.RegisterVideoAction(async (args) => await this.lessonsViewModel.UpdateLessonCompletedStatus(lesson.Id, args));
                    this.webview.RegisterVideoSecureTokenAction(async () => this.webview.secureToken = await this.lessonsViewModel.GetVideoSecureToken(this.CourseId));
                }

                this.lessonsViewModel.IsLoading = false;
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.setWebViewSource ", ex);
            }
        }

        /// <summary>
        /// Shows the PDF view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="eventArgs">The <see cref="ViewEventArgs{string}"/> instance containing the event data.</param>
        private async void ShowPdfView(object sender, ViewEventArgs<string> eventArgs)
        {
            try
            {
                if (eventArgs != null && eventArgs.Result != null)
                {
                    string pdfFilePath = eventArgs.Result.ElementAt(0);
                    if (this.lessonsViewModel != null && this.SelectedItemIndex >= 0 && this.lessonsViewModel.CombinedItems[this.SelectedItemIndex] != null)
                    {
                        Lesson lessonData = this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].LessonData;
                        if (lessonData != null)
                        {
                            lessonData.Title = this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].Title;
                            lessonData.ServerCourseId = this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].ServerCourseId;
                            this.ExternalWebView.Source = pdfFilePath;

                            this.lessonsViewModel.IsDownloadingLoader = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.lessonsViewModel.IsDownloadingLoader = false;
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.ShowPdfView ", ex);
                // TODO:: we may need to show message to the user like "something went wrong, not able to open the pdf".
            }
        }

        /// <summary>
        /// The onTap
        /// </summary>
        /// <param name="arg1">The arg1<see cref="Xamarin.Forms.View"/></param>
        /// <param name="arg2">The arg2<see cref="object"/></param>
        private void OnTap(Xamarin.Forms.View arg1, object arg2)
        {
            this.OnDisappearing();
            this.Navigation.PopAsync();
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            this.pageEventName = StringConstants.CoursePageViewEvent;
            this.SetTrackEventListener(this);
            base.OnAppearing();
            this.isNaviagtedtoForumsView = false;
            if (this.firstApiCall)
            {
                this.firstApiCall = false;
                this.lessonsViewModel.GetCourseInfo();
            }
            else
            {
                this.lessonsViewModel.IsLoading = false;
            }

            this.lessonsViewModel.SubscribeEvents();
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            MessagingCenter.Send(StringConstants.ExitFullScreen, StringConstants.AllowLandscapePortraitMsg);
            this.pageEventName = StringConstants.CoursePageViewEvent;
            base.OnDisappearing();

            if (!this.isDownloadsView && this.lastLessonIndex >= 0 && this.lastLessonIndex < this.lessonsViewModel.CombinedItems.Count)
            {
                this.lessonsViewModel.UpdateLastLessonStatus(this.lessonsViewModel.CombinedItems[this.lastLessonIndex].Id);
            }

            this.lessonsViewModel.UnSubscribeEvents();
        }

        /// <summary>
        /// Called when the <see cref="T:Xamarin.Forms.Page" />'s <see cref="P:Xamarin.Forms.Element.Parent" /> property has changed.
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.lessonsViewModel.OnViewDisappear();
                this.lessonsViewModel.IsLessonAvailableUpdate -= this.UpdateLessonAvailableStatus;
                this.lessonsViewModel.lessonViewDataListener -= this.OnLessonsLoaded;
                this.lessonsViewModel.ShowLoginViewOnTokenFailure -= this.ShowLoginView;
                this.StartQuizBtn.Clicked -= this.StartQuizBtn_Clicked;

            }
        }

        /// <summary>
        /// The OnSizeAllocated
        /// </summary>
        /// <param name="width">The width<see cref="double"/></param>
        /// <param name="height">The height<see cref="double"/></param>
        protected override void OnSizeAllocated(double width, double height)
        {
            // The OnSizeAllocated Method of Lesson View is getting hit when we focus the entry in the Forum View i.e. for every focus and unfocus 
            // of an entry which is the default behavior of OnSizeAllocated, So we have to restrict OnSizeAllocated which is handling 
            // ComputeMaximizeButtonVisibility, SetHorizontalLayoutParams and SetLayoutParams

            if (!isNaviagtedtoForumsView)
            {
                base.OnSizeAllocated(width, height);
                if (this.lessonsViewModel != null)
                {
                    this.lessonsViewModel.DeviceWidth = width;
                    this.lessonsViewModel.DeviceHeight = height;

                    if (width != this.width || height != this.height)
                    {
                        this.width = width;
                        this.height = height;
                        if (width > height)
                        {
                            // Page in landscape mode
                            // In landcsape mode, we are hiding navigation title bar so that video player can take full screen.
                            if (Device.Idiom == TargetIdiom.Phone)
                            {
                                this.lessonsViewModel.NoInternetImageHeight = 100;
                                NavigationPage.SetHasNavigationBar(this, false);
                            }
                            else
                            {
                                // tablet
                                this.lessonsViewModel.NoInternetImageHeight = 200;
                            }

                            this.lessonsViewModel.IsLandscapeMode = true;
                            this.lessonsViewModel.ComputeMaximizeButtonVisibility();
                            this.lessonsViewModel.SetHorizontalLayoutParams();
                        }
                        else
                        {
                            this.lessonsViewModel.IsLandscapeMode = false;
                            // Page in portrait mode
                            // In portrait mode, we are making navigation title bar visible.
                            if (Device.Idiom == TargetIdiom.Phone)
                            {
                                this.lessonsViewModel.NoInternetImageHeight = 100;
                                NavigationPage.SetHasNavigationBar(this, true);
                            }
                            else
                            {
                                // tablet
                                this.lessonsViewModel.NoInternetImageHeight = 200;
                            }

                            this.lessonsViewModel.ComputeMaximizeButtonVisibility();
                            this.lessonsViewModel.SetLayoutParams();
                            this.listView.BeginRefresh();
                            this.listView.EndRefresh();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Tracks the page visit.
        /// </summary>
        /// <param name="pageVisitDurationInMilliseconds">The page visit duration in milliseconds.</param>
        public void TrackPageVisit(double pageVisitDurationInMilliseconds = 0)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>
            {
                { StringConstants.CourseIdProperty, this.CourseId }
            };

            if (this.pageEventName.Equals(StringConstants.CoursePageViewEvent))
            {
                properties.Add(StringConstants.CourseItemIdProperty, 0);
            }
            else
            {
                properties.Add(StringConstants.CourseItemIdProperty, this.courseItemId);
            }

            // pageVisitDurationInMilliseconds will be 0 whenver we lands to leson detail page or we change lessons on tap of list so page visit count will be incremented in this case . 
            if (pageVisitDurationInMilliseconds == 0)
            {
                properties.Add(StringConstants.NumOfVisit, 1);
            }
            else
            {
                // On other hand pageVisitDurationInMilliseconds will have some value greater than zero whenver we are leaving any course detail through onDisappear method. in case of leaving course detail, we will not increment page visit count instead we will update only page duration for already existing page visit.
                properties.Add(StringConstants.NumOfVisit, 0);
            }

            properties.Add(StringConstants.PageViewEventProperty, this.pageEventName);

            properties.Add(StringConstants.PageVisitTimeSpent, pageVisitDurationInMilliseconds);
            properties.Add(StringConstants.PageVisitDateStamp, GetCurrentDate(StringConstants.PageAnalyticsCurrentDateFormat));
            AnalyticsTrackLogger.LogPageViewData(properties);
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
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            this.lessonsViewModel.GetCourseContentFromService();
        }

        /// <summary>
        /// Handles the clicked event of the ShowCertificate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public async void ShowCertificate_clicked(object sender, EventArgs e)
        {
            try
            {
                string lessonContentUrl = string.Empty;
                if (this.SelectedItemIndex < this.lessonsViewModel.CombinedItems.Count())
                {
                    Lesson lesson = this.lessonsViewModel.CombinedItems[this.SelectedItemIndex].LessonData;
                    if (lesson != null)
                    {
                        lessonContentUrl = lesson.LessonContentUrl;
                        if (string.IsNullOrEmpty(lessonContentUrl))
                        {
                            string lessonUrl = GetFilename(lesson.LessonContentUrl);
                            string fileType = lessonUrl.Substring(lessonUrl.LastIndexOf(".") + 1);
                            if (!CheckFileFormat(fileType))
                            {
                                DependencyService.Get<IOpenUrl>().PauseVideo();
                            }
                        }
                    }
                }

                await this.Navigation.PushPopupAsync(new CertificateView(this.lessonsViewModel.CourseCompleted, this.lessonsViewModel.CourseObj));
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.ShowCertificate_clicked ", ex);
            }
        }

        /// <summary>
        /// The OnLessonTitleTapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        public void OnLessonTitleTapped(object sender, EventArgs e)
        {
            if (this.lessonsViewModel.ShowLessonsList)
            {
                this.LessonTitle.LineBreakMode = UtilityHelper.SwitchLineBreakMode(this.LessonTitle);
            }
        }

        /// <summary>
        /// Computes the download cours toolbar item.
        /// </summary>
        /// <param name="state">The state<see cref="CourseToolBarItemEnum"/></param>
        public void ComputeDownloadCourseToolbarItem(CourseToolBarItemEnum state)
        {
            ToolbarItem downloadMenu = new ToolbarItem()
            {
                Text = AppResource.DownloadCourse,
                Order = ToolbarItemOrder.Secondary,
                Command = lessonsViewModel.DownloadCourseCommand
            };

            ToolbarItem downloadCompleteMenu = new ToolbarItem()
            {
                Icon = IconConstantsHelper.DownloadedCourseWhiteIconPng,
                Order = ToolbarItemOrder.Primary
            };

            this.ToolbarItems.Clear();

            if (state == CourseToolBarItemEnum.DownloadCourseToolbarItem)
            {
                this.ToolbarItems.Add(downloadMenu);
            }
            else if (state == CourseToolBarItemEnum.DownloadCompleteToolbarItem)
            {
                this.ToolbarItems.Add(downloadCompleteMenu);
            }
        }

        /// <summary>
        /// Verifies if a video is vertical or not based on video downloade url.
        /// </summary>
        /// <param name="videoDownloadUrl"></param>
        /// <returns>true if height of the video is more than width else false</returns>
        public bool IsVerticalVideo(string videoDownloadUrl)
        {
            bool isVertical = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(videoDownloadUrl) && videoDownloadUrl.Contains("_430"))
                {
                    // Regex to find {width}x{height}_430 match
                    Regex rgx = new Regex(@"(\d+)x(\d+)(?=_430)");
                    Match match = rgx.Match(videoDownloadUrl.ToLower());

                    if (match?.Groups?.Count >= 3)
                    {
                        double width = ConvertValue<double>(match.Groups[1].Value);
                        double height = ConvertValue<double>(match.Groups[2].Value);
                        return height > width;
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on LessonsView.IsVerticalVideo() ", ex);
            }

            return isVertical;
        }
    }
}
