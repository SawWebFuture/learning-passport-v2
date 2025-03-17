// <copyright file="EdgeDeviceModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Newtonsoft.Json;

    /// <summary>
    /// Model for Edge Device
    /// </summary>
    public class EdgeDeviceModel
    {
        /// <summary>
        /// Gets or Sets the Device Id
        /// </summary>
        [JsonProperty(PropertyName = "deviceId")]
        public int DeviceId { get; set; }

        /// <summary>
        /// Gets or Sets the Device Name
        /// </summary>
        [JsonProperty(PropertyName = "deviceName")]
        public string DeviceName { get; set; }

        /// <summary>
        /// Gets or Sets the Device Prefix
        /// </summary>
        [JsonProperty(PropertyName = "devicePrefix")]
        public string DevicePrefix { get; set; }

        /// <summary>
        /// Gets or Sets the creation datetime of the device
        /// </summary>
        [JsonProperty(PropertyName ="createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or Sets whether the device is active
        /// </summary>
        [JsonProperty(PropertyName ="isActive")]
        public bool IsActive { get; set; }
    }
}
