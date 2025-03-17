// ***********************************************************************
// <copyright file="Lesson.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Lesson.
    /// </summary>
    public class Lesson
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lesson"/> class.
        /// </summary>
        public Lesson()
        {
            // Initialize with default values
            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(this))
            {
                if (prop.Attributes[typeof(DefaultValueAttribute)] is DefaultValueAttribute attr)
                {
                    prop.SetValue(this, attr.Value);
                }
            }

            this.DisplayOrder = 1000;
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
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>The URL.</value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "justified")]
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the download URL.
        /// </summary>
        /// <value>The download URL.</value>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets the thumbnail URL.
        /// </summary>
        /// <value>The thumbnail URL.</value>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>The display order.</value>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>The tags.</value>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets the Asset id for videos.
        /// </summary>
        /// <value>The tags.</value>
        public string VideoAsset { get; set; }

        /// <summary>
        /// Gets or sets the RowVersion
        /// </summary>
        /// <value>The row version.</value>
        public byte[] RowVersion { get; set; }

        /// <summary>
        /// Gets or sets the File Type
        /// </summary>
        /// <value>The File Type.</value>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets GUID that represents unique id for the lesson.
        /// </summary>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the type of the lesson.
        /// </summary>
        [DefaultValue(LessonType.Unknown)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public LessonType LessonType { get; set; }

        /// <summary>
        /// Gets or sets the File extension
        /// </summary>
        /// <value>The File extension.</value>
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string FileExtension { get; set; }

        /// <summary>
        /// Gets or sets the metadata about the lesson.
        /// </summary>
        /// <value>The meta data.</value>
        public string Metadata { get; set; }

        /// <summary>
        /// Gets or sets the Summary Progress of the lesson.
        /// </summary>
        /// <value>The meta data.</value>
        public SummaryGenerationStatus SummaryGenerationStatus { get; set; }

        /// <summary>
        /// Gets or sets the Summary Url of the lesson.
        /// </summary>
        /// <value>The meta data.</value>
        public string SummaryUrl { get; set; }

        /// <summary>
        /// Blob storage URL of the source video
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OriginalMediaBlobUrl { get; set; }

        /// <summary>
        /// Gets or sets the Playback Url of the lesson.
        /// </summary>
        /// <value>The playback url.</value>
        public string PlaybackUrl { get; set; }
    }
}
