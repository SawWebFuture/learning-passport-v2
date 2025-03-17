// <copyright file="NotificationResponseEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Notifications Response Entity contains the response template for the APIs and Services
    /// </summary>
    public class NotificationResponseEntity
    {
        /// <summary>
        /// Gets or sets the notifications for the response
        /// </summary>
        public IEnumerable<NotificationEntity> Notifications { get; set; }

        /// <summary>
        /// Gets or sets the next page link for the notifications
        /// </summary>
        public PaginationEntity NextPageEntity { get; set; }

        /// <summary>
        /// Gets or sets the total number of unread notification
        /// </summary>
        public int TotalUnreadNotifications { get; set; }

        /// <summary>
        /// Gets or sets the error
        /// </summary>
        public string Error { get; set; }
    }
}