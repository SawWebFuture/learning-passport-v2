//-------------------------------------------------------------------------------------
// <copyright file="UserUploadData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Information associated to users in the uploaded json.
    /// </summary>
    public class UserUploadData
    {
        /// <summary>
        /// Gets or sets List of users.
        /// </summary>
        [JsonProperty("users")]
        public List<UserData> Users { get; set; }
    }
}
