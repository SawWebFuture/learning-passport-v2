//-------------------------------------------------------------------------------------
// <copyright file="CsvDataModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// CSV Data Model
    /// </summary>
    public class CsvDataModel
    {
        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        public string Header { get; set; }

        /// <summary>
        /// Gets or sets the items.
        /// </summary>
        /// <value>
        /// The items.
        /// </value>
        public List<string> Items { get; set; }
    }

    /// <summary>
    /// CSV items by column model
    /// </summary>
    public class CsvItemsByColumnsModel
    {
        /// <summary>
        /// Gets or sets the name of the column.
        /// </summary>
        /// <value>
        /// The name of the column.
        /// </value>
        public List<string> ColumnName { get; set; }

        /// <summary>
        /// Gets or sets the items by columns.
        /// </summary>
        /// <value>
        /// The items by columns.
        /// </value>
        public List<string[]> ItemsByColumns { get; set; }
    }
}