// ***********************************************************************
// <copyright file="UserContactDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using Newtonsoft.Json;

    /// <summary>
    /// Data holder class for user contacts.
    /// </summary>
    public class UserContactDataHolder
    {
        /// <summary>
        /// Gets or sets the current contact of user.
        /// </summary>
        [JsonProperty(PropertyName = "currentContact")]
        public string CurrentContact { get; set; }

        /// <summary>
        /// Gets or sets the contact which is supposed to replace the current contact of the user.
        /// </summary>
        [JsonProperty(PropertyName = "newContact")]
        public string NewContact { get; set; }
    }
}