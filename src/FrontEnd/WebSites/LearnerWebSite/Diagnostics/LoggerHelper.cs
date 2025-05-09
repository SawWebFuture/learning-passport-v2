// ***********************************************************************
// <copyright file="LoggerHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Diagnostics
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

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
        private const string SqlExceptionStoredProcedurePrefix = "Stored Procedure";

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
        private const string ExceptionSeverityPrefix = "Severity";

        /// <summary>
        /// Added to exception logs
        /// </summary>
        private const string ExceptionHttpStatusCodePrefix = "HttpStatusCode";

        /// <summary>
        /// Session Culture key string
        /// </summary>
        private const string SessionCultureKey = "SessionCulture";

        /// <summary>
        /// Private LoggerFactory object
        /// </summary>
        private static ILoggerFactory Factory = null;

        /// <summary>
        /// Public LoggerFactory object
        /// </summary>
        public static ILoggerFactory LoggerFactory
        {
            get
            {
                if (Factory == null)
                {
                    Factory = new LoggerFactory();
                }

                return Factory;
            }

            set
            {
                Factory = value;
            }
        }

        /// <summary>
        /// prepare log from status code and message
        /// </summary>
        /// <param name="statusCode"> status code </param>
        /// <param name="message"> exception message </param>
        /// <returns> string to be logged </returns>
        public static string PrepareLogMessage(HttpStatusCode statusCode, string message)
        {
            Dictionary<string, string> exceptionInfo = new Dictionary<string, string>
            {
                { ExceptionMessagePrefix, message },
                { ExceptionHttpStatusCodePrefix, statusCode.ToString() }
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
        public static string PrepareLogMessage(Exception ex, Dictionary<string, string> customData, params ScenarioTags[] tags)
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
            exceptionInfo.Add(SessionCultureKey, Thread.CurrentThread.CurrentCulture.ToString());

            tags = (tags.Length == 0) ? new ScenarioTags[] { ScenarioTags.Missing } : tags;

            // Adding all tags                
            exceptionInfo.Add("Tags", string.Join(", ", tags));

            if (!exceptionInfo.ContainsKey("Severity"))
            {
                // Adding severity
                exceptionInfo.Add("Severity", GetMaxSeverity(tags).ToString());
            }

            return JsonConvert.SerializeObject(exceptionInfo);
        }

        /// <summary>
        /// Convert exception to string, extract more relevant information from request and logs all of them
        /// </summary>
        /// <param name="ex">exception to be logged</param>
        /// <param name="request">Http Request from current exception context</param>
        /// <param name="data">Custom Exception details</param>
        /// <param name="tags">Optional set of tags</param>
        public static string PrepareLogMessage(Exception ex, RequestData request, Dictionary<string, string> data = null, params ScenarioTags[] tags)
        {
            if (data == null)
            {
                data = new Dictionary<string, string>();
            }

            try
            {
                if (request != null)
                {
                    // Adding URL of the current request
                    data.Add("Url", request.Url?.ToString());

                    // Adding the HTTP data transfer method used by the client (GET, POST, etc.)
                    data.Add("RequestType", request.HttpMethod);

                    // Adding Url of client's previous request
                    data.Add("UrlReferrer", request.UrlReferrer?.ToString());

                    // Adding client Browser capabilities               
                    data.Add("Browser", request.UserAgent);

                    data.Add("UserIdHash", request.UserIdHash);
                }
            }
            catch (Exception e)
            {
                data.Add("LogError", e.ToJsonString());
            }

            return PrepareLogMessage(ex, data, tags);
        }

        /// <summary>
        /// Takes a Microsoft.Extensions.Logging Log Level and returns the equivalent Log Level terminology used by Serilog.
        /// This is because Serilog uses different terminology for some logging levels when compared to the Microsoft.Extensions.Logging "LogLevel" enum
        /// </summary>
        /// <param name="logLevel">The log level used by Microsoft.Extensions.Logging</param>
        /// <returns>The equivalent Serilog log level</returns>
        public static string ConvertToSerilogLogLevel(LogLevel logLevel)
        {
            switch (logLevel)
            {
                case LogLevel.Trace:
                    return "Verbose";

                case LogLevel.Critical:
                    return "Fatal";

                default:
                    return logLevel.ToString();
            }
        }

        /// <summary>
        /// Scrubs the log by removing new line characters.
        /// </summary>
        /// <param name="log">The log string to be scrubbed.</param>
        /// <returns>The scrubbed log string.</returns>
        public static string ScrubLog(string log)
        {
            if (string.IsNullOrEmpty(log) || string.IsNullOrWhiteSpace(log))
            {
                return string.Empty;
            }

            return log.Replace(Environment.NewLine, string.Empty).Replace("\n", string.Empty).Replace("\r", string.Empty);
        }

        /// <summary>
        /// prepare log from status code and message
        /// </summary>
        /// <param name="statusCode"> status code </param>
        /// <param name="message"> exception message </param>
        /// <returns> string to be logged </returns>
        internal static Dictionary<string, string> PrepareLog(HttpStatusCode statusCode, string message)
        {
            Dictionary<string, string> exceptionInfo = new Dictionary<string, string>
            {
                { ExceptionMessagePrefix, message },
                { ExceptionHttpStatusCodePrefix, statusCode.ToString() }
            };

            return exceptionInfo;
        }

        /// <summary>
        /// Creates a string log of the exception
        /// </summary>
        /// <param name="ex">Exception to be logged</param>
        /// <param name="customData">Custom Exception details</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Log returned as string</returns>
        internal static Dictionary<string, string> PrepareLog(Exception ex, Dictionary<string, string> customData, params ScenarioTags[] tags)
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
            exceptionInfo.Add(SessionCultureKey, Thread.CurrentThread.CurrentCulture.ToString());

            tags = (tags.Length == 0) ? new ScenarioTags[] { ScenarioTags.Missing } : tags;
            
            // Adding all tags                
            exceptionInfo.Add("Tags", string.Join(", ", tags));

            if (!exceptionInfo.ContainsKey("Severity"))
            {
                // Adding severity
                exceptionInfo.Add("Severity", GetMaxSeverity(tags).ToString());
            }

            return exceptionInfo;
        }

        /// <summary>
        /// Appends database exception related information to provided dictionary
        /// </summary>
        /// <param name="data">The Provided dictionary</param>
        /// <param name="sqlEx">exception instance</param>
        private static void AddSqlExceptionLogString(Dictionary<string, string> data, SqlException sqlEx)
        {
            data.Add(ExceptionMessagePrefix, string.Concat(sqlEx.Message, "(", sqlEx.Number, ")"));
            data.Add(SqlExceptionStoredProcedurePrefix, string.Concat(sqlEx.Procedure, ":", sqlEx.LineNumber));
            data.Add(ExceptionStackTracePrefix, sqlEx.StackTrace);
        }

        /// <summary>
        /// Gets the inner exception logs in a dictionary
        /// </summary>
        /// <param name="innerEx">Exception instance</param>
        /// <returns>Dictionary of logs</returns>
        private static Dictionary<string, string> GetInnerExceptionLogs(Exception innerEx)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();

            if (innerEx is SqlException sqlException)
            {
                AddSqlExceptionLogString(data, sqlException);
            }
            else
            {
                data.Add(ExceptionMessagePrefix, innerEx.Message);
                data.Add(ExceptionStackTracePrefix, innerEx.StackTrace);
                data.Add(ExceptionDataPrefix, JsonConvert.SerializeObject(innerEx.Data));

                if (innerEx is SangamException sangamEx)
                {
                    InsertSangamExceptionLogs(data, sangamEx);
                }
                else if (innerEx is WebException webException)
                {
                    string responseData = GetResponseData(webException);
                    if (!string.IsNullOrWhiteSpace(responseData))
                    {
                        data.Add("ResponseData", responseData);
                    }
                }
            }

            return data;
        }

        /// <summary>
        /// Extracts response data if present in the provided web exception
        /// </summary>
        /// <param name="ex">The web exception instance</param>
        /// <returns>Response data if present</returns>
        private static string GetResponseData(WebException ex)
        {
            string responseData = string.Empty;
            try
            {
                using (StreamReader streamReader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    responseData = streamReader.ReadToEnd();
                }
            }
            catch (Exception)
            {
            }

            return responseData;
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

        /// <summary>
        /// Gets the maximum severity from a given list of tags
        /// </summary>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>An int value representing the maximum severity</returns>
        private static int GetMaxSeverity(params ScenarioTags[] tags)
        {
            return Convert.ToInt32(tags.Select(tag => ScenarioSeverity[tag]).Max());
        }
    }
}