// ***********************************************************************
// <copyright file="NotificationServiceResponseEntity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;

    /// <summary>
    /// Defines the <see cref="NotificationServiceResponseEntity" />
    /// </summary>
    public class NotificationServiceResponseEntity
    {
        /// <summary>
        /// Defines the Notifications
        /// </summary>
        public List<ServerNotificationEntity> Notifications;

        /// <summary>
        /// Defines the Error
        /// </summary>
        public string Error;

        /// <summary>
        /// Defines the NextPageEntity
        /// </summary>
        public PaginatedEntity NextPageEntity;
    }
}
