//-----------------------------------------------------------------------
// <copyright file="LessonDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using ProtoBuf;

    /// <summary>
    /// The Lesson Data Transfer class
    /// </summary>
    [ProtoContract]
    public class LessonDTO
    {
        /// <summary>
        /// Gets or sets the Lesson id
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the user id of the lesson creator
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the title
        /// </summary>        
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description
        /// </summary>        
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the download url
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets the thumbnail url
        /// </summary>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the Playback url
        /// </summary>
        public string PlaybackUrl { get; set; }

        /// <summary>
        /// Gets or sets the total duration
        /// </summary>
        public int? TotalDuration { get; set; }

        /// <summary>
        /// Gets or sets the tags
        /// </summary>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets the video asset of the lesson
        /// </summary>
        public string VideoAsset { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether it is protected
        /// </summary>
        public bool IsProtected { get; set; }

        /// <summary>
        /// Gets or sets the row version
        /// </summary>
        public byte[] RowVersion { get; set; }

        /// <summary>
        /// Gets or sets the file type
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the course item id
        /// </summary>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the video text tracks
        /// </summary>
        public string VideoTextTracks { get; set; }

        /// <summary>
        /// Gets or sets the lesson type
        /// </summary>
        public int LessonType { get; set; }

        /// <summary>
        /// Gets or sets the File Extension
        /// </summary>
        /// <value>
        /// The File Type.
        /// </value>
        public string FileExtension { get; set; }

        /// <summary>
        /// Gets or sets the uuid
        /// </summary>
        public Guid? Uuid { get; set; }

        /// <summary>
        /// Gets or sets the alternativeMediaId
        /// </summary>
        public Guid? AlternativeMediaId { get; set; }

        /// <summary>
        /// Gets or sets the metadata
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// Gets or sets the Summary Progress of the lesson.
        /// </summary>
        /// <value>The meta data.</value>
        public int SummaryGenerationStatus { get; set; }

        /// <summary>
        /// Gets or sets the Summary Url of the lesson.
        /// </summary>
        /// <value>The meta data.</value>
        public string SummaryUrl { get; set; }
    }
}
