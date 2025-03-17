// ***********************************************************************
// <copyright file="KC.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Class KC.
    /// </summary>
    public class KC
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KC"/> class.
        /// </summary>
        public KC()
        {
            // Initialize with default values
            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(this))
            {
                if (prop.Attributes[typeof(DefaultValueAttribute)] is DefaultValueAttribute attr)
                {
                    prop.SetValue(this, attr.Value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>The title.</value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the total score.
        /// </summary>
        /// <value>The total score.</value>
        [DefaultValue("100")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string TotalScore { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>The display order.</value>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>The start time.</value>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>The end time.</value>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is certification KC.
        /// </summary>
        /// <value><c>true</c> if this instance is certification KC; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsCertificationKc { get; set; }

        /// <summary>
        /// Gets or sets the question ids.
        /// </summary>
        /// <value>The question ids.</value>
        public string QuestionIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shuffle questions.
        /// </summary>
        /// <value><c>true</c> if this instance is shuffle questions; otherwise, <c>false</c>.</value>
        [DefaultValue(true)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsShuffleQuestions { get; set; }

        /// <summary>
        /// Gets or sets the maximum questions on shuffle.
        /// </summary>
        /// <value>The maximum questions on shuffle.</value>
        [DefaultValue(0)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public int MaxQuestionsOnShuffle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is answer correctness hidden.
        /// </summary>
        /// <value><c>true</c> if this instance is answer correctness hidden; otherwise, <c>false</c>.</value>
        [DefaultValue(true)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsAnswerCorrectnessHidden { get; set; }

        /// <summary>
        /// Gets or sets the message on quiz end.
        /// </summary>
        /// <value>The message on quiz end.</value>
        public string MessageOnQuizEnd { get; set; }

        /// <summary>
        /// Gets or sets the reminder before days.
        /// </summary>
        /// <value>The reminder before days.</value>
        [DefaultValue(-1)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public int ReminderBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is survey.
        /// </summary>
        /// <value><c>true</c> if this instance is survey; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsSurvey { get; set; }

        /// <summary>
        /// Gets or sets the passing percent
        /// </summary>
        /// <value>Passing percent required for the quiz</value>
        public byte PassingPercent { get; set; }

        /// <summary>
        /// Gets or sets the quiz type
        /// </summary>
        /// <value>Quiz type can be set to exam or practice</value>
        public byte QuizType { get; set; }

        /// <summary>
        /// Gets or sets the number of attempts
        /// </summary>
        /// <value>Number of attempts for a quiz</value>
        public int NumOfAttempts { get; set; }

        /// <summary>
        /// Gets or sets the GUID for the quiz.
        /// </summary>
        public string Uuid { get; set; }
    }
}
