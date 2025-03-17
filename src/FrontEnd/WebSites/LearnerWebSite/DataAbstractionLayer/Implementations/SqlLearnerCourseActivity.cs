// ***********************************************************************
// <copyright file="SqlLearnerCourseActivity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Security.Cryptography.Xml;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Class SQL Learner Course Activity
    /// </summary>
    public class SqlLearnerCourseActivity : SqlCommonTask, ILearnerCourseActivity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerCourseActivity"/> class.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearnerCourseActivity(int? connectionTimeout = null, MlxContainer context = null)
        {
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Get learner course activity.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <returns>LearnerCourseActivity object</returns>
        public LearnerCourseActivity GetLearnerCourseActivity(int userId, int courseId)
        {
            return this.DbContext.LearnerCourseActivity.Where(lca => lca.MLXUser.UserID == userId && lca.Course.CourseID == courseId).FirstOrDefault();
        }

        /// <summary>
        /// Gets the learner course certificate.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Learner Course Certificate</returns>
        public Task<LearnerCourseCertificate> GetLearnerCourseCertificateAsync(int userId, int courseId)
        {
            return this.DbContext.LearnerCourseActivity.Where(x => x.CourseID == courseId && x.UserID == userId)
                                                       .DefaultIfEmpty()
                                                       .Select(x => new LearnerCourseCertificate()
                                                       {
                                                           CourseCompletionStatus = x != null ? x.CompletionStatus : (byte)0,
                                                           LearnerCourseCertificateStatus = x != null ? x.CertificateStatus : (byte)0,
                                                           CertificateUrl = x != null ? x.CertificateUrl : null,
                                                           ExamScore = (x != null && x.ExamScore != null) ? (double)x.ExamScore : (double)0.0D,
                                                           ChangeDatetime = x != null ? x.ChangeDatetime : default(DateTime),
                                                       })
                                                       .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets all courseUsers to process certificates for
        /// </summary>
        /// <param name="limit">Limit</param>
        /// <returns>List of CourseUsers</returns>
        public async Task<List<CourseUsers>> GetAllCertificatesToProcessAsync(int limit)
        {
            var result = await this.DbContext.LearnerCourseActivity
                    .Where(lca => lca.CompletionStatus == (byte)CourseCompletionStatus.Completed
                            && (lca.CertificateStatus == (byte)CertificateGenerationStatus.Regenerate 
                            || (lca.CertificateUrl == null && lca.CertificateStatus != (byte)CertificateGenerationStatus.Generating)))
                    .Join(this.DbContext.Course, lca => lca.CourseID, c => c.CourseID, (lca, c) => new { lca, c })
                    .Where(x => x.c.CertificateStatus != (byte)CertificateStatus.NotApplicable)
                    .OrderByDescending(x => x.lca.ChangeDatetime)
                    .Take(limit)
                    .Select(x => x.lca)
                    .Join(this.DbContext.MLXUser, lca => lca.UserID, u => u.UserID, (lca, u) => new { lca.CourseID, u.UserID, u.EmailAddress })
                    .Select(lcau => new
                    {
                        CourseId = lcau.CourseID,
                        UserID = lcau.UserID,
                        EmailAddress = lcau.EmailAddress
                    })
                    .ToListAsync();

            return result.Select(c => new CourseUsers
            {
                CourseId = c.CourseId,
                MLXUser = new MLXUser()
                {
                    UserID = c.UserID,
                    EmailAddress = c.EmailAddress
                }
            }).ToList();
        }

        /// <summary>
        /// Update certificate URL.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="certificateUrl">Certificate URL</param>
        /// <param name="certificateStatus">Certificate Status</param>
        public void UpdateCertificate(int userId, int courseId, string certificateUrl, byte certificateStatus)
        {
            var learnerProgress = this.DbContext.LearnerCourseActivity.Where(lca => lca.MLXUser.UserID == userId && lca.Course.CourseID == courseId).FirstOrDefault();
            learnerProgress.CertificateUrl = certificateUrl;
            learnerProgress.CertificateStatus = certificateStatus;
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Update course completion status
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="completionStatus">Completion status</param>
        public void UpdateCourseCompletionStatus(int courseId, byte completionStatus)
        {
            this.DbContext.LearnerCourseActivity.Where(c => c.CourseID == courseId).ToList().ForEach(x => x.CompletionStatus = completionStatus);
        }

        /// <summary>
        /// Get list of course certificates a user has received.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of course certificates a user has received.</returns>
        public Task<List<CourseCertificateDTO>> GetAllCourseCertificatesAsync(int userId)
        {
            return this.DbContext.LearnerCourseActivity
                        .Where(lca => lca.UserID == userId && !string.IsNullOrEmpty(lca.CertificateUrl))
                        .Join(this.DbContext.Course.Where(c => c.CertificateStatus != 0), lca => lca.CourseID, c => c.CourseID, (lca, c) => new
                        {
                            lca.CourseID,
                            c.CourseName,
                            lca.CertificateUrl,
                            lca.CourseEndDatetime,
                            lca.CertificateStatus,
                        })
                        .Select(x => new CourseCertificateDTO()
                        {
                            CourseId = x.CourseID,
                            CourseName = x.CourseName,
                            Url = x.CertificateUrl,
                            GeneratedAt = x.CourseEndDatetime ?? DateTime.UtcNow,
                            CertificateStatus = x.CertificateStatus,
                        }).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> GetCourseCertificatesCountAsync(int userId)
        {
            return await this.DbContext.LearnerCourseActivity
                        .Where(lca => lca.UserID == userId && !string.IsNullOrEmpty(lca.CertificateUrl))
                        .CountAsync();
        }

        /// <inheritdoc/>
        public void MarkLearnerCertificatesDirty()
        {
            this.DbContext.spMarkLearnerCertificateDirty();
        }

        /// <inheritdoc/>
        public async Task MarkCourseCertificatesDirtyForUserAsync(int userId)
        {
            var learnerCourseActivities = await this.DbContext.LearnerCourseActivity.Where(lca => lca.UserID == userId).ToListAsync();
            learnerCourseActivities.ForEach(lca => lca.CertificateStatus = 1);
            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateCertificateStatusAsync(int userId, int courseId, byte certificateStatus)
        {
            var learnerProgress = this.DbContext.LearnerCourseActivity.Where(lca => lca.MLXUser.UserID == userId && lca.Course.CourseID == courseId).FirstOrDefault();
            learnerProgress.CertificateStatus = certificateStatus;
            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task MarkAllCertificatesInQueueBackToRegenerateAsync()
        {
            await this.DbContext.Database.ExecuteSqlCommandAsync("UPDATE MSLCatalog.LearnerCourseActivity SET CertificateStatus=1 WHERE CertificateStatus=2");
        }
    }
}