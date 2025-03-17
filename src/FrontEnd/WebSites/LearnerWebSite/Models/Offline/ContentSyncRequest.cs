// <copyright file="ContentSyncRequest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using Newtonsoft.Json;

    /// <summary>
    /// A request for Content Synchronization between Online instance and Edge instance
    /// </summary>
    public class ContentSyncRequest : ContentSyncMessage
    {
        /// <summary>
        /// Gets or sets the action type of the request
        /// </summary>
        [JsonProperty(PropertyName = "action", Required = Required.Always)]
        public ContentSyncActionType Action { get; set; }
    }
}