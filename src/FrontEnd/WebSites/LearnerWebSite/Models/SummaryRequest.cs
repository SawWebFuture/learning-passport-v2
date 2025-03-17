// ***********************************************************************
// <copyright file="SummaryRequest.cs" company="Microsoft Corporation">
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
    public class SummaryRequest
    {
        /// <summary>
        /// Gets or sets the list of summaries modified by user.
        /// </summary>
        /// <value>list of contents to be summarized.</value>
        public List<UserSummary> UserSummaries { get; set; } = new List<UserSummary>();

        /// <summary>
        /// Gets or sets the Lesson Id for which summary is modified.
        /// </summary>
        /// <value>list of contents to be summarized.</value>
        public string CourseName { get; set; }
    }

    /// <summary>
    /// Gets or sets the list of contents to be summarized.
    /// </summary>
    /// <value>list of contents to be summarized.</value>
    public class UserSummary
    {
        /// <summary>
        /// Gets or sets the summaries modified by user.
        /// </summary>
        /// <value>list of contents to be summarized.</value>
        public string ModifiedSummary { get; set; }

        /// <summary>
        /// Gets or sets the Lesson Id for which summary is modified.
        /// </summary>
        /// <value>list of contents to be summarized.</value>
        public string LessonId { get; set; }

        /// <summary>
        /// Gets or sets the Lesson Id for which summary is modified.
        /// </summary>
        /// <value>list of contents to be summarized.</value>
        public string LessonName { get; set; }

        /// <summary>
        /// Gets or sets the Summary Generation Status
        /// </summary>
        public SummaryGenerationStatus SummaryGenerationStatus { get; set; }
    }
}
