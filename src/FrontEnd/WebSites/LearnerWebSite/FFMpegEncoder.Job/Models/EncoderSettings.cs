// <copyright file="EncoderSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// EncoderSettings class.
    /// </summary>
    public class EncoderSettings
    {
        /// <summary>
        /// List of encoding presets.
        /// </summary>
        public List<Rendition> Presets { get; set; } = new List<Rendition>();

        /// <summary>
        /// Audio bitrate.
        /// </summary>
        public int AudioBitrate { get; set; } = MediaEncodingConstants.DefaultAudioBitrate;

        /// <summary>
        /// Height of the thumbnail.
        /// </summary>
        public int ThumbnailHeight { get; set; }

        /// <summary>
        /// Preset for encoding the download video.
        /// </summary>
        public Rendition? DownloadVideoPreset { get; set; }

        /// <summary>
        /// Indicates if the encoding job should log the FFMpeg output to stdout.
        /// </summary>
        public bool LogFFMpegOutputToStdOut { get; set; } = false;

        /// <summary>
        /// Percentage interval to trigger progress notification.
        /// </summary>
        public int ProgressNotificationPercentageInterval { get; set; } = MediaEncodingConstants.DefaultProgressNotificationPercentageInterval;

        /// <summary>
        /// Seconds interval to trigger progress notification.
        /// </summary>
        public int ProgressNotificationSecondsInterval { get; set; } = MediaEncodingConstants.DefaultProgressNotificationSecondsInterval;
    }
}
