// ***********************************************************************
// <copyright file="DeploymentServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class containing implementations for <see cref="IDeploymentServiceInternal"/> methods.
    /// </summary>
    public class DeploymentServiceInternal : IDeploymentServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DeploymentServiceInternal> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentServiceInternal"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public DeploymentServiceInternal(ILogger<DeploymentServiceInternal> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public async Task<DeploymentInfo> GetDeploymentInfoAsync()
        {
            VersionModel versionModel = await this.dataAccessFactory.GetGlobalConfigInstance().GetVersionAsync();
            return new DeploymentInfo
            {
                PackageVersion = versionModel.Version,
                ServiceUpdateDate = versionModel.AppVersion,
                DatabaseUpdateDate = versionModel.DatabaseVersion,
                DatabaseBuildDate = versionModel.DatabaseBuildDate,
                PackageBuildDate = versionModel.PackageBuildDate
            };
        }

        /// <inheritdoc/>
        public async Task<DeploymentInfo> GetDeploymentInfoV2Async()
        {
            VersionModel versionModel = await this.dataAccessFactory.GetGlobalConfigInstance().GetVersionAsync();
            List<PendingMigrations> allMigrations = await dataAccessFactory.GetPendingMigrationsInstance().ListAsync();
            
            string version = Assembly.GetExecutingAssembly()?.GetName().Version.ToString();
            int lastPeriodIndex = version.LastIndexOf('.');
            string applicationVersion = version.Substring(0, lastPeriodIndex);

            return new DeploymentInfo
            {
                ApplicationVersion = applicationVersion,
                ApplicationBuildDetails = Assembly.GetExecutingAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
                DataMigrationVersion = versionModel.Version,
                ServiceUpdateDate = versionModel.AppVersion,
                PendingMigrationIDs = allMigrations.Where(p => p.JobStatus == 0).Select(p => p.PendingMigrationId).ToList(),
                CompletedMigrationIDs = allMigrations.Where(p => p.JobStatus == 1).Select(p => p.PendingMigrationId).ToList(),
                DatabaseUpdateDate = versionModel.DatabaseVersion
            };
        }

        /// <summary>
        /// Get information on various related entities, where there's a mismatch in organization ID.
        /// </summary>
        public async Task<OrganizationMismatchInfo> GetOrganizationMismatchInfoAsync()
        {
            ILearningPathGroup lpGroupDao = this.dataAccessFactory.GetLearningPathGroupInstance(this.dataAccessFactory, Constants.DbConnectionTimeoutForAsync);
            ILearningPathCourse lpCourseDao = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory, Constants.DbConnectionTimeoutForAsync);
            ILearningPathUser lpUserDao = this.dataAccessFactory.GetLearningPathUserInstance(Constants.DbConnectionTimeoutForAsync);
            ICourseUser courseUserDao = this.dataAccessFactory.GetCourseUserInstance(Constants.DbConnectionTimeoutForAsync);
            IGroup groupDao = this.dataAccessFactory.GetGroupInstance(Constants.DbConnectionTimeoutForAsync);

            return new OrganizationMismatchInfo()
            {
                GroupLearningPathOrgMismatchCount = await lpGroupDao.GetGroupLearningPathOrgMismatchCountAsync(),
                GroupCourseOrgMismatchCount = await groupDao.GetGroupCourseOrgMismatchCountAsync(),
                GroupUserOrgMismatchCount = await groupDao.GetGroupUserOrgMismatchCountAsync(),
                LearningPathCourseOrgMismatchCount = await lpCourseDao.GetLearningPathCourseOrgMismatchCountAsync(),
                LearningPathUserOrgMismatchCount = await lpUserDao.GetLearningPathUserOrgMismatchCountAsync(),
                CourseUserOrgMismatchCount = await courseUserDao.GetCourseUserOrgMismatchCountAsync()
            };
        }

        /// <summary>
        /// Remove relationship between course, learning path, group and users, 
        /// where there's a mismatch in organization ID and the organization is not default organization.
        /// Sanitization will be done in the following order:
        /// 1. Groups and learning paths assigned to them.
        /// 2. Groups and courses assigned to them.
        /// 3. Learning paths and courses assigned to them.
        /// 4. Groups and user assigned to them.
        /// 5. Learning paths and users assigned to them.
        /// 6. Courses and users assigned to them.
        /// </summary>
        public async Task SanitizeOrganizationRelationshipAsync() 
        {
            if (ConfigHelper.IsMultiOrgDeployment)
            {
                var watch = new Stopwatch();
                watch.Start();

                OrganizationMismatchInfo orgMismatchInfo = await this.GetOrganizationMismatchInfoAsync();

                logger.LogInformation("Stopwatch time after retrieving current Org mismatch information : " + watch.ElapsedMilliseconds);
                //// Note: For the first 3 sanitization operations, there are already few available utility methods, which does that and 
                //// percolate downwards in asynchronous manner. 
                //// As the downward processes are also being taken care in the next 3 sanitize operations, we won't need the downstream processing available 
                //// in the existing code for the first 3 operations.

                // Sanitize Groups and learning paths assigned to them
                if (orgMismatchInfo.GroupLearningPathOrgMismatchCount > 0)
                {
                    await this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeGroupLearningPathOrganizationRelationshipAsync();
                }

                logger.LogInformation("Stopwatch time after sanitizing groups and learning path relationship : " + watch.ElapsedMilliseconds);

                // Sanitize Groups and courses assigned to them
                if (orgMismatchInfo.GroupCourseOrgMismatchCount > 0)
                {
                    await this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeGroupCourseOrganizationRelationshipAsync();
                }

                logger.LogInformation("Stopwatch time after sanitizing groups and course relationship : " + watch.ElapsedMilliseconds);

                // Sanitize learning paths and courses assigned to them
                if (orgMismatchInfo.LearningPathCourseOrgMismatchCount > 0)
                {
                    await this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeLearningPathCourseOrganizationRelationshipAsync();
                }

                logger.LogInformation("Stopwatch time after sanitizing courses and learning path relationship : " + watch.ElapsedMilliseconds);

                // Sanitize Groups and users assigned to them
                if (orgMismatchInfo.GroupUserOrgMismatchCount > 0)
                {
                    this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeGroupUserOrganizationRelationship();
                }

                logger.LogInformation("Stopwatch time after sanitizing groups and users relationship : " + watch.ElapsedMilliseconds);

                // Sanitize learning paths and users assigned to them
                if (orgMismatchInfo.LearningPathUserOrgMismatchCount > 0)
                {
                    this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeLearningPathUserOrganizationRelationship();
                }

                logger.LogInformation("Stopwatch time after sanitizing users and learning path relationship : " + watch.ElapsedMilliseconds);

                // Sanitize courses and users assigned to them
                if (orgMismatchInfo.CourseUserOrgMismatchCount > 0)
                {
                    this.dataAccessFactory.GetMigrationsInstance(Constants.DbConnectionTimeoutForAsync).SanitizeCourseUserOrganizationRelationship();
                }

                watch.Stop();
                logger.LogInformation("Stopwatch time after sanitizing courses and users relationship : " + watch.ElapsedMilliseconds);
            }
        }
    }
}


