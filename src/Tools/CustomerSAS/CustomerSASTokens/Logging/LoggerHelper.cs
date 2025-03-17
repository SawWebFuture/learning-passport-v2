// ***********************************************************************
// <copyright file="LoggerHelper.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Logging
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using CustomerSASTokens.Exceptions;
    using CustomerSASTokens.Telemetry;
    using Newtonsoft.Json;
    using static CustomerSASTokens.Helpers.Constants;

    /// <summary>
    /// Static logger helper class to assist in logging functions
    /// </summary>
    public class LoggerHelper
    {
        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionMessagePrefix = "Exception message";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionStackTracePrefix = "Stack Trace";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string InnerExceptionPrefix = "Inner Exception";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionDataPrefix = "Data";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionErrorCodePrefix = "ErrorCode";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionHttpStatusCodePrefix = "HttpStatusCode";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionSeverityPrefix = "Severity";

        /// <summary>
        /// Private dictionary mapping defined scenarios to their severity levels
        /// </summary>
        private static readonly Dictionary<ScenarioTags, Severity> ScenarioSeverity = new Dictionary<ScenarioTags, Severity>
        {
            { ScenarioTags.Missing, Severity.Missing },
            { ScenarioTags.CreateTokens, Severity.Catastrophic }
        };

        /// <summary>
        /// Enum of scenarios
        /// </summary>
        public enum ScenarioTags
        {
            /// <summary>
            /// Default value set to missing. Can be used as a marker to find missing tags in the future
            /// </summary>
            Missing,

            /// <summary>
            /// Unknown Exception while submitting user images for exam quiz
            /// </summary>
            CreateTokens
        }

        /// <summary>
        /// Gets the maximum severity from a given list of tags
        /// </summary>
        /// <param name="tags">>Optional set of tags</param>
        /// <returns>An int value representing the maximum severity</returns>
        public static int GetMaxSeverity(params ScenarioTags[] tags)
        {
            return Convert.ToInt32(tags.Select(tag => ScenarioSeverity[tag]).Max());
        }

        /// <summary>
        /// prepare log from status code and message
        /// </summary>
        /// <param name="statusCode"> status code </param>
        /// <param name="message"> exception message </param>
        /// <returns> string to be logged </returns>
        public static string PrepareLog(HttpStatusCode statusCode, string message)
        {
            var exceptionInfo = new Dictionary<string, string>
            {
                { ExceptionMessagePrefix, message },
                { ExceptionStackTracePrefix, statusCode.ToString() }
            };

            return JsonConvert.SerializeObject(exceptionInfo);
        }

        /// <summary>
        /// Creates a string log of the exception
        /// </summary>
        /// <param name="ex">Exception to be logged</param>
        /// <param name="customData">Custom Exception details</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Log returned as string</returns>
        public static string PrepareLog(Exception ex, Dictionary<string, string> customData, params ScenarioTags[] tags)
        {
            Dictionary<string, string> exceptionInfo = GetInnerExceptionLogs(ex);

            int level = 0;

            // log inner exceptions if present
            for (Exception e = ex.InnerException; e != null; e = e.InnerException, level++)
            {
                exceptionInfo.Add(InnerExceptionPrefix + level, JsonConvert.SerializeObject(GetInnerExceptionLogs(e)));
            }

            // log request data if present
            if (customData != null)
            {
                foreach (KeyValuePair<string, string> item in customData)
                {
                    exceptionInfo.Add(item.Key, item.Value);
                }
            }

            // Adding current culture
            exceptionInfo.Add("SessionCulture", Thread.CurrentThread.CurrentCulture.ToString());

            tags = (tags.Length == 0) ? new ScenarioTags[] { ScenarioTags.Missing } : tags;

            // Adding all tags                
            exceptionInfo.Add("Tags", string.Join(", ", tags));

            if (!exceptionInfo.ContainsKey("Severity"))
            {
                // Adding severity
                exceptionInfo.Add("Severity", GetMaxSeverity(tags).ToString());
            }

            if (ConfigurationManager.AppSettings["LiveDebugging"].Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                AppInsightsTelemetryHelper.TrackException(ex);
            }

            return JsonConvert.SerializeObject(exceptionInfo);
        }

        /// <summary>
        /// Gets the inner exception logs in a dictionary
        /// </summary>
        /// <param name="innerEx">Exception instance</param>
        /// <returns>Dictionary of logs</returns>
        private static Dictionary<string, string> GetInnerExceptionLogs(Exception innerEx)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();

            data.Add(ExceptionMessagePrefix, innerEx.Message);
            data.Add(ExceptionStackTracePrefix, innerEx.StackTrace);
            data.Add(ExceptionDataPrefix, JsonConvert.SerializeObject(innerEx.Data));

            if (innerEx is SangamException sangamEx)
            {
                InsertSangamExceptionLogs(data, sangamEx);
            }
            else if (innerEx is WebException webException)
            {
                data.Add("ResponseData", webException.Response?.ToString());
            }

            return data;
        }

        /// <summary>
        /// Inserts sangam exception related data for logging
        /// </summary>
        /// <param name="data">Data dictionary</param>
        /// <param name="sangamEx">Sangam Exception</param>
        private static void InsertSangamExceptionLogs(Dictionary<string, string> data, SangamException sangamEx)
        {
            data.Add(ExceptionErrorCodePrefix, sangamEx.ErrorCode.ToString());
            data.Add(ExceptionHttpStatusCodePrefix, string.Concat((int)sangamEx.HttpStatusCode, " - ", sangamEx.HttpStatusCode.ToString()));
            data.Add(ExceptionSeverityPrefix, sangamEx.Severity.ToString("D"));
        }
    }
}