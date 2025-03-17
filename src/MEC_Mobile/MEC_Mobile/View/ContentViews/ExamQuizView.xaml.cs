// ***********************************************************************
// <copyright file="ExamQuizView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using System.Globalization;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Exam instructions view
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExamQuizView : ContentView
    {
        /// <summary>
        /// The inovke start exam quiz
        /// </summary>
        public Action InovkeStartExamQuiz;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExamQuizView"/> class.
        /// </summary>
        /// <param name="examQuiz">The exam quiz.</param>
        /// <param name="courseName">Name of the course.</param>
        public ExamQuizView(Quiz examQuiz, string courseName, bool certificateAvailable)
        {
            this.InitializeComponent();
            string passCenterStr = string.Format(certificateAvailable ? AppResource.ExamRuleQuiz : AppResource.ExamRuleQuizNoCertificate, examQuiz.PassPercentage, CultureInfo.CurrentCulture);

            if (examQuiz.NumOfUserAttempts > 0 && examQuiz.NumOfUserAttempts < examQuiz.NumOfAllowedAttempts)
            {
                PreviousScoreText.Text = string.Format(AppResource.ExamPreviousAttemptScore, examQuiz.Score, CultureInfo.InvariantCulture);
            }

            IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            int quizQuestionCount = iClientConfigurationManager.GetNumberOfQuizQuestions(examQuiz._id);
            this.quizQuestionTxt.Text = string.Format("{0} {1}", quizQuestionCount, AppResource.QuestionsTxt);

            this.ExamRule1.Text = string.Format(AppResource.ExamRule1, StringConstants.HtmlBoldStartTag, courseName, StringConstants.HtmlBoldEndTag);
            this.ExamRule3.Text = passCenterStr;

            if (StringConstants.EnableExamAudit)
            {
                this.StartQuizBtn.Text = AppResource.NextBtnString;
                this.NextArrow.IsVisible = true;
            }
            else
            {
                this.StartQuizBtn.Text = AppResource.StartExamQuizTxt;
                this.NextArrow.IsVisible = false;
            }
        }

        /// <summary>
        /// Handles the Clicked event of the Start control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        public void Start_Clicked(object sender, EventArgs e)
        {
            if (this.InovkeStartExamQuiz != null)
            {
                this.InovkeStartExamQuiz.Invoke();
            }
        }
    }
}
