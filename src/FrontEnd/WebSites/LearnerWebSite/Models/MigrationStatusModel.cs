//-------------------------------------------------------------------------------------
// <copyright file="MigrationStatusModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated migration status of learner assessment responses
    /// </summary>
    public class MigrationStatusModel
    {
        /// <summary>
        /// Gets or sets the total number of rows.
        /// </summary>
        /// <value>The total number of rows.</value>
        public int? TotalEntries { get; set; }

        /// <summary>
        /// Gets or sets the number of rows that were not migrated.
        /// </summary>
        /// <value>The number of rows that were not migrated.</value>
        public int? NotMigratedRowCount { get; set; }

        /// <summary>
        /// Gets or sets the number of rows that were successfully migrated.
        /// </summary>
        /// <value>The number of rows that were successfully migrated.</value>
        public int? SuccessfullyMigratedRowCount { get; set; }

        /// <summary>
        /// Gets or sets the number of rows whose migration failed in first run.
        /// </summary>
        /// <value>The number of rows whose migration failed in first run.</value>
        public int? FailureMigrationNoRetryRowCount { get; set; }

        /// <summary>
        /// Gets or sets the number of rows whose migration failed during retry.
        /// </summary>
        /// <value>The number of rows whose migration failed during retry.</value>
        public int? FailureMigrationWithRetryRowCount { get; set; }
    }
}