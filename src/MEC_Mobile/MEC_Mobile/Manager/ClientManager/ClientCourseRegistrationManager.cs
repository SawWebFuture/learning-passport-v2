// ***********************************************************************
// <copyright file="ClientCourseRegistrationManager.cs" 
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
    using System.Runtime.InteropServices;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Client layer class for managing course registrations.
    /// </summary>
    public class ClientCourseRegistrationManager : IClientCourseRegistrationManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCourseRegistrationManager> CCourseRegistrationManager =
            new Lazy<ClientCourseRegistrationManager>(() => new ClientCourseRegistrationManager());

        /// <summary>
        /// The login object
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCourseRegistrationManager"/> class from being created.
        /// </summary>
        private ClientCourseRegistrationManager()
        {
        }

        /// <summary>
        /// Defines the ViewUnregisteredCourseDataListener
        /// </summary>
        public event ClientConstants.UnregisteredCourseDataResponseListener ViewUnregisteredCourseDataListener;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCourseRegistrationManager Instance => CCourseRegistrationManager.Value;

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        public void GetUnregisteredCategoriesData()
        {
            Task.Run(async () =>
            {
                List<Category> savedUnregisteredCategoryList = null;
                List<Category> serverUnregisteredCategoryList = null;

                try
                {

                    //// DB Layer Function to be called to get values from Database and Update UI
                    savedUnregisteredCategoryList = DBAbstractionLayer.Instance().GetDefaultDB().GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.UnRegistered);
                    if (savedUnregisteredCategoryList.Count > 0)
                    {
                        this.UpdateUnRegisteredCourseView(savedUnregisteredCategoryList, Status.Success, string.Empty);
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
                    serverUnregisteredCategoryList = await this.GetUnregisteredCategoriesFromService();
                    List<Category> UpdatedCategoryList = this.CompareAndSaveUnregisteredCategoryList(serverUnregisteredCategoryList, savedUnregisteredCategoryList);
                    this.UpdateUnRegisteredCourseView(UpdatedCategoryList, Status.Success, string.Empty);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (savedUnregisteredCategoryList.Count > 0)
                    {
                        /**
                         * Local unregistered courses exist,
                         * ignoring service exception.
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * No unregistered courses from server due to exception and no unregistered courses in local db. 
                         * Event to UI : SERVICE_ERROR_NO_UnRegisteredCourses
                         */
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateUnRegisteredCourseView(savedUnregisteredCategoryList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError)
                {
                    if (savedUnregisteredCategoryList.Count > 0)
                    {
                        /**
                         * Local unregistered courses exists,
                         * ignoring Database update exception from service
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * Save database failed due to exception and no unregistered courses in local db. 
                         */
                        this.UpdateUnRegisteredCourseView(serverUnregisteredCategoryList, Status.Failure, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetCourseContent, ErrorHelper.StatusCodes.Data_Fetch_Error));
                    }
                }
                catch (Exception ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error on ClientCourseRegistrationManager.GetUnregisteredCategoriesData: ", ex);
                }
            });
        }

        /// <summary>
        /// The GetUnregisteredCategoriesFromService
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        private async Task<List<Category>> GetUnregisteredCategoriesFromService()
        {
            bool breakFromLoop = false;
            int retryCount = 0;
            List<Category> categoryList = null;
            do
            {
                try
                {
                    categoryList = await ServiceAbstractionLayer.Instance().GetDefaultService().GetUnRegisteredCategoriesData();
                    breakFromLoop = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Status statusCode = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;

                    if (statusCode != Status.Success)
                    {
                        breakFromLoop = true;
                        throw;
                    }
                    if (statusCode == Status.RefreshTokenFailure)
                    {
                        breakFromLoop = true;
                        this.UpdateUnRegisteredCourseView(null, Status.RefreshTokenFailure, string.Empty);
                    }
                }
            } while (!breakFromLoop);
            return categoryList;
        }

        /// <summary>
        /// Compares the and save unregistered category list.
        /// </summary>
        /// <param name="serverUnregisteredCategoryList">The server unregistered category list.</param>
        /// <param name="savedUnregisteredCategoryList">The saved unregistered category list.</param>
        /// <returns></returns>
        private List<Category> CompareAndSaveUnregisteredCategoryList(List<Category> serverUnregisteredCategoryList, List<Category> savedUnregisteredCategoryList)
        {
            List<Category> updatedCategoryList = this.CompareAndSaveCategoryList(serverUnregisteredCategoryList, savedUnregisteredCategoryList);
            return updatedCategoryList;
        }

        /// <summary>
        /// Compares the and save unregistered category list.
        /// </summary>
        /// <param name="serverUnregisteredCategoryList">The server unregistered category list.</param>
        /// <param name="savedUnregisteredCategoryList">The saved unregistered category list.</param>
        /// <returns></returns>
        private List<Category> CompareAndSaveCategoryList(List<Category> serverUnregisteredCategoryList, List<Category> savedUnregisteredCategoryList)
        {
            List<Category> updatedCategoryResultList = null;

            List<Category> insertCategoryList = new List<Category>();
            List<Category> updateCategoryList = new List<Category>();
            List<Category> deleteCategoryList = new List<Category>();

            List<CategoryCourse> allDeleteCategoryCourseList = new List<CategoryCourse>();

            try
            {
                foreach (Category savedUnregisteredCategory in savedUnregisteredCategoryList)
                {
                    if (serverUnregisteredCategoryList.Any(p => p.Id == savedUnregisteredCategory.Id) == false)
                    {
                        deleteCategoryList.Add(savedUnregisteredCategory);
                    }
                }

                foreach (Category serverUnRegisteredCategory in serverUnregisteredCategoryList)
                {
                    if (savedUnregisteredCategoryList.Any(p => p.Id == serverUnRegisteredCategory.Id) == false)
                    {
                        insertCategoryList.Add(serverUnRegisteredCategory);
                    }
                    else
                    {
                        Category savedUnregisteredCategory = savedUnregisteredCategoryList.FirstOrDefault(p => p.Id == serverUnRegisteredCategory.Id);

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
                                serverUnRegisteredCategory.categoryCourses = insertCategoryCourseList;
                                serverUnRegisteredCategory.categoryCourses.AddRange(updateCategoryCourseList);
                                updateCategoryList.Add(serverUnRegisteredCategory);
                            }
                        }
                        insertCategoryCourseList = null;
                        updateCategoryCourseList = null;
                    }
                }

                DBAbstractionLayer.Instance().GetDefaultDB().SetCategoryDetails(insertCategoryList, updateCategoryList,
                      deleteCategoryList, allDeleteCategoryCourseList);


                updatedCategoryResultList = DBAbstractionLayer.Instance().GetDefaultDB().GetCategoriesByRegistrationStatus(EnumHelper.CourseRegistrationStatus.UnRegistered);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("DB Exception Inside CompareAndSaveUnregisteredCategoryList", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception Inside CompareAndSaveUnregisteredCategoryList : {0}", ex.Message);
                throw new Exception("Exception Inside CompareAndSaveUnregisteredCategoryList: " + ex.Message + "\n" + ex.StackTrace, ex);
            }
            return updatedCategoryResultList;
        }

        /// <summary>
        /// Compares the course list.
        /// </summary>
        /// <param name="serverUnRegisteredCategory">The server un registered category.</param>
        /// <param name="savedUnregisteredCategory">The saved unregistered category.</param>
        /// <param name="insertCategoryCourseList">The insert course list.</param>
        /// <param name="updateCategoryCourseList">The update course list.</param>
        /// <param name="deleteCategoryCourseList">The delete course list.</param>
        private void CompareCourseList(Category serverUnRegisteredCategory, Category savedUnregisteredCategory, List<CategoryCourse> insertCategoryCourseList, List<CategoryCourse> updateCategoryCourseList, List<CategoryCourse> deleteCategoryCourseList)
        {
            foreach (CategoryCourse catcourse in savedUnregisteredCategory.categoryCourses)
            {
                if (serverUnRegisteredCategory.categoryCourses.Any(p => p.Course.Id == catcourse.Course.Id) == false)
                {
                    deleteCategoryCourseList.Add(catcourse);
                }
            }

            foreach (CategoryCourse categoryCourse in serverUnRegisteredCategory.categoryCourses)
            {
                if (savedUnregisteredCategory.categoryCourses.Any(p => p.Course.Id == categoryCourse.Course.Id) == false)
                {
                    insertCategoryCourseList.Add(categoryCourse);
                }
                else
                {
                    CategoryCourse savedCategoryCourseData = savedUnregisteredCategory.categoryCourses.FirstOrDefault(p => p.Course.Id == categoryCourse.Course.Id);
                    if (!savedCategoryCourseData.Compare(categoryCourse))
                    {
                        categoryCourse._id = savedCategoryCourseData._id;
                        categoryCourse.Course._id = savedCategoryCourseData.Course._id;
                        // Completion percentage is overrding with server value bacuase of this registered courses percentage was also getting updated to "0"
                        // From service completion percentage is zero for all courses
                        // Her ignored the service value
                        categoryCourse.Course.CompletionPercentage = savedCategoryCourseData.Course.CompletionPercentage;
                        updateCategoryCourseList.Add(categoryCourse);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the un registered course view.
        /// </summary>
        /// <param name="unRegisteredCategoryList">The unRegisteredCategoryList<see cref="List{Category}"/></param>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        private void UpdateUnRegisteredCourseView(List<Category> unRegisteredCategoryList, Status status, string errorText)
        {
            ViewEventArgs<Category> viewEventArgs = new ViewEventArgs<Category>();
            if (unRegisteredCategoryList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Category>(unRegisteredCategoryList);
            }
            else
            {
                viewEventArgs.Result = null;
            }
            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;

            ViewUnregisteredCourseDataListener?.Invoke(this, viewEventArgs);

            if (status == Status.RefreshTokenFailure)
            {
                ViewUnregisteredCourseDataListener = null;
            }
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> RegisterCourse(Course courseData)
        {
            bool breakFromLoop = false;
            int retryCount = 0;
            Status status;
            do
            {
                try
                {
                    status = await ServiceAbstractionLayer.Instance().GetDefaultService().RegisterCourse(courseData);
                    if (status == Status.Success)
                    {
                        courseData.RegistrationStatus = true;
                        DBAbstractionLayer.Instance().GetDefaultDB().RegisterCourse(courseData);
                    }
                    return status;
                }
                catch (ErrorManager.DBManagerError)
                {
                    return Status.Failure;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    status = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;

                    Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                    if (errorInfo.Item2 == ErrorHelper.StatusCodes.No_Internet_Connectivity)
                    {
                        breakFromLoop = true;
                        return Status.InternetConnection_Failure;
                    }
                    else
                    {
                        if (status == Status.Failure)
                        {
                            //// Need to throw exception if any error occurs other than RefreshTokenFailure for handling error scenarios if api fails.
                            breakFromLoop = true;
                        }
                        if(status == Status.RefreshTokenFailure)
                        {
                            breakFromLoop = true;
                            this.UpdateUnRegisteredCourseView(null, Status.RefreshTokenFailure, null);
                        }
                    }
                }
            } while (!breakFromLoop);
            return status;
        }

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }
    }
}
