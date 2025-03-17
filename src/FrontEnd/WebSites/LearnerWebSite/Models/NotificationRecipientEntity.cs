// ***********************************************************************
// <copyright file="NotificationRecipientEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of INotification</summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The Notification Recipient Entity.
    /// </summary>
    public class NotificationRecipientEntity
    {
        /// <summary>
        /// Gets or sets the Notification Id.
        /// </summary>
        public int NotificationId { get; set; }

        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the Status.
        /// </summary>
        public byte Status { get; set; }

        /// <summary>
        /// Gets or sets the Create Date Time.
        /// </summary>
        public System.DateTime CreateDateTime { get; set; }
    }
}
