// ***********************************************************************
// <copyright file="ProfileFieldType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Profile Field Type
    /// </summary>
    public enum ProfileFieldType
    {
        /// <summary>
        /// Profile field type is string
        /// </summary>
        String = 0,

        /// <summary>
        /// Profile field type is dropdown
        /// </summary>
        Dropdown = 1,

        /// <summary>
        /// Profile field type is multi-select
        /// </summary>
        Multiselect = 2
    }
}