//-------------------------------------------------------------------------------------
// <copyright file="CsvUserData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to user in the imported CSV.
    /// </summary>
    public class CsvUserData : CsvUserParsing
    {
        /// <summary>
        /// Gets or sets the Custom Profile Fields string.
        /// </summary>
        /// <value>The Custom Profile Fields string.</value>
        public string CustomProfileFields { get; set; }
    }
}