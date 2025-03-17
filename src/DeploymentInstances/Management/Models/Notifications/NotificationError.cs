// ***********************************************************************
// <copyright file="NotificationError.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class NotificationError
    /// </summary>
    public class NotificationError : NotificationErrorDetails
    {
        /// <summary>
        /// Gets or sets the error details
        /// </summary>
        [JsonProperty("details")]
        public NotificationErrorDetails[] Details { get; set; }
    }
}
