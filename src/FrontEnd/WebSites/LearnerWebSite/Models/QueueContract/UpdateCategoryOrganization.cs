// <copyright file="UpdateCategoryOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// UpdateCategoryOrganization event model.
    /// </summary>
    public class UpdateCategoryOrganization
    {
        /// <summary>
        /// Gets or sets the CategoryId.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the ToOrgId.
        /// </summary>
        public int ToOrgId { get; set; }

        /// <summary>
        /// Gets or sets the FromOrgId.
        /// </summary>
        public int FromOrgId { get; set; }

        /// <summary>
        /// Gets or sets the ByUserId.
        /// </summary>
        public int ByUserId { get; set; }
    }
}
