// ***********************************************************************
// <copyright file="SqlLearningPathUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Class SQL Learning path User.
    /// </summary>
    public class SqlLearningPathUser : SqlCommonTask, ILearningPathUser
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearningPathUser"/> class.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearningPathUser(int? connectionTimeout = null, MlxContainer context = null)
        {
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Adds list of users to a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userContacts">List of user contacts.</param>
        public void AddLearningPathUsers(int learningPathId, List<string> userContacts)
        {
            foreach (string userContact in userContacts)
            {
                int userId = this.DbContext.MLXUser
                                    .Where(u => u.EmailAddress == userContact)
                                    .Select(u => u.UserID)
                                    .FirstOrDefault();

                if (!this.DbContext.LearningPathUserActivity.Any(lpu => lpu.LearningPathID == learningPathId && lpu.UserID == userId))
                {
                    this.DbContext.LearningPathUserActivity.Add(new LearningPathUserActivity
                    {
                        LearningPathID = learningPathId,
                        UserID = userId,
                        CreateDatetime = DateTime.UtcNow,
                        ChangeDatetime = DateTime.UtcNow,
                    });
                }
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Adds list of users to a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userIds">List of user ids.</param>
        public void AssignLearningPathToUsers(int learningPathId, List<int> userIds)
        {
            foreach (int userId in userIds)
            {
                if (!this.DbContext.LearningPathUserActivity.Any(lpu => lpu.LearningPathID == learningPathId && lpu.UserID == userId))
                {
                    this.DbContext.LearningPathUserActivity.Add(new LearningPathUserActivity
                    {
                        LearningPathID = learningPathId,
                        UserID = userId,
                        CreateDatetime = DateTime.UtcNow,
                        ChangeDatetime = DateTime.UtcNow,
                    });
                }
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Get number of users in the learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <returns>Number of users in the learning path.</returns>
        public int GetUsersCountInLearningPath(int learningPathId)
        {
            return this.DbContext.LearningPathUserActivity.Count(lpu => lpu.LearningPathID == learningPathId);
        }

        /// <summary>
        /// Get paginated list of users in the learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="offset">Number of items to skip in the result set.</param>
        /// <param name="pageSize">Number of users to be fetched.</param>
        /// <returns>Paginated list of users in the learning path.</returns>
        public IEnumerable<User> GetLearningPathUsers(int learningPathId, int offset, int pageSize)
        {
            return this.DbContext.spGetLearningPathUsers(learningPathId, pageSize, offset).Select(r => new User
            {
                Id = r.UserId,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Name = (r.FirstName ?? string.Empty) + " " + (r.LastName ?? string.Empty),
                EmailAddress = r.EmailAddress,
                CreatedDateTime = r.CreateDatetime,
            });
        }

        /// <summary>
        /// Search users matching with the search term from the list of users enrolled in a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <param name="skip">Initial Offset in the list.</param>
        /// <param name="pageSize">Number of users to be fetched.</param>
        /// <returns>Paginated list of users in the learning path.</returns>
        /// <returns>List of users matching with the search term from the list of users enrolled in a learning path.</returns>
        public IEnumerable<User> SearchLearningPathUsers(int learningPathId, string searchTerm, int skip, int pageSize)
        {
            return this.DbContext.LearningPathUserActivity
                        .Where(lpu => lpu.LearningPathID == learningPathId)
                        .Join(this.DbContext.MLXUser, lpu => lpu.UserID, u => u.UserID, (lpu, u) => new { lpu, u })
                        .Where(x => (x.u.FirstName.Contains(searchTerm)
                        || x.u.LastName.Contains(searchTerm) || x.u.EmailAddress.Contains(searchTerm)
                        || (!string.IsNullOrEmpty(x.u.FirstName) && !string.IsNullOrEmpty(x.u.LastName) && (x.u.FirstName + " " + x.u.LastName).Contains(searchTerm))))
                        .Select(x => new User
                        {
                            Id = x.u.UserID,
                            FirstName = x.u.FirstName,
                            LastName = x.u.LastName,
                            Name = (x.u.FirstName ?? string.Empty) + " " + (x.u.LastName ?? string.Empty),
                            EmailAddress = x.u.EmailAddress,
                            CreatedDateTime = x.lpu.CreateDatetime,
                        }).OrderBy(x => (x.FirstName + x.LastName));
        }

        /// <summary>
        /// Remove list of users from a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="userIds">List of user identifiers.</param>
        public void RemoveLearningPathUsers(int learningPathId, List<int> userIds)
        {
            var userEntries = this.DbContext.LearningPathUserActivity
                                  .Where(lpua => lpua.LearningPathID == learningPathId && userIds.Contains(lpua.UserID));
            this.DbContext.LearningPathUserActivity.RemoveRange(userEntries.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Remove user from learning paths.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <param name="learningPathIds">Hashset of learning path identifiers.</param>
        public void RemoveLearningPathsUser(int userId, HashSet<int> learningPathIds)
        {
            var learningPathEntries = this.DbContext.LearningPathUserActivity
                                  .Where(lpua => lpua.UserID == userId && learningPathIds.Contains(lpua.LearningPathID));
            this.DbContext.LearningPathUserActivity.RemoveRange(learningPathEntries.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Adds course-user mapping for existing Learning path users.
        /// </summary>
        /// <param name="currentUserId">Current user identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="courseIdsToBeAdded">List of course identifiers, for which the course mapping needs to be added.</param>
        public void AddCourseMappingForLearningPathUsers(int currentUserId, int learningPathId, int orgId, List<int> courseIdsToBeAdded)
        {
            this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;
            this.DbContext.spAddCourseUserForLearningPath(currentUserId, string.Join(",", courseIdsToBeAdded), learningPathId, orgId);
        }

        /// <summary>
        /// Gets the learning path user certificate.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <returns>Learning path user Certificate</returns>
        public Task<LearningPathUserCertificate> GetLearningPathUserCertificateAsync(int userId, int learningPathId)
        {
            return this.DbContext.LearningPathUserActivity.Where(x => x.LearningPathID == learningPathId && x.UserID == userId)
                                                       .DefaultIfEmpty()
                                                       .Select(x => new LearningPathUserCertificate()
                                                       {
                                                           LearningPathCompletionStatus = x != null ? x.CompletionStatus : (byte)0,
                                                           LearningPathUserCertificateStatus = x != null ? x.CertificateStatus : (byte)0,
                                                           CertificateUrl = x != null ? x.CertificateUrl : null,
                                                           ChangeDatetime = x != null ? x.ChangeDatetime : default(DateTime),
                                                       })
                                                       .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets all LearningPath Users to process certificates for
        /// </summary>
        /// <param name="limit">Limit</param>
        /// <returns>List of LearningPathUserActivity</returns>
        public async Task<List<LearningPathUserActivity>> GetAllCertificatesToProcessAsync(int limit)
        {
            var result = await this.DbContext.LearningPathUserActivity
                    .Where(lpua => lpua.CompletionStatus == (byte)LearningPathCompletionStatus.Completed
                            && (lpua.CertificateStatus == (byte)CertificateGenerationStatus.Regenerate 
                            || (lpua.CertificateUrl == null && lpua.CertificateStatus != (byte)CertificateGenerationStatus.Generating)))
                    .Join(this.DbContext.LearningPath, lpua => lpua.LearningPathID, l => l.LearningPathID, (lpua, l) => new { lpua, l })
                    .Where(x => x.l.CertificateStatus != (byte)CertificateStatus.NotApplicable)
                    .OrderByDescending(x => x.lpua.ChangeDatetime)
                    .Take(limit)
                    .Select(x => x.lpua)
                    .Join(this.DbContext.MLXUser, lpua => lpua.UserID, u => u.UserID, (lpua, u) => new { lpua.LearningPathID, u.UserID, u.EmailAddress })
                    .Select(lpua => new
                    {
                        LearningPathID = lpua.LearningPathID,
                        UserID = lpua.UserID,
                        EmailAddress = lpua.EmailAddress
                    })
                    .ToListAsync();

            return result.Select(x => new LearningPathUserActivity()
            {
                LearningPathID = x.LearningPathID,
                MLXUser = new MLXUser()
                {
                    UserID = x.UserID,
                    EmailAddress = x.EmailAddress
                }
            }).ToList();
        }

        /// <summary>
        /// Gets the learning path user activity
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>LearningPathUserActivity object</returns>
        public Task<LearningPathUserActivity> GetLearningPathUserActivityAsync(int userId, int learningPathId)
        {
            return this.DbContext.LearningPathUserActivity.Where(lpua => lpua.LearningPathID == learningPathId && lpua.UserID == userId).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Update certificate URL.
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="certificateUrl">Certificate URL</param>
        /// <param name="certificateStatus">Certificate Status</param>
        public Task UpdateCertificateAsync(int userId, int learningPathId, string certificateUrl, byte certificateStatus)
        {
            return this.DbContext.Database.ExecuteSqlCommandAsync(
                string.Concat(
                    "UPDATE [MSLCatalog].[LearningPathUserActivity] ",
                    "SET CertificateUrl = @certificateUrl, CertificateStatus = @certificateStatus ",
                    "WHERE LearningPathID = @learningPathId AND UserID = @userId"),
                new SqlParameter("@certificateUrl", certificateUrl),
                new SqlParameter("@certificateStatus", certificateStatus),
                new SqlParameter("@learningPathId", learningPathId),
                new SqlParameter("@userId", userId));
        }

        /// <inheritdoc/>
        public async Task UpdateCertificateStatusAsync(int userId, int learningPathId, byte certificateStatus)
        {
            var learnerProgress = this.DbContext.LearningPathUserActivity.Where(lpua => lpua.UserID == userId && lpua.LearningPathID == learningPathId).FirstOrDefault();
            learnerProgress.CertificateStatus = certificateStatus;
            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Get list of learning path identifiers in which a user is enrolled.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of learning path identifiers in which a user is enrolled.</returns>
        public IEnumerable<int> GetUserLearningPaths(int userId)
        {
            return this.DbContext.LearningPathUserActivity
                       .Where(x => x.UserID == userId)
                       .Select(x => x.LearningPathID)
                       .Distinct();
        }

        /// <summary>
        /// Get list of learning path certificates a user has received.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of learning path certificates a user has received.</returns>
        public Task<List<LearningPathCertificateLocalizedDTO>> GetAllLearningPathCertificatesAsync(int userId)
        {
            return this.DbContext.LearningPathUserActivity
                        .Where(lpua => lpua.UserID == userId && !string.IsNullOrEmpty(lpua.CertificateUrl))
                        .Join(this.DbContext.LearningPath.Where(lp => lp.CertificateStatus != 0), lpua => lpua.LearningPathID, lp => lp.LearningPathID, (lpua, lp) => new 
                        { 
                            lpua.LearningPathID, 
                            lp.Name, 
                            lp.LocalizedNames,
                            lp.DefaultLanguageCode,
                            lpua.CertificateUrl, 
                            lpua.ChangeDatetime,
                            lpua.CertificateStatus,
                        })
                        .Select(x => new LearningPathCertificateLocalizedDTO()
                        {
                            LearningPathId = x.LearningPathID,
                            LearningPathName = x.Name,
                            LocalizedLearningPathNames = x.LocalizedNames,
                            LearningPathDefaultLanguageCode = x.DefaultLanguageCode,
                            Url = x.CertificateUrl,
                            GeneratedAt = x.ChangeDatetime,
                            CertificateStatus = x.CertificateStatus
                        }).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> GetLearningPathCertificatesCountAsync(int userId)
        {
            return await this.DbContext.LearningPathUserActivity
                        .Where(lpua => lpua.UserID == userId && !string.IsNullOrEmpty(lpua.CertificateUrl))
                        .CountAsync();
        }

        /// <summary>
        /// Get number of instances, where Learning Path and user's organization do not match and 
        /// the learning path is not in default Organization
        /// </summary>
        public Task<int> GetLearningPathUserOrgMismatchCountAsync()
        {
            return this.DbContext.LearningPath.Where(lp => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && lp.OrgId != Constants.DefaultOrganizationId))
                .Join(this.DbContext.LearningPathUserActivity, lp => lp.LearningPathID, lpua => lpua.LearningPathID, (lp, lpua) => new { lp.OrgId, lpua.UserID })
                .Join(this.DbContext.MLXUser, lpu => lpu.UserID, u => u.UserID, (lpu, u) => new { lpOrgId = lpu.OrgId, userOrgId = u.OrganizationID })
                .Where(entry => entry.userOrgId != entry.lpOrgId)
                .CountAsync();
        }

        /// <inheritdoc/>
        public async Task MarkLearningPathCertificatesDirtyForUserAsync(int userId)
        {
            var learningPathUserActivities = await this.DbContext.LearningPathUserActivity.Where(lpua => lpua.UserID == userId).ToListAsync();
            learningPathUserActivities.ForEach(lpua => lpua.CertificateStatus = 1);
            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task MarkAllCertificatesInQueueBackToRegenerateAsync()
        {
            await this.DbContext.Database.ExecuteSqlCommandAsync("UPDATE MSLCatalog.LearningPathUserActivity SET CertificateStatus=1 WHERE CertificateStatus=2");
        }
    }
}
