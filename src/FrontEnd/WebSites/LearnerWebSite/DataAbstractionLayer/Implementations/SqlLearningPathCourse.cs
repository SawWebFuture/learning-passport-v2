// ***********************************************************************
// <copyright file="SqlLearningPathCourse.cs" company="Microsoft Corporation">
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
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Class SQL Learning path Course.
    /// </summary>
    public class SqlLearningPathCourse : SqlCommonTask, ILearningPathCourse
    {
        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearningPathCourse"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout.</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearningPathCourse(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, MlxContainer context = null)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Adds list of course users.
        /// </summary>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="addedCourses">Added Course list.</param>
        /// <param name="removedCourseIds">Removed Course identifier list.</param>
        /// <param name="reorderedCourses">Reordered Course mappings list.</param>
        public void UpsertLearningPathCourses(int orgId, int userId, int learningPathId, List<LearningPathCourseBase> addedCourses, List<int> removedCourseIds, List<LearningPathCourse> reorderedCourses)
        {
            IAuditLog auditLogDAO = this.dataAccessFactory.GetAuditLogInstance();

            // Handle Course addition
            foreach (LearningPathCourseBase course in addedCourses)
            {
                this.DbContext.LearningPathCourseMap.Add(new LearningPathCourseMap
                {
                    LearningPathID = learningPathId,
                    CourseID = course.CourseId,
                    DisplayOrder = course.DisplayOrder,
                    CreateDatetime = DateTime.UtcNow,
                    ChangeDatetime = DateTime.UtcNow,
                    CreatedBy = userId,
                    UpdatedBy = userId,
                });
            }

            // Handle Course removal
            if (removedCourseIds.Count > 0)
            {
                var courseMappings = this.DbContext.LearningPathCourseMap
                                         .Where(lpcm => lpcm.LearningPathID == learningPathId && removedCourseIds.Contains(lpcm.CourseID));
                this.DbContext.LearningPathCourseMap.RemoveRange(courseMappings.AsEnumerable());
            }

            // Handle course reordering
            foreach (LearningPathCourse courseMapping in reorderedCourses)
            {
                LearningPathCourseMap entry = this.DbContext.LearningPathCourseMap.Find(courseMapping.MappingId);
                entry.DisplayOrder = courseMapping.DisplayOrder;
                entry.ChangeDatetime = DateTime.UtcNow;
                entry.UpdatedBy = userId;
            }

            // Save changes in database
            this.DbContext.SaveChanges();

            List<int> addedCourseIds = addedCourses.Select(c => c.CourseId).ToList();
            List<int> reorderedCourseIds = reorderedCourses.Select(c => c.CourseId).ToList();
            var auditLog = this.GetAuditLogObject(userId, orgId, "Add Courses to Learning Path", "LearningpathId:" + Convert.ToString(learningPathId), string.Join(",", addedCourseIds));
            auditLogDAO.InsertAuditLog(auditLog);
            auditLog = this.GetAuditLogObject(userId, orgId, "Remove Courses from Learning Path", "LearningpathId:" + Convert.ToString(learningPathId), string.Join(",", removedCourseIds));
            auditLogDAO.InsertAuditLog(auditLog);
            auditLog = this.GetAuditLogObject(userId, orgId, "Reorder Courses in Learning Path", "LearningpathId:" + Convert.ToString(learningPathId), string.Join(",", reorderedCourseIds));
            auditLogDAO.InsertAuditLog(auditLog);
        }

        /// <summary>
        /// Check whether a list of course is assigned to a learning path or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="courseIds">List of course identifiers.</param>
        /// <returns>Flag indicating whether a list of course is assigned to a learning path or not.</returns>
        public bool DoesCourseMappingsExist(int learningPathId, List<int> courseIds)
        {
            bool mappingExists = true;
            foreach (int courseId in courseIds)
            {
                if (!this.DbContext.LearningPathCourseMap.Any(lpc => lpc.LearningPathID == learningPathId && lpc.CourseID == courseId))
                {
                    mappingExists = false;
                    break;
                }
            }

            return mappingExists && courseIds.Count > 0;
        }

        /// <summary>
        /// Get courses inside a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>List of courses inside a learning path.</returns>
        public IEnumerable<LearningPathCourse> GetLearningPathCourses(int learningPathId)
        {
            return this.DbContext.LearningPathCourseMap
                .Where(lpc => lpc.LearningPathID == learningPathId)
                .Join(this.DbContext.Course, lpcm => lpcm.CourseID, course => course.CourseID, (lpcm, course) => new { lpcm.LearningPathCourseMapID, lpcm.DisplayOrder, course.CourseID, course.CourseName, course.NumPublishedLessons, course.NumPublishedKCs, course.CourseIconFileURL })
                .Join(this.DbContext.OfferProduct, lpc => lpc.CourseID, offerProduct => offerProduct.CourseID, (lpc, offerProduct) => new { lpc.LearningPathCourseMapID, lpc.DisplayOrder, lpc.CourseID, lpc.CourseName, lpc.NumPublishedLessons, lpc.NumPublishedKCs, lpc.CourseIconFileURL, offerProduct.OfferID })
                .Join(this.DbContext.Offer, lpcop => lpcop.OfferID, category => category.OfferID, (lpcop, category) => new { lpcop.LearningPathCourseMapID, lpcop.DisplayOrder, lpcop.CourseID, lpcop.CourseName, lpcop.NumPublishedLessons, lpcop.NumPublishedKCs, lpcop.CourseIconFileURL, category.OfferName, category.LocalizedOfferNames, category.OfferID, category.Logo })
                .OrderBy(op => op.DisplayOrder)
                .Select(op =>
                    new LearningPathCourse
                    {
                        MappingId = op.LearningPathCourseMapID,
                        CourseId = op.CourseID,
                        CourseName = op.CourseName,
                        CategoryId = op.OfferID,
                        CourseThumbnailUrl = op.CourseIconFileURL,
                        CategoryThumbnailUrl = op.Logo,
                        CategoryName = op.OfferName,
                        LocalizedCategoryNames = op.LocalizedOfferNames,
                        NumPublishedLessons = op.NumPublishedLessons,
                        NumPublishedQuizes = op.NumPublishedKCs,
                        DisplayOrder = op.DisplayOrder,
                    });
        }

        /// <summary>
        /// Get courses inside learning paths.
        /// </summary>
        /// <param name="learningPathIds">Learning path identifiers hashset.</param>
        /// <returns>List of courses inside a hashset of learning paths.</returns>
        public IEnumerable<int> GetLearningPathCourses(HashSet<int> learningPathIds)
        {
            return this.DbContext.LearningPathCourseMap
                .Where(lpc => learningPathIds.Contains(lpc.LearningPathID))
                .Select(lpc => lpc.CourseID)
                .Distinct();
        }

        /// <inheritdoc/>
        public IEnumerable<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper> GetAllLearningPathCourses(int orgId, int groupId)
        {
            return this.DbContext.LearningPathCourseMap
                .OrderBy(lpcm => lpcm.LearningPathID)
                .ThenBy(lpcm => lpcm.DisplayOrder)
                .Join(this.DbContext.LearningPath, lpcm => lpcm.LearningPathID, lp => lp.LearningPathID, (lpcm, lp) => new { lpcm.LearningPathCourseMapID, lpcm.LearningPathID, lpcm.DisplayOrder, lp.Name, lp.LocalizedNames, lpcm.CourseID, lp.OrgId })
                .Where(lpcmlp => lpcmlp.OrgId == orgId)
                .Join(this.DbContext.Course, lpcm => lpcm.CourseID, course => course.CourseID, (lpcm, course) => new { lpcm.LearningPathCourseMapID, lpcm.LearningPathID, lpcm.Name, lpcm.LocalizedNames, lpcm.DisplayOrder, course.CourseID, course.CourseName, course.NumPublishedLessons, course.NumPublishedKCs, course.CourseIconFileURL, lpcm.OrgId })
                .GroupJoin(
                    this.DbContext.CourseGroup,
                    lpcm => lpcm.CourseID,
                    courseGroup => courseGroup.CourseId,
                    (lpcm, courseGroups) => new { lpcm = lpcm, courseGroup = courseGroups.Where(cg => cg.GroupID == groupId).DefaultIfEmpty() })
                .SelectMany(
                    join => join.courseGroup,
                    (lpcm, cg) => new { lpcm = lpcm.lpcm, Priority = cg.Priority, GroupID = cg.GroupID })
                .Join(this.DbContext.OfferProduct, lpc => lpc.lpcm.CourseID, offerProduct => offerProduct.CourseID, (lpc, offerProduct) => new { lpc.lpcm.LearningPathCourseMapID, lpc.lpcm.LearningPathID, lpc.lpcm.Name, lpc.lpcm.LocalizedNames, lpc.lpcm.DisplayOrder, lpc.lpcm.CourseID, lpc.lpcm.CourseName, lpc.lpcm.NumPublishedLessons, lpc.lpcm.NumPublishedKCs, offerProduct.OfferID, lpc.lpcm.CourseIconFileURL, lpc.lpcm.OrgId, lpc.Priority })
                .Join(this.DbContext.Offer, lpcop => lpcop.OfferID, category => category.OfferID, (lpcop, category) => new { lpcop.LearningPathCourseMapID, lpcop.LearningPathID, lpcop.Name, lpcop.LocalizedNames, lpcop.DisplayOrder, lpcop.CourseID, lpcop.CourseName, lpcop.NumPublishedLessons, lpcop.NumPublishedKCs, lpcop.CourseIconFileURL, category.OfferName, category.LocalizedOfferNames, category.OfferID, category.Logo, lpcop.OrgId, lpcop.Priority })
                .Select(op =>
                    new LearningPathGroupAssignmentResponse.LearningPathCourseWrapper
                    {
                        MappingId = op.LearningPathCourseMapID,
                        CourseId = op.CourseID,
                        CourseName = op.CourseName,
                        CategoryName = op.OfferName,
                        LocalizedCategoryNames = op.LocalizedOfferNames,
                        CategoryId = op.OfferID,
                        CourseThumbnailUrl = op.CourseIconFileURL,
                        CategoryThumbnailUrl = op.Logo,
                        NumPublishedLessons = op.NumPublishedLessons,
                        NumPublishedQuizes = op.NumPublishedKCs,
                        DisplayOrder = op.DisplayOrder,
                        LearningPathId = op.LearningPathID,
                        LearningPathName = op.Name,
                        LocalizedLearningPathNames = op.LocalizedNames,
                        OrganizationId = op.OrgId,
                        Priority = ((CoursePriority)op.Priority).ToString()
                    });
        }

        /// <summary>
        /// Returns registered courses for a user in a Learning path.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="contentLanguage">Content language.</param>
        /// <returns>Returns list of courses for the learning path based on content language.</returns>
        public IEnumerable<spGetRegisteredLearningPathCourses_Result> GetCoursesForRegisteredLearningPathUser(int userId, int learningPathId, int contentLanguage)
        {
            return this.DbContext.spGetRegisteredLearningPathCourses(userId, learningPathId, contentLanguage);
        }

        /// <summary>
        /// Returns list of identifiers for the learning paths having the provided course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>List of learning path IDs</returns>
        public IEnumerable<int> GetLearningPathsContainingCourse(int courseId)
        {
            return this.DbContext.LearningPathCourseMap
                .Where(lpc => lpc.CourseID == courseId)
                .Select(lpc => lpc.LearningPathID);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(List<int> courseIds)
        {
            // Remove entries of the selected courses from LearningPathCourseMap.
            this.DbContext.LearningPathCourseMap.RemoveRange(
                this.DbContext.LearningPathCourseMap
                .Where(lpc => courseIds.Contains(lpc.CourseID)));

            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Get number of instances, where Learning Path and course's organization do not match and 
        /// neither the course is not in default Organization nor the learning path is in default Organization
        /// </summary>
        public Task<int> GetLearningPathCourseOrgMismatchCountAsync()
        {
            return this.DbContext.Course.Where(c => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && c.OrgId != Constants.DefaultOrganizationId))
                .Join(this.DbContext.LearningPathCourseMap, c => c.CourseID, lpcm => lpcm.CourseID, (c, lpcm) => new { c.OrgId, lpcm.LearningPathID })
                .Join(this.DbContext.LearningPath.Where(lp => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && lp.OrgId != Constants.DefaultOrganizationId)), lpc => lpc.LearningPathID, lp => lp.LearningPathID, (lpc, lp) => new { courseOrgId = lpc.OrgId, lpOrgId = lp.OrgId })
                .Where(entry => entry.courseOrgId != entry.lpOrgId)
                .CountAsync();
        }
    }
}
