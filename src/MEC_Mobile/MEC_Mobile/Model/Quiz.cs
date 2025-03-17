// ***********************************************************************
// <copyright file="Quiz.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using SQLite;
    using SQLiteNetExtensions.Attributes;

    /// <summary>
    /// Defines the <see cref="Quiz" />
    /// </summary>
    public class Quiz
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the CourseItemId
        /// </summary>
        [Indexed(Name = "QuizKey", Unique = true), ForeignKey(typeof(CourseItem))]
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the CourseItem
        /// </summary>
        [OneToOne(CascadeOperations = CascadeOperation.All)]
        public CourseItem CourseItem { get; set; }

        /// <summary>
        /// Gets or sets the StartTime
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the EndTime
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        [Ignore]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Ignore]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ServerCourseId
        /// </summary>
        [Ignore]
        public int ServerCourseId { get; set; }

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        [Ignore]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>
        [Ignore]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the ThumbUrl
        /// </summary>
        [Ignore]
        public string ThumbUrl { get; set; }

        /// <summary>
        /// Gets or sets the TotalScore
        /// </summary>
        [Ignore]
        public string TotalScore { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsCertificationKc
        /// </summary>
        [Ignore]
        public bool IsCertificationKc { get; set; }

        /// <summary>
        /// Gets or sets the QuestionIds
        /// </summary>
        [Ignore]
        public string QuestionIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsShuffleQuestions
        /// </summary>
        [Ignore]
        public bool IsShuffleQuestions { get; set; }

        /// <summary>
        /// Gets or sets the MaxQuestionsOnShuffle
        /// </summary>
        [Ignore]
        public int MaxQuestionsOnShuffle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether CanRetakeQuiz
        /// </summary>
        [Ignore]
        public bool CanRetakeQuiz { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsAnswerCorrectnessHidden
        /// </summary>
        [Ignore]
        public bool IsAnswerCorrectnessHidden { get; set; }

        /// <summary>
        /// Gets or sets the MessageOnQuizEnd
        /// </summary>
        [Ignore]
        public object MessageOnQuizEnd { get; set; }

        /// <summary>
        /// Gets or sets the ReminderBeforeDays
        /// </summary>
        [Ignore]
        public int ReminderBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsSurvey
        /// </summary>
        [Ignore]
        public bool IsSurvey { get; set; }

        /// <summary>
        /// Gets or sets the QuizQuestions
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Question> QuizQuestions { get; set; }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="Quiz"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(Quiz obj)
        {
            if ((this.Id == obj.Id) &&
                (this.StartTime == obj.StartTime) && (this.EndTime == obj.EndTime) && (this.Title == obj.Title) &&
                (this.PassPercentage == obj.PassPercentage) && (this.Score == obj.Score) && (this.QuizType == obj.QuizType) && (this.NumOfAllowedAttempts == obj.NumOfAllowedAttempts) && (this.NumOfUserAttempts == obj.NumOfUserAttempts))  //Need to discuss how to ovveride equals method as right now courste item contains quiz id and title. quiz table does have foreign key relation to courseitem table. So added Id related comparison in equals method of CourseItem class.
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
            Quiz quizObj = obj as Quiz;
            if (quizObj == null)
                return false;
            else
                return this.Id.Equals(quizObj.Id);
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
        /// Gets or sets the type of the quiz.
        /// </summary>
        public int QuizType { get; set; }

        /// <summary>
        /// Gets or sets the passing percent.
        /// </summary>
        public double PassPercentage { get; set; }

        /// <summary>
        /// Gets or sets the user score.
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets the NumOfAllowedAttempts
        /// The number of attempts
        /// </summary>
        public int NumOfAllowedAttempts { get; set; }

        /// <summary>
        /// Gets or sets the NumOfUserAttempts
        /// The number of user attempts
        /// </summary>
        public int NumOfUserAttempts { get; set; }
    }
}
