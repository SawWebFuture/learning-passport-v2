// ***********************************************************************
// <copyright file="AdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Newtonsoft.Json;

    /// <summary>
    /// Class AnalyticsServiceInternal
    /// // [TODO] As analytics API are increasing, we should start moving them to the appropriate controller.
    /// </summary>
    /// <seealso cref="IAdminServiceInternal" />
    public class AdminServiceInternal : IAdminServiceInternal
    {
        /// <summary>
        /// The learners in course analytics size
        /// </summary>
        private const int LearnersInCourseAnalyticsSize = 1000;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instace of IDataAccessFactory.</param>
        /// <param name="secureAccessHelper">Instance of Secure Acceess Helper</param>
        /// <param name="configHelper">The configuration helper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        public AdminServiceInternal(
            IDataAccessFactory dataAccessFactory,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            MaskingHelper maskingHelper,
            AuthorizationManager authorizationManager)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.maskingHelper = maskingHelper;
            this.authorizationManager = authorizationManager;
        }

        /// <summary>
        /// Gets the categories and modules.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="fetchPublishedCourses">If flag is set, only published courses are fetched.</param>
        /// <returns>Model containing Categories and modules</returns>
        public async Task<HomeModel> GetCategoriesAndCoursesForAdminAsync(MlxUser currentUser, bool fetchPublishedCourses = false)
        {
            // Fetch all categories and courses.
            // If api caller role is not super admin.
            // Filter out the categories and courses based on the api caller role.
            // If api caller is category admin. Find all the categories he/she is admin of.
            //  Filter out those categories and return.
            // If api caller is course admin. Find all the courses he/she is admin of.
            //  Filter out those courses and return.
            // Additionally if current deployment is multi org and global content feature is switched on.
            HomeModelLocalized localizedModel = dataAccessFactory.GetOfferAdminInstance().GetL2sAndL3sForAdmin(fetchPublishedCourses);
            List<CategoryListInfo> offersList = new List<CategoryListInfo>();
            List<CourseCategoryInfo> courseItemsList = new List<CourseCategoryInfo>();

            localizedModel.Offers?.ForEach(localizedCategory =>
            {
                List<LocalizedData> names = new List<LocalizedData>();
                if (!string.IsNullOrWhiteSpace(localizedCategory.LocalizedNames))
                {
                    names = JsonConvert.DeserializeObject<List<LocalizedData>>(localizedCategory.LocalizedNames);
                }

                CategoryListInfo offer = new CategoryListInfo
                {
                    Id = localizedCategory.Id,
                    Name = localizedCategory.Name,
                    Names = names,
                    DefaultLanguageCode = localizedCategory.DefaultLanguageCode,
                    Logo = localizedCategory.Logo,
                    OrganizationId = localizedCategory.OrganizationId,
                    OrganizationName = localizedCategory.OrganizationName,
                };

                offersList.Add(offer);
            });

            localizedModel.CourseItems?.ForEach(localizedCourse =>
            {
                List<LocalizedData> names = new List<LocalizedData>();
                if (!string.IsNullOrWhiteSpace(localizedCourse.LocalizedParentNames))
                {
                    names = JsonConvert.DeserializeObject<List<LocalizedData>>(localizedCourse.LocalizedParentNames);
                }

                CourseCategoryInfo courseItem = new CourseCategoryInfo
                {
                    Id = localizedCourse.Id,
                    ParentId = localizedCourse.ParentId,
                    Name = localizedCourse.Name,
                    ParentName = localizedCourse.ParentName,
                    ParentNames = names,
                    ParentDefaultLanguageCode = localizedCourse.ParentDefaultLanguageCode,
                    Description = localizedCourse.Description,
                    Logo = localizedCourse.Logo,
                    OrganizationId = localizedCourse.OrganizationId,
                    OrganizationName = localizedCourse.OrganizationName,
                    EnrollmentType = localizedCourse.EnrollmentType,
                    IsCertificate = localizedCourse.IsCertificate,
                    ContentLanguage = localizedCourse.ContentLanguage,
                    ParentCourseId = localizedCourse.ParentCourseId,
                    LearningFlowType = localizedCourse.LearningFlowType,
                    CertificateTemplateId = localizedCourse.CertificateTemplateId,
                    NumPublishedLessons = localizedCourse.NumPublishedLessons,
                    NumPublishedKCs = localizedCourse.NumPublishedKCs,
                    FeedbackFormUrl = localizedCourse.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)localizedCourse.ImportContentType,
                    ImportContentURL = localizedCourse.ImportContentURL,
                    OfflineSync = localizedCourse.OfflineSync,
                    SummaryGenerationStatus = localizedCourse.SummaryGenerationStatus
                };
                courseItemsList.Add(courseItem);
            });

            var model = new HomeModel
            {
                Offers = offersList,
                CourseItems = courseItemsList
            };

            HashSet<CategoryListInfo> offers = new HashSet<CategoryListInfo>();
            HashSet<CourseCategoryInfo> courseItems = new HashSet<CourseCategoryInfo>();

            if (!authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator))
            {
                if (authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.Administrator))
                {
                    HashSet<int> offerIds = dataAccessFactory.GetOfferAdminInstance().GetOfferForAdminEmail(currentUser.EmailAddress).Select(op => op.OfferId).ToHashSet();

                    var administratorOffers = model.Offers.Where(x => offerIds.Contains(x.Id)).ToHashSet();
                    offers.UnionWith(administratorOffers);

                    var administratorCourseItems = model.CourseItems.Where(x => offerIds.Contains(x.ParentId)).ToHashSet();
                    courseItems.UnionWith(administratorCourseItems);
                }

                if (authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.Instructor))
                {
                    var instructorCourses = await dataAccessFactory.GetCourseInstance().GetCourseForInstructorAsync(currentUser.EmailAddress);

                    HashSet<int> courseIds = instructorCourses.Select(c => c.CourseID).ToHashSet();
                    var instructorCourseItems = model.CourseItems.Where(x => courseIds.Contains(x.Id)).ToHashSet();
                    courseItems.UnionWith(instructorCourseItems);

                    HashSet<int> parentIds = instructorCourseItems.Select(c => c.ParentId).ToHashSet();
                    var instructorOffers = model.Offers.Where(x => parentIds.Contains(x.Id)).ToHashSet();
                    offers.UnionWith(instructorOffers);
                }

                // Fetch all course & category in Default Org, when the deployment is multi-org and IsGlobalContentEnabled flag is enabled.
                if (configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent()
                    && (authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.Administrator) || authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.Instructor)))
                {
                    List<spGetCoursesForDefaultOrg_Result> defaultOrgCourses = await dataAccessFactory.GetCourseInstance().GetCourseForDefaultOrgAsync(currentUser.EmailAddress);

                    HashSet<int> courseIds = defaultOrgCourses.Where(c => c.HasEditAccess == 0).Select(c => c.CourseID).ToHashSet();
                    List<CourseCategoryInfo> commonCourseItems = model.CourseItems.Where(x => courseIds.Contains(x.Id)).ToList();
                    commonCourseItems.ForEach(x => x.HasEditAccess = false); // set edit access as false for default course, where the admin does not have edit access
                    courseItems.UnionWith(commonCourseItems.ToHashSet());

                    HashSet<int> parentIds = commonCourseItems.Select(c => c.ParentId).ToHashSet();
                    List<CategoryListInfo> commonCategory = model.Offers.Where(x => parentIds.Contains(x.Id)).ToList();
                    commonCategory.ForEach(x => x.HasEditAccess = false); // set edit access as false for default category, where the admin does not have edit access
                    offers.UnionWith(commonCategory.ToHashSet());
                }

                model.CourseItems = courseItems.ToList();
                model.Offers = offers.ToList();
            }

            // update blob api path for logo and image urls
            model.CourseItems?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(x.Logo));
            model.RestrictedCourseItems?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(x.Logo));
            model.Offers?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(x.Logo));

            return model;
        }

        /// <summary>
        /// Manages the super administrators.
        /// </summary>
        /// <returns>Returns list of Super administrators</returns>
        public SuperAdminsModel GetSuperAdmins()
        {
            var model = dataAccessFactory.GetUserInstance().GetSuperAdmins();
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(model, typeof(Mlx.Models.User));
            }

            return new SuperAdminsModel { SuperAdminDetails = model };
        }

        /// <inheritdoc/>
        public AllUsersModel GetOrganizationUsers(int? orgId, string orgName, int skip, int pageSize)
        {
            OrganizationDTO org;
            if (orgId.HasValue)
            {
                org = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByIdNew(orgId.Value);
            }
            else
            {
                org = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByName(orgName);
            }

            (List<MlxUser> users, int totalUsers) = dataAccessFactory.GetUserInstance().GetOrganizationUsers(org.Id, skip, pageSize);
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(users, typeof(Mlx.Models.MlxUser));
            }

            var model = new AllUsersModel
            {
                UserDetails = users,
                TotalUsers = totalUsers
            };

            if (skip + pageSize < totalUsers)
            {
                model.NextPageLink = "?skip=" + (skip + pageSize) + "&pageSize=" + pageSize;
            }

            return model;
        }

        /// <inheritdoc/>
        public AllUsersModel GetAll(int skip, int pageSize)
        {
            (List<MlxUser> users, int totalUsers) = dataAccessFactory.GetUserInstance().GetAll(skip, pageSize);
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(users, typeof(Mlx.Models.MlxUser));
            }

            var model = new AllUsersModel
            {
                UserDetails = users,
                TotalUsers = totalUsers
            };
            
            if (model.UserDetails != null)
            {
                foreach (Mlx.Models.MlxUser mlxUser in model.UserDetails)
                {
                    mlxUser.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(mlxUser.ProfilePicUrl);
                }
            }

            if (skip + pageSize < totalUsers)
            {
                model.NextPageLink = "?skip=" + (skip + pageSize) + "&pageSize=" + pageSize;
            }

            return model;
        }

        /// <summary>
        /// Shows the accessible offers.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>Returns view results</returns>
        public async Task<AccessibleCategoriesAndCoursesModel> GetAccessibleOffersAndCoursesAsync(int userId)
        {
            var model = new AdminViewAnalyticsModel();

            // Perform the data fetch tasks in parallel
            int coursesCount = 0, lessonsCount = 0, quizzesCount = 0;
            Task coursesDataTask = Task.Run(() =>
            {
                CourseAnalyticsDTO courseAnalyticsData = dataAccessFactory.GetAdministratorAnalyticsInstance().GetCourseAnalyticsData();

                coursesCount = courseAnalyticsData.CoursesCount;
                lessonsCount = courseAnalyticsData.LessonsCount;
                quizzesCount = courseAnalyticsData.QuizzesCount;

                model.TopModulesByCompletion = courseAnalyticsData.TopModulesByCompletion;
                model.TopModulesByEnrollment = courseAnalyticsData.TopModulesByEnrollment;
                model.ModulesNotCompletedList = courseAnalyticsData.ModulesNotCompletedList;
                model.ModulesWithNoEnrollmentsList = courseAnalyticsData.ModulesNotCompletedList;
            });

            int categoriesCount = 0;
            int? courseCompletions = 0;
            Task categoriesDataTask = Task.Run(() =>
            {
                CategoryAnalyticsDTO categoryAnalyticsData = dataAccessFactory.GetAdministratorAnalyticsInstance().GetCategoryAnalyticsData(userId);

                categoriesCount = categoryAnalyticsData.CategoriesCount;
                courseCompletions = categoryAnalyticsData.CourseCompletions;
                model.Categories = categoryAnalyticsData.CategoryData;
            });

            int learnersEnrolled = 0;
            Task learnersOverTimeDataTask = Task.Run(() =>
            {
                LearnerAnalyticsOverTimeDTO learnerAnalyticsOverTimeData = dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnerAnalyticsDataOverTime();

                learnersEnrolled = learnerAnalyticsOverTimeData.LearnersEnrolled;
                model.LearnersEnrolledOverTime = learnerAnalyticsOverTimeData.LearnersEnrolledOverTimeData;
            });

            Task courseUsersOverTimeDataTask = Task.Run(() =>
            {
                model.CourseEnrollmentsAndCompletionsOverTime = dataAccessFactory.GetAdministratorAnalyticsInstance().GetCourseUserDataOverTime();
            });

            // Wait for all the tasks to get completed
            await Task.WhenAll(coursesDataTask, categoriesDataTask, learnersOverTimeDataTask, courseUsersOverTimeDataTask);

            return new AccessibleCategoriesAndCoursesModel
            {
                Model = model,
                CategoriesCount = categoriesCount,
                CoursesCount = coursesCount,
                LessonsCount = lessonsCount,
                QuizzesCount = quizzesCount,
                LearnersEnrolled = learnersEnrolled,
                CourseCompletions = courseCompletions
            };
        }

        /// <summary>
        /// Shows the accessible courses.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>Returns view results</returns>
        public AccessibleCoursesModel GetAccessibleCourses(int offerId)
        {
            return dataAccessFactory.GetAdministratorAnalyticsInstance().GetCategoryAnalyticsReport(offerId);
        }

        /// <summary>
        /// Get learner analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="searchTerm">The optional search term.</param>
        /// <returns>Returns string of users with analytics.</returns>
        public string GetLearnerAnalyticsForCourse(int courseId, string searchTerm)
        {
            var learnersInCourseAnalytics = dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnersInCourseAnalytics(courseId, 0, LearnersInCourseAnalyticsSize, searchTerm);
            learnersInCourseAnalytics = ProcessUserListForMaximumPerformanceInChildCourses(learnersInCourseAnalytics).ToList();
            
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(learnersInCourseAnalytics, typeof(LearnerAnalyticsDTO));
            }

            return JsonConvert.SerializeObject(learnersInCourseAnalytics.ToArray(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
        }

        /// <summary>
        /// Get lesson analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns lesson analytics model.</returns>
        public LessonAnalyticsModel GetLessonAnalyticsForCourse(int courseId)
        {
            return dataAccessFactory.GetAdministratorAnalyticsInstance().GetLessonAnalyticsForCourse(courseId);
        }

        /// <summary>
        /// Get quiz analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns quiz analytics model.</returns>
        public QuizAnalyticsModel GetQuizAnalyticsForCourse(int courseId)
        {
            return dataAccessFactory.GetAdministratorAnalyticsInstance().GetQuizAnalyticsForCourse(courseId);
        }

        /// <summary>
        /// Get course user graph analytics and course data.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="offerId">The offerId identifier</param>
        /// <returns>Returns course user graph analytics model.</returns>
        public async Task<CourseUserGraphAnalyticsAndMetaModel> GetCourseUsersGraphAndCourseDataAsync(int courseId, int offerId)
        {
            CourseUserGraphAnalyticsAndMetaModel analyticsModel = new CourseUserGraphAnalyticsAndMetaModel();
            (analyticsModel.LearnersEnrolledOverTime, analyticsModel.CourseEnrollmentsAndCompletionsOverTime) = dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnersEnrollmentDataOverTime(courseId);
            var course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
            analyticsModel.CourseName = course.CourseName;
            analyticsModel.CourseId = courseId;
            analyticsModel.OfferId = offerId;
            analyticsModel.LearnersEnrolled = course.NumCourseEnrollments;
            analyticsModel.CourseCompletions = course.NumCourseCompletions;
            analyticsModel.OfferName = (await dataAccessFactory.GetCategoryInstance().GetAsync(offerId)).CategoryName;

            return analyticsModel;
        }

        /// <summary>
        /// Get job's current progress
        /// </summary>
        /// <param name="jobId">Job id</param>
        /// <returns>Job progress</returns>
        public async Task<AsyncJobProgress> GetAsyncJobProgressAsync(string jobId)
        {
            IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
            return await asyncJobProgressDao.GetJobProgressAsync(jobId);
        }

        /// <summary>
        /// Adds super admins.
        /// </summary>
        /// <param name="adminContacts">The admins to add.</param>
        /// <param name="userId">The user identifier.</param>
        public async Task AddGlobalAdminsAsync(ContactsDataHolder adminContacts, int userId)
        {
            var userDAO = dataAccessFactory.GetUserInstance();
            foreach (string adminContact in adminContacts.Contacts)
            {
                await userDAO.AddSuperAdminAsync(adminContact, userId);
            }
        }

        /// <summary>
        /// Deletes super admins.
        /// </summary>
        /// <param name="adminContacts">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        public async Task DeleteGlobalAdminsAsync(ContactsDataHolder adminContacts, int userId)
        {
            var userDAO = dataAccessFactory.GetUserInstance();
            foreach (string adminContact in adminContacts.Contacts)
            {
                await userDAO.DeleteSuperAdminAsync(adminContact, userId);
            }
        }

        /// <summary>Process child course list for fetching maximum performance for each learner in list.</summary>
        /// <param name="learnerListWithCourseAnalytics">The model entity.</param>
        /// <returns>Processed list of user which contain maximum performance among all the child courses.</returns>
        private List<LearnerAnalyticsDTO> ProcessUserListForMaximumPerformanceInChildCourses(List<LearnerAnalyticsDTO> learnerListWithCourseAnalytics)
        {
            Dictionary<int, LearnerAnalyticsDTO> finalResultsMap = new Dictionary<int, LearnerAnalyticsDTO>();
            learnerListWithCourseAnalytics.ForEach(data =>
            {
                if (finalResultsMap.ContainsKey(data.UserID))
                {
                    if (Convert.ToDouble(data.CourseCompletionPercentage.Equals(Constants.NotApplicableSP) ? Constants.ZeroString : data.CourseCompletionPercentage) >
                            Convert.ToDouble(finalResultsMap[data.UserID].CourseCompletionPercentage.Equals(Constants.NotApplicableSP) ? Constants.ZeroString : finalResultsMap[data.UserID].CourseCompletionPercentage))
                    {
                        finalResultsMap[data.UserID].CourseCompletionPercentage = data.CourseCompletionPercentage;
                        finalResultsMap[data.UserID].LessonsCompleted = data.LessonsCompleted;
                        finalResultsMap[data.UserID].AverageScore = data.AverageScore;
                        finalResultsMap[data.UserID].ContentLanguage = data.ContentLanguage;
                        finalResultsMap[data.UserID].QuizzesCompleted = data.QuizzesCompleted;
                    }

                    if (data.ParentCourseId == data.ModuleId)
                    {
                        finalResultsMap[data.UserID].ModuleName = data.ModuleName;
                    }
                }
                else
                {
                    finalResultsMap.Add(data.UserID, data);
                }
            });

            return new List<LearnerAnalyticsDTO>(finalResultsMap.Values);
        }
    }
}
