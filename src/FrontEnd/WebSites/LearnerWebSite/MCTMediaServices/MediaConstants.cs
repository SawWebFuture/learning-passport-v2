// <copyright file="MediaConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTMediaServices
{
    /// <summary>
    /// All common constants related to Media Service operations.
    /// </summary>
    public static class MediaConstants
    {
        /// <summary>
        /// The issuer value in the token used for retrieving content keys.
        /// </summary>
        public const string TokenMCTIssuer = "SangamTokenIssuer";

        /// <summary>
        /// Filetype extension of the video thumbnails.
        /// </summary>
        public const string ThumbnailExtension = ".png";

        /// <summary>
        /// Default prefix for job names.
        /// </summary>
        public const string JobNamePrefix = "job";

        /// <summary>
        /// Default prefix for output asset names.
        /// </summary>
        public const string OutputAssetNamePrefix = "output";

        /// <summary>
        /// Default prefix for input asset names.
        /// </summary>
        public const string InputAssetNamePrefix = "input";

        /// <summary>
        /// The default value for the name of the dash manifest created by the encoding job
        /// </summary>
        public const string DefaultDashManifestFileName = "manifest.mpd";

        /// <summary>
        /// The default value fot the output path of the donwload.mp4 file created by the encoding job
        /// </summary>
        public const string DefaultMp4OutputPath = "/video";

        /// <summary>
        /// The default value for the name of the mp4 file created by the encoding job
        /// </summary>
        public const string DefaultMp4DownloadFileName = "download.mp4";

        /// <summary>
        /// The default value for the output path of the manifest files created by the encoding job
        /// </summary>
        public const string DefaultManifestsOutputPath = "/";

        /// <summary>
        /// The default value for the output path of the dash sgements files created by the encoding job
        /// </summary>
        public const string DefaultSegmentsOutputPath = "/data";

        /// <summary>
        /// The default value for the hls manifest file name created by the encoding job
        /// </summary>
        public const string DefaultHlsManifestFileName = "manifest.m3u8";

        /// <summary>
        /// The default value for the thumbnail file name created by the encoding job
        /// </summary>
        public const string DefaultThumbnailFileName = "thumbnail.png";

        /// <summary>
        /// The default value for the output path of the thumbnail file created by the encoding job
        /// </summary>
        public const string DefaultThumbnailOutputPath = "/thumbnail";

        /// <summary>
        /// The name of the queue used for encoding jobs.
        /// </summary>
        public const string FFMpegEncodingQueueName = "ffmpeg-sbq";

        /// <summary>
        /// The maximum time in minutes that a job can be in a non-final state.
        /// </summary>
        public const int MaxTimeInMinutesInNonFinalState = 300;

        /// <summary>
        /// The maximum number of retry attemps for a job.
        /// </summary>
        public const int MaxRetryCount = 5;

        /// <summary>
        /// Delay between retries in seconds.
        /// </summary>
        public const int RetryDelay = 5;

        /// <summary>
        /// Default encoding job name.
        /// </summary>
        public const string DefaultJobName = "DefaultJob";
    }
}