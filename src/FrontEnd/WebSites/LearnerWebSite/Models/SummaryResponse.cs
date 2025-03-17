// ***********************************************************************
// <copyright file="SummaryResponse.cs" company="Microsoft Corporation">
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
    /// Class SummaryRequestDTO.
    /// </summary>
    public class SummaryResponse
    {
        /// <summary>
        /// Parametrised constructor of Summary response.
        /// </summary>
        /// <value>Lesson name.</value>
        public SummaryResponse(string lessonName, int lessonId)
        {
            this.LessonName = lessonName;
            this.LessonId = lessonId;
        }
        
        /// <summary>
        /// Gets or sets the lesson name.
        /// </summary>
        /// <value>Lesson name.</value>
        public string LessonName { get; set; }

        /// <summary>
        /// Gets or sets the lesson ID.
        /// </summary>
        /// <value>Lesson ID.</value>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the Generated Summary.
        /// </summary>
        /// <value>Generated Summary</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> GeneratedSummary { get; set; }

        /// <summary>
        /// Gets or sets the Modified Summary.
        /// </summary>
        /// <value>Modified Summary</value>
        public string ModifiedSummary { get; set; }

        /// <summary>
        /// Gets or sets the Lesson Content.
        /// </summary>
        /// <value>Lesson Content</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LessonContent { get; set; }

        /// <summary>
        /// Gets or sets the Summary Summary Generation Status
        /// </summary>
        public SummaryGenerationStatus SummaryGenerationStatus { get; set; }
    }
}
