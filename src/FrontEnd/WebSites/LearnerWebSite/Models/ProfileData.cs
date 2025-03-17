//-------------------------------------------------------------------------------------
// <copyright file="ProfileData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Information associated to profile fields and corresponding user values.
    /// </summary>
    public class ProfileData
    {
        /// <summary>
        /// Gets or sets the profile data.
        /// </summary>
        /// <value>The profile data.</value>
        public List<UIProfileField> ProfileFields { get; set; }
    }
}