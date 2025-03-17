// <copyright file="ContentSyncMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using Newtonsoft.Json;

    /// <summary>
    /// An acknowledgement for Content Synchronization between Online instance and Edge instance.
    /// </summary>
    public class ContentSyncMessage
    {
        /// <summary>
        /// Gets or sets the identifier of the request
        /// </summary>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the body of the request
        /// </summary>
        [JsonProperty(PropertyName = "body")]
        public string Body { get; set; }
    }
}