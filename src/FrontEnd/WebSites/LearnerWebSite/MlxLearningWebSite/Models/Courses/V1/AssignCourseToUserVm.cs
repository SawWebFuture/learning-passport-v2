// <copyright file="AssignCourseToUserVm.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// List of users view model.
    /// </summary>
    public class AssignCourseToUserVm
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssignCourseToUserVm"/> class.
        /// </summary>
        public AssignCourseToUserVm()
        {
        }

        /// <summary>
        /// Gets or sets the list of users.
        /// </summary>
        [JsonProperty("Users")]
        public IList<UserVm> Users { get; set; }
    }
}
