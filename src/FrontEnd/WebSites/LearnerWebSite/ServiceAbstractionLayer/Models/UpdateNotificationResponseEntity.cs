// ***********************************************************************
// <copyright file="UpdateNotificationResponseEntity.cs" company="Microsoft Corporation">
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
    /// Model for update notification response
    /// </summary>
    public class UpdateNotificationResponseEntity
    {
        /// <summary>
        /// Gets or sets the Notification Id for the Notification
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Status for the Notification is success or failure
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// Gets or sets the Error Message for the notification update
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the Error Code for the notification
        /// </summary>
        public int ErrorCode { get; set; }
    }
}