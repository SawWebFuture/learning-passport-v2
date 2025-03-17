// ***********************************************************************
// <copyright file="LogWriter.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Diagnostics
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Microsoft.Learning.Mlx.Commons;
    using Newtonsoft.Json;
    using Serilog;

    /// <summary>
    /// LogWriter class to assist in writing logs to data stores
    /// </summary>
    public static class LogWriter
    {
        /// <summary>
        /// Message template to log custom dimensions to Serilog
        /// </summary>
        private static string customLogPropertiesTemplate = "Custom log properties: {@CustomLogProperties}";

        /// <summary>
        /// Writes an information message to logs
        /// </summary>
        /// <param name="message">The informational message to be tracked</param>
        /// <param name="properties">Custom properties to be logged along with the exception</param>
        public static void WriteInformationLog(string message, IDictionary<string, string> properties = null)
        {
            string serializedProperties = JsonConvert.SerializeObject(properties);

            Trace.TraceError(serializedProperties);

            if (!ConfigHelper.HubDevice)
            {
                AppInsightsTelemetryHelper.TrackInfoMessage(message, properties);
            }
            else
            {
                string.Concat(message, customLogPropertiesTemplate);
                Log.Information(message, serializedProperties);
            }
        }

        /// <summary>
        /// Writes an error message to logs
        /// </summary>
        /// <param name="ex">The exception to be tracked</param>
        /// <param name="properties">Custom properties to be logged along with the exception</param>
        public static void WriteErrorLog(Exception ex, IDictionary<string, string> properties = null)
        {
            string serializedProperties = JsonConvert.SerializeObject(properties);

            Trace.TraceError(serializedProperties);

            if (!ConfigHelper.HubDevice)
            {
                AppInsightsTelemetryHelper.TrackException(ex, properties);
            }
            else
            {
                Log.Error(ex, customLogPropertiesTemplate, serializedProperties);
            }
        }

        /// <summary>
        /// Flush buffered telemetry and error log items
        /// </summary>
        public static void Flush()
        {
            if (!ConfigHelper.HubDevice)
            {
                AppInsightsTelemetryHelper.Flush();
            }
        }
    }
}
