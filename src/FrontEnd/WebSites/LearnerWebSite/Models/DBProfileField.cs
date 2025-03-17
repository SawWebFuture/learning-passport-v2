// ***********************************************************************
// <copyright file="DBProfileField.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Class DBProfileField
    /// </summary>
    public class DBProfileField : CommonProfileField
    {
        /// <summary>
        /// Gets or sets the Type
        /// </summary>
        public ProfileFieldType Type { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is hidden
        /// </summary>
        [DefaultValue(false)]
        public bool Hidden { get; set; }
    }
}