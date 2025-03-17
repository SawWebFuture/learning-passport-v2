// ***********************************************************************
// <copyright file="ILearningPathCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ILearningPathCourse.
    /// </summary>
    public interface ILearningPathCourse
    {
        /// <summary>
        /// Adds list of course users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="addedCourses">Added Course list.</param>
        /// <param name="removedCourseIds">Removed Course identifier list.</param>
        /// <param name="reorderedCourses">Reordered Course mappings list.</param>
        void UpsertLearningPathCourses(int orgId, int userId, int learningPathId, List<LearningPathCourseBase> addedCourses, List<int> removedCourseIds, List<LearningPathCourse> reorderedCourses);

        /// <summary>
        /// Check whether a list of course is assigned to a learning path or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="courseIds">List of course identifiers.</param>
        /// <returns>Flag indicating whether a list of course is assigned to a learning path or not.</returns>
        bool DoesCourseMappingsExist(int learningPathId, List<int> courseIds);

        /// <summary>
        /// Get courses inside a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>List of courses inside a learning path.</returns>
        IEnumerable<LearningPathCourse> GetLearningPathCourses(int learningPathId);

        /// <summary>
        /// Get courses inside learning paths.
        /// </summary>
        /// <param name="learningPathIds">Learning path identifiers hashset.</param>
        /// <returns>List of courses inside a hashset of learning paths.</returns>
        IEnumerable<int> GetLearningPathCourses(HashSet<int> learningPathIds);

        /// <summary>
        /// List learning paths and its courses in an organization.
        /// </summary>
        /// <returns>List of courses inside all learning paths.</returns>
        IEnumerable<LearningPathGroupAssignmentResponse.LearningPathCourseWrapper> GetAllLearningPathCourses(int orgId, int groupId);

        /// <summary>
        /// Returns registered courses for a user in a Learning path.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="contentLanguage">Content language.</param>
        /// <returns>Returns list of courses for the learning path based on content language.</returns>
        public IEnumerable<spGetRegisteredLearningPathCourses_Result> GetCoursesForRegisteredLearningPathUser(int userId, int learningPathId, int contentLanguage);

        /// <summary>
        /// Returns list of learning paths which contain the course having courseId
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>List of learning path IDs</returns>
        IEnumerable<int> GetLearningPathsContainingCourse(int courseId);

        /// <summary>
        /// Remove course entries from learning path course map.
        /// For all the courses identified by 'courseIds'.
        /// </summary>
        /// <param name="courseIds">Courses to be removed.</param>
        Task DeleteAsync(List<int> courseIds);

        /// <summary>
        /// Get number of instances, where Learning Path and course's organization do not match and 
        /// neither the course is not in default Organization nor the learning path is in default Organization
        /// </summary>
        Task<int> GetLearningPathCourseOrgMismatchCountAsync();
    }
}
