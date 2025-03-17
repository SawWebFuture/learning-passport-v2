// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd
{
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// For holding constant for LeaningWebSite.
    /// </summary>
    public class Constants
    {
        /// <summary>
        /// Stores Timeout error message
        /// </summary>
        public const string TimeoutErrorMessage = "Thread Timed out after {0} milliseconds.";

        /// <summary>
        /// Stores timeout setting for thread timeout
        /// </summary>
        public const int ThreadTimeoutInMillis = 5000;

        /// <summary>
        /// URL for blob storage API for HTML/Scorm lesson
        /// </summary>
        public const string HtmlLessonBlobStorageApiUrl = "/api/v1/manifest/storage/htmllessoncontent";

        /// <summary>
        /// The key for the logging configuration section in the app settings
        /// </summary>
        public static readonly string LoggingConfigurationSectionKey = ConfigHelper.HubDevice ? "Serilog:MinimumLevel" : "LoggingOverride:LogLevel";
    }
}