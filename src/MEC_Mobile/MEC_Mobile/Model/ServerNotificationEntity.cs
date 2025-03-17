// ***********************************************************************
// <copyright file="ServerNotificationEntity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Defines the <see cref="ServerNotificationEntity" />
    /// </summary>
    public class ServerNotificationEntity
    {
        /// <summary>
        /// Gets or sets the NotificationId
        /// </summary>
        public int NotificationId { get; set; }

        /// <summary>
        /// Gets or sets the Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the DetailsJSON
        /// </summary>
        public string DetailsJSON { get; set; }

        /// <summary>
        /// Gets or sets the ActionLink
        /// </summary>
        public string ActionLink { get; set; }

        /// <summary>
        /// Gets or sets the Action
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the Entity
        /// </summary>
        public string Entity { get; set; }

        /// <summary>
        /// Gets or sets the Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the CreateDateTime
        /// </summary>
        public string CreateDateTime { get; set; }

        /// <summary>
        /// Gets or sets the CreatedBy
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the UserId
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The Equals
        /// </summary>
        /// <param name="notification">The notification<see cref="Notification"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Equals(Notification notification)
        {
            try
            {
                if (this.NotificationId == notification.NotificationId
                && ConversionHelper.ConvertValue<int>(Enum.Parse(typeof(EnumHelper.Action), this.Action)) == notification.Action
                && ConversionHelper.ConvertValue<int>(Enum.Parse(typeof(EnumHelper.Entity), this.Entity)) == notification.Entity
                && ConversionHelper.ConvertValue<int>(Enum.Parse(typeof(EnumHelper.NotificationType), this.Type)) == notification.Type
                && ConversionHelper.ConvertValue<int>(Enum.Parse(typeof(EnumHelper.NotificationStatus), this.Status)) == notification.Status
                && this.ActionLink.Equals(notification.ActionLink)
                && this.CreatedBy == notification.CreatedBy
                && (!string.IsNullOrWhiteSpace(this.DetailsJSON) && this.DetailsJSON.Equals(notification.DetailsJSON))
                && !string.IsNullOrWhiteSpace(this.Message) && this.Message.Equals(notification.Message)
                && this.NotificationId == notification.NotificationId
                && this.OrganizationId == notification.OrganizationId
                && this.UserId == notification.UserId)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
