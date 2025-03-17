// <copyright file="EdgeDeviceListModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model for list of Edge Devices
    /// </summary>
    public class EdgeDeviceListModel
    {
        /// <summary>
        /// Paginated list of Edge Devices
        /// </summary>
        [JsonProperty(PropertyName ="edgeDevices")]
        public List<EdgeDeviceModel> EdgeDevices { get; set; }

        /// <summary>
        /// The total number of EdgeDevices
        /// </summary>
        [JsonProperty(PropertyName = "totalDeviceCount")]
        public int TotalDeviceCount { get; set; }

        /// <summary>
        /// Gets or sets the next batch of edge device results' link
        /// </summary>
        [JsonProperty(PropertyName ="nextLink")]
        public string NextLink { get; set; }
    }
}
