// <copyright file="IndexMediaFileProcessorMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// Index Media Files Queue Message Contract
    /// </summary>
    public class IndexMediaFileProcessorMessage
    {
        /// <summary>
        /// Id of the course the lesson belongs to
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Id of the lesson
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Name for the file on Video Indexer
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Url of the media file
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Language code for the media
        /// </summary>
        public string LanguageCode { get; set; }
    }
}
