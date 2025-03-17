// ***********************************************************************
// <copyright file="Notification.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using Management.Notifications;

    /// <summary>
    /// Class Notification
    /// </summary>
    public class Notification
    {
        /// <summary>
        /// Gets or sets the Notification type
        /// </summary>
        public NotificationType Type { get; set; }

        /// <summary>
        /// Gets or sets the notification body
        /// </summary>
        public string Body { get; set; }
    }
}
