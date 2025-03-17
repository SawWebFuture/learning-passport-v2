// <copyright file="DataMigrationTaskType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Models.Enums
{
    /// <summary>
    /// Data migration task enumeration
    /// </summary>
    public enum DataMigrationTaskType
    {
        /// <summary>
        /// Migration task for copying admin and self enroll
        /// course user entries from CourseUsers table to
        /// UserCourseEnrollments table
        /// </summary>
        UserCourseEnrollmentMigration = 0,

        /// <summary>
        /// Migration task for rectifying CourseEndDatetime in LearnerCourseActivity as 
        /// maximum of CompletedDate column in LearnerModuleProgress table
        /// </summary>
        UserCourseCompletionDateMigration = 1,

        /// <summary>
        /// Migration task for converting all user contact to lower case
        /// </summary>
        UserContactCaseMigration = 2,

        /// <summary>
        /// Migration task for populating the default new column(ContentUuid) value
        /// </summary>
        OfflineContentUuidDataMigration = 3
    }
}
