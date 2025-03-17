// ***********************************************************************
// <copyright file="ContactsDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Data holder class for user contacts.
    /// </summary>
    public class ContactsDataHolder
    {
        /// <summary>
        /// Gets or sets contacts of the administrators
        /// </summary>
        [Required]
        public List<string> Contacts { get; set; }
    }
}
