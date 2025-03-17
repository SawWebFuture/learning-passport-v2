// <copyright file="EdgeDeviceInfoModel.cs" company="Microsoft Corporation">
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
    /// Model for Edge Device Space Related Information
    /// </summary>
    public class EdgeDeviceInfoModel
    {
        /// <summary>
        /// Gets or Sets the Device's total space
        /// </summary>
        [JsonProperty(PropertyName = "totalspace")]
        public double TotalSpace { get; set; }

        /// <summary>
        /// Gets or Sets the Device's used space
        /// </summary>
        [JsonProperty(PropertyName = "usedspace")]
        public double UsedSpace { get; set; }

        /// <summary>
        /// Gets or Sets the Device's available space
        /// </summary>
        [JsonProperty(PropertyName = "availablespace")]
        public double AvailableSpace { get; set; }
    }
}
