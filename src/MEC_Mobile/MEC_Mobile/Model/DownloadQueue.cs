// ***********************************************************************
// <copyright file="DownloadQueue.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="DownloadQueue" />
    /// </summary>
    public class DownloadQueue
    {
        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the LessonId
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether DownloadFullCourse
        /// </summary>
        public bool DownloadFullCourse { get; set; }
    }
}
