// ***********************************************************************
// <copyright file="UpdateNotificationStatusResponseEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Response entity for the Update Notification Status Service Response
    /// </summary>
    public class UpdateNotificationStatusResponseEntity
    {
        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful or failed
        /// </summary>
        public bool UpdateStatus { get; set; }

        /// <summary>
        /// Gets or sets the error if occurred
        /// </summary>
        public string Error { get; set; }
    }
}