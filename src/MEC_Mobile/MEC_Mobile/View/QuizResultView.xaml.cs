// ***********************************************************************
// <copyright file="QuizResultView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="QuizResultView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QuizResultView : BaseContentView, ITrackEventListener
    {
        /// <summary>
        /// Gets or sets the viewModel
        /// </summary>
        private QuizResultViewModel viewModel { get; set; }

        /// <summary>
        /// The QuizRetryListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{Quiz}"/></param>
        public delegate void QuizRetryListener(object sender, ViewEventArgs<Quiz> eventArgs);

        /// <summary>
        /// Defines the QuizRetryClick
        /// </summary>
        public event QuizRetryListener QuizRetryClick;

        /// <summary>
        /// Defines the UpdateQuizStatus
        /// </summary>
        public Action<int> UpdateQuizStatus;

        /// <summary>
        /// Defines the CurrentServerCourseItemId
        /// </summary>
        private int CurrentServerCourseItemId;

        /// <summary>
        /// Defines the CourseServerId
        /// </summary>
        private int CourseServerId;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizResultView"/> class.
        /// </summary>
        /// <param name="completedQuiz">The completedQuiz<see cref="Quiz"/></param>
        /// <param name="ServerCourseItemId">The ServerCourseItemId<see cref="int"/></param>
        /// <param name="quizCompletedAction">The quizCompletedAction<see cref="Action{int}"/></param>
        public QuizResultView(Quiz completedQuiz, int ServerCourseItemId, SubmitQuizResponse submitQuiz, double percentage, List<SubmitAnswer> userAnsersList, Action<int> quizCompletedAction = null)
        {
            this.InitializeComponent();
            this.CourseServerId = completedQuiz.ServerCourseId;
            this.UpdateQuizStatus = quizCompletedAction;
            this.viewModel = new QuizResultViewModel(completedQuiz, ServerCourseItemId, submitQuiz, percentage, userAnsersList, (quizId => this.updateQuizStatusAfterSubmit(quizId)));
            this.Title = completedQuiz.Title;
            this.BindingContext = this.viewModel;
            this.CurrentServerCourseItemId = ServerCourseItemId;

            if (completedQuiz != null && completedQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
            {
                this.RetryButton.IsVisible = false;
                this.ResultListScroll.IsVisible = false;
            }

            this.RetryButton.Clicked += async (sender, e) =>
            {
                await this.Navigation.PushAsync(new QuizDetailsView(completedQuiz, this.CurrentServerCourseItemId));
                this.Navigation.RemovePage(this);
            };

            this.DoneButton.Clicked += async (sender, e) =>
            {
                await this.Navigation.PopAsync();
            };

            if (completedQuiz != null && completedQuiz.QuizType == ConvertValue<int>(QuizType.Practice))
            {
                // Add each question as a QuizResultContentView to the ResultList StackLayout
                foreach (Question question in this.viewModel.CurrentQuizQuestions)
                {
                    QuizResultContentView quizResultContentView = new QuizResultContentView(question);
                    this.ResultList.Children.Add(quizResultContentView);
                }
            }          
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            this.SetTrackEventListener(this);
            base.OnAppearing();
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        /// <summary>
        /// The updateQuizStatusAfterSubmit
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        private void updateQuizStatusAfterSubmit(int quizId)
        {
            if (this.UpdateQuizStatus != null)
            {
                this.UpdateQuizStatus.Invoke(quizId);
            }
        }

        /// <summary>
        /// The ResultList_ItemTapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="ItemTappedEventArgs"/></param>
        private void ResultList_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            ((ListView)sender).SelectedItem = null;
            Question selectedQuestion = e.Item as Question;

            if (selectedQuestion != null && selectedQuestion.IsCorrect)
            {
                selectedQuestion.IsExpanded = !selectedQuestion.IsExpanded;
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
                { StringConstants.CourseIdProperty, this.CourseServerId },
                { StringConstants.CourseItemIdProperty, 0 },
                { StringConstants.NumOfVisit, 0 }, //As quiz result page tracks time spent for any course. So when we land to lesson detail page, we already increment page visit count to 1. So when user lands to quiz page then we just needs to update page duration time, and page visit count should not be incremented.
                { StringConstants.PageViewEventProperty, StringConstants.CoursePageViewEvent },
                { StringConstants.PageVisitTimeSpent, pageVisitDurationInMilliseconds },
                { StringConstants.PageVisitDateStamp, GetCurrentDate(StringConstants.PageAnalyticsCurrentDateFormat) }
            };
            AnalyticsTrackLogger.LogPageViewData(properties);
        }
    }
}
