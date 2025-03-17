// ***********************************************************************
// <copyright file="AsyncTaskExecutorMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Async Task Executor Message
    /// </summary>
    public class AsyncTaskExecutorMessage
    {
        /// <summary>
        /// Gets or sets the Async queue action type
        /// </summary>
        public AsyncTaskActionType AsyncTaskActionType { get; set; }

        /// <summary>
        /// Gets or sets the message content
        /// </summary>
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public string MessageId { get; set; }

        /// <summary>
        /// Gets or sets the message content
        /// </summary>
        public string Content { get; set; }
    }
}
