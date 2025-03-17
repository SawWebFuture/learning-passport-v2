// <copyright file="CourseDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using AutoMapper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL Implementation for Course table
    /// </summary>
    public class CourseDataAccessor : ICourse
    {
        /// <summary>
        /// Instance of DB Course service
        /// </summary>
        private readonly IDBCourse databaseCourse;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="mapper">Mapper</param>
        /// <param name="configHelper">Instance of config helper.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Database type</param>
        public CourseDataAccessor(ILogger logger, IMapper mapper, ConfigHelper configHelper, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseCourse = new SqlCourse(connectionTimeout);
            }

            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
            this.mapper = mapper;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Filter admin enroll and self enroll type courses from a set of courses.
        /// </summary>
        /// <param name="courseIds">Hashset of course identifiers.</param>
        /// <returns>Filtered set of courses</returns>
        public HashSet<int> FilterAdminEnrollSelfEnrollCourses(HashSet<int> courseIds)
        {
            return this.databaseCourse.FilterAdminEnrollSelfEnrollCourses(courseIds);
        }

        /// <summary>
        /// Gets child course list for the course.
        /// </summary>
        /// <param name="parentCourseId">The course identifier.</param>
        /// <returns>List of the child courses.</returns>
        public List<CourseCategoryInfo> GetChildCourses(int parentCourseId)
        {
            return this.databaseCourse.GetChildCourses(parentCourseId);
        }

        /// <summary>
        /// Get an instance of the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Course object</returns>
        public CourseDTO Get(int courseId)
        {
            /* WARNING: This method can return stale course data, particularly quiz related values.
               USE WITH CAUTION: Make sure to verify all references, and ensure data required is fresh. */

            DataAccess.Entities.Course course = default;

            string applicationRuntimeContext = Environment.GetEnvironmentVariable(Constants.ApplicationRuntimeContext);
            if (string.IsNullOrWhiteSpace(applicationRuntimeContext) || applicationRuntimeContext.Equals(Constants.AppServiceApplicationEnvironment) || configHelper.IsDistributedCacheEnabled())
            {
                course = this.cacheCourse.GetCourseMetaData(courseId);
            }

            if (course == null)
            {
                course = this.databaseCourse.Get(courseId);
                if (course != null)
                {
                    this.cacheCourse.SetCourseMetaData(courseId, course);
                }
            }

            return mapper.Map<CourseDTO>(course);
        }

        /// <inheritdoc />
        public async Task<CourseDTO> GetAsync(int courseId, bool ignoreCacheForSummaryGeneration = false)
        {
            DataAccess.Entities.Course course = default;

            string applicationRuntimeContext = Environment.GetEnvironmentVariable(Constants.ApplicationRuntimeContext);
            if (string.IsNullOrWhiteSpace(applicationRuntimeContext) || applicationRuntimeContext.Equals(Constants.AppServiceApplicationEnvironment) || configHelper.IsDistributedCacheEnabled())
            {
                course = this.cacheCourse.GetCourseMetaData(courseId);
            }

            var courseSummarygenerationStatus = ignoreCacheForSummaryGeneration ? await this.databaseCourse.GetCourseSummaryGenerationStatusAsync(courseId) : -1;

            if (course == null || (ignoreCacheForSummaryGeneration && course.SummaryGenerationStatus != courseSummarygenerationStatus))
            {
                course = await this.databaseCourse.GetAsync(courseId);
                if (course != null)
                {
                    this.cacheCourse.SetCourseMetaData(courseId, course);
                }
            }

            return mapper.Map<CourseDTO>(course);
        }

        /// <summary>
        /// Get list of published auto-enroll courses
        /// </summary>
        /// <returns>Course object list</returns>
        public List<CourseInfo> GetPublishedAutoEnrollCourses()
        {
            return this.databaseCourse.GetPublishedAutoEnrollCourses()
                .Select(x => new CourseInfo { CourseIdKey = x.CourseID, CourseName = x.CourseName })
                .ToList();
        }

        /// <summary>
        /// Gets list of Courses based on list of Course Ids.
        /// </summary>
        /// <param name="courseIdList">List of Course Ids.</param>
        /// <returns>List of Courses</returns>
        public List<CourseInfo> GetCourseList(List<int> courseIdList)
        {
            return this.databaseCourse.GetCourseList(courseIdList)
                .Select(x => new CourseInfo
                {
                    CourseIdKey = x.CourseID,
                    CourseName = x.CourseName
                }).ToList();
        }

        /// <summary>
        /// Gets child course by language for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <returns>Child course with matching language.</returns>
        public CourseDTO GetChildCourseByLanguage(int parentCourseId, int contentLanguage)
        {
            DataAccess.Entities.Course childCourse = this.cacheCourse.GetChildCourseByLanguage(parentCourseId, contentLanguage);
            if (childCourse == null)
            {
                childCourse = this.databaseCourse.GetChildCourseByLanguage(parentCourseId, contentLanguage);

                // Safety net against wrong requests
                if (childCourse != null)
                {
                    this.cacheCourse.SetChildCourseByLanguage(parentCourseId, contentLanguage, childCourse);
                }
            }

            return mapper.Map<CourseDTO>(childCourse);
        }

        /// <summary>
        /// Check whether a course has an exam quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Whether the course has an exam quiz</returns>
        public bool ContainsExamQuiz(int courseId)
        {
            return this.databaseCourse.ContainsExamQuiz(courseId);
        }

        /// <summary>
        /// Returns course Id for a quiz Id or exam Id
        /// </summary>
        /// <param name="quizId">Quiz Id</param>
        /// <param name="published">If course is published</param>
        /// <returns>Returns course Id and courseItem Id for a quiz Id</returns>
        public Tuple<int, int> GetCourseIdCourseItemIdForQuizId(int quizId, bool published = false)
        {
            return this.databaseCourse.GetCourseIdCourseItemIdForQuizId(quizId, published);
        }

        /// <summary>
        /// Returns the search results for courses for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>Courses for search keywords</returns>
        public List<spSearchCourses_Result> SearchCourses(string searchTerm, int userId)
        {
            return this.databaseCourse.SearchCourses(searchTerm, userId);
        }

        /// <summary>
        /// Checks if a course has quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>True if course has quiz else false</returns>
        public bool CheckIfCourseHasQuizes(int courseId)
        {
            return this.databaseCourse.CheckIfCourseHasQuizes(courseId);
        }

        /// <summary>
        /// Returns list of all the courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.</returns>
        public List<CourseAndLearningPathDTO> GetCoursesDataForBlockedCoursesList(int userId)
        {
            return this.databaseCourse.GetCoursesDataForBlockedCoursesList(userId);
        }

        /// <summary>
        /// Returns list of all the courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>List of all the courses for user.</returns>
        public Task<IEnumerable<CommonModel>> GetCoursesForUserAsync(int userId)
        {
            return this.databaseCourse.GetCoursesForUserAsync(userId);
        }

        /// <summary>
        /// Returns registered courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">The content language.</param>
        /// <returns>Returns list of course users</returns>
        public Task<List<spGetRegisteredCourses_Result>> GetRegisteredCoursesForUserAsync(int userId, int contentLanguage)
        {
            return this.databaseCourse.GetRegisteredCoursesForUserAsync(userId, contentLanguage);
        }

        /// <inheritdoc />
        public async Task<List<RegisteredCourse>> ListRegisteredCoursesForUserAsync(int userId, int contentLanguage)
        {
            return mapper.Map<List<RegisteredCourse>>(await this.databaseCourse.ListRegisteredCoursesForUserAsync(userId, contentLanguage));
        }

        /// <inheritdoc />
        public async Task<List<LearningPathCourseWrapper>> ListLearningPathCoursesForUserAsync(int userId)
        {
            return mapper.Map<List<LearningPathCourseWrapper>>(await this.databaseCourse.ListLearningPathCoursesForUserAsync(userId));
        }

        /// <summary>
        /// Courses for the instructor email address.
        /// </summary>
        /// <param name="emailAddress">Admin email address</param>
        /// <returns>Returns list courses for the instructor email.</returns>
        public Task<List<spGetCoursesForInstructor_Result>> GetCourseForInstructorAsync(string emailAddress)
        {
            return this.databaseCourse.GetCourseForInstructorAsync(emailAddress);
        }

        /// <summary>
        /// Get courses in Organization
        /// </summary>
        /// <param name="orgId"> the org id</param>
        /// <returns>list of courses</returns>
        public List<int> GetCoursesInOrg(int orgId)
        {
            return this.databaseCourse.GetCoursesInOrg(orgId);
        }

        /// <summary>
        /// Gets the course for default org asynchronous.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>Returns list courses for the default org.</returns>
        public Task<List<spGetCoursesForDefaultOrg_Result>> GetCourseForDefaultOrgAsync(string emailAddress)
        {
            return this.databaseCourse.GetCourseForDefaultOrgAsync(emailAddress);
        }

        /// <summary>
        /// Returns registered courses for user based on the Learning paths.
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <returns>Returns list of courses for learning paths</returns>
        public Task<List<LearningPathCourseWrapper>> GetRegisteredLearningPathCoursesForUserAsync(int userId)
        {
            return this.databaseCourse.GetRegisteredLearningPathCoursesForUserAsync(userId);
        }

        /// <summary>
        /// Get all self and auto-enrolled courses with category details
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>List Common Model which is alphabetically sorted first based on Category name and then course name</returns>
        public List<CommonModel> GetAllSelfAndAutoEnrolledCourses(int userId, int contentLanguage, int orgId)
        {
            List<CommonModel> courses = new List<CommonModel>();

            // Getting All courses for landing page
            if (userId == 0)
            {
                List<CommonModel> selfAndAutoEnrollCourses = this.cacheCourse.GetSelfAndAutoEnrolledCourses();
                if (selfAndAutoEnrollCourses == null)
                {
                    selfAndAutoEnrollCourses = this.databaseCourse.GetAllSelfAndAutoEnrolledCourses(userId, contentLanguage, orgId);
                    this.cacheCourse.SetSelfAndAutoEnrolledCourses(selfAndAutoEnrollCourses);
                }

                courses.AddRange(selfAndAutoEnrollCourses);
                return courses;
            }
            else
            {
                courses.AddRange(this.databaseCourse.GetAllSelfAndAutoEnrolledCourses(userId, contentLanguage, orgId));
            }

            return courses;
        }

        /// <summary>
        /// Returns list of all L2s
        /// </summary>
        /// <param name="includeAutoEnroll">Boolean to check if we want to include auto enroll</param>
        /// <returns>List of Common model for all L2s</returns>
        public List<CommonModel> GetAllL2s(bool includeAutoEnroll)
        {
            return this.databaseCourse.GetAllL2s(includeAutoEnroll);
        }

        /// <summary>
        /// Publish course items
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        public void PublishCourseItems(int courseId, int userId)
        {
            this.cacheCourse.RemoveCourse(courseId);
            this.databaseCourse.PublishCourseItems(courseId, userId);
        }

        /// <summary>
        /// Mark course as modified
        /// </summary>
        /// <param name="courseId">Identifier of the course</param>
        /// <param name="changedCourse">New course Object</param>
        public void ModifyCourse(int courseId, CourseDTO changedCourse)
        {
            this.cacheCourse.RemoveCourse(courseId);
            this.cacheCourse.RemoveCachedCourseTranslations(changedCourse.ParentCourseId);
            DataAccess.Entities.Course changedCourseDb = mapper.Map<CourseDTO, DataAccess.Entities.Course>(changedCourse);
            this.databaseCourse.ModifyCourse(courseId, changedCourseDb);
        }

        /// <summary>
        /// Delete course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        public void Delete(int courseId, int userId)
        {
            this.cacheCourse.RemoveCourse(courseId);
            CourseDTO course = this.Get(courseId);
            this.cacheCourse.RemoveCachedCourseTranslations(course.ParentCourseId);
            this.databaseCourse.Delete(courseId, userId);
        }

        /// <summary>
        /// Adds a new course to specified category
        /// </summary>
        /// <param name="categoryId">The category Id</param>
        /// <param name="userId">The user Id</param>
        /// <param name="courseMetadata">The course meta data</param>
        /// <returns>The course id</returns>
        public int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata)
        {
            return this.databaseCourse.AddCourse(categoryId, userId, courseMetadata);
        }

        /// <summary>
        /// Gets all the course icon url where its not null or empty
        /// </summary>
        /// <returns>List of course icons</returns>
        public List<string> GetAllCourseIconURLs()
        {
            return this.databaseCourse.GetAllCourseIconURLs();
        }

        /// <summary>
        /// Gets a list of course ids for all auto enrolled courses
        /// </summary>
        /// <returns>List of auto enrolled course ids</returns>
        public IEnumerable<int> GetAutoEnrollPublishedCourseIds()
        {
            IEnumerable<int> autoEnrollPublishedCourseIds = this.cacheCourse.GetAutoEnrollPublishedCourseIds();
            if (autoEnrollPublishedCourseIds == null)
            {
                autoEnrollPublishedCourseIds = new List<int>(this.databaseCourse.GetAutoEnrollPublishedCourseIds());
                this.cacheCourse.SetAutoEnrollPublishedCourseIds(autoEnrollPublishedCourseIds);
            }

            return autoEnrollPublishedCourseIds;
        }

        /// <summary>
        /// Gets a list of course ids for all admin managed courses
        /// </summary>
        /// <returns>List of admin managed course ids</returns>
        public IEnumerable<int> GetAdminManagedPublishedCourseIds()
        {
            IEnumerable<int> adminManagedPublishedCourseIds = this.cacheCourse.GetAdminManagedPublishedCourseIds();
            if (adminManagedPublishedCourseIds == null)
            {
                adminManagedPublishedCourseIds = new List<int>(this.databaseCourse.GetAdminManagedPublishedCourseIds());
                this.cacheCourse.SetAdminManagedPublishedCourseIds(adminManagedPublishedCourseIds);
            }

            return adminManagedPublishedCourseIds;
        }

        /// <summary>
        /// Gets a list of course ids for all offline sync courses
        /// </summary>
        /// <returns>List of offline sync course ids</returns>
        public List<int> GetOfflineSyncCourseIds()
        {
            List<int> offlineSyncCourseIds = this.databaseCourse.GetOfflineSyncCourseIds();
            return offlineSyncCourseIds;
        }

        /// <summary>
        /// Update the learning path completion status for the user after completion of a course
        /// </summary>
        /// <param name="userId">The user Identifier.</param>
        /// <param name="courseId">The course Identifier</param>
        public void UpdateLearningPathCompletionStatus(int userId, int courseId)
        {
            this.databaseCourse.UpdateLearningPathCompletionStatus(userId, courseId);
        }

        /// <summary>
        /// Get groups for the course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Groups for the course</returns>
        public Task<List<CourseGroupInfo>> GetCourseGroupsAsync(int courseId)
        {
            return this.databaseCourse.GetCourseGroupsAsync(courseId);
        }

        /// <summary>
        /// Get course by UUID
        /// </summary>
        /// <param name="courseUUID">Course UUID</param>
        public async Task<CourseDTO> GetCourseByUUIDAsync(string courseUUID)
        {
            DataAccess.Entities.Course course = await this.databaseCourse.GetCourseByUUIDAsync(courseUUID);
            return mapper.Map<CourseDTO>(course);
        }

        /// <summary>
        /// Get product of course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        public Offer GetProduct(int courseId)
        {
            return this.databaseCourse.GetProduct(courseId);
        }

        /// <inheritdoc/>
        public Task UpdateCoursesOrganizationAsync(List<int> courseIds, int orgId)
        {
            return this.databaseCourse.UpdateCoursesOrganizationAsync(courseIds, orgId);
        }

        /// <inheritdoc />
        public Task<bool> CheckUserCourseEnrollmentViaGroupAsync(int courseId, int userId)
        {
            return this.databaseCourse.CheckUserCourseEnrollmentViaGroupAsync(courseId, userId);
        }

        /// <inheritdoc />
        public async Task UpdateCourseSummaryStatusAsync(int courseId, int summaryGenerationStatus)
        {
            await this.databaseCourse.UpdateCourseSummaryStatusAsync(courseId, summaryGenerationStatus);
            this.cacheCourse.RemoveCourseMetaData(courseId);
        }

        /// <summary>
        /// Checks if the user can perform course related operations for the given course
        /// </summary>
        /// <param name="courseId">course Id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if it is a learner can perform operation or false</returns>
        public Task<bool> CanPerformCourseLearnerOperationsAsync(int courseId, int userId)
        {
            return this.databaseCourse.CanPerformCourseLearnerOperationsAsync(courseId, userId);
        }

        /// <inheritdoc />
        public async Task<int> GetContentLanguageCodeAsync(int courseId)
        {
            var course = this.cacheCourse.GetCourseMetaData(courseId);
            if (course != null)
            {
                return course.ContentLanguage;
            }
            else
            {
                return await this.databaseCourse.GetContentLanguageCodeAsync(courseId);
            }
        }
    }
}
