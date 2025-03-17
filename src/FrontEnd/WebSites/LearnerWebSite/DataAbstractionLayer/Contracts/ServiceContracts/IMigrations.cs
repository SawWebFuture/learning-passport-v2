// ***********************************************************************
// <copyright file="IMigrations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IMigrations
    /// </summary>
    public interface IMigrations
    {
        /// <summary>
        /// Migrate learner assessment responses.
        /// </summary>
        /// <param name="migrationStatusTuple">Migration status tuple</param>
        /// <returns>The tuple with relevant error codes.</returns>
        public Tuple<int, int> LearnerAssessmentResponsesMigration(Tuple<int, int, int> migrationStatusTuple);

        /// <summary>
        /// Get the migration status of different rows of data for learner assessment responses
        /// </summary>
        /// <returns>The migration status of different rows of data for learner assessment responses</returns>
        public Task<MigrationStatusModel> GetLearnerAssessmentResponseMigrationStatusAsync();

        /// <summary>
        /// Migrate all database URLs from absolute to relative
        /// </summary>
        /// <param name="oldContentEndpointPlaceholder">Content endpoint in old absolute URLs</param>
        /// <param name="newContentEndpointPlaceholder">New placeholder text to be used</param>
        void RelativeContentUrlMigration(string oldContentEndpointPlaceholder, string newContentEndpointPlaceholder);

        /// <summary>
        /// Migrate references of custom certificate template data into the course tables.
        /// </summary>
        /// <param name="templateId">The custom certificate template id.</param>
        void MigrateCourseCertificateTemplates(int templateId);

        /// <summary>
        /// Migrate super Administrator Bitmask, to set the bit for 8(Learning path Administrator).
        /// </summary>
        void MigrateSuperAdminBitmask();

        /// <summary>
        /// Migrate media lesson entries with new assets, locators, and content key policies.
        /// </summary>
        /// <param name="mediaCourseItem">Migrated media lesson metadata.</param>
        void MigrateAMSv3Lesson(MediaCourseItem mediaCourseItem);

        /// <summary>
        /// Update parent course id value to course id for parent courses.
        /// </summary>
        /// <param name="initialParentCourseId">Initial parent course id values that needs to be migrated.</param>
        void UpdateParentCourseIds(int initialParentCourseId);

        /// <summary>
        /// Update the scoring strategy with default value for certificate templates.
        /// </summary>
        void UpdateCertificateTemplates();

        /// <summary>
        /// Populate the lesson type and file extension column in the lesson table.
        /// </summary>
        public void PopulateLessonTypeAndExtension();

        /// <summary>
        /// Migrate learning paths for localization
        /// </summary>
        public void MigrateLearningPathData(IOrganizationConfig orgConfigDbAccessor);

        /// <summary>
        /// Migrates the category names for localization
        /// </summary>
        /// <param name="orgConfigDbAccessor">The org configuration database accessor.</param>
        public void MigrateCategoryNames(IOrganizationConfig orgConfigDbAccessor);

        /// <summary>
        /// Sanitize Groups and learning paths assigned to them.
        /// </summary>
        Task SanitizeGroupLearningPathOrganizationRelationshipAsync();

        /// <summary>
        /// Sanitize Groups and courses assigned to them.
        /// </summary>
        Task SanitizeGroupCourseOrganizationRelationshipAsync();

        /// <summary>
        /// Sanitize Learning paths and courses assigned to them.
        /// </summary>
        Task SanitizeLearningPathCourseOrganizationRelationshipAsync();

        /// <summary>
        /// Sanitize groups and users assigned to them.
        /// </summary>
        void SanitizeGroupUserOrganizationRelationship();

        /// <summary>
        /// Sanitize learning path and users assigned to them.
        /// </summary>
        void SanitizeLearningPathUserOrganizationRelationship();

        /// <summary>
        /// Sanitize course and users assigned to them.
        /// </summary>
        void SanitizeCourseUserOrganizationRelationship();

        /// <summary>
        /// Migrate custom profile fields to support nested fields
        /// </summary>           
        Task MigrateCustomProfileFieldOptionsOrValidationLogicAsync(IOrganizationConfigNew organizationConfigNewDataAccessor);

        /// <summary>
        /// Fix ValidationLogic data for custom textfield type profile fields
        /// </summary>        
        Task ValidationLogicDataFixAsync();

        /// <summary>
        /// Migrate to new URLs of MS Learn in the courses table.
        /// </summary>
        Task MigrateMSLearnCourseURLsAsync();

        /// <summary>
        /// Migrate CourseUsers entries corresponding to admin and self enrollments
        /// to the UserCourseEnrollments table and mark the processed CourseUsers entries
        /// as migrated.
        /// The underlying data operations (stored procedure) will return
        ///     1. 1 if the number of CourseUsers entries to be processed are > 0 for the current iteration
        ///     2. -1 if the stored procedure encountered any error during processing of the batch
        ///     3. 0 if all entries in CourseUsers have been processed for migration
        /// </summary>
        /// <param name="offset">The offset for the next batch of user identifiers</param>
        /// <param name="batchSize">The batch size in which to fetch the CourseUsers entries</param>
        Task<int> MigrateCourseUserEntriesAsync(int offset, int batchSize);

        /// <summary>
        /// Rectify CourseEndDatetime in LearnerCourseActivity table as 
        /// maximum of CompletedDate column in LearnerModuleProgress table.
        /// The underlying data operations (stored procedure) will return
        ///     1. 1 if the number of CourseUsers entries to be processed are > 0 for the current iteration
        ///     2. -1 if the stored procedure encountered any error during processing of the batch
        ///     3. 0 if all entries in CourseUsers have been processed for migration
        /// </summary>
        /// <param name="offset">Last processed entity Id.</param>
        /// <param name="batchSize">The batch size in which to fetch the LearnerCourseActivity entries</param>        
        Task<int> MigrateCourseCompletionDateAsync(int offset, int batchSize);

        /// <summary>
        /// Created a new column in OfflineContent table ContentUuid
        /// For populating the ContentUuid column values
        /// </summary>
        /// <returns>Task</returns>
        Task<int> MigrateOfflineContentUuidAsync();

        /// <summary>
        /// Convert the user contact to lower case
        /// </summary>
        /// <param name="offset">Last processed entity Id.</param>
        /// <param name="batchSize">The batch size in which to fetch the MlxUser entries</param>        
        Task<int> MigrateUserContactCaseAsync(int offset, int batchSize);
    }
}
