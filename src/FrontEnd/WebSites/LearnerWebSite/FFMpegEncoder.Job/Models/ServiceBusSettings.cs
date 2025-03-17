// <copyright file="ServiceBusSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.MCTMediaServices;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// ServiceBusSettings class.
    /// </summary>
    public class ServiceBusSettings
    {
        /// <summary>
        /// Service Bus namespace.
        /// </summary>
        public string Namespace { get; set; } = ConfigHelper.FFMpegEncodingServiceBusNamespace;

        /// <summary>
        /// Service Bus queue name used by the encoding job to receive/send messages.
        /// </summary>
        public string Queue { get; set; } = MediaConstants.FFMpegEncodingQueueName;
    }
}
