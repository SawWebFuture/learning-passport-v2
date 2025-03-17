// <copyright file="SqlCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL Implementation for Course table
    /// </summary>
    public class SqlCourse : SqlCommonTask, IDBCourse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourse"/> class.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlCourse(int? connectionTimeout = null)
            : this(null, connectionTimeout)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourse"/> class.
        /// </summary>
        /// <param name="mlxContainer">Database connection object.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlCourse(MlxContainer mlxContainer, int? connectionTimeout = null)
        {
            this.Init(mlxContainer, connectionTimeout);
        }

        /// <summary>
        /// Filter admin enroll and self enroll type courses from a set of courses.
        /// </summary>
        /// <param name="courseIds">Hashset of course identifiers.</param>
        /// <returns>Filtered set of courses</returns>
        public HashSet<int> FilterAdminEnrollSelfEnrollCourses(HashSet<int> courseIds)
        {
            return this.DbContext.Course
                       .Where(c => c.CourseRegistrationFlow != (byte)CourseRegistrationFlow.OpenToAll)
                       .Where(c => courseIds.Contains(c.CourseID))
                       .Select(c => c.CourseID)
                       .ToHashSet();
        }

        //// TO DO: Change to async await pattern.

        /// <summary>
        /// Get an instance of the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Course object</returns>
        public DataAccess.Entities.Course Get(int courseId)
        {
            var c = this.DbContext.Course
                    .Include(c => c.CourseItems.Select(ci => ci.Lesson))
                    .Include(c => c.CourseItems.Select(ci => ci.KC.Select(kc => kc.KCQuestion.Select(q => q.Question))))
                    .FirstOrDefault(c => c.CourseID == courseId);

            return c;
        }

        /// <inheritdoc />
        public Task<DataAccess.Entities.Course> GetAsync(int courseId)
        {
            return this.DbContext.Course
                    .Include(c => c.CourseItems.Select(ci => ci.Lesson))
                    .Include(c => c.CourseItems.Select(ci => ci.KC.Select(kc => kc.KCQuestion.Select(q => q.Question))))
                    .FirstOrDefaultAsync(c => c.CourseID == courseId);
        }

        /// <summary>
        /// Get list of published auto-enroll courses
        /// </summary>
        /// <returns>Course object list</returns>
        public IQueryable<DataAccess.Entities.Course> GetPublishedAutoEnrollCourses()
        {
            return this.DbContext.Course.Where(c => c.IsPublished == true && c.CourseRegistrationFlow == 1);
        }

        /// <summary>
        /// Gets list of Courses based on list of Course Ids.
        /// </summary>
        /// <param name="courseIdList">List of Course Ids.</param>
        /// <returns>List of Courses</returns>
        public List<DataAccess.Entities.Course> GetCourseList(List<int> courseIdList)
        {
            List<DataAccess.Entities.Course> courseList = this.DbContext.Course.Join(courseIdList, c => c.CourseID, courseId => courseId, (course, courseId) => course).ToList();
            courseList.ForEach(x => x.CourseIconFileURL = ContentDeliveryHelper.GetAbsoluteContentUrl(x.CourseIconFileURL));
            return courseList;
        }

        /// <summary>
        /// Check whether a course has an exam quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Whether the course has an exam quiz</returns>
        public bool ContainsExamQuiz(int courseId)
        {
            return (from course in this.DbContext.Course
                    join ci in this.DbContext.CourseItems
                    on course.CourseID equals ci.CourseId
                    join kc in this.DbContext.KC
                    on ci.CourseItemId equals kc.CourseItemId
                    where kc.QuizType == 1 && course.CourseID == courseId
                    select kc.KCId).Count() > 0;
        }

        /// <summary>
        /// Gets child course by language for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <returns>Child course with matching language.</returns>
        public DataAccess.Entities.Course GetChildCourseByLanguage(int parentCourseId, int contentLanguage)
        {
            return this.DbContext.Course.Where(c => c.ParentCourseId == parentCourseId && c.ParentCourseId != c.CourseID).Where(c => c.ContentLanguage == contentLanguage && c.IsPublished == true).FirstOrDefault();
        }

        /// <summary>
        /// Gets child course list for the course.
        /// </summary>
        /// <param name="parentCourseId">The parent course identifier.</param>
        /// <returns>List of the child courses.</returns>
        public List<CourseCategoryInfo> GetChildCourses(int parentCourseId)
        {
            var courses = (from offerProduct in this.DbContext.OfferProduct
                           join course in this.DbContext.Course on offerProduct.CourseID equals course.CourseID
                           join organization in this.DbContext.Organization on course.OrgId equals organization.OrganizationID
                           select new CourseCategoryModel()
                           {
                               Id = course.CourseID,
                               ParentId = offerProduct.OfferID,
                               Name = course.CourseName,
                               ParentName = offerProduct.Offer.OfferName,
                               Description = course.Description,
                               Logo = course.CourseIconFileURL,
                               OrganizationId = course.OrgId,
                               OrganizationName = organization.OrganizationName,
                               EnrollmentType = course.CourseRegistrationFlow,
                               IsCertificate = course.CertificateStatus == 0 ? false : true,
                               ContentLanguage = course.ContentLanguage,
                               ParentCourseId = course.ParentCourseId,
                               LearningFlowType = course.LearningFlowType == 0 ? false : true,
                               CertificateTemplateId = course.CertificateStatus != 0 ? course.CertificateTemplateId : 0,
                               NumPublishedLessons = course.NumPublishedLessons,
                               NumPublishedKCs = course.NumPublishedKCs,
                               OfflineSync = course.OfflineSync,
                               SummaryGenerationStatus = ((SummaryGenerationStatus)course.SummaryGenerationStatus).ToString()
                           }).Where(x => x.ParentCourseId == parentCourseId && x.Id != x.ParentCourseId).OrderBy(x => x.ParentName).ThenBy(x => x.Name).ToList();
            courses.ForEach(x => x.Logo = ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo));

            // Convert DB object to the DTO
            List<CourseCategoryInfo> courseCategoryInfoList = new List<CourseCategoryInfo>();
            courses.ForEach(course =>
            {
                CourseCategoryInfo courseCategoryInfo = new CourseCategoryInfo();
                courseCategoryInfo.Id = course.Id;
                courseCategoryInfo.ParentId = course.ParentId;
                courseCategoryInfo.Name = course.Name;
                courseCategoryInfo.ParentName = course.ParentName;
                courseCategoryInfo.Description = course.Description;
                courseCategoryInfo.Logo = course.Logo;
                courseCategoryInfo.OrganizationId = course.OrganizationId;
                courseCategoryInfo.OrganizationName = course.OrganizationName;
                courseCategoryInfo.EnrollmentType = course.EnrollmentType;
                courseCategoryInfo.IsCertificate = course.IsCertificate;
                courseCategoryInfo.ContentLanguage = ((ContentLanguage)course.ContentLanguage).ToString().Replace("_", "-");
                courseCategoryInfo.ParentCourseId = course.ParentCourseId;
                courseCategoryInfo.LearningFlowType = course.LearningFlowType;
                courseCategoryInfo.CertificateTemplateId = course.CertificateTemplateId;
                courseCategoryInfo.NumPublishedLessons = course.NumPublishedLessons;
                courseCategoryInfo.NumPublishedKCs = course.NumPublishedKCs;
                courseCategoryInfo.OfflineSync = course.OfflineSync;
                courseCategoryInfo.SummaryGenerationStatus = course.SummaryGenerationStatus;
                courseCategoryInfoList.Add(courseCategoryInfo);
            });

            return courseCategoryInfoList;
        }

        /// <summary>
        /// Returns course Id for a quiz Id or exam Id
        /// </summary>
        /// <param name="quizId">Quiz Id</param>
        /// <param name="published">If course is published</param>
        /// <returns>Returns course Id and courseItem Id for a quiz Id</returns>
        public Tuple<int, int> GetCourseIdCourseItemIdForQuizId(int quizId, bool published = false)
        {
            IQueryable<CourseItems> queryRes = from ci in this.DbContext.CourseItems
                                               join kc in this.DbContext.KC
                                               on ci.CourseItemId equals kc.CourseItemId
                                               where kc.KCId == quizId && (published ? ci.IsPublished == true : true)
                                               select ci;
            int courseId = queryRes.Select(c => c.CourseId).FirstOrDefault();
            int courseItemId = queryRes.Select(c => c.CourseItemId).FirstOrDefault();
            Tuple<int, int> courseIdAndCourseItemId = new Tuple<int, int>(courseId, courseItemId);
            return courseIdAndCourseItemId;
        }

        /// <summary>
        /// Returns the search results for courses for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>Courses for search keywords</returns>
        public List<spSearchCourses_Result> SearchCourses(string searchTerm, int userId)
        {
            return this.DbContext.spSearchCourses(searchTerm, userId).ToList();
        }

        /// <summary>
        /// Returns list of all the courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Courses for user with following properties, status is Incompleted, order restriction is enabled in LearningPath.</returns>
        public List<CourseAndLearningPathDTO> GetCoursesDataForBlockedCoursesList(int userId)
        {
            return this.DbContext.Database.SqlQuery<CourseAndLearningPathDTO>(
                "SELECT LPCM.[LearningPathID], C.CourseID, LPCM.DisplayOrder , C.ParentCourseId, ISNULL(LCA.CompletionStatus, 0) AS CompletionStatus"
                + " FROM[MSLCatalog].learningpathUserActivity LPUA"
                + " INNER JOIN[MSLCatalog].[LearningPathCourseMap] LPCM ON LPUA.LearningPathID = LPCM.LearningPathID AND LPUA.UserID = @p0"
                + " INNER JOIN[MSLCatalog].[LearningPath] LP ON LPCM.LearningPathID = LP.LearningPathID"
                + " INNER JOIN[MSLCatalog].[Course] C ON LPCM.CourseID = C.ParentCourseId"
                + " LEFT JOIN[MSLCatalog].LearnerCourseActivity LCA ON C.CourseID = LCA.CourseID and LCA.UserID = @p0"
                + " WHERE  LP.OrderRestrictionEnabled = 'True'"
                + " ORDER BY LPCM.LearningPathID, LPCM.DisplayOrder", userId).ToList();
        }

        /// <summary>
        /// Returns list of all the courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>List of all the courses for user.</returns>
        public async Task<IEnumerable<CommonModel>> GetCoursesForUserAsync(int userId)
        {
            // [todo:scaling] use UserCourseEnrollments table
            List<int> listUserCourseIds = await this.DbContext.Database.SqlQuery<int>(
                "SELECT [Course].[CourseID] AS[CourseID] FROM[MSLCatalog].[Course] AS [Course] "
                + "LEFT OUTER JOIN[MSLCatalog].[CourseUsers] AS[CU] "
                + "ON([Course].[CourseID] = [CU].[CourseId]) AND([CU].[UserId] = @p0) "
                + "WHERE([Course].[IsPublished] = 1) AND ([CU].[UserId] = @p0 OR[Course].[CourseRegistrationFlow] = 1)"
                + "GROUP BY [Course].[CourseID]", userId)
                .ToListAsync();

            return listUserCourseIds.Select(userCourseId => new CommonModel
            {
                Id = userCourseId
            });
        }

        /// <summary>
        /// Checks if a course has quiz
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>True if course has quiz else false</returns>
        public bool CheckIfCourseHasQuizes(int courseId)
        {
            return (from ci in this.DbContext.CourseItems
                    join kc in this.DbContext.KC
                    on ci.CourseItemId equals kc.CourseItemId
                    select ci).Any(ci => ci.CourseId == courseId);
        }

        /// <summary>
        /// Returns registered courses for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>Returns list of course users</returns>
        public Task<List<spGetRegisteredCourses_Result>> GetRegisteredCoursesForUserAsync(int userId, int contentLanguage)
        {
            return this.DbContext.Database.SqlQuery<spGetRegisteredCourses_Result>(
                "EXEC [MSLCatalog].[spGetRegisteredCourses] @userId, @contentLanguage",
                new SqlParameter("@userId", userId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@contentLanguage", contentLanguage)
                {
                    SqlDbType = SqlDbType.Int
                }).ToListAsync();
        }

        /// <inheritdoc />
        public Task<List<spGetRegisteredCoursesV2_Result>> ListRegisteredCoursesForUserAsync(int userId, int contentLanguage)
        {
            return this.DbContext.Database.SqlQuery<spGetRegisteredCoursesV2_Result>(
                "EXEC [MSLCatalog].[spGetRegisteredCoursesV2] @userId, @contentLanguage",
                new SqlParameter("@userId", userId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@contentLanguage", contentLanguage)
                {
                    SqlDbType = SqlDbType.Int
                }).ToListAsync();
        }

        /// <inheritdoc />
        public Task<List<spListRegisteredLearningPathCourses_Result>> ListLearningPathCoursesForUserAsync(int userId)
        {
            return this.DbContext.Database.SqlQuery<spListRegisteredLearningPathCourses_Result>(
                "EXEC [MSLCatalog].[spListRegisteredLearningPathCourses] @userId",
                new SqlParameter("@userId", userId)
                {
                    SqlDbType = SqlDbType.Int
                }).ToListAsync();
        }

        /// <summary>
        /// Courses for the instructor email address.
        /// </summary>
        /// <param name="emailAddress">Admin email address</param>
        /// <returns>Returns list courses for the instructor email.</returns>
        public Task<List<spGetCoursesForInstructor_Result>> GetCourseForInstructorAsync(string emailAddress)
        {
            return this.DbContext.Database.SqlQuery<spGetCoursesForInstructor_Result>(
                "EXEC [MSLCatalog].[spGetCoursesForInstructor] @instructorEmailId",
                new SqlParameter("@instructorEmailId", emailAddress)
                {
                    SqlDbType = SqlDbType.VarChar
                }).ToListAsync();
        }

        /// <summary>
        /// Gets the course for default org asynchronous.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns list course for default org.
        /// </returns>
        public Task<List<spGetCoursesForDefaultOrg_Result>> GetCourseForDefaultOrgAsync(string emailAddress)
        {
            return this.DbContext.Database.SqlQuery<spGetCoursesForDefaultOrg_Result>(
                "EXEC [MSLCatalog].[spGetCoursesForDefaultOrg] @instructorEmailId",
                new SqlParameter("@instructorEmailId", emailAddress)
                {
                    SqlDbType = SqlDbType.VarChar
                }).ToListAsync();
        }

        /// <summary>
        /// Returns registered courses for user assigned through the Learning paths
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <returns>Returns list of courses for learning paths</returns>
        public Task<List<LearningPathCourseWrapper>> GetRegisteredLearningPathCoursesForUserAsync(int userId)
        {
            return this.DbContext.LearningPathUserActivity
                    .Where(lpu => lpu.UserID == userId)
                    .Join(this.DbContext.LearningPath, lpu => lpu.LearningPathID, lp => lp.LearningPathID, (lpu, lp) => new
                    {
                        lp.LearningPathID,
                        lp.Name,
                        lp.LocalizedNames,
                        lp.Description,
                        lp.LocalizedDescriptions,
                        lp.DefaultLanguageCode,
                        lp.IconFileURL,
                        lp.OrderRestrictionEnabled,
                        lpu.CertificateStatus,
                        lpu.CertificateUrl
                    })
                    .Join(this.DbContext.LearningPathCourseMap, lp => lp.LearningPathID, lpcm => lpcm.LearningPathID, (lp, lpcm) => new
                    {
                        lp.LearningPathID,
                        lp.Name,
                        lp.LocalizedNames,
                        lp.Description,
                        lp.LocalizedDescriptions,
                        lp.DefaultLanguageCode,
                        lp.IconFileURL,
                        lp.OrderRestrictionEnabled,
                        lpcm.CourseID,
                        lpcm.DisplayOrder,
                        lp.CertificateStatus,
                        lp.CertificateUrl
                    })
                    .OrderBy(lpc => lpc.LearningPathID)
                    .ThenBy(lpc => lpc.DisplayOrder)
                    .Select(lpc => new LearningPathCourseWrapper
                    {
                        CourseId = lpc.CourseID,
                        LearningPathId = lpc.LearningPathID,
                        DisplayOrder = lpc.DisplayOrder,
                        LearningPathName = lpc.Name,
                        LearningPathDescription = lpc.Description,
                        LearningPathLocalizedNames = lpc.LocalizedNames,
                        LearningPathLocalizedDescriptions = lpc.LocalizedDescriptions,
                        LearningPathDefaultLanguageCode = lpc.DefaultLanguageCode,
                        LearningPathLogo = lpc.IconFileURL,
                        IsOrderRestrictionEnabled = lpc.OrderRestrictionEnabled,
                        CertificateStatus = lpc.CertificateStatus,
                        CertificateUrl = lpc.CertificateUrl
                    }).ToListAsync();
        }

        /// <summary>
        /// Get all self and auto-enrolled courses with category details
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>List Courses which is alphabetically sorted first based on Category name and then course name</returns>
        public List<CommonModel> GetAllSelfAndAutoEnrolledCourses(int userId, int contentLanguage, int orgId)
        {
            // [todo:scaling] check why CourseUsers is referenced in this query
            List<CourseLibraryModel> courseList = this.DbContext.Database.SqlQuery<CourseLibraryModel>(
                "SELECT course.CourseID		AS CourseId,"
                + "offer.OfferID AS ParentId,"
                + "offer.OfferName AS ParentName,"
                + "offer.LocalizedOfferNames AS LocalizedParentNames,"
                + "offer.DefaultLanguageCode AS ParentDefaultLanguageCode,"
                + "offer.OfferDesc AS ParentDescription,"
                + "offer.Logo AS ParentLogo,"
                + "course.CourseName AS Name,"
                + "course.ParentCourseId AS ParentCourseId,"
                + "course.ContentLanguage AS ContentLanguage,"
                + "course.Description AS Description,"
                + "course.CourseIconFileURL AS Logo,"
                + "CASE WHEN(courseUser.UserId = @p0 OR @p0 > 0 AND course.CourseRegistrationFlow = 1) THEN 'true' ELSE 'false' END AS IsRegistered,"
                + "COUNT(courseItems.CourseItemId)     AS ChildCount,"
                + "course.CourseRegistrationFlow AS EnrollmentType, "
                + "course.ImportContentType AS ImportContentType, "
                + "course.ImportContentURL AS ImportContentURL"
                + " FROM [MSLCatalog].[Offer] offer"
                + " JOIN [MSLCatalog].[OfferProduct] offerProduct ON offer.OfferID = offerProduct.OfferID"
                + " JOIN [MSLCatalog].[Course] course ON offerProduct.CourseID = course.CourseID"
                + " LEFT OUTER JOIN [MSLCatalog].[CourseUsers] courseUser ON(course.CourseID = courseUser.CourseId OR (course.ParentCourseId = courseUser.CourseId AND course.ContentLanguage = @p1)) AND courseUser.UserId = @p0"
                + " JOIN [MSLCatalog].[CourseItems] courseItems ON course.CourseID = courseItems.CourseId"
                + " WHERE course.IsPublished = 1 AND courseItems.IsPublished = 1 AND(course.CourseRegistrationFlow = 1 OR (course.CourseRegistrationFlow = 2 AND (course.OrgId = @p2 OR courseUser.UserId IS NOT NULL OR @p3 = 0 OR (course.OrgId = 1 AND @p4 = 1))))"
                + " GROUP BY course.CourseID, offer.OfferID, offer.OfferName, offer.LocalizedOfferNames, offer.DefaultLanguageCode, offer.OfferDesc, offer.Logo, course.CourseName, course.Description, course.CourseIconFileURL, courseUser.UserId, course.CourseRegistrationFlow, course.ContentLanguage, course.ParentCourseId, course.ImportContentType, course.ImportContentURL "
                + " ORDER BY offer.OfferName, course.CourseName",
                userId,
                contentLanguage,
                orgId,
                ConfigHelper.IsMultiOrgDeployment ? 1 : 0,
                ConfigHelper.IsMultiOrgDeployment && ConfigHelper.IsGlobalContentEnabled ? 1 : 0 /*Show self enrolled course in Common Org */)
                .ToList();

            List<CommonModel> commonModels = new List<CommonModel>();
            courseList.ForEach(x =>
            {
                CommonModel commonModel = new CommonModel();
                commonModel.Logo = ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo);
                commonModel.Id = x.CourseId;
                commonModel.ParentId = x.ParentId;
                commonModel.ParentName = x.ParentName;
                commonModel.LocalizedParentNames = x.LocalizedParentNames;
                commonModel.ParentDefaultLanguageCode = x.ParentDefaultLanguageCode;
                commonModel.ParentDescription = x.ParentDescription;
                commonModel.ParentLogo = x.ParentLogo;
                commonModel.Name = x.Name;
                commonModel.ImportContentType = (ImportContentType)x.ImportContentType;
                commonModel.ImportContentURL = x.ImportContentURL;
                commonModel.Description = x.Description;
                commonModel.IsRegistered = x.IsRegistered.Equals("true");
                commonModel.EnrollmentType = x.EnrollmentType;
                commonModel.ParentCourseId = x.ParentCourseId;
                commonModel.ContentLanguage = ((ContentLanguage)x.ContentLanguage).ToString().Replace("_", "-");
                commonModels.Add(commonModel);
            });

            return commonModels;
        }

        /// <summary>
        /// Returns list of all L2s
        /// </summary>
        /// <param name="includeAutoEnroll">Boolean to check if we want to include auto enroll</param>
        /// <returns>List of Common model for all L2s</returns>
        public List<CommonModel> GetAllL2s(bool includeAutoEnroll)
        {
            return (from offer in this.DbContext.Offer
                    join offerProduct in this.DbContext.OfferProduct on offer.OfferID equals offerProduct.OfferID
                    join course in this.DbContext.Course on offerProduct.CourseID equals course.CourseID
                    where course.IsPublished == true && (includeAutoEnroll ? (course.CourseRegistrationFlow == (byte)CourseRegistrationFlow.SelfSignup || course.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll) : course.CourseRegistrationFlow == (byte)CourseRegistrationFlow.SelfSignup)
                    select new CommonModel()
                    {
                        Id = offer.OfferID,
                        Name = offer.OfferName,
                        Description = offer.OfferDesc,
                        Logo = offer.Logo
                    }).Distinct().ToList();
        }

        /// <summary>
        /// Get courses in Organization
        /// </summary>
        /// <param name="orgId"> the org id</param>
        /// <returns>list of courses</returns>
        public List<int> GetCoursesInOrg(int orgId)
        {
            return this.DbContext.Course.Where(x => x.OrgId == orgId).Select(x => x.CourseID).Distinct().ToList();
        }

        /// <summary>
        /// Publish course items
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        public void PublishCourseItems(int courseId, int userId)
        {
            this.DbContext.spPublishCourseItems(courseId, userId);
        }

        /// <summary>
        /// Modify the course
        /// </summary>
        /// <param name="courseId">Identifier of the course to mark</param>
        /// <param name="changedCourse">New course metadata Object</param>
        public void ModifyCourse(int courseId, DataAccess.Entities.Course changedCourse)
        {
            DataAccess.Entities.Course course = this.DbContext.Course.Where(c => c.CourseID == courseId).FirstOrDefault();
            ClassPropertyHelper.CopyProperties(changedCourse, new DataAccess.Entities.Course().GetType(), course, true);
            this.DbContext.Entry(course).State = System.Data.Entity.EntityState.Modified;
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Delete course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        public void Delete(int courseId, int userId)
        {
            this.DbContext.spDeleteCourse(courseId, userId);
        }

        /// <inheritdoc/>
        public int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata)
        {
            ObjectParameter courseId = new ObjectParameter("courseId", 0);
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));

            Enum.TryParse(courseMetadata.ContentLanguage.Replace("-", "_").ToUpper(), out ContentLanguage contentLanguage);
            this.DbContext.spCreateMasterCourse(
                                                courseMetadata.CourseName,
                                                courseMetadata.CourseDesc,
                                                categoryId,
                                                courseMetadata.ImgUrl,
                                                userId,
                                                Convert.ToInt32(courseMetadata.CourseRegistrationFlow, CultureInfo.InvariantCulture),
                                                Convert.ToByte(courseMetadata.CertificateStatus, CultureInfo.InvariantCulture),
                                                Convert.ToByte(courseMetadata.LearningFlowType, CultureInfo.InvariantCulture),
                                                courseMetadata.CertificateTemplateId,
                                                courseMetadata.FeedbackFormUrl,
                                                (int)contentLanguage,
                                                courseMetadata.ParentCourseId,
                                                (int)courseMetadata.ImportContentType,
                                                courseMetadata.ImportContentURL,
                                                courseMetadata.Uuid,
                                                courseMetadata.OfflineSync,
                                                courseId,
                                                errorCodeParam);

            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorCreateCourseGeneric;

            if (errorCode != 0)
            {
                if (errorCode == ErrorResourceCode.ErrorCertificateTemplateNotFound)
                {
                    throw new SangamException(ErrorResource.ErrorCertificateTemplateNotFound, ErrorResourceCode.ErrorCertificateTemplateNotFound, HttpStatusCode.NotFound, Severity.Minor);
                }
                else if (errorCode == ErrorResourceCode.ErrorOrganizationNotFound)
                {
                    throw new SangamException(ErrorResource.ErrorOrganizationNotFound, ErrorResourceCode.ErrorOrganizationNotFound, HttpStatusCode.NotFound, Severity.Minor);
                }
                else
                {
                    throw new SangamException(ErrorResource.ErrorCreateCourseGeneric, ErrorResourceCode.ErrorCreateCourseGeneric, HttpStatusCode.InternalServerError, Severity.Significant);
                }
            }

            return Convert.ToInt32(courseId.Value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Gets all courses inside a category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user id</param>
        /// <returns>List of courses</returns>
        public List<DataAccess.Entities.Course> GetCoursesByCategory(int categoryId, int userId)
        {
            ObjectParameter canAdminCategory = new ObjectParameter("canAdmin", false);
            this.DbContext.spCanAdminOffer(userId, categoryId, string.Empty, canAdminCategory);
            if (!Convert.ToBoolean(canAdminCategory.Value))
            {
                throw new SangamException(ErrorResource.ErrorUserCategoryPermissionDenied, ErrorResourceCode.ErrorUserCategoryPermissionDenied, HttpStatusCode.Forbidden, LoggingConstants.Severity.Minor);
            }

            return this.DbContext.OfferProduct.Where(x => x.OfferID == categoryId)
                                                .Join(this.DbContext.Course, x => x.CourseID, y => y.CourseID, (op, c) => new { op, c })
                                                .Select(x => x.c)
                                                .ToList();
        }

        /// <summary>
        /// Gets all the course icon url where its not null or empty
        /// </summary>
        /// <returns>List of course icons</returns>
        public List<string> GetAllCourseIconURLs()
        {
            List<string> courseIconUrls = this.DbContext.Course
                                                        .Where(c => c.CourseIconFileURL != null && !c.CourseIconFileURL.Equals(string.Empty))
                                                        .Select(c => c.CourseIconFileURL)
                                                        .ToList();

            courseIconUrls.ForEach(x => x = ContentDeliveryHelper.GetAbsoluteContentUrl(x));
            return courseIconUrls;
        }

        /// <summary>
        /// Gets a list of course ids for all auto enrolled courses
        /// </summary>
        /// <returns>List of auto enrolled course ids</returns>
        public IEnumerable<int> GetAutoEnrollPublishedCourseIds()
        {
            return this.DbContext.Course.Where(x => x.IsPublished && x.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll)
                                        .Select(x => x.CourseID);
        }

        /// <summary>
        /// Gets a list of course ids for all admin managed courses
        /// </summary>
        /// <returns>List of admin managed course ids</returns>
        public IEnumerable<int> GetAdminManagedPublishedCourseIds()
        {
            return this.DbContext.Course.Where(x => x.IsPublished && x.CourseRegistrationFlow == (byte)CourseRegistrationFlow.AdminManaged)
                                        .Select(x => x.CourseID);
        }

        /// <summary>
        /// Gets a list of course ids for all offline sync enabled courses
        /// </summary>
        /// <returns>List of offline sync enabled course ids</returns>
        public List<int> GetOfflineSyncCourseIds()
        {
            return this.DbContext.Course.Where(x => x.OfflineSync && x.IsPublished).Select(x => x.CourseID).ToList();
        }

        /// <summary>
        /// Update the learning path completion status for the user after completion of a course
        /// </summary>
        /// <param name="userId">The user Identifier.</param>
        /// <param name="courseId">The course Identifier</param>
        public void UpdateLearningPathCompletionStatus(int userId, int courseId)
        {
            this.DbContext.spUpdateLearningPathCompletionStatus(userId, courseId);
        }

        /// <summary>
        /// Get groups for the course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Groups for the course</returns>
        public Task<List<CourseGroupInfo>> GetCourseGroupsAsync(int courseId)
        {
            return this.DbContext.CourseGroup
                    .Where(cg => cg.CourseId == courseId)
                    .Join(this.DbContext.Group, cg => cg.GroupID, g => g.GroupID, (cg, g) => new { g.GroupID, g.GroupName, g.Rules, cg.Priority, cg.CourseGroupID })
                    .Select(cgi => new CourseGroupInfo
                    {
                        CourseGroupId = cgi.CourseGroupID,
                        CourseId = courseId,
                        GroupId = cgi.GroupID,
                        GroupInfo = new GroupInfo
                        {
                            GroupId = cgi.GroupID,
                            GroupName = cgi.GroupName,
                            Rules = cgi.Rules
                        },
                        Priority = ((CoursePriority)cgi.Priority).ToString()
                    })
                    .ToListAsync();
        }

        /// <summary>
        /// Get course by UUID
        /// </summary>
        /// <param name="courseUUID">Course UUID</param>
        public Task<DataAccess.Entities.Course> GetCourseByUUIDAsync(string courseUUID)
        {
            Guid courseGUID = Guid.Parse(courseUUID);
            return this.DbContext.Course.FirstOrDefaultAsync(c => c.Uuid == courseGUID);
        }

        /// <summary>
        /// Get product of course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        public Offer GetProduct(int courseId)
        {
            return this.DbContext.Course
                .FirstOrDefault(c => c.CourseID == courseId)
                .OfferProduct.First().Offer;
        }

        /// <inheritdoc/>
        public async Task UpdateCoursesOrganizationAsync(List<int> courseIds, int orgId)
        {
            List<DataAccess.Entities.Course> courses = await this.DbContext.Course.Where(c => courseIds.Contains(c.CourseID)).ToListAsync();

            foreach (var course in courses)
            {
                course.OrgId = orgId;
            }

            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc />
        public Task<bool> CheckUserCourseEnrollmentViaGroupAsync(int courseId, int userId)
        {
            return this.DbContext.Database.SqlQuery<bool>(
                "SELECT " +
                "   CASE WHEN EXISTS " +
                "   (" +
                "       SELECT 1 " +
                "       FROM [MSLCatalog].[GroupUser] AS GU " +
                "       INNER JOIN [MSLCatalog].[CourseGroup] AS CG " +
                "       ON GU.[groupId] = CG.[groupId] AND GU.[userId] = @userId AND CG.[courseId] = @courseId" +
                "   ) " +
                "   THEN CAST(1 AS BIT) " +
                "   ELSE CAST(0 AS BIT) " +
                "   END ",
                new SqlParameter("@userId", userId),
                new SqlParameter("@courseId", courseId)).SingleAsync();
        }

        /// <inheritdoc />
        public async Task UpdateCourseSummaryStatusAsync(int courseId, int summaryGenerationStatus)
        {
            var course = await this.DbContext.Course.FirstOrDefaultAsync(c => c.CourseID == courseId);
            course.SummaryGenerationStatus = summaryGenerationStatus;
            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<int> GetCourseSummaryGenerationStatusAsync(int courseId)
        {
            return await this.DbContext.Course.Where(c => c.CourseID == courseId).Select(c => c.SummaryGenerationStatus).FirstOrDefaultAsync();
        }

        /// <inheritdoc />
        public async Task<int> GetContentLanguageCodeAsync(int courseId)
        {
            return await this.DbContext.Course.Where(c => c.CourseID == courseId).Select(c => c.ContentLanguage).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Checks if the user can perform course related operations for the given course
        /// </summary>
        /// <param name="courseId">course Id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if it is a learner perform operation or false</returns>
        public async Task<bool> CanPerformCourseLearnerOperationsAsync(int courseId, int userId)
        {
            SqlParameter errorCodeParam = new SqlParameter("@errorCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC [MSLCatalog].[spCheckValidCourseAndUserAccess] @courseId, @userId, @errorCode = @errorCode OUTPUT",
                new SqlParameter("@courseId", courseId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@userId", userId)
                {
                    SqlDbType = SqlDbType.Int
                },
                errorCodeParam);            

            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorUserCoursePermissionDenied;
            return errorCode == 0;
        }
    }
}
