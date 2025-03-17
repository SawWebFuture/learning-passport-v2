// <copyright file="UpdateNotificationEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Model for Update Notification API Body
    /// </summary>
    public class UpdateNotificationEntity
    {
        /// <summary>
        /// Gets or sets the Notification Id for the Notification
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Status for the Notification
        /// </summary>
        public string Status { get; set; }
    }
}