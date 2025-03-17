// <copyright file="FailureMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.Messages
{
    using Newtonsoft.Json;

    /// <summary>
    /// CreateIcm failure message.
    /// </summary>
    public class FailureMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FailureMessage"/> class.
        /// </summary>
        /// <param name="context">Json string containing exception context.</param>
        /// <param name="message">Exception message.</param>
        public FailureMessage(string context, string message)
        {
            this.Context = context;
            this.Message = message;
        }

        /// <summary>
        /// Gets or sets json string containing exception context.
        /// </summary>
        [JsonProperty("context")]
        public string Context { get; set; }

        /// <summary>
        /// Gets or sets exception message.
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
