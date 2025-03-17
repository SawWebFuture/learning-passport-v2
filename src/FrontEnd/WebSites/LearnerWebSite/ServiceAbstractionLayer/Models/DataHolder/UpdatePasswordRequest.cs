// ****************************************************************************
// <copyright file="UpdatePasswordRequest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ****************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.ComponentModel.DataAnnotations;

    using Newtonsoft.Json;

    /// <summary>
    /// Model class for set password api to be invoked by admin.
    /// </summary>
    public class UpdatePasswordRequest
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
        [Required]
        [DataType(DataType.Password)]
        [JsonProperty("NewPassword")]
        public string NewPassword { get; set; }
    }
}
