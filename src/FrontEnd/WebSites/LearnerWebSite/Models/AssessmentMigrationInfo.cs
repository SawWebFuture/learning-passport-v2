// ***********************************************************************
// <copyright file="AssessmentMigrationInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Users list model.
    /// </summary>
    public class AssessmentMigrationInfo
    {
        /// <summary>
        /// True, if database should be upscaled before triggering migration, false otherwise.
        /// </summary>
        /// <value>
        /// Whether database should be upscaled or not before triggering migration.
        /// </value>
        public bool IsUpgradeDatabase { get; set; }
    }
}