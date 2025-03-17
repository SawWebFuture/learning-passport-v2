//-------------------------------------------------------------------------------------
// <copyright file="RestrictCourseInGroupMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Restrict courses in Group Queue Message model
    /// </summary>
    public class RestrictCourseInGroupMessage
    {
        /// <summary>
        /// Gets or sets the admin user Id.
        /// </summary>
        public int AdminUserId { get; set; }
    }
}
