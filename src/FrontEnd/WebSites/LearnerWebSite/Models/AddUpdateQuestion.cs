// ***********************************************************************
// <copyright file="AddUpdateQuestion.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Add update question
    /// </summary>
    public class AddUpdateQuestion
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddUpdateQuestion"/> class.
        /// </summary>
        public AddUpdateQuestion()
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
        /// Gets or sets Question Type
        /// </summary>
        [JsonProperty(PropertyName = "type", Required = Required.Always)]
        public int Type { get; set; }

        /// <summary>
        /// Gets or sets Question Content
        /// </summary>
        [JsonProperty(PropertyName = "content", Required = Required.Always)]
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets Answer options
        /// </summary>
        [JsonProperty(PropertyName = "answerOptions")]
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets Assesment images path and SAS URL
        /// </summary>
        [JsonProperty(PropertyName = "assessmentImages")]
        public List<string> AssessmentImages { get; set; }

        /// <summary>
        /// Gets or sets Questions comments
        /// </summary>
        [DefaultValue("")]
        [JsonProperty(PropertyName = "comments", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to shuffle the answers
        /// </summary>
        [DefaultValue(false)]
        [JsonProperty(PropertyName = "isShuffleAnswers", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsShuffleAnswers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is private
        /// </summary>
        [DefaultValue(false)]
        [JsonProperty(PropertyName = "isPrivate", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool IsPrivate { get; set; }

        /// <summary>
        /// Gets or sets Question weightage
        /// </summary>
        [DefaultValue(1.0)]
        [JsonProperty(PropertyName = "weightage", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public double Weightage { get; set; }

        /// <summary>
        /// Gets or sets Question tags
        /// </summary>
        [DefaultValue("")]
        [JsonProperty(PropertyName = "tags", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets Answer for the question
        /// </summary>
        [JsonProperty(PropertyName = "answer", Required = Required.Always)]
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets GUID for the question.
        /// </summary>
        [JsonProperty(PropertyName = "uuid", Required = Required.Default)]
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets additional information.
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty(PropertyName = "additionalInfo", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public AdditionalInfo AdditionalInfo { get; set; }
    }
}