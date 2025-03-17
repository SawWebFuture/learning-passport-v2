// <copyright file="NotificationEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Information associated to a Notification.
    /// </summary>
    public class NotificationEntity
    {
        /// <summary>
        /// Gets or sets the Id for the notification
        /// </summary>
        public int NotificationId { get; set; }

        /// <summary>
        /// Gets or sets the Message for notification 
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the Organization for notification
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the Notification Details JSON
        /// </summary>
        public string DetailsJSON { get; set; }

        /// <summary>
        /// Gets or sets the Link for Actions
        /// </summary>
        public string ActionLink { get; set; }

        /// <summary>
        /// Gets or sets the Action enumerator
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the Entity enumerator
        /// </summary>
        public string Entity { get; set; }

        /// <summary>
        /// Gets or sets the Notification Type enumerator
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the Creation time
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// Gets or sets the User who created the notification
        /// </summary>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the Current status for the notification
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the User for the notification
        /// </summary>
        public int UserId { get; set; }
    }
}