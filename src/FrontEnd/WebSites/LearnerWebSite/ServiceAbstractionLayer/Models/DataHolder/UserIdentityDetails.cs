// ****************************************************************************
// <copyright file="UserIdentityDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ****************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.ComponentModel.DataAnnotations;

    using Newtonsoft.Json;

    /// <summary>
    /// Model class for admin api to create new user in offline.
    /// </summary>
    public class UserIdentityDetails
    {
        /// <summary>
        /// Username for the user for 
        /// </summary>
        [Required]
        [JsonProperty("Username")]
        public string Username { get; set; }

        /// <summary>
        /// Updated password set by the admin.
        /// </summary>
        [DataType(DataType.Password)]
        [JsonProperty("Password")]
        public string Password { get; set; }
    }
}
