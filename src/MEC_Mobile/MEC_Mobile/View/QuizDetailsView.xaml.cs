// ***********************************************************************
// <copyright file="QuizDetailsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="QuizDetailsView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QuizDetailsView : BaseContentView, ITrackEventListener
    {
        /// <summary>
        /// Defines the currentServerCourseItemId
        /// </summary>
        private int currentServerCourseItemId;

        /// <summary>
        /// Defines the UpdateQuizResultStatus
        /// </summary>
        public Action<int> UpdateQuizResultStatus;

        /// <summary>
        /// The on CarouselContentView changed
        /// </summary>
        internal static Action<double, double> OnCarouselContentViewChanged;

        /// <summary>
        /// Defines the courseServerId
        /// </summary>
        private int courseServerId;

        /// <summary>
        /// The width
        /// </summary>
        private double width = 0;

        /// <summary>
        /// The height
        /// </summary>
        private double height = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizDetailsView"/> class.
        /// </summary>
        /// <param name="quiz">The quiz<see cref="Quiz"/></param>
        /// <param name="serverCourseItemId">The ServerCourseItemId<see cref="int"/></param>
        /// <param name="quizAction">The quizAction<see cref="Action{int}"/></param>
        public QuizDetailsView(Quiz quiz, int serverCourseItemId, Action<int> quizAction = null)
        {
            this.InitializeComponent();
            this.courseServerId = quiz.ServerCourseId;
            this.carousel.ItemTemplate = new DataTemplate(typeof(CarouselContentView));
            this.QuizViewModel = new QuizDetailsViewModel(quiz, this.carousel);
            this.BindingContext = this.QuizViewModel;
            this.Title = quiz.Title;
            this.currentServerCourseItemId = serverCourseItemId;
            this.UpdateQuizResultStatus = quizAction;
        }

        /// <summary>
        /// Gets or sets the QuizViewModel
        /// </summary>
        private QuizDetailsViewModel QuizViewModel { get; set; }

        /// <summary>
        /// The AnsPicker_CheckedChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="int"/></param>
        private void AnsPicker_CheckedChanged(object sender, int e)
        {
            this.QuizViewModel.SaveSelectionOption(e);
        }

        /// <summary>
        /// The IsQuizSubmittedUpdate
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{Quiz}"/></param>
        private async void IsQuizSubmittedUpdate(object sender, ViewEventArgs<Quiz> viewEventArgs)
        {
            if (viewEventArgs.Status == Status.Success)
            {
                QuizResultView quizResult = new QuizResultView(viewEventArgs.Result.FirstOrDefault(), this.currentServerCourseItemId, this.QuizViewModel.SubmitQuizResponse, this.QuizViewModel.QuizPercentage, this.QuizViewModel.UserAnswerList, quizId => this.UpdateQuizCompletedStatus(quizId));
                await this.Navigation.PushAsync(quizResult);
                this.Navigation.RemovePage(this);
                this.QuizViewModel.IsQuizSubmittedUpdate -= this.IsQuizSubmittedUpdate;
            }
        }

        /// <summary>
        /// The updateQuizCompletedStatus
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        private void UpdateQuizCompletedStatus(int quizId)
        {
            if (this.UpdateQuizResultStatus != null)
            {
                this.UpdateQuizResultStatus.Invoke(quizId);
            }
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            this.SetTrackEventListener(this);
            base.OnAppearing();
            this.QuizViewModel.IsQuizSubmittedUpdate += this.IsQuizSubmittedUpdate;
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            OnCarouselContentViewChanged = null;
            this.QuizViewModel.IsQuizSubmittedUpdate -= this.IsQuizSubmittedUpdate;
        }

        /// <summary>
        /// The OnSizeAllocated
        /// </summary>
        /// <param name="width">The width<see cref="double"/></param>
        /// <param name="height">The height<see cref="double"/></param>
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            if (width > 0 && height > 0)
            {
                if (width != this.width || height != this.height)
                {
                    this.width = width;
                    this.height = height;

                    if (width > height)
                    {
                        /**
                         * Page in landscape mode
                         * In landcsape mode, we are hiding navigation title bar so that video player can take full screen.
                         */
                        NavigationPage.SetHasNavigationBar(this, false);
                    }
                    else
                    {
                        /**
                         * Page in portrait mode
                         * In portrait mode, we are making navigation title bar visible.
                         */
                        NavigationPage.SetHasNavigationBar(this, true);
                    }
                    OnCarouselContentViewChanged?.Invoke(width, height);
                }
            }
            
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.QuizViewModel.IsQuizSubmittedUpdate -= this.IsQuizSubmittedUpdate;
                this.QuizViewModel.OnViewDisappear();
            }
        }

        /// <summary>
        /// The TrackPageVisit
        /// </summary>
        /// <param name="pageVisitDurationInMilliseconds">The pageVisitDurationInMilliseconds<see cref="double"/></param>
        public void TrackPageVisit(double pageVisitDurationInMilliseconds = 0)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>
            {
                { StringConstants.CourseIdProperty, this.courseServerId },
                { StringConstants.CourseItemIdProperty, 0 },
                { StringConstants.NumOfVisit, 0 },
                { StringConstants.PageViewEventProperty, StringConstants.CoursePageViewEvent },
                { StringConstants.PageVisitTimeSpent, pageVisitDurationInMilliseconds },
                { StringConstants.PageVisitDateStamp, GetCurrentDate(StringConstants.PageAnalyticsCurrentDateFormat) }
            };
            AnalyticsTrackLogger.LogPageViewData(properties);
        }
    }
}
