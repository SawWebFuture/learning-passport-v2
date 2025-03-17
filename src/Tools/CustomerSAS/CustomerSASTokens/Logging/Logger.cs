// ***********************************************************************
// <copyright file="Logger.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Logging
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net;
    using System.Web;
    using CustomerSASTokens.Utilities;
    using static CustomerSASTokens.Logging.LoggerHelper;

    /// <summary>
    /// Class Logger
    /// </summary>
    public class Logger
    {
        /// <summary>
        /// Convert exception to string, extract more relevant information from HttpContext and logs all of them
        /// </summary>
        /// <param name="ex">exception to be logged</param>
        /// <param name="request">Http Request from current exception context</param>
        /// <param name="data">Custom Exception details</param>
        /// <param name="tags">Optional set of tags</param>
        public static void LogException(Exception ex, HttpRequestBase request, Dictionary<string, string> data = null, params ScenarioTags[] tags)
        {
            if (data == null)
            {
                data = new Dictionary<string, string>();
            }

            try
            {
                // Adding URL of the current request
                data.Add("Url", request.Url?.ToString());

                // Adding the HTTP data transfer method used by the client (GET, POST, etc.)
                data.Add("RequestType", request.HttpMethod);

                // Adding Url of client's previous request
                data.Add("UrlReferrer", request.UrlReferrer?.ToString());

                // Adding client Browser capabilities               
                data.Add("Browser", request.UserAgent);
            }
            catch (Exception e)
            {
                data.Add("LogError", e.ToJsonString());
            }

            Trace.TraceError(PrepareLog(ex, data, tags));
        }

        /// <summary>
        /// Convert exception to string, extract more relevant information from HttpContext and logs all of them
        /// </summary>
        /// <param name="ex">exception to be logged</param>
        /// <param name="data">Custom Exception details</param>
        /// <param name="tags">Optional set of tags</param>
        public static void LogException(Exception ex, Dictionary<string, string> data = null, params ScenarioTags[] tags)
        {
            try
            {
                LogException(ex, new HttpRequestWrapper(HttpContext.Current.Request), data, tags);
            }
            catch (Exception)
            {
                Trace.TraceError(PrepareLog(ex, data, tags));
            }
        }

        /// <summary>
        /// convert message and status to string and log
        /// </summary>
        /// <param name="statusCode">status code</param>
        /// <param name="message"> message to be logged</param>
        public static void LogMessageAndStatus(HttpStatusCode statusCode, string message)
        {
            Trace.TraceError(PrepareLog(statusCode, message));
        }
    }
}