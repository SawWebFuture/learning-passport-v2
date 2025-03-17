// ***********************************************************************
// <copyright file="ICourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICourse
    /// </summary>
    public interface ICourse
    {
        /// <summary>
        /// Filter admin enroll and self enroll type courses from a set of courses.
        /// </summary>
        /// <param name="courseIds">Database connection timeout</param>
        /// <returns>Filtered set of courses</returns>
        HashSet<int> FilterAdminEnrollSelfEnrollCourses(HashSet<int> courseIds);

        /// <summary>
        /// Gets child course list for the course.
        /// </summary>
        /// <param name="parentCourseId">The course identifier.</param>
        /// <returns>List of the child courses.</returns>
        List<CourseCategoryInfo> GetChildCourses(int parentCourseId);

        /// <summary>
        /// Get an instance of the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Course object</returns>
        CourseDTO Get(int courseId);

        /// <summary>
        /// Get an instance of the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="ignoreCacheForSummaryGeneration">Check to ignore cache for summary generation flow</param>
        /// <returns>Task object containing the result of the GET operation. The result contains the course details object</returns>
        Task<CourseDTO> GetAsync(int courseId, bool ignoreCacheForSummaryGeneration = false);

        /// <summary>
        /// Get list of published auto-enroll courses
        /// </summary>
        /// <returns>Course object list</returns>
        List<CourseInfo> GetPublishedAutoEnrollCourses();

        /// <summary>
        /// Gets list of Courses based on list of Course Ids.
        /// </summary>
        /// <param name="courseIdList">List of Course Ids.</param>
        /// <returns>List of Courses</returns>
        List<CourseInfo> GetCourseList(List<int> courseIdList);

        /// <summary>
        /// Gets child course by language for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <returns>Child course with matching language.</returns>
        CourseDTO GetChildCourseByLanguage(int parentCourseId, int contentLanguage);

        /// <summary>
        /// Check whether a course has an exam quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Whether the course has an exam quiz</returns>
        bool ContainsExamQuiz(int courseId);

        /// <summary>
        /// Returns a course Id for a given kcId
        /// </summary>
        /// <param name="quizId">Quiz Id</param>
        /// <param name="published">To fetch only published courses</param>
        /// <returns>Returns course Id and courseItem Id for a quiz Id</returns>
        Tuple<int, int> GetCourseIdCourseItemIdForQuizId(int quizId, bool published = false);

        /// <summary>
        /// Returns the search results for courses for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>List of courses</returns>
        List<spSearchCourses_Result> SearchCourses(string searchTerm, int userId);

        /// <summary>
        /// Checks if a course has quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>True if course has quiz else false</returns>
        bool CheckIfCourseHasQuizes(int courseId);

        /// <summary>
        /// Returns list of all the courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.</returns>
        List<CourseAndLearningPathDTO> GetCoursesDataForBlockedCoursesList(int userId);

        /// <summary>
        /// Returns list of all the courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>List of all the courses for user.</returns>
        Task<IEnumerable<CommonModel>> GetCoursesForUserAsync(int userId);

        /// <summary>
        /// Returns registered courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">The content language.</param>
        /// <returns>Returns list of Registered Courses</returns>
        Task<List<spGetRegisteredCourses_Result>> GetRegisteredCoursesForUserAsync(int userId, int contentLanguage);

        /// <summary>
        /// Returns registered courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">The content language.</param>
        /// <returns>Returns list of Registered Courses</returns>
        Task<List<RegisteredCourse>> ListRegisteredCoursesForUserAsync(int userId, int contentLanguage);

        /// <summary>
        /// List enrolled learning paths for user
        /// </summary>
        /// <param name="userId">user identifier</param>
        /// <returns>List of learning path courses</returns>
        Task<List<LearningPathCourseWrapper>> ListLearningPathCoursesForUserAsync(int userId);

        /// <summary>
        /// Courses for the instructor email address.
        /// </summary>
        /// <param name="emailAddress">Admin email address</param>
        /// <returns>Returns list courses for the instructor email.</returns>
        Task<List<spGetCoursesForInstructor_Result>> GetCourseForInstructorAsync(string emailAddress);

        /// <summary>
        /// Get courses in Organization
        /// </summary>
        /// <param name="orgId"> the org id</param>
        /// <returns>list of courses</returns>
        List<int> GetCoursesInOrg(int orgId);

        /// <summary>
        /// Gets the course for default org asynchronous.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>Returns list courses for the default org.</returns>
        Task<List<spGetCoursesForDefaultOrg_Result>> GetCourseForDefaultOrgAsync(string emailAddress);

        /// <summary>
        /// Returns registered courses for user based on the Learning paths
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <returns>Returns list of courses for learning paths</returns>
        Task<List<LearningPathCourseWrapper>> GetRegisteredLearningPathCoursesForUserAsync(int userId);

        /// <summary>
        /// Get all self and auto-enrolled courses with category details
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content Language</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>List Common Model which is alphabetically sorted first based on Category name and then course name</returns>
        List<CommonModel> GetAllSelfAndAutoEnrolledCourses(int userId, int contentLanguage, int orgId);

        /// <summary>
        /// Returns list of all L2s
        /// </summary>
        /// <param name="includeAutoEnroll">Boolean to check if we want to include auto enroll</param>
        /// <returns>List of Common model for all L2s</returns>
        List<CommonModel> GetAllL2s(bool includeAutoEnroll);

        /// <summary>
        /// Publish course items
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        void PublishCourseItems(int courseId, int userId);

        /// <summary>
        /// Mark course as modified
        /// </summary>
        /// <param name="courseId">Identifier of the course to mark</param>
        /// <param name="changedCourse">New course Object</param>
        void ModifyCourse(int courseId, CourseDTO changedCourse);

        /// <summary>
        /// Delete course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        void Delete(int courseId, int userId);

        /// <summary>
        /// Adds a new course to specified category
        /// </summary>
        /// <param name="categoryId">The category Id</param>
        /// <param name="userId">The user Id</param>
        /// <param name="courseMetadata">The course meta data</param>
        /// <returns>The course id</returns>
        int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata);

        /// <summary>
        /// Gets all the course icon url where its not null or empty
        /// </summary>
        /// <returns>List of course icons</returns>
        List<string> GetAllCourseIconURLs();

        /// <summary>
        /// Gets a list of course ids for all auto enrolled courses
        /// </summary>
        /// <returns>List of auto enrolled course ids</returns>
        IEnumerable<int> GetAutoEnrollPublishedCourseIds();

        /// <summary>
        /// Gets a list of course ids for all admin managed courses
        /// </summary>
        /// <returns>List of admin managed course ids</returns>
        IEnumerable<int> GetAdminManagedPublishedCourseIds();

        /// <summary>
        /// Gets a list of course ids for all offline sync courses
        /// </summary>
        /// <returns>List of offline sync course ids</returns>
        List<int> GetOfflineSyncCourseIds();

        /// <summary>
        /// Update the learning path completion status for the user after completion of a course
        /// </summary>
        /// <param name="userId">The user Identifier.</param>
        /// <param name="courseId">The course Identifier</param>
        void UpdateLearningPathCompletionStatus(int userId, int courseId);

        /// <summary>
        /// Get groups for the course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Groups for the course</returns>
        Task<List<CourseGroupInfo>> GetCourseGroupsAsync(int courseId);

        /// <summary>
        /// Delete course by UUID
        /// </summary>
        /// <param name="courseUUID">Course UUID</param>
        Task<CourseDTO> GetCourseByUUIDAsync(string courseUUID);

        /// <summary>
        /// Get product of course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        Offer GetProduct(int courseId);

        /// <summary>
        /// Updated organization id of all the courses in the 'courseIds' list
        /// to 'orgId'
        /// </summary>
        /// <param name="courseIds">Identifiers of the courses to be updated.</param>
        /// <param name="orgId">Identifiers of the organization to which courses are being moved.</param>
        Task UpdateCoursesOrganizationAsync(List<int> courseIds, int orgId);

        /// <summary>
        /// Checks whether a user is assigned to a course via group
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userId">The user identifier</param>        
        Task<bool> CheckUserCourseEnrollmentViaGroupAsync(int courseId, int userId);

        /// <summary>
        /// Updates the summary of the course
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="summaryGenerationStatus">Summary Generation Status</param>
        Task UpdateCourseSummaryStatusAsync(int courseId, int summaryGenerationStatus);

        /// <summary>
        /// Checks if the user can perform course related operations for the given course
        /// </summary>
        /// <param name="courseId">course Id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if it is a learner can perform operation or false</returns>
        Task<bool> CanPerformCourseLearnerOperationsAsync(int courseId, int userId);

        /// <summary>
        /// Get the language content code of the course
        /// </summary>
        /// <param name="courseId">Id of the course for which language code is requested for</param>
        /// <returns>LanguageCode of the course</returns>
        Task<int> GetContentLanguageCodeAsync(int courseId);
    }
}
