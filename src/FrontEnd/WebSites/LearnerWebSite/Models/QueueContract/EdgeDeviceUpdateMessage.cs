//-------------------------------------------------------------------------------------
// <copyright file="EdgeDeviceUpdateMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// Edge device registration Queue Message Model
    /// </summary>
    public class EdgeDeviceUpdateMessage
    {
        /// <summary>
        /// The Id of the message
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The topic of the message
        /// </summary>
        public string Topic { get; set; }

        /// <summary>
        /// The event type of the message
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// The subject of the message
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// The data of the message
        /// </summary>
        public EdgeDeviceRegistrationData Data { get; set; }
    }
}
