// ***********************************************************************
// <copyright file="GroupAnnouncementResponse.cs" company="Microsoft Corporation">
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
    /// Response entity for Group Announcement
    /// </summary>
    public class GroupAnnouncementResponse
    {
        /// <summary>
        /// Gets or sets the Error part of the response
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the update operation was successful or not
        /// </summary>
        public bool Status { get; set; }
    }
}