// ***********************************************************************
// <copyright file="AppInsightsPublish.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TaskAutomationFunction.Services
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using TaskAutomationFunction.Contracts;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Application Insights based implementation for publishing telemetry data.
    /// </summary>
    public class AppInsightsPublish : IPublishData
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Instance of Telemetry Client.
        /// </summary>
        private readonly TelemetryClient telemetryClient;

        /// <summary>
        /// String for metric reporting
        /// </summary>
        private readonly string metricReporting = "PublishedTelemetry";

        /// <summary>
        /// String for name of dictionary type
        /// </summary>
        private readonly string dictionaryName = "Dictionary`2";

        /// <summary>
        /// Initializes a new instance of the <see cref="AppInsightsPublish"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="telemetryConfiguration">Instance of TelemetryConfiguration</param>
        public AppInsightsPublish(ILogger logger, TelemetryConfiguration telemetryConfiguration)
        {
            this.logger = logger;
            this.telemetryClient = new TelemetryClient(telemetryConfiguration);
        }

        /// <summary>
        /// This method publishes the telemetry data to Application Insights
        /// </summary>
        /// <param name="telemetryData">Telemetry data instance</param>
        public void PublishTelemetryData(TelemetryData telemetryData)
        {
            try 
            { 
                PropertyInfo[] telemetryPropertyInfo;

                telemetryPropertyInfo = telemetryData.GetType().GetProperties();

                foreach (PropertyInfo telemetryMetric in telemetryPropertyInfo)
                {
                    if (string.Equals(telemetryMetric.PropertyType.Name, dictionaryName))
                    {
                        foreach (KeyValuePair<string, long> entry in (IDictionary<string, long>)telemetryMetric.GetValue(telemetryData))
                        {
                            string metricName = string.Concat(telemetryMetric.Name, ": ", entry.Key.ToString());
                            this.telemetryClient.TrackMetric(metricName, Convert.ToDouble(entry.Value), new Dictionary<string, string>() { { metricReporting, bool.TrueString } });
                        }
                    }
                    else if (IsNumeric(telemetryMetric.PropertyType))
                    {
                        this.telemetryClient.TrackMetric(telemetryMetric.Name, Convert.ToDouble(telemetryMetric.GetValue(telemetryData)), new Dictionary<string, string>() { { metricReporting, bool.TrueString } });
                    }
                    else
                    {
                        this.telemetryClient.TrackMetric(telemetryMetric.Name, 0, new Dictionary<string, string>() { { metricReporting, bool.TrueString }, { telemetryMetric.Name, Convert.ToString(telemetryMetric.GetValue(telemetryData)) } });
                    }
                }

                this.telemetryClient.Flush();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
            }
        }

        #region Private Methods

        /// <summary>
        /// This method determines whether a type is numeric or not
        /// </summary>
        /// <param name="type">Type to be determined</param>
        /// <returns>True if numeric, else false</returns>
        private bool IsNumeric(Type type)
        {
            if (type == null)
            {
                return false;
            }

            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Byte:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.SByte:
                case TypeCode.Single:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                    return true;
                case TypeCode.Object:
                    if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        return IsNumeric(Nullable.GetUnderlyingType(type));
                    }

                    return false;
            }

            return false;
        }
        #endregion
    }
}