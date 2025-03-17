// ***********************************************************************
// <copyright file="QuizResultContentView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;    

    /// <summary>
    /// Defines the <see cref="QuizResultContentView"/>
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QuizResultContentView : ContentView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QuizResultContentView"/> class
        /// </summary>
        /// <param name="question">The instance of the question object instance that is used to set the data of the view</param>
        public QuizResultContentView(Question question)
        {
            this.InitializeComponent();
            this.QuestionNumber.Text = question.QuestionNumberText;
            this.QuestionContentLabel.Source = new HtmlWebViewSource { Html = QuestionHtmlHelper.HtmlWrapperString.Replace("{0}", $@"{question.QuestionContent}") };
            this.QuestionContentLabel.IsEnabled = false;
            if (question.CorrectAnswerString.ImageUrl != null)
            {
                this.CorrectAnswerImage.IsVisible = true;
                this.CorrectAnswerImage.Source = question.CorrectAnswerString.ImageUrl;
            }
            else
            {
                this.CorrectAnswerImage.IsVisible = false;
            }
            this.CorrectAnswerText.Text = question.CorrectAnswerString.Text;

            if (question.UserAnswerExplanation.ImageUrl != null)
            {
                this.UserAnswerImage.IsVisible = true;
                this.UserAnswerImage.Source = question.UserAnswerExplanation.ImageUrl;
            }
            else
            {
                this.UserAnswerImage.IsVisible = false;
            }
            this.UserAnswerText.Text = question.UserAnswerExplanation.Text;
        }               
    }
}