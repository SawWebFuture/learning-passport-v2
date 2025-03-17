// ***********************************************************************
// <copyright file="ExamQuizStartView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Exam quiz start view has the instructions to start the exam
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExamQuizStartView : ContentPage
    {
        /// <summary>
        /// The update quiz result status
        /// </summary>
        public Action<int> UpdateQuizResultStatus;

        /// <summary>
        /// Gets or sets the Quiz
        /// </summary>
        private Quiz Quiz { set; get; }

        /// <summary>
        /// The server courseid
        /// </summary>
        private int serverCourseid = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExamQuizStartView"/> class.
        /// </summary>
        /// <param name="quiz">The quiz.</param>
        /// <param name="ServerCourseItemId">The server course item identifier.</param>
        /// <param name="courseName">The courseName<see cref="string"/></param>
        /// <param name="quizAction">The quiz action.</param>
        public ExamQuizStartView(Quiz quiz, int ServerCourseItemId, string courseName, bool certificateAvailable, Action<int> quizAction = null)
        {
            this.InitializeComponent();
            this.Quiz = quiz;
            this.serverCourseid = ServerCourseItemId;
            this.UpdateQuizResultStatus = quizAction;

            ExamQuizView examStartView = new ExamQuizView(quiz, courseName, certificateAvailable)
            {
                InovkeStartExamQuiz = (() => this.StartExamQuiz())
            };
            this.ExamStack.Children.Add(examStartView);
        }

        /// <summary>
        /// Starts the exam quiz.
        /// </summary>
        private async void StartExamQuiz()
        {
            if (StringConstants.EnableExamAudit)
            {
                ExamPicInstructionsView examInstructionsView = new ExamPicInstructionsView
                {
                    InovkeStartExamQuiz = (() => this.ShowQuizDetailsView())
                };

                this.ExamStack.Children.RemoveAt(0);
                this.ExamStack.Children.Add(examInstructionsView);
                UtilityHelper.AnimateView(this.ExamStack, this.FlowDirection);
            }
            else
            {
                this.ShowQuizDetailsView();
            }
        }

        /// <summary>
        /// Shows the quiz details view.
        /// </summary>
        private async void ShowQuizDetailsView()
        {
            QuizDetailsView quizDetail = new QuizDetailsView(this.Quiz, this.serverCourseid)
            {
                UpdateQuizResultStatus = (quizId => this.UpdateQuizCompletedStatus(quizId))
            };
            await this.Navigation.PushAsync(quizDetail);
            this.Navigation.RemovePage(this);
        }

        /// <summary>
        /// Updates the quiz completed status.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        private void UpdateQuizCompletedStatus(int quizId)
        {
            if (this.UpdateQuizResultStatus != null)
            {
                this.UpdateQuizResultStatus.Invoke(quizId);
            }
        }
    }
}
