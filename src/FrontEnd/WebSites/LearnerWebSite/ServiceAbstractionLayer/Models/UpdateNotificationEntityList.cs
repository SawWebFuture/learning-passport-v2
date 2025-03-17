// ***********************************************************************
// <copyright file="UpdateNotificationEntityList.cs" company="Microsoft Corporation">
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
    /// Module for notification entity list
    /// </summary>
    public class UpdateNotificationEntityList
    {
        /// <summary>
        /// Gets or sets the notification entity list
        /// </summary>
        public List<UpdateNotificationEntity> NotificationList { get; set; }
    }
}