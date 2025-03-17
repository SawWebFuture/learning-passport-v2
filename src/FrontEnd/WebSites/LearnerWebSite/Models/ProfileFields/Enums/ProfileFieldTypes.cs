// <copyright file="ProfileFieldTypes.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    /// <summary>
    /// Enumeration Profile Field Type
    /// </summary>
    public enum ProfileFieldTypes
    {
        /// <summary>
        /// Textfield type profile field.
        /// </summary>
        TextfieldType = 0,

        /// <summary>
        /// Dropdown type profile field.
        /// </summary>
        DropdownType = 1,

        /// <summary>
        /// Multiselect type profile field.
        /// </summary>
        MultiselectType = 2,

        /// <summary>
        /// Textfield unit.
        /// </summary>
        TextfieldUnit = 100,

        /// <summary>
        /// Dropdown unit.
        /// </summary>
        DropdownUnit = 101,

        /// <summary>
        /// Multiselect unit.
        /// </summary>
        MultiselectUnit = 102,
    }
}