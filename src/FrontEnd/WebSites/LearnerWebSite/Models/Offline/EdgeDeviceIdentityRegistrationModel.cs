// <copyright file="EdgeDeviceIdentityRegistrationModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using Newtonsoft.Json;

    /// <summary>
    /// Model for Edge device identity management between Online instance and Edge instance
    /// </summary>
    public class EdgeDeviceIdentityRegistrationModel
    {
        /// <summary>
        /// Gets or sets the device prefix, which will be used to uniquely identify the Edge device
        /// </summary>
        [JsonProperty(PropertyName = "devicePrefix")]
        public string DevicePrefix { get; set; }
    }
}
