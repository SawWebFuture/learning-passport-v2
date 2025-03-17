// ***********************************************************************
// <copyright file="LearnerAssessmentResponseMigrationStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration for Learner Assessment Migration Status
    /// </summary>
    public enum LearnerAssessmentResponseMigrationStatus
    {
        /// <summary>
        /// Row not migrated
        /// </summary>
        NotMigrated = 0,

        /// <summary>
        /// Row successfully migrated
        /// </summary>
        SuccessfullyMigrated = 1,

        /// <summary>
        /// Failure migrating the row in the first run
        /// </summary>
        FailedMigrationFirstRun = 2,

        /// <summary>
        /// Failure in migrating the row after retry
        /// </summary>
        FailedMigrationRetry = 3,
    }
}