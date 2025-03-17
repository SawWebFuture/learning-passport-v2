// ***********************************************************************
// <copyright file="ImportQuizProgressHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Dataholder for importing quiz progress
    /// </summary>
    public class ImportQuizProgressHolder
    {
        /// <summary>
        /// Gets or sets the user contact.
        /// </summary>
        /// <value>
        /// The user contact
        /// </value>
        [JsonProperty(PropertyName = "userContact", Required = Required.Always)]
        public string UserContact { get; set; }

        /// <summary>
        /// Gets or sets the quiz progress.
        /// </summary>
        /// <value>
        /// The quiz progress
        /// </value>
        [JsonProperty(PropertyName = "quizProgress", Required = Required.Always)]
        public List<QuizData> QuizProgress { get; set; }
    }
}