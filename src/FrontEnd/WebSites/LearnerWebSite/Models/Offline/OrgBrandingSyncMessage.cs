//-------------------------------------------------------------------------------------
// <copyright file="OrgBrandingSyncMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    /// <summary>
    /// Model class representing the Org branding setting message to be consumed by IOT edge device.
    /// </summary>
    public class OrgBrandingSyncMessage
    {
        /// <summary>
        /// Unique identifier for the Branding content file in Online Storage.
        /// </summary>
        public string Id { get; set; }
    }
}
