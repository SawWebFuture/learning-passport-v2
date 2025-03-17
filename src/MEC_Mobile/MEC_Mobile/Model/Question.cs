// ***********************************************************************
// <copyright file="Question.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Defines the <see cref="Question" />
    /// </summary>
    public class Question : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Indexed(Name = "QuizQuestionKey", Order = 1, Unique = true)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the QuizId
        /// </summary>
        [Indexed(Name = "QuizQuestionKey", Order = 1, Unique = true), ForeignKey(typeof(Quiz))]
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets the QuestionTypeId
        /// </summary>
        public int QuestionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the QuestionContent
        /// </summary>
        public string QuestionContent { get; set; }  

        /// <summary>
        /// Gets or sets the AnswerOptions
        /// </summary>
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets the Answer
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// Defines the userAnswer
        /// </summary>
        private int userAnswer;

        /// <summary>
        /// Defines the PropertyChanged
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the UserAnswer
        /// </summary>
        public int UserAnswer
        {
            get => this.userAnswer;

            set
            {
                this.userAnswer = value;
                this.RaisePropertyChanged("UserAnswer");
            }
        }

        /// <summary>
        /// Gets or sets the UserAnswerExplanation
        /// </summary>
        [Ignore]
        public Option UserAnswerExplanation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsCorrect
        /// </summary>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Defines the isExpanded
        /// </summary>
        private bool isExpanded;

        /// <summary>
        /// Gets or sets a value indicating whether IsExpanded
        /// </summary>
        [Ignore]
        public bool IsExpanded
        {
            get => this.isExpanded;

            set
            {
                this.isExpanded = value;
                this.RaisePropertyChanged("IsExpanded");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsShuffleAnswers
        /// </summary>
        public bool IsShuffleAnswers { get; set; }

        /// <summary>
        /// Defines the _questionNumberText
        /// </summary>
        private string _questionNumberText;

        /// <summary>
        /// Gets or sets the QuestionNumberText
        /// </summary>
        [Ignore]
        public string QuestionNumberText
        {
            get => this._questionNumberText;

            set
            {
                this._questionNumberText = value;
                this.RaisePropertyChanged("QuestionNumberText");
            }
        }

        /// <summary>
        /// Gets or sets the AnswerOptionsList
        /// </summary>
        [Ignore]
        public List<Option> AnswerOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the CorrectAnswer
        /// </summary>
        [Ignore]
        public Option CorrectAnswerString { get; set; }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="Question"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(Question obj)
        {
            if ((this.Answer == obj.Answer) && (this.Id == obj.Id) &&
                (this.AnswerOptions == obj.AnswerOptions) && (this.QuestionContent == obj.QuestionContent) &&
                (this.QuestionTypeId == obj.QuestionTypeId) && (this.IsShuffleAnswers == obj.IsShuffleAnswers)
                && (this.QuizId == obj.QuizId))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// The Equals
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool Equals(object obj)
        {
            Question questionObj = obj as Question;
            if (questionObj == null)
                return false;
            else
                return this.Id.Equals(questionObj.Id);
        }

        /// <summary>
        /// The GetHashCode
        /// </summary>
        /// <returns>The <see cref="int"/></returns>
        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }

        /// <summary>
        /// The RaisePropertyChanged
        /// </summary>
        /// <param name="propName">The propName<see cref="string"/></param>
        public void RaisePropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
