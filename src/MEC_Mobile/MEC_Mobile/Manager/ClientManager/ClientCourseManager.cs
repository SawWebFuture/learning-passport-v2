// ***********************************************************************
// <copyright file="ClientCourseManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;
    using Plugin.Connectivity;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="ClientCourseManager" />
    /// </summary>
    internal class ClientCourseManager : IClientCourseManager
    {
        /// <summary>
        /// Defines the loginObject
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Defines the ViewCourseListener
        /// </summary>
        public event ClientConstants.CourseResponseListener ViewCourseListener;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCourseManager> CCourseManager =
            new Lazy<ClientCourseManager>(() => new ClientCourseManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCourseManager"/> class from being created.
        /// </summary>
        private ClientCourseManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCourseManager Instance => CCourseManager.Value;

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void IClientCourseManager.DownloadCourse()
        {
        }

        /// <summary>
        /// The GetRegisteredLocalCourses
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public async Task<bool> GetRegisteredLocalCourses()
        {
            List<Category> savedRegisteredCategoryList = null;
            List<Course> savedCoursesList = null;

            try
            {
                // DB Layer Function to be called to get values from Database and Update UI
                savedRegisteredCategoryList = DBAbstractionLayer.Instance().GetDefaultDB().GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.Registered);
                savedCoursesList = this.PopulateSavedCoursesListFromCategories(savedRegisteredCategoryList);
                if (savedCoursesList.Count > 0)
                {
                    this.UpdateCoursesView(savedCoursesList, Status.Success, string.Empty);
                }
            }
            catch (ErrorManager.DBManagerError ex)
            {
                /**
                 * Ignore exception.
                 */
                Debug.WriteLine("Exception: {0}", ex.Message);
                return false;
            }

            return true;
        }

        /// <summary>
        /// The SetOrganizationDetails
        /// </summary>
        /// <param name="category">The category<see cref="Category"/></param>
        public void SetOrganizationDetails(Category category)
        {
            try
            {
                /**
                 * Job is sent to Thread pool to save course details 
                 */
                DBAbstractionLayer.Instance().GetDefaultDB().SetCategoryDetails(category);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The UpdateCoursesView
        /// </summary>
        /// <param name="couresList">The couresList<see cref="List{Course}"/></param>
        /// <param name="status">The status<see cref="Status"/></param>
        /// <param name="errorText">The errorText<see cref="string"/></param>
        /// <param name="broadcastCoursesPresent">The broadcastCoursesPresent<see cref="bool"/></param>
        private void UpdateCoursesView(List<Course> couresList, Status status, string errorText, bool broadcastCoursesPresent = false)
        {
            ViewEventArgs<Course> viewEventArgs = new ViewEventArgs<Course>();
            if (couresList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Course>(couresList);
            }
            else
            {
                viewEventArgs.Result = null;
            }

            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;
            viewEventArgs.NoConent = couresList?.Count == 0;
            viewEventArgs.BroadcastCoursesPresent = broadcastCoursesPresent;

            // In case of token refresh we are setting ViewCourseListener to null and when the call comes back to here in case of status other than token failure
            // the ViewCourseListener is still null which is misleading the ui updation.
            if (status != Status.RefreshTokenFailure && ViewCourseListener == null)
            {
                ViewCourseListener += CoursesViewModelLocator.CoursesViewModel.OnCoursesResult;
            }

            ViewCourseListener?.Invoke(this, viewEventArgs);

            // If the status is tokenfailure making ViewCourseItemsListener to null to avoid futher callback invoke
            if (status == Status.RefreshTokenFailure)
            {
                ViewCourseListener = null;
            }
        }

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="Course"/></returns>
        public Course GetCourseDetails(int Id)
        {
            Course course = null;
            try
            {
                /**
                 * Read course details
                 */
                course = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseDetails(Id);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }

            return course;
        }

        /// <summary>
        /// Gets the course details by category.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public Course GetCourseDetailsByCategory(int courseId)
        {
            Course course = null;
            try
            {
                /**
                 * Read course details
                 */
                course = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseDetailsByCategory(courseId);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }

            return course;
        }

        /// <summary>
        /// The GetUserStatus
        /// </summary>
        /// <returns>The <see cref="Task{ClientConstants.ClientConfigUserResponse}"/></returns>
        public async Task<ClientConstants.ClientConfigUserResponse> GetUserStatus()
        {
            List<Course> courseLocalList = null;
            if (!CrossConnectivity.Current.IsConnected)
            {
                /**
                 *  Checking user registration details in offline mode
                 */
                try
                {
                    courseLocalList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllCourses();
                    if (courseLocalList.Count > 0)
                    {
                        return ClientConstants.ClientConfigUserResponse.SUCCESS;
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    /**
                        * Exception reading from DB. Ignores exception, to handle data further
                        * from service call
                        */
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
                /**
                 * No valid information if the user is registered or not
                 */
                return ClientConstants.ClientConfigUserResponse.NETWORK_FAILURE_ERROR;
            }

            /**
             * Read courses from server
             */
            try
            {
                await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllCourses();

            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                //// [Linkedin] Retry GetCourses() in case of Linkedin, after acquiring a new token, if the api returned invalid token
                if (this.TokenRefreshRequired(ex))
                {
                    return ClientConstants.ClientConfigUserResponse.RELOGIN;
                }
                courseLocalList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllCourses();
                if (courseLocalList.Count > 0)
                {
                    /**
                     * Local downloaded course exists,
                     * ignoring web exception from service
                     */
                    return ClientConstants.ClientConfigUserResponse.SUCCESS;
                }

                /**
                 * No courses from server due to exception
                 * Event to UI : SERVICE_ERROR_NO_COURSE
                 */
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.GetType() == typeof(Refit.ApiException))
                    {
                        Refit.ApiException apiException = (Refit.ApiException)ex.InnerException;
                        if (apiException.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return ClientConstants.ClientConfigUserResponse.USER_NOT_REGISTERED;
                        }
                        else if (apiException.StatusCode == System.Net.HttpStatusCode.NoContent)
                        {
                            return ClientConstants.ClientConfigUserResponse.NO_COURSES_FOUND;
                        }
                        else { }
                    }
                    else
                    {
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        if (errorInfo != null && errorInfo.Item2 == ErrorHelper.StatusCodes.No_Internet_Connectivity)
                        {
                            return ClientConstants.ClientConfigUserResponse.NETWORK_FAILURE_ERROR;
                        }
                    }
                }

                return ClientConstants.ClientConfigUserResponse.FAILURE;
            }
            catch (ErrorManager.DBManagerError)
            {
                if (courseLocalList.Count > 0)
                {
                    /**
                     * Local downloaded course exists,
                     * ignoring Database update exception from service
                     */
                    return ClientConstants.ClientConfigUserResponse.SUCCESS;
                }
                else
                {
                    /**
                     * Save database failed due to exception and no courses in local db. 
                     */
                    return ClientConstants.ClientConfigUserResponse.FAILURE;

                }
            }

            return ClientConstants.ClientConfigUserResponse.SUCCESS;
        }

        /// <summary>
        /// The TokenRefreshRequired
        /// </summary>
        /// <param name="ex">The ex<see cref="Exception"/></param>
        /// <returns>The <see cref="bool"/></returns>
        private bool TokenRefreshRequired(Exception ex)
        {
            return this.loginObject.TokenRefreshRequired(ex);
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(List<Course> courses, int OrganizationValue)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetCourseDetails(courses,
                    OrganizationValue);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Model.Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(Model.Course course, int OrganizationValue)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        public void SetCourseComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseCompletionPercentageResponse}"/></returns>
        public async Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list)
        {
            int courseItemId;
            double percentage = 0;
            try
            {
                // Null Exception Caught
                courseItemId = list.courseModuleStatus.FirstOrDefault().id;
                double moduleCompletionPercentage = list.courseModuleStatus.FirstOrDefault().status.Equals("completed") ? 100 : 0;
                // Updating Local DB and marking as unsynced
                percentage = DBAbstractionLayer.Instance().GetDefaultDB().UpdateCourseModuleStatus(courseItemId, moduleCompletionPercentage, (int)SyncState.NotSynced, CourseItemType.Lesson);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error updating course module status" + ex.Message);
                return null;
            }

            CourseModuleResponseList dummyResponseList = new CourseModuleResponseList();
            dummyResponseList.courseModuleResponseList.Add(new CourseModuleResponse(courseItemId, StringConstants.courseCompletedStatus));

            try
            {
                // Service Call
                CourseModuleResponseList response = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateCourseModuleStatus(list);

                // Marking item as synced on Success
                if (response != null && response.courseModuleResponseList != null && response.courseModuleResponseList.FirstOrDefault().status.Equals("Success"))
                {
                    DBAbstractionLayer.Instance().GetDefaultDB().ClearSyncState(new List<int> { courseItemId }, CourseItemType.Lesson);
                    return new CourseCompletionPercentageResponse { courseResponse = response, coursePercentage = percentage };
                }

                throw new ErrorManager.ServiceManagerError("Unsuccessful service update");
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Debug.WriteLine("Error updating course module status on service" + ex.Message);
                return new CourseCompletionPercentageResponse { courseResponse = dummyResponseList, coursePercentage = percentage };
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Error updating local sync flag for course module update" + ex.Message);
                return new CourseCompletionPercentageResponse { courseResponse = dummyResponseList, coursePercentage = percentage };
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error updating course module status" + ex.Message);
                ErrorManager.ExceptionHandler.HandleException("Error updating course module status in ClientCourseManager.UpdateCourseModuleStatus", ex);
                return new CourseCompletionPercentageResponse { courseResponse = dummyResponseList, coursePercentage = percentage };
            }
        }

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        public void UpdateCourseToken(int courseId, string token, double timestamp)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateCourseToken(courseId,
                    token, timestamp);
            }
            catch (ErrorManager.DBManagerError)
            {
            }
        }

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <returns>The <see cref="Task"/></returns>
        public async Task GetVideoLessonCourseToken(Course course)
        {
            try
            {
                string secureToken = await ServiceAbstractionLayer.Instance().GetDefaultService().GetVideoLessonCourseToken(course.Id);
                if (secureToken != null)
                {
                    /**
                     * Token valid upto 60mins from now
                     */
                    double timestamp = GetCurrentTimeInMillis() + StringConstants.HourInMillis;
                    this.UpdateCourseToken(course.Id, secureToken, timestamp);
                    course.VideoLessonToken = secureToken;
                    course.TokenValidTime = timestamp;
                }
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Debug.WriteLine("Error obtaining secure token for video" + ex.Message);
                ex = null;
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Error obtaining secure token for video" + ex.Message);
                ex = null;
            }

            return;
        }

        /// <summary>
        /// The GetRegisteredCourses
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public Task<bool> GetRegisteredCourses()
        {
            Task.Run(async () =>
            {
                // This is required so that we only broadcast once that courses now exist on the UI, for notifications
                bool broadcastCoursesPresent = true;

                List<Category> savedRegisteredCategoryList = null;
                List<Course> savedCoursesList = null;

                List<Category> serverRegisteredCategoryList = null;
                List<Course> updatedCourseList = null;
                try
                {

                    //// DB Layer Function to be called to get values from Database and Update UI
                    savedRegisteredCategoryList = DBAbstractionLayer.Instance().GetDefaultDB().GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.Registered);
                    savedCoursesList = this.PopulateSavedCoursesListFromCategories(savedRegisteredCategoryList);
                    if (savedCoursesList.Count > 0)
                    {
                        this.UpdateCoursesView(savedCoursesList, Status.Success, string.Empty, broadcastCoursesPresent);
                        if (broadcastCoursesPresent)
                        {
                            broadcastCoursesPresent = false;
                        }
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    /**
                     * Ignore exception.
                     */
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }

                try
                {
                    serverRegisteredCategoryList = await this.GetRegisteredCategoriesFromService();
                    updatedCourseList = (this.CompareAndSaveRegisteredCategoryList(serverRegisteredCategoryList, savedRegisteredCategoryList));
                    this.UpdateCoursesView(updatedCourseList, Status.Success, string.Empty, broadcastCoursesPresent);
                    if (broadcastCoursesPresent)
                    {
                        broadcastCoursesPresent = false;
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (savedCoursesList.Count > 0)
                    {
                        /**
                         * Local registered courses exist,
                         * ignoring service exception.
                         */
                        return new Task<bool>(() => true);
                    }
                    else
                    {
                        /**
                         * No registered courses from server due to exception and no registered courses in local db. 
                         * Event to UI : SERVICE_ERROR_NO_RegisteredCourses
                         */
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateCoursesView(savedCoursesList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2), broadcastCoursesPresent);
                        if (broadcastCoursesPresent)
                        {
                            broadcastCoursesPresent = false;
                        }
                    }
                }
                catch (ErrorManager.DBManagerError)
                {
                    if (savedCoursesList.Count > 0)
                    {
                        /**
                         * Local registered courses exists,
                         * ignoring Database update exception from service
                         */
                        return new Task<bool>(() => true);
                    }
                    else
                    {
                        /**
                         * Save database failed due to exception and no registered courses in local db. 
                         */
                        this.UpdateCoursesView(updatedCourseList, Status.Failure, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetCourseContent, ErrorHelper.StatusCodes.Data_Fetch_Error), broadcastCoursesPresent);
                        if (broadcastCoursesPresent)
                        {
                            broadcastCoursesPresent = false;
                        }
                    }
                }

                return new Task<bool>(() => true);
            });

            return new Task<bool>(() => true);
        }

        /// <summary>
        /// The GetRegisteredCategoriesFromService
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        private async Task<List<Category>> GetRegisteredCategoriesFromService()
        {
            bool breakFromLoop = false;
            int retryCount = 0;
            List<Category> categoryList = null;
            do
            {
                try
                {
                    categoryList = await ServiceAbstractionLayer.Instance().GetDefaultService().GetRegisteredCategoriesData();
                    breakFromLoop = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Status statusCode = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;

                    if (statusCode == Status.Failure)
                    {
                        breakFromLoop = true;
                        throw;
                    }

                    if (statusCode == Status.RefreshTokenFailure)
                    {
                        breakFromLoop = true;
                        this.UpdateCoursesView(null, Status.RefreshTokenFailure, string.Empty);

                        // need to throw exception here other wise it's calling UpdateCoursesView in the line no 524 which is not required here.
                        throw;
                    }
                }
            } while (!breakFromLoop);
            return categoryList;
        }

        /// <summary>
        /// Populates the saved courses list from categories.
        /// </summary>
        /// <param name="savedUnregisteredCategoryList">The saved unregistered category list.</param>
        /// <returns></returns>
        private List<Course> PopulateSavedCoursesListFromCategories(List<Category> savedUnregisteredCategoryList)
        {
            List<Course> savedCoursesList = new List<Course>();

            if (savedUnregisteredCategoryList != null)
            {
                foreach (Category category in savedUnregisteredCategoryList)
                {
                    if (category?.categoryCourses != null)
                    {
                        foreach (CategoryCourse categoryCourse in category.categoryCourses)
                        {
                            if (categoryCourse?.Course != null)
                            {
                                Course course = categoryCourse.Course;
                                course.CategoryName = category.Name;
                                savedCoursesList.Add(course);
                            }
                        }
                    }
                }
            }

            return savedCoursesList;
        }

        /// <summary>
        /// Compares the and save unregistered category list.
        /// </summary>
        /// <param name="serverUnregisteredCategoryList">The server unregistered category list.</param>
        /// <param name="savedUnregisteredCategoryList">The saved unregistered category list.</param>
        /// <returns></returns>
        private List<Course> CompareAndSaveRegisteredCategoryList(List<Category> serverUnregisteredCategoryList, List<Category> savedUnregisteredCategoryList)
        {
            List<Category> updatedCategoryResultList = this.CompareAndSaveCategoryList(serverUnregisteredCategoryList, savedUnregisteredCategoryList);
            List<Course> updatedCourseResultList = this.PopulateSavedCoursesListFromCategories(updatedCategoryResultList);
            return updatedCourseResultList;
        }

        /// <summary>
        /// Compares the and save category list.
        /// </summary>
        /// <param name="serverRegisteredCategoryList">The server unregistered category list.</param>
        /// <param name="savedRegisteredCategoryList">The saved unregistered category list.</param>
        /// <returns></returns>
        private List<Category> CompareAndSaveCategoryList(List<Category> serverRegisteredCategoryList, List<Category> savedRegisteredCategoryList)
        {
            List<Category> updatedCategoryResultList = null;

            List<Category> insertCategoryList = new List<Category>();
            List<Category> updateCategoryList = new List<Category>();
            List<Category> deleteCategoryList = new List<Category>();

            List<CategoryCourse> allDeleteCategoryCourseList = new List<CategoryCourse>();

            try
            {
                if (serverRegisteredCategoryList != null && savedRegisteredCategoryList != null)
                {
                    foreach (Category savedUnregisteredCategory in savedRegisteredCategoryList)
                    {
                        if (serverRegisteredCategoryList.Any(p => p.Id == savedUnregisteredCategory.Id) == false)
                        {
                            deleteCategoryList.Add(savedUnregisteredCategory);
                        }
                    }

                    foreach (Category serverUnRegisteredCategory in serverRegisteredCategoryList)
                    {
                        if (savedRegisteredCategoryList.Any(p => p.Id == serverUnRegisteredCategory.Id) == false)
                        {

                            foreach (CategoryCourse categoryCourse in serverUnRegisteredCategory.categoryCourses)
                            {
                                Course savedCourseData = this.GetCourseDetailsByCategory(categoryCourse.Course.Id);
                                if (savedCourseData != null)
                                {
                                    //// if this course does not exist for server category, but exist for any other category. then in that case we need to sync EntitiesSyncCounter and complete precentage from local for this course data if EntitiesSyncCounter(offline data) is ahead from server .
                                    this.MergeLocalCompletionPrecentageIfRequired(categoryCourse.Course, savedCourseData);
                                    this.MergeLocalCertificateDataIfRequired(categoryCourse.Course, savedCourseData);
                                }
                            }

                            insertCategoryList.Add(serverUnRegisteredCategory);
                        }
                        else
                        {
                            Category savedUnregisteredCategory = savedRegisteredCategoryList.FirstOrDefault(p => p.Id == serverUnRegisteredCategory.Id);
                            if (savedUnregisteredCategory != null)
                            {
                                List<CategoryCourse> insertCategoryCourseList = new List<CategoryCourse>();
                                List<CategoryCourse> updateCategoryCourseList = new List<CategoryCourse>();

                                serverUnRegisteredCategory._id = savedUnregisteredCategory._id;
                                if (!savedUnregisteredCategory.Compare(serverUnRegisteredCategory))
                                {
                                    this.CompareCourseList(serverUnRegisteredCategory, savedUnregisteredCategory, insertCategoryCourseList, updateCategoryCourseList, allDeleteCategoryCourseList);
                                    updateCategoryList.Add(serverUnRegisteredCategory);
                                }
                                else
                                {
                                    this.CompareCourseList(serverUnRegisteredCategory, savedUnregisteredCategory, insertCategoryCourseList, updateCategoryCourseList, allDeleteCategoryCourseList);
                                    if (insertCategoryCourseList.Count > 0 || updateCategoryCourseList.Count > 0)
                                    {
                                        serverUnRegisteredCategory.categoryCourses = new List<CategoryCourse>();
                                        serverUnRegisteredCategory.categoryCourses.AddRange(insertCategoryCourseList);
                                        serverUnRegisteredCategory.categoryCourses.AddRange(updateCategoryCourseList);
                                        updateCategoryList.Add(serverUnRegisteredCategory);
                                    }
                                }
                            }
                        }
                    }

                    DBAbstractionLayer.Instance().GetDefaultDB().SetCategoryDetails(insertCategoryList, updateCategoryList,
                          deleteCategoryList, allDeleteCategoryCourseList);

                    updatedCategoryResultList = DBAbstractionLayer.Instance().GetDefaultDB().GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.Registered);
                }
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("DB Exception Inside CompareAndSaveregisteredCategoryList", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception Inside CompareAndSaveUnregisteredCategoryList : {0}", ex.Message);
                ErrorManager.ExceptionHandler.HandleException("Exception Inside ClientCourseManager.CompareAndSaveCategoryList : ", ex);
            }

            return updatedCategoryResultList;
        }

        /// <summary>
        /// Compares the course list.
        /// </summary>
        /// <param name="serverUnRegisteredCategory">The server un registered category.</param>
        /// <param name="savedUnregisteredCategory">The saved unregistered category.</param>
        /// <param name="insertCategoryCourseList">The insert category course list.</param>
        /// <param name="updateCategoryCourseList">The update category course list.</param>
        /// <param name="deleteCategoryCourseList">The delete category course list.</param>
        private void CompareCourseList(Category serverUnRegisteredCategory, Category savedUnregisteredCategory, List<CategoryCourse> insertCategoryCourseList, List<CategoryCourse> updateCategoryCourseList, List<CategoryCourse> deleteCategoryCourseList)
        {
            //// Dictionary<int, List<CategoryCourse>> data = new Dictionary<int, List<CategoryCourse>>();
            //// List<CategoryCourse> deleteCategoryCoursesValues = new List<CategoryCourse>();
            foreach (CategoryCourse catcourse in savedUnregisteredCategory.categoryCourses)
            {
                if (serverUnRegisteredCategory.categoryCourses.Any(p => p.Course.Id == catcourse.Course.Id) == false)
                {
                    deleteCategoryCourseList.Add(catcourse);
                }
            }

            foreach (CategoryCourse categoryCourseFromServer in serverUnRegisteredCategory.categoryCourses)
            {
                if (savedUnregisteredCategory.categoryCourses.Any(p => p.Course.Id == categoryCourseFromServer.Course.Id) == false)
                {
                    Course savedCourseData = this.GetCourseDetailsByCategory(categoryCourseFromServer.Course.Id);
                    if (savedCourseData != null)
                    {
                        //// if this course does not exist for server category, but exist for any other category. then in that case we need to sync EntitiesSyncCounter and complete precentage from local for this course data if EntitiesSyncCounter(offline data) is ahead from server .
                        this.MergeLocalCompletionPrecentageIfRequired(categoryCourseFromServer.Course, savedCourseData);
                        this.MergeLocalCertificateDataIfRequired(categoryCourseFromServer.Course, savedCourseData);
                    }

                    insertCategoryCourseList.Add(categoryCourseFromServer);
                }
                else
                {
                    CategoryCourse savedCategoryCourseData = savedUnregisteredCategory.categoryCourses.FirstOrDefault(p => p.Course.Id == categoryCourseFromServer.Course.Id);
                    if (!savedCategoryCourseData.Compare(categoryCourseFromServer))
                    {
                        this.MergeLocalCompletionPrecentageIfRequired(categoryCourseFromServer.Course, savedCategoryCourseData.Course);
                        this.MergeLocalCertificateDataIfRequired(categoryCourseFromServer.Course, savedCategoryCourseData.Course);

                        categoryCourseFromServer._id = savedCategoryCourseData._id;
                        categoryCourseFromServer.Course._id = savedCategoryCourseData.Course._id;
                        updateCategoryCourseList.Add(categoryCourseFromServer);
                    }
                }
            }
        }

        /// <summary>
        /// Merges the local completion precentage if required.
        /// </summary>
        /// <param name="serverCourse">The server course.</param>
        /// <param name="savedCourseData">The savedCourseData<see cref="Course"/></param>
        private void MergeLocalCompletionPrecentageIfRequired(Course serverCourse, Course savedCourseData)
        {
            IClientSyncHandler<Course> syncHandler = ClientCourseComparator.Instance;
            syncHandler.MergeLocalCompletionPercentage(serverCourse, savedCourseData);
        }

        /// <summary>
        /// Merges the local completion percentage if required.
        /// </summary>
        /// <param name="serverCourse">The server course.</param>
        /// <param name="savedCourseData">The savedCourseData<see cref="Course"/></param>
        private void MergeLocalCertificateDataIfRequired(Course serverCourse, Course savedCourseData)
        {
            //// if course data changed we are keeping the local data
            //// if not course CertificateUrl and CertificateAvailable is saved with default values
            //// if internet is not there when calling the get course content old data will be there

            if (serverCourse.CertificateUrl != savedCourseData.CertificateUrl || serverCourse.CertificateAvailable != savedCourseData.CertificateAvailable)
            {
                serverCourse.CertificateAvailable = savedCourseData.CertificateAvailable;
                serverCourse.CertificateUrl = savedCourseData.CertificateUrl;
            }
        }

        /// <summary>Gets the course meta data asynchronous.</summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        public async Task<CourseMetaContent> GetCourseMetaDataAsync(int courseId)
        {
            CourseMetaContent courseContent = null;
            try
            {
                courseContent = await ServiceAbstractionLayer.Instance().GetDefaultService().GetCourseMetaContent(courseId);
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Debug.WriteLine("Error updating course module status on service" + ex.Message);
            }
            return courseContent;
        }

        /// <summary>
        /// Gets the course list from database
        /// </summary>
        /// <returns></returns>
        public List<Course> GetAllCoursesFromDB()
        {
            return DBAbstractionLayer.Instance().GetDefaultDB().GetAllCourses();
        }

        /// <summary>
        /// Gets search results for specified search term.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Model object with required results</returns>
        public async Task<CKBSearchResponse> GetCKBSearchResults(string searchString)
        {
            return await ServiceAbstractionLayer.Instance().GetDefaultService().GetCKBSearchResults(searchString);
        }

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        public int CheckShouldAllowDownloadCourseFromDB()
        {
            return DBAbstractionLayer.Instance().GetDefaultDB().CheckShouldAllowDownloadCourseFromDB();
        }

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public bool AddCourseToDownloadQueue(int courseId)
        {
            return DBAbstractionLayer.Instance().GetDefaultDB().AddCourseToDownloadQueue(courseId);
        }

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        public bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course)
        {
            return DBAbstractionLayer.Instance().GetDefaultDB().RemoveCourseEntryFromDownloadQueue(course);
        }
    }
}
