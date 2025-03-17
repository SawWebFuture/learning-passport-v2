// ***********************************************************************
// <copyright file="ProductSummary.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Service entity representing a product
    /// </summary>
    public class ProductSummary
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has children.
        /// </summary>
        /// <value><c>true</c> if this instance has children; otherwise, <c>false</c>.</value>
        public bool HasChildren { get; set; }

        /// <summary>
        /// Gets or sets the state of the selection.
        /// </summary>
        /// <value>The state of the selection.</value>
        public int? SelectionState { get; set; }

        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>The children.</value>
        public IEnumerable<ProductSummary> Children { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [children populated].
        /// </summary>
        /// <value><c>null</c> if [children populated] contains no value, <c>true</c> if [children populated]; otherwise, <c>false</c>.</value>
        public bool? ChildrenPopulated { get; set; }

        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>The offer identifier.</value>
        public int? OfferId { get; set; }

        /// <summary>
        /// Gets or sets the percent modules complete.
        /// </summary>
        /// <value>The percent modules complete.</value>
        public int? PercentModulesComplete { get; set; }

        /// <summary>
        /// Gets or sets the time complete.
        /// </summary>
        /// <value>The time complete.</value>
        public int? TimeComplete { get; set; }

        /// <summary>
        /// Gets or sets the short description.
        /// </summary>
        /// <value>The short description.</value>
        public string ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the image URL.
        /// </summary>
        /// <value>The image URL.</value>
        public Uri ImageUrl { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>The score.</value>
        public string Score { get; set; }
    }
}