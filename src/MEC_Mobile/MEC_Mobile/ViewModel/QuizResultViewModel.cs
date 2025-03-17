// ***********************************************************************
// <copyright file="QuizResultViewModel.cs" 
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
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Manager.ServiceManager;
    using MEC_Mobile.Model;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="QuizResultViewModel" />
    /// </summary>
    internal class QuizResultViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Defines the UpdateSubmittedQuizStatus
        /// </summary>
        public Action<int> UpdateSubmittedQuizStatus;

        /// <summary>
        /// Gets or sets the clientConfigurationManager
        /// </summary>
        private IClientConfigurationManager clientConfigurationManager { get; set; }

        /// <summary>
        /// Defines the serverCourseItemId
        /// </summary>
        private readonly int serverCourseItemId;

        /// <summary>
        /// Gets or sets the CorrectResultCount
        /// </summary>
        public int CorrectResultCount { get; set; }

        /// <summary>
        /// Gets or sets the UserAnswerList
        /// </summary>
        private List<SubmitAnswer> UserAnswerList { get; set; }

        /// <summary>
        /// Defines the correctResultCountString
        /// </summary>
        private string correctResultCountString;

        /// <summary>
        /// Gets or sets the CorrectResultCountString
        /// </summary>
        public string CorrectResultCountString
        {
            get => this.correctResultCountString;
            set
            {
                this.correctResultCountString = value;
                this.RaisePropertyChanged("CorrectResultCountString");
            }
        }

        /// <summary>
        /// Defines the percentageString
        /// </summary>
        private string percentageString;

        /// <summary>
        /// Gets or sets the PercentageString
        /// </summary>
        public string PercentageString
        {
            get => this.percentageString;
            set
            {
                this.percentageString = value;
                this.RaisePropertyChanged("PercentageString");
            }
        }

        /// <summary>
        /// Defines the resultStatusString
        /// </summary>
        private string resultStatusString;

        /// <summary>
        /// Gets or sets the ResultStatusString
        /// </summary>
        public string ResultStatusString
        {
            get => this.resultStatusString;
            set
            {
                this.resultStatusString = value;
                this.RaisePropertyChanged("ResultStatusString");
            }
        }

        /// <summary>
        /// Defines the correctAnswerString
        /// </summary>
        private string correctAnswerString;

        /// <summary>
        /// Gets or sets the CorrectAnswerString
        /// </summary>
        public string CorrectAnswerString
        {
            get => this.correctAnswerString;
            set
            {
                this.correctAnswerString = value;
                this.RaisePropertyChanged("CorrectAnswerString");
            }
        }

        /// <summary>
        /// Defines the currentQuizQuestions
        /// </summary>
        private ObservableCollection<Question> currentQuizQuestions;

        /// <summary>
        /// Gets or sets the CurrentQuizQuestions
        /// </summary>
        public ObservableCollection<Question> CurrentQuizQuestions
        {
            get => this.currentQuizQuestions;
            set
            {
                this.currentQuizQuestions = value;
                this.RaisePropertyChanged("CurrentQuizQuestions");
            }
        }

        /// <summary>
        /// Gets or sets the SelectedQuiz
        /// </summary>
        private Quiz SelectedQuiz { get; set; }

        /// <summary>
        /// Gets or sets the submit quiz.
        /// </summary>
        /// <value>
        /// The submit quiz.
        /// </value>
        private SubmitQuizResponse SubmitQuiz { get; set; }

        /// <summary>
        /// Gets or sets the quiz score percentage.
        /// </summary>
        /// <value>
        /// The quiz score percentage.
        /// </value>
        private double QuizScorePercentage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizResultViewModel"/> class.
        /// </summary>
        /// <param name="selectedQuiz">The selectedQuiz<see cref="Quiz"/></param>
        /// <param name="serverCourseItemId">The serverCourseItemId<see cref="int"/></param>
        /// <param name="quizAction">The quizAction<see cref="Action{int}"/></param>
        public QuizResultViewModel(Quiz selectedQuiz, int serverCourseItemId, SubmitQuizResponse submitQuiz, double percentage, List<SubmitAnswer> userAnswersList, Action<int> quizAction)
        {
            this.SelectedQuiz = selectedQuiz;
            this.IsLoading = true;
            this.serverCourseItemId = serverCourseItemId;
            this.CorrectResultCount = 0;
            this.clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.CurrentQuizQuestions = new ObservableCollection<Question>(this.SelectedQuiz.QuizQuestions);
            this.UpdateSubmittedQuizStatus = quizAction;
            this.SubmitQuiz = submitQuiz;
            this.QuizScorePercentage = percentage;
            this.UserAnswerList = userAnswersList;
            this.GetFinalResult();
        }

        /// <summary>
        /// Gets the final result.
        /// </summary>
        public void GetFinalResult()
        {
            this.GetFinalResult(this.serverCourseItemId);
        }

        /// <summary>
        /// Set all values for QuizResultView
        /// </summary>
        /// <param name="quizQuestions">Quiz Questions</param>
        /// <param name="selectedQuizId">The selectedQuizId<see cref="int"/></param>
        private void GetFinalResult(int selectedQuizId)
        {
            this.CorrectResultCount = this.SubmitQuiz.TotalCorrectAnswers;
            this.SetResultStringValues(this.QuizScorePercentage);

            if (this.SelectedQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
            {
                if (this.QuizScorePercentage >= this.SelectedQuiz.PassPercentage)
                {
                    this.UpdateSubmittedQuizStatus.Invoke(selectedQuizId);
                }
            }
            else
            {
                this.clientConfigurationManager.SubmitAnswersToQuiz(this.SelectedQuiz.Id, this.UserAnswerList, StringConstants.courseCompletedPercentage, this.SelectedQuiz.QuizType);
                
                // We need not await on above service call as we should support offline for practice quiz.
                this.UpdateSubmittedQuizStatus.Invoke(selectedQuizId);                
            }

            this.IsLoading = false;
        }

        /// <summary>
        /// The SetResultStringValues
        /// </summary>
        /// <returns>The <see cref="double"/></returns>
        private void SetResultStringValues(double percentage)
        {
            try
            {
                this.CorrectResultCountString = string.Format(AppResource.ResultCountString, this.CorrectResultCount, this.CurrentQuizQuestions.Count);
                this.PercentageString = string.Format("{0}{1}", ConvertValue<string>(percentage), "%", CultureInfo.CurrentCulture);
                this.CorrectAnswerString = string.Format(AppResource.WrongAnsCountText, this.CurrentQuizQuestions.Count - this.CorrectResultCount);
                if (percentage == 100)
                {
                    this.ResultStatusString = AppResource.PerfectScoreString;
                    this.CorrectAnswerString = AppResource.PerfectScoreAnsString;
                }
                else if (percentage >= 80)
                {
                    this.ResultStatusString = AppResource.GreatJobString;
                }
                else if (percentage >= 50)
                {
                    this.ResultStatusString = AppResource.WellDoneString;
                }
                else
                {
                    this.ResultStatusString = AppResource.DoBetterString;
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on QuizResultViewModel.SetResultStringValues: ", ex);
            }
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
        }
    }
}
