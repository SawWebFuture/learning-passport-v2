// ***********************************************************************
// <copyright file="QuizDetailsViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using HtmlAgilityPack;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web;
    using System.Windows.Input;
    using CarouselView.FormsPlugin.Abstractions;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ServiceManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="QuizDetailsViewModel" />
    /// </summary>
    internal class QuizDetailsViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The IsQuizSubmittedListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{Quiz}"/></param>
        public delegate void IsQuizSubmittedListener(object sender, ViewEventArgs<Quiz> eventArgs);

        /// <summary>
        /// Defines the IsQuizSubmittedUpdate
        /// </summary>
        public event IsQuizSubmittedListener IsQuizSubmittedUpdate;

        /// <summary>
        /// Defines the IsUserImageTakenForExamQuiz
        /// </summary>
        public event ClientConstants.IsUserImageTakenForExamQuiz IsUserImageTakenForExamQuiz;

        /// <summary>
        /// Gets or sets the questionIndex
        /// </summary>
        public int questionIndex { get; set; }

        /// <summary>
        /// Gets or sets the CurrentQuiz
        /// </summary>
        private Quiz CurrentQuiz { get; set; }

        /// <summary>
        /// Gets or sets the IClientConfigurationManager
        /// </summary>
        internal IClientConfigurationManager iClientConfigurationManager { get; set; }

        /// <summary>
        /// Gets or sets the StartQuizCommand
        /// </summary>
        public ICommand StartQuizCommand { get; set; }

        /// <summary>
        /// Gets or sets the SaveAnsCommand
        /// </summary>
        public ICommand SaveAnsCommand { get; set; }

        /// <summary>
        /// Gets or sets the SubmitCommand
        /// </summary>
        public ICommand SubmitCommand { get; set; }

        /// <summary>
        /// Gets or sets the NextQuestionCommand
        /// </summary>
        public ICommand NextQuestionCommand { get; set; }

        /// <summary>
        /// Gets or sets the PreviousQuestionCommand
        /// </summary>
        public ICommand PreviousQuestionCommand { get; set; }

        /// <summary>
        /// Defines the currentQuizQuestions
        /// </summary>
        private ObservableCollection<Question> currentQuizQuestions;

        /// <summary>
        /// The questions number labels
        /// </summary>
        internal static List<View> QuestionsNumberLabels { get; set; } = null;

        /// <summary>
        /// Gets or sets the correct result count.
        /// </summary>
        /// <value>
        /// The correct result count.
        /// </value>
        public int CorrectResultCount { get; set; }

        /// <summary>
        /// Gets or sets the quiz percentage.
        /// </summary>
        /// <value>
        /// The quiz percentage.
        /// </value>
        public double QuizPercentage { get; set; }

        /// <summary>
        /// Gets or sets the submit quiz response.
        /// </summary>
        /// <value>
        /// The submit quiz response.
        /// </value>
        public SubmitQuizResponse SubmitQuizResponse { get; set; }

        /// <summary>
        /// Gets or sets the UserAnswerList
        /// </summary>
        public  List<SubmitAnswer> UserAnswerList { get; set; }


        /// <summary>
        /// Defines the isPopped
        /// </summary>
        private bool isPopped;

        /// <summary>
        /// Defines the carouselView
        /// </summary>
        private readonly CarouselViewControl carouselView;

        /// <summary>
        /// Defines the isUserPhotoTaken
        /// </summary>
        private bool isUserPhotoTaken;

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
        /// Defines the _isfirstQuestion
        /// </summary>
        private bool _isfirstQuestion;

        /// <summary>
        /// Gets or sets a value indicating whether IsFirstQuestion
        /// </summary>
        public bool IsFirstQuestion
        {
            get => this._isfirstQuestion;
            set
            {
                this._isfirstQuestion = value;
                this.RaisePropertyChanged("IsFirstQuestion");
            }
        }

        /// <summary>
        /// Defines the _isLastQuestion
        /// </summary>
        private bool _isLastQuestion;

        /// <summary>
        /// Gets or sets a value indicating whether IsLastQuestion
        /// </summary>
        public bool IsLastQuestion
        {
            get => this._isLastQuestion;
            set
            {
                this._isLastQuestion = value;
                this.RaisePropertyChanged("IsLastQuestion");
            }
        }

        /// <summary>
        /// Defines the _isMultipleQuestionsForCurrentQuiz
        /// </summary>
        private bool _isMultipleQuestionsForCurrentQuiz;

        /// <summary>
        /// Gets or sets a value indicating whether IsMultipleQuestionsForCurrentQuiz
        /// </summary>
        public bool IsMultipleQuestionsForCurrentQuiz
        {
            get => this._isMultipleQuestionsForCurrentQuiz;
            set
            {
                this._isMultipleQuestionsForCurrentQuiz = value;
                this.RaisePropertyChanged("IsMultipleQuestionsForCurrentQuiz");
            }
        }

        /// <summary>
        /// Defines the currentQuestion
        /// </summary>
        private Question currentQuestion;

        /// <summary>
        /// Gets or sets the CurrentQuestion
        /// </summary>
        public Question CurrentQuestion
        {
            get => this.currentQuestion;
            set
            {
                this.currentQuestion = value;
                this.RaisePropertyChanged("CurrentQuestion");
            }
        }

        /// <summary>
        /// Defines the currentAnswer
        /// </summary>
        private int currentAnswer;

        /// <summary>
        /// Gets or sets the CurrentAnswer
        /// </summary>
        public int CurrentAnswer
        {
            get => this.currentAnswer;
            set
            {
                this.currentAnswer = value;
                this.RaisePropertyChanged("CurrentAnswer");
            }
        }

        /// <summary>
        /// Defines the questionNumberText
        /// </summary>
        private string questionNumberText;

        /// <summary>
        /// Gets or sets the QuestionNumberText
        /// </summary>
        public string QuestionNumberText
        {
            get => this.questionNumberText;
            set
            {
                this.questionNumberText = value;
                this.RaisePropertyChanged("QuestionNumberText");
            }
        }

        /// <summary>
        /// Defines the isNextButtonVisible
        /// </summary>
        private bool isNextButtonVisible;

        /// <summary>
        /// Gets or sets the IsNextButtonVisible
        /// </summary>
        public bool IsNextButtonVisible
        {
            get => this.isNextButtonVisible;
            set
            {
                this.isNextButtonVisible = value;
                this.RaisePropertyChanged("IsNextButtonVisible");
            }
        }

        /// <summary>
        /// Defines the isPreviousButtonVisible
        /// </summary>
        private bool isPreviousButtonVisible;

        /// <summary>
        /// Gets or sets the IsPreviousButtonVisible
        /// </summary>
        public bool IsPreviousButtonVisible
        {
            get => this.isPreviousButtonVisible;
            set
            {
                this.isPreviousButtonVisible = value;
                this.RaisePropertyChanged("IsPreviousButtonVisible");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizDetailsViewModel"/> class.
        /// </summary>
        /// <param name="selectedQuiz">The selectedQuiz<see cref="Quiz"/></param>
        /// <param name="carousel">The carousel<see cref="CarouselViewControl"/></param>
        public QuizDetailsViewModel(Quiz selectedQuiz, CarouselViewControl carousel)
        {
            this.isPopped = false;
            this.CurrentQuiz = selectedQuiz;
            this.IsLoading = true;
            this.IsFirstQuestion = true;
            this.IsLastQuestion = false;
            this.UserAnswerList = new List<SubmitAnswer>();
            this.currentQuizQuestions = new ObservableCollection<Question>();
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.iClientConfigurationManager.GetQuizQuestions(selectedQuiz._id, this.OnQuizQuestionsResult);
            this.questionIndex = 0;
            this.NextQuestionCommand = new Command(() => this.NextQuizQuestion_Clicked());
            this.PreviousQuestionCommand = new Command(() => this.PreviousQuizQuestion_Clicked());
            this.SubmitCommand = new Command(() => this.SubmitAnswer_Clicked());
            this.carouselView = carousel;
            this.carouselView.PositionSelected += this.PositionSelected;
        }

        /// <summary>
        /// The IsUserImageTakenForExamQuizListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{string}"/></param>
        private async void IsUserImageTakenForExamQuizListener(object sender, ViewEventArgs<string> viewEventArgs)
        {
            if (viewEventArgs.Status == Status.Success)
            {
                this.isUserPhotoTaken = true;

                if (this.CurrentQuizQuestions.Count == 1)
                {
                    await this.iClientConfigurationManager.UploadUserImageOnExamQuiz(this.CurrentQuiz.Id);
                }
                IsUserImageTakenForExamQuiz -= this.IsUserImageTakenForExamQuizListener;
            }
        }

        //// Adding all quiz questions
        /// <summary>
        /// The OnQuizQuestionsResult
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{Question}"/></param>
        private void OnQuizQuestionsResult(object sender, ViewEventArgs<Question> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                if (viewEventArgs.Status == Status.Success)
                {
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        foreach (Question question in viewEventArgs.Result)
                        {
                            //// insert operation
                            if (this.CurrentQuizQuestions.Any(p => p.Id == question.Id) == false)
                            {
                                this.GetAnswerOptions(question);
                                this.CurrentQuizQuestions.Add(question);
                            }
                        }
                        if (this.CurrentQuizQuestions.Count > 1)
                        {
                            this.IsMultipleQuestionsForCurrentQuiz = true;
                            if (this.questionIndex == 0)
                            {
                                this.IsNextButtonVisible = this.IsFirstQuestion = true;
                            }
                        }
                    }
                }
                if (!this.isPopped)
                {
                    this.isPopped = true;
                    this.StartQuiz();
                }
            });
        }

        /// <summary>
        /// The PositionSelected
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PositionSelectedEventArgs"/></param>
        private async void PositionSelected(object sender, PositionSelectedEventArgs e)
        {
            this.IsFirstQuestion = this.questionIndex == 0;

            int changedPosition = e.NewValue;
            if (changedPosition > this.questionIndex)
            {
                this.NextQuizQuestion_Clicked();
            }
            else if (changedPosition < this.questionIndex)
            {
                this.PreviousQuizQuestion_Clicked();
            }
            else { }

            if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
            {
                // have to delay to set the accessibility focus
                if (QuizDetailsViewModel.QuestionsNumberLabels != null)
                {
                    await Task.Delay(500);
                    var questionNumberLabel = QuizDetailsViewModel.QuestionsNumberLabels.FirstOrDefault(x => x is Label && (x as Label).Text == this.CurrentQuestion.QuestionNumberText);
                    if (questionNumberLabel != null)
                    {
                        UtilityHelper.SetAccessibilityFocusToControl(questionNumberLabel);
                    }
                }
            }
        }

        /// <summary>
        /// Submit Answer Button is Clicked
        /// </summary>
        private async void SubmitAnswer_Clicked()
        {
            if (this.CurrentQuiz.QuizType == ConvertValue<int>(QuizType.Exam) && !CrossConnectivity.Current.IsConnected)
            {
                await UtilityHelper.ShowErrorAlert(AppResource.QuizTitle, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.None, ErrorHelper.StatusCodes.No_Internet_Connectivity), AppResource.OKTitle);
                return;
            }

            //Condition For User has answered all answers or not
            if (this.CurrentQuizQuestions.Any(p => p.UserAnswer == -1) == true)
            {
                string messageTitle;

                messageTitle = (this.CurrentQuiz.QuizType == ConvertValue<int>(QuizType.Practice)) ? AppResource.QuizNotCompletedTitle : AppResource.ExamQuizNotCompletedTitle;

                //// not answered show pop up
                bool response = await App.Current.MainPage.DisplayAlert(messageTitle, AppResource.QuizNotCompletedMessage, AppResource.YesTitle, AppResource.NoTitle);

                //// User wants to proceed. So show results screen
                if (response)
                {
                    if (StringConstants.EnableExamAudit && this.CurrentQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
                    {
                        this.HandleUserImageOnQuizSubmit();
                    }

                    this.UpdateQuizResult();
                }
            }
            else
            {
                if (StringConstants.EnableExamAudit && this.CurrentQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
                {
                    this.HandleUserImageOnQuizSubmit();
                }

                this.UpdateQuizResult();
            }
        }

        /// <summary>
        /// Handles the user image on quiz submit.
        /// </summary>
        private async void HandleUserImageOnQuizSubmit()
        {
            if (this.CurrentQuizQuestions.Count == 1)
            {
                if (!this.isUserPhotoTaken)
                {
                    this.StartUserImageCapture();
                }
            }
            else if (this.isUserPhotoTaken)
            {
                await this.iClientConfigurationManager.UploadUserImageOnExamQuiz(this.CurrentQuiz.Id);
            }
        }

        /// <summary>
        /// The StartUserImageCapture
        /// </summary>
        private void StartUserImageCapture()
        {
            Random rnd = new Random();
            int randomQuestionIndex;
            if (this.CurrentQuizQuestions.Count == 1)
            {
                randomQuestionIndex = rnd.Next(0, this.CurrentQuizQuestions.Count - 1);
            }
            else
            {
                randomQuestionIndex = rnd.Next(0, this.CurrentQuizQuestions.Count - 2); //// if there are three questions, next button will be visible for 2 times but next button swap trigger will only occur one time as first question will be automatically visible to user that is the reason for setting random number limit between 0 to questioncount-2
            }

            if (this.questionIndex == randomQuestionIndex)
            {
                IOpenCamera iOpenCameraService = Xamarin.Forms.DependencyService.Get<IOpenCamera>();
                IsUserImageTakenForExamQuiz += this.IsUserImageTakenForExamQuizListener;
                iOpenCameraService.TakePicture(IsUserImageTakenForExamQuiz);
            }
        }

        /// <summary>
        /// The UpdateQuizResult
        /// </summary>      
        private async void UpdateQuizResult()
        {
            this.CurrentQuiz.QuizQuestions = this.CurrentQuizQuestions.ToList();
            if (null != IsQuizSubmittedUpdate)
            {
                this.IsLoading = true;
                this.UserAnswerList?.Clear();
                int typeExam = ConvertValue<int>(QuizType.Exam);

                this.CurrentQuiz.QuizQuestions.ForEach((ques) =>
                {
                    this.UserAnswerList.Add(new SubmitAnswer { QuestionId = ques.Id, Answer = (ques.UserAnswer + 1).ToString() });
                    if (this.CurrentQuiz.QuizType != typeExam)
                    {
                        this.GetAnswer(ques);
                    }
                });

                if (this.CurrentQuiz.QuizType != typeExam)
                {
                    this.QuizPercentage = this.CalculateQuizPercentage();
                    this.SubmitQuizResponse = new SubmitQuizResponse { TotalCorrectAnswers = this.CorrectResultCount };
                    this.CurrentQuiz.Score = this.QuizPercentage;
                }
                else
                {

                    this.SubmitQuizResponse = await this.iClientConfigurationManager.SubmitAnswersToQuiz(this.CurrentQuiz.Id, this.UserAnswerList, this.QuizPercentage, this.CurrentQuiz.QuizType);

                    if (this.SubmitQuizResponse.Status.Equals(Status.Success))
                    {
                        this.CorrectResultCount = this.SubmitQuizResponse.TotalCorrectAnswers;
                        this.QuizPercentage = this.CalculateQuizPercentage();
                        this.CurrentQuiz.NumOfUserAttempts = this.CurrentQuiz.NumOfAllowedAttempts - this.SubmitQuizResponse.RemainingAttempts;
                        this.iClientConfigurationManager.SaveUserQuizAttempt(this.CurrentQuiz.Id, this.UserAnswerList, this.QuizPercentage);
                        this.iClientConfigurationManager.UpdateExamAttempts(this.CurrentQuiz.NumOfUserAttempts, this.CurrentQuiz.CourseItemId);
                        this.CurrentQuiz.Score = Convert.ToDouble(this.SubmitQuizResponse.BestScore);
                        this.iClientConfigurationManager.UpdateLocalUserScore(this.CurrentQuiz.Score, this.CurrentQuiz.CourseItemId);

                    }
                    else
                    {
                        this.IsLoading = false;
                        await UtilityHelper.ShowErrorAlert(string.Empty, AppResource.SubmitExamToServiceFailedString, AppResource.OKTitle);
                        return;
                    }

                }

                this.IsLoading = false;

                ViewEventArgs<Quiz> viewerEventArgs = new ViewEventArgs<Quiz>
                {
                    Result = new ObservableCollection<Quiz>()
                };
                viewerEventArgs.Result.Add(this.CurrentQuiz);
                viewerEventArgs.ParentId = this.CurrentQuiz.Id;
                viewerEventArgs.Status = Status.Success;

                IsQuizSubmittedUpdate?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// Next Question Button Clicked
        /// </summary>
        public void NextQuizQuestion_Clicked()
        {
            if (StringConstants.EnableExamAudit && this.CurrentQuiz.QuizType == ConvertValue<int>(QuizType.Exam))
            {
                if (!this.isUserPhotoTaken)
                {
                    this.StartUserImageCapture();
                }
            }

            this.IsFirstQuestion = false;
            this.IsPreviousButtonVisible = !this.IsFirstQuestion;

            //// Any question before the last question condition
            if (this.questionIndex < (this.CurrentQuizQuestions.Count - 2))
            {
                this.questionIndex++;
                this.carouselView.Position = this.questionIndex;
                this.CurrentQuestion = this.CurrentQuizQuestions[this.questionIndex];
                this.CurrentQuestion.QuestionNumberText = string.Format(AppResource.QuestionCountText, this.questionIndex + 1, this.CurrentQuizQuestions.Count);
                this.CurrentAnswer = this.CurrentQuestion.UserAnswer;
            }
            //// Last question condition
            else if (this.questionIndex < (this.CurrentQuizQuestions.Count - 1))
            {
                this.questionIndex++;
                this.carouselView.Position = this.questionIndex;
                this.CurrentQuestion = this.CurrentQuizQuestions[this.questionIndex];
                this.CurrentQuestion.QuestionNumberText = string.Format(AppResource.QuestionCountText, this.questionIndex + 1, this.CurrentQuizQuestions.Count);
                this.CurrentAnswer = this.CurrentQuestion.UserAnswer;
                this.IsLastQuestion = true;
                this.IsNextButtonVisible = !this.IsLastQuestion;
            }
        }

        /// <summary>
        /// Previous Question Button Clicked
        /// </summary>
        public void PreviousQuizQuestion_Clicked()
        {
            if (this.questionIndex == 0 || this.carouselView.Position == 0)
            {
                this.IsFirstQuestion = true;
            }

            if (this.questionIndex > 0)
            {
                this.IsLastQuestion = false;
                this.IsNextButtonVisible = true;
                this.questionIndex--;
                this.carouselView.Position = this.questionIndex;
                this.CurrentQuestion = this.CurrentQuizQuestions[this.questionIndex];
                this.CurrentQuestion.QuestionNumberText = string.Format(AppResource.QuestionCountText, this.questionIndex + 1, this.CurrentQuizQuestions.Count);
                this.CurrentAnswer = this.CurrentQuestion.UserAnswer;

                if (this.questionIndex == 0)
                {
                    this.IsPreviousButtonVisible = false;
                }
            }
        }

        /// <summary>
        /// Start Quiz Button is Clicked
        /// </summary>
        public async void StartQuiz()
        {
            this.carouselView.ItemsSource = new ObservableCollection<Question>();
            this.questionIndex = 0;
            //isSubmitted = false;
            //StartTimer();
            foreach (Question ques in this.CurrentQuizQuestions)
            {
                ques.UserAnswer = -1;
            }

            this.carouselView.Position = 0;
            this.carouselView.ItemsSource = this.CurrentQuizQuestions;

            if (this.CurrentQuizQuestions.Count > 0)
            {
                if (this.CurrentQuizQuestions.Count == 1)
                    this.IsLastQuestion = true;
                this.CurrentQuestion = this.CurrentQuizQuestions[this.questionIndex];
                this.CurrentQuestion.QuestionNumberText = string.Format(AppResource.QuestionCountText, this.questionIndex + 1, this.CurrentQuizQuestions.Count);
                this.IsLoading = false;
            }
            else
            {
                //// Temp fix added for isPopped as the OnQuizQuestionsResult is getting called multiple times.

                await App.Current.MainPage.DisplayAlert(AppResource.QuizTitle, AppResource.QuizMessage, AppResource.OKTitle);
                MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                if (masterDetailsView != null && masterDetailsView.Detail != null
                    && masterDetailsView.Detail.Navigation != null)
                {
                    await masterDetailsView.Detail.Navigation.PopAsync();
                }

            }
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            this.iClientConfigurationManager.UnRegisterGetQuizQuestions(this.OnQuizQuestionsResult);
        }

        /// <summary>
        /// The SaveSelectionOption
        /// </summary>
        /// <param name="option">The option<see cref="int"/></param>
        public void SaveSelectionOption(int option)
        {
            this.CurrentQuestion.UserAnswer = option;
            this.CurrentAnswer = option;
        }

        /// <summary>
        /// Converting the options json to list and adding it to the question
        /// </summary>
        /// <param name="question"></param>
        private void GetAnswerOptions(Question question)
        {
            List<Option> optionsList = new List<Option>();
            JObject jo = JObject.Parse(question.AnswerOptions);
            JArray optionsArray = (JArray)jo["answerOptions"];            
            foreach (JToken option in optionsArray)
            {
                HtmlDocument optionHtml = new HtmlDocument();
                optionHtml.LoadHtml($@"{(string)option}");
                string imageUrl = optionHtml.DocumentNode.SelectSingleNode(QuestionHtmlHelper.ImageElementXPath)?.Attributes["src"].Value;
                string optionText = imageUrl != null ? HttpUtility.HtmlDecode(optionHtml.DocumentNode.SelectSingleNode(QuestionHtmlHelper.OptionTextXPath).InnerHtml) : (string)option;
                optionsList.Add(new Option { Text = optionText, ImageUrl = imageUrl });
            }

            question.AnswerOptionsList = optionsList;
            question.UserAnswer = -1;
        }

        /// <summary>
        /// The Deserialize
        /// </summary>
        /// <typeparam name="JObject"></typeparam>
        /// <param name="responseStream">The responseStream<see cref="Stream"/></param>
        /// <returns>The <see cref="JObject"/></returns>
        public JObject Deserialize<JObject>(Stream responseStream)
        {
            using (StreamReader sr = new StreamReader(responseStream))
            {
                JsonTextReader reader = new JsonTextReader(sr);
                JsonSerializer serializer = new JsonSerializer { };
                return serializer.Deserialize<JObject>(reader);
            }
        }

        /// <summary>
        /// Get the correct answer option and check it with user answer.
        /// </summary>
        /// <param name="question">Question</param>
        private void GetAnswer(Question question)
        {
            // get correct answer from the json
            question.IsCorrect = false;

            string answer = string.Format(CultureInfo.InvariantCulture, "{0}", question.Answer);
            byte[] jsonBytes = Encoding.UTF8.GetBytes(answer);
            JObject answerObj;
            using (MemoryStream stream = new MemoryStream(jsonBytes))
            {
                answerObj = this.Deserialize<JObject>(stream);
            }

            if (answerObj != null && answerObj.Count > 0)
            {
                JArray answersArray = (JArray)answerObj["correctAnswers"];
                int correctAnswerIndex, userAnswerIndex;
                if (answersArray != null)
                {
                    foreach (string correctAns in answersArray)
                    {
                        correctAnswerIndex = ConvertValue<int>(correctAns) - 1;
                        question.CorrectAnswerString = question.AnswerOptionsList[correctAnswerIndex];
                    }

                    // get correct answer index
                    correctAnswerIndex = ConvertValue<int>((string)answersArray.FirstOrDefault()) - 1;
                    question.CorrectAnswerString = question.AnswerOptionsList[correctAnswerIndex];

                    // get user answer index
                    userAnswerIndex = ConvertValue<int>(question.UserAnswer);

                    if (question.UserAnswer != -1)
                    {
                        // get user answer
                        question.UserAnswerExplanation = question.AnswerOptionsList[userAnswerIndex];

                        // check correct answer and user answer
                        if (correctAnswerIndex == userAnswerIndex)
                        {
                            this.CorrectResultCount++;
                            question.IsCorrect = true;
                            question.IsExpanded = true;
                        }
                    }
                    else
                    {
                        // Set user answer as not attempted
                        question.UserAnswerExplanation = new Option { Text = AppResource.NotAttemptedString };
                    }
                }
            }
        }

        /// <summary>
        /// Calculates the quiz percentage.
        /// </summary>
        /// <returns></returns>
        private double CalculateQuizPercentage()
        {
            return Math.Round(((ConvertValue<double>(this.CorrectResultCount) * 100) / ConvertValue<double>(this.CurrentQuizQuestions.Count > 0 ? this.CurrentQuizQuestions.Count : 1)), 1);
        }

    }
}
