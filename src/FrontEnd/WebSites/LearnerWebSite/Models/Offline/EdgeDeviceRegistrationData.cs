// <copyright file="EdgeDeviceRegistrationData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using Newtonsoft.Json;

    /// <summary>
    /// Model for Edge device data in Edge Device Registration Queue Message
    /// </summary>
    public class EdgeDeviceRegistrationData
    {
        /// <summary>
        /// Gets or sets the hub name, which is used to identify the IoT Hub
        /// </summary>
        [JsonProperty(PropertyName = "hubName")]
        public string HubName { get; set; }

        /// <summary>
        /// Gets or sets the device id, which is used to uniquely identify the Edge device
        /// </summary>
        [JsonProperty(PropertyName = "deviceId")]
        public string DeviceId { get; set; }
    }
}
