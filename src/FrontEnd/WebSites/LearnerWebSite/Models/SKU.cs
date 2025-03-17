//-------------------------------------------------------------------------------------
// <copyright file="SKU.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Database.
    /// </summary>
    public class SKU
    {
        /// <summary>
        /// Gets or sets the Database Name.
        /// </summary>
        /// <value>The Database Name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Database Tier.
        /// </summary>
        /// <value>The Database Tier.</value>
        public string Tier { get; set; }

        /// <summary>
        /// Gets or sets the Database Capacity.
        /// </summary>
        /// <value>The Database Capacity.</value>
        public int Capacity { get; set; }
    }
}