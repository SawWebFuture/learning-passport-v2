// ***********************************************************************
// <copyright file="NotificationErrorDetails.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class NotificationErrorDetails
    /// </summary>
    public class NotificationErrorDetails
    {
        /// <summary>
        /// Gets or sets the Error Code
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the error message
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
