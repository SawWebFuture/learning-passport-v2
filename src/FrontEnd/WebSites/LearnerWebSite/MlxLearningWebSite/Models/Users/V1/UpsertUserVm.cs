// <copyright file="UpsertUserVm.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// List of users view model.
    /// </summary>
    public class UpsertUserVm
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Users"/> class.
        /// </summary>
        public UpsertUserVm()
        {
        }

        /// <summary>
        /// Gets or sets the list of users.
        /// </summary>
        [JsonProperty("Users")]
        public IList<UserVm> Users { get; set; }
    }
}
