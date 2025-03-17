// <copyright file="AppSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.MCTMediaServices;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// AppSettings class for the encoding job.
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Service Bus settings.
        /// </summary>
        public ServiceBusSettings ServiceBusSettings { get; set; } = new ServiceBusSettings();

        /// <summary>
        /// Encoding job working directory.
        /// </summary>
        public string WorkingDirectory { get; set; } = string.Empty;

        /// <summary>
        /// Azure Storage settings.
        /// </summary>
        public AzureStorageSettings AzureStorageSettings { get; set; } = new AzureStorageSettings();

        /// <summary>
        /// Encoder settings.
        /// </summary>
        public EncoderSettings EncoderSettings { get; set; } = new EncoderSettings();

        /// <summary>
        /// Max retry count for the encoding job.
        /// </summary>
        public int MaxRetryAttemps { get; set; } = MediaConstants.MaxRetryCount;

        /// <summary>
        /// Delay between retries.
        /// </summary>
        public int RetryDelay { get; set; } = MediaConstants.RetryDelay;
    }
}
