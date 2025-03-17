// <copyright file="EncodingPaths.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.MCTMediaServices;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// Encoding paths.
    /// </summary>
    /// <param name="workingDirectory"> working direcotory of the encoding job. </param>
    /// <param name="inputContainer"> name of the Azure Storage Blob container we will get the input asset. </param>
    /// <param name="outputContainer"> name of the Azure Storage Blob container we will upload the encoding ouptut. </param>
    /// <param name="fileName"> name of the input asset. </param>
    public record EncodingPaths(string workingDirectory, string inputContainer, string outputContainer, string fileName)
    {
        /// <summary>
        /// Base path of the input asset.
        /// </summary>
        public string InputPath => string.Format(MediaEncodingConstants.InputPathFormat, workingDirectory, inputContainer);

        /// <summary>
        /// Path of the video file/input asset.
        /// </summary>
        public string VideoFilePath => string.Format(MediaEncodingConstants.InputPathFormat, InputPath, fileName);

        /// <summary>
        /// Base path of the output assets when running locally or using volume mount instead of file share.
        /// </summary>
        public string LocalOutputPath => string.Format(MediaEncodingConstants.InputPathFormat, workingDirectory, outputContainer);

        /// <summary>
        /// Path of the DASH manifest file.
        /// </summary>
        public string DashManifestOutputFilePath => string.Format(MediaEncodingConstants.InputPathFormat, LocalOutputPath, MediaConstants.DefaultDashManifestFileName);

        /// <summary>
        /// Path of the thumbnail file.
        /// </summary>
        public string ThumbnailPath => string.Format(MediaEncodingConstants.DownloadPathFormat, LocalOutputPath, MediaConstants.DefaultThumbnailOutputPath);

        /// <summary>
        /// Path of the manigest segments.
        /// </summary>
        public string ManifestSegmentsPath => string.Format(MediaEncodingConstants.DownloadPathFormat, LocalOutputPath, MediaConstants.DefaultSegmentsOutputPath);

        /// <summary>
        /// Path of the MP4 video file.
        /// </summary>
        public string Mp4DownloadVideoPath => string.Format(MediaEncodingConstants.DownloadPathFormat, LocalOutputPath, MediaConstants.DefaultMp4OutputPath);

        /// <summary>
        /// Base path of the output assets when using file share.
        /// </summary>
        public string FileShareOutputPath => outputContainer;
    }
}
