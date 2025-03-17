// ***********************************************************************
// <copyright file="AppInsightsTelemetryHelper.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Telemetry
{
    using System;
    using Microsoft.ApplicationInsights;

    /// <summary>
    /// Helper to track app insights events
    /// </summary>
    public static class AppInsightsTelemetryHelper
    {
        /// <summary>
        /// private variable storing telemetry instance
        /// </summary>
        private static TelemetryClient telemetry;

        /// <summary>
        /// Gets singleton telemetry instance
        /// </summary>
        private static TelemetryClient Telemetry
        {
            get
            {
                if (telemetry == null)
                {
                    telemetry = new TelemetryClient();
                }

                return telemetry;
            }
        }

        /// <summary>
        /// Track exception
        /// </summary>
        /// <param name="ex">The exception to be tracked</param>        
        internal static void TrackException(Exception ex)
        {
            Telemetry.TrackException(ex);
        }
    }
}