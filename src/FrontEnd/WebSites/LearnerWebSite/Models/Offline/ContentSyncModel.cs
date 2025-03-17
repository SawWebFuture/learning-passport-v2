// <copyright file="ContentSyncModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model for Content Synchronization between Online instance and Edge instance
    /// </summary>
    public class ContentSyncModel
    {
        /// <summary>
        /// Gets or sets the container SAS URL from where content will be downloaded
        /// </summary>
        [JsonProperty(PropertyName = "containerSasUrl")]
        public string ContainerSasUrl { get; set; }

        /// <summary>
        /// Gets or sets the list of content sync requests
        /// </summary>
        [JsonProperty(PropertyName = "requests")]
        public List<ContentSyncRequest> Requests { get; set; }

        /// <summary>
        /// Gets or sets the list of content sync acknowledgements
        /// </summary>
        [JsonProperty(PropertyName = "acknowledgements")]
        public List<ContentSyncMessage> Acknowledgements { get; set; }

        /// <summary>
        /// Gets or sets the space related details 
        /// </summary>
        [JsonProperty(PropertyName = "space")]
        public EdgeDeviceInfoModel SpaceInfo { get; set; }
    }
}