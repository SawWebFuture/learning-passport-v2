//-------------------------------------------------------------------------------------
// <copyright file="LessonResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Lesson results
    /// </summary>
    public class LessonResult : BaseCourseContentResult
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the download URL.
        /// </summary>
        /// <value>
        /// The download URL.
        /// </value>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets the Playback URL.
        /// </summary>
        /// <value>
        /// The Playback URL.
        /// </value>
        public string PlaybackUrl { get; set; }

        /// <summary>
        /// Gets or sets the total duration.
        /// </summary>
        /// <value>
        /// The total duration.
        /// </value>
        public int? TotalDuration { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets the File Type
        /// </summary>
        /// <value>
        /// The File Type.
        /// </value>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the video text tracks.
        /// </summary>
        /// <value>
        /// The video text tracks.
        /// </value>
        public string VideoTextTracks { get; set; }

        /// <summary>
        /// Gets or sets universally unique id for the lesson.
        /// </summary>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the type of the lesson.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LessonType { get; set; }

        /// <summary>
        /// Gets or sets the File Extension
        /// </summary>
        /// <value>
        /// The File extension.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FileExtension { get; set; }

        /// <summary>
        /// Gets or sets the hierarchical lessons.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<HierarchicalLessonItem> HierarchialLessonItems { get; set; }

        /// <summary>
        /// Gets or sets the Aux PPT url
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuxPptUrl { get; set; }

        /// <summary>
        /// Gets or sets the Aux video url
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuxVideoUrl { get; set; }

        /// <summary>
        /// Gets or sets the Aux word url
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuxWordUrl { get; set; }

        /// <summary>
        /// Gets or sets the Aux zip url
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuxZipUrl { get; set; }

        /// <summary>
        /// Gets or sets the Aux pdf url
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AuxPdfUrl { get; set; }

        /// <summary>
        /// Gets or sets the flag for isChild
        /// </summary>
        public bool IsChild { get; set; }

        /// <summary>
        /// Gets or Sets the Lesson SummaryGenerationStatus
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SummaryGenerationStatus { get; set; }
    }
}