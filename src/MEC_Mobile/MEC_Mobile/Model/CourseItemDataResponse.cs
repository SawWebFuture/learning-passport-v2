// ***********************************************************************
// <copyright file="CourseItemDataResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;

    /// <summary>
    /// Defines the <see cref="CourseItemDataResponse" />
    /// </summary>
    public class CourseItemDataResponse
    {
        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the AuxPptUrl
        /// </summary>
        public string AuxPptUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxVideoUrl
        /// </summary>
        public string AuxVideoUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxWordUrl
        /// </summary>
        public string AuxWordUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxZipUrl
        /// </summary>
        public string AuxZipUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxPdfUrl
        /// </summary>
        public string AuxPdfUrl { get; set; }

        /// <summary>
        /// Gets or sets the DownloadUrl
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets the ThumbnailUrl
        /// </summary>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the TotalDuration
        /// </summary>
        public object TotalDuration { get; set; }

        /// <summary>
        /// Gets or sets the Tags
        /// </summary>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsChild
        /// </summary>
        public bool IsChild { get; set; }

        /// <summary>
        /// Gets or sets the QuizData
        /// </summary>
        public Quiz QuizData { get; set; }

        /// <summary>
        /// Gets or sets the Questions
        /// </summary>
        public List<Question> Questions { get; set; }
    }
}
