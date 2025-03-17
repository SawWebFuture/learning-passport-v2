// ***********************************************************************
// <copyright file="LogicAppsEmailer.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Email.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Text;
    using Management.Email.Contracts;
    using Management.Logging;
    using Management.Models.Email;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// Class LogicAppsEmailer
    /// </summary>
    public class LogicAppsEmailer : IEmailer
    {
        /// <summary>
        /// Gets or sets the logger
        /// </summary>
        private ILogger logger;

        /// <summary>
        /// Gets or sets the telemetry client
        /// </summary>
        private TelemetryClient telemetryClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogicAppsEmailer" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClientInstance">Telemetry client instance</param>
        public LogicAppsEmailer(ILogger loggerInstance, TelemetryClient telemetryClientInstance)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClientInstance;
        }

        /// <summary>
        /// Send mail
        /// </summary>
        /// <param name="recipients">List of recipients</param>
        /// <param name="subject">Subject of the mail</param>
        /// <param name="body">Body of the mail</param>
        public void SendEmail(List<string> recipients, string subject, string body)
        {
            if (recipients == null || recipients.Count == 0 || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            {
                //// Intentionally skipping logging the data of the email since that might contain PII data
                this.logger.LogInvalidMailParameters();
                return;
            }

            try
            {
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(Environment.GetEnvironmentVariable(Constants.LogicAppsHTTPEndpointWithSignature));
                webRequest.Method = "POST";

                LogicAppMessage postBody = new LogicAppMessage
                {
                    Body = body,
                    Subject = subject,
                    Recipients = string.Join(';', recipients)
                };

                string requestBody = JsonConvert.SerializeObject(postBody, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                byte[] postBytes = Encoding.ASCII.GetBytes(requestBody);

                webRequest.ContentType = "application/json";
                webRequest.ContentLength = postBytes.Length;

                Stream postStream = webRequest.GetRequestStream();
                postStream.Write(postBytes, 0, postBytes.Length);
                postStream.Close();

                HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
                if (((HttpWebResponse)webResponse).StatusCode != HttpStatusCode.OK)
                {
                    this.logger.LogInvalidMailResponse(((HttpWebResponse)webResponse).StatusCode);
                    return;
                }
            }
            catch (Exception ex)
            {
                //// Intentionally skipping logging the data of the email since that might contain PII data
                this.telemetryClient.TrackSendEmailException(ex);
                return;
            }
        }
    }
}
