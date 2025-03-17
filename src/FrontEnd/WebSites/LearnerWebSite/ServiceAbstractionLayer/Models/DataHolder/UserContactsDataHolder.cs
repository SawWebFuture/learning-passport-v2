// ***********************************************************************
// <copyright file="UserContactsDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Data holder class for user contacts.
    /// </summary>
    public class UserContactsDataHolder
    {
        /// <summary>
        /// Gets or sets the list of user contacts.
        /// </summary>
        [JsonPropertyName("userContacts")]
        public List<string> UserContacts { get; set; }
    }
}