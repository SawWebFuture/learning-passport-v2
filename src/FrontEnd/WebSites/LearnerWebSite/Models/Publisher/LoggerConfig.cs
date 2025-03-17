// <copyright file="LoggerConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Publisher
{
    using System.ComponentModel;
    using Microsoft.Extensions.Logging;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    /// <summary>
    /// Logger config request and response object.
    /// </summary>
    public class LoggerConfig
    {
        /// <summary>
        /// Current log level.
        /// </summary>
        [JsonRequired]
        [JsonProperty("LogLevel")]
        [JsonConverter(typeof(StringEnumConverter))]
        public LogLevel LogLevel { get; set; }

        /// <summary>
        /// Current video trace level.
        /// </summary>
        [DefaultValue(0)]
        [JsonProperty("VideoTraceLevel", DefaultValueHandling = DefaultValueHandling.Populate)]
        public int VideoTraceLevel { get; set; } = 0;

        /// <summary>
        /// Current verbose logging enabled/disabled
        /// </summary>
        [DefaultValue(false)]
        [JsonProperty("enableVerboseAuthenticationLogging", DefaultValueHandling = DefaultValueHandling.Populate)]
        public bool EnableVerboseAuthenticationLogging { get; set; } = false;
    }
}
