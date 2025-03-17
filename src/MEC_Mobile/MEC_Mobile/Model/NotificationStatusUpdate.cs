// ***********************************************************************
// <copyright file="NotificationStatusUpdate.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="NotificationStatusUpdate" />
    /// </summary>
    public class NotificationStatusUpdate
    {
        /// <summary>
        /// Gets or sets the local identifier for notification
        /// </summary>
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the notification
        /// </summary>
        public int NotificationId { get; set; }

        /// <summary>
        /// Gets or sets the notification status
        /// </summary>
        public NotificationStatus Status { get; set; }
    }
}
