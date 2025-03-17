// ***********************************************************************
// <copyright file="ClientCourseContentManager.cs" 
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
    using Newtonsoft.Json;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// The Class for ClientCourseContentManager
    /// </summary>
    internal class ClientCourseContentManager : IClientCourseContentManager
    {
        /// <summary>
        /// The login object
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCourseContentManager> CCourseContentManager =
            new Lazy<ClientCourseContentManager>(() => new ClientCourseContentManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCourseContentManager"/> class from being created.
        /// </summary>
        private ClientCourseContentManager()
        {
        }

        /// <summary>
        /// Occurs when [view course items listener].
        /// </summary>
        public event ClientConstants.CourseItemsListener ViewCourseItemsListener;

        /// <summary>
        /// Occurs when [view download course item listener].
        /// </summary>
        public event ClientConstants.DownloadCourseItemResponseListener ViewDownloadCourseItemListener;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCourseContentManager Instance => CCourseContentManager.Value;

        /// <summary>
        /// Gets the content of the course.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        public void GetCourseContent(Course courseObj)
        {
            Task.Run(async () =>
            {
                List<CourseItem> savedCourseItemsList = null;
                List<CourseItem> serverCourseItemsList = null;
                List<CourseItem> updatedCourseItemsList = null;
                CourseContent serverCourseContent = new CourseContent();
                CourseContent savedCourseContent = new CourseContent();
                try
                {
                    //// DB Layer Function to be called to get values from Database and Update UI
                    savedCourseContent = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseContent(courseObj);
                    savedCourseItemsList = savedCourseContent.CourseItems;

                    if (savedCourseItemsList != null && savedCourseItemsList.Count > 0)
                    {
                        this.UpdateCourseItemsView(savedCourseContent, Status.Success, string.Empty);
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
                    serverCourseContent = await this.GetAllCourseContent(courseObj);
                    serverCourseItemsList = serverCourseContent.CourseItems;

                    updatedCourseItemsList = this.CompareAndSaveCourseItemList(serverCourseItemsList, savedCourseItemsList, courseObj);
                    serverCourseContent.CourseItems = updatedCourseItemsList;

                    courseObj.LearningFlowType = serverCourseContent.LearningFlowType;
                    if (serverCourseContent.LearningFlowType != savedCourseContent.LearningFlowType)
                    {
                        DBAbstractionLayer.Instance().GetDefaultDB().SetLearningFlowType(courseObj);
                    }

                    this.UpdateCourseItemsView(serverCourseContent, Status.Success, string.Empty);
                    this.UpdateCourseCertificate(courseObj);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (savedCourseItemsList.Count > 0)
                    {
                        /**
                         * Local downloaded lessons exist,
                         * ignoring service exception.
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * No lessons from server due to exception and no lesson in local db. 
                         * Event to UI : SERVICE_ERROR_NO_LESSON
                         */
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateCourseItemsView(savedCourseContent, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError)
                {
                    if (savedCourseItemsList.Count > 0)
                    {
                        /**
                         * Local downloaded lesson exists,
                         * ignoring Database update exception from service
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * Save database failed due to exception and no lessons in local db. 
                         */
                        CourseContent updatedContent = new CourseContent(updatedCourseItemsList);
                        this.UpdateCourseItemsView(updatedContent, Status.Failure, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetCourseContent, ErrorHelper.StatusCodes.Data_Fetch_Error));
                    }
                }
                catch (Exception ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientCourseContentManager.GetCourseContent: ", ex);
                    //// TODO:: may be we should make sure to show an empty page showing "Unable to fetch Course Content"
                }
            });
        }

        /// <summary>
        /// Gets the messages.
        /// </summary>
        public void GetMessages()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Receives the messages.
        /// </summary>
        public void ReceiveMessages()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Sends the message.
        /// </summary>
        public void SendMessage()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the downloaded course item lessons.
        /// </summary>
        public void GetDownloadedCourseItemLessons()
        {
            Task.Run(() =>
            {
                List<CourseItem> savedCourseItemList = null;
                try
                {
                    savedCourseItemList = DBAbstractionLayer.Instance().GetDefaultDB().GetDownloadedCourseItemLessons();
                    if (savedCourseItemList != null)
                    {
                        this.UpdateDownloadsView(savedCourseItemList, Status.Success, string.Empty);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    /**
                     * Read database failed due to exception and no lessons in local db. 
                     */
                    this.UpdateDownloadsView(savedCourseItemList, Status.Failure, ex.getErrorText());
                }
            });
        }

        /// <summary>
        /// Deletes the downloaded course items.
        /// </summary>
        /// <param name="courseItem">The course item.</param>
        public void DeleteDownloadedCourseItems(CourseItem courseItem)
        {
            Task.Run(async () =>
            {
                IOpenUrl iOpenUrlService = Xamarin.Forms.DependencyService.Get<IOpenUrl>();

                if (courseItem != null && courseItem.ItemType == ConvertValue<int>(CourseModuleType.Lesson)
                    && courseItem.LessonData != null)
                {
                    Lesson lesson = courseItem.LessonData;
                    string LessonUrl = null;
                    if (!string.IsNullOrEmpty(lesson.TextTracksLocal))
                    {
                        List<TextTrack> videoTextTracks = JsonConvert.DeserializeObject<List<TextTrack>>(lesson.TextTracksLocal);
                        foreach (TextTrack textTrack in videoTextTracks)
                        {
                            try
                            {
                                await iOpenUrlService.DeleteLocalFile(textTrack.Src);
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine("Exception" + ex);
                                ErrorManager.ExceptionHandler.HandleException("ClientCourseContentManager.DeleteDownloadedCourseItems : ", ex);
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(lesson.LocalPath))
                    {
                        LessonUrl = lesson.LocalPath;
                    }
                    else if (!string.IsNullOrEmpty(lesson.LessonDownloadUrl))
                    {
                        LessonUrl = lesson.LessonDownloadUrl;
                    }
                    else
                    {
                        return;
                    }

                    string fileName = LessonUrl.Substring(LessonUrl.LastIndexOf("/") + 1);
                    try
                    {
                        await iOpenUrlService.DeleteLocalFile(fileName);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Exception" + ex);
                        ErrorManager.ExceptionHandler.HandleException("ClientCourseContentManager.DeleteDownloadedCourseItems : ", ex);
                    }
                }
            });
        }

        /// <summary>
        /// Sets the course item details.
        /// </summary>
        /// <param name="insertList">The insert list.</param>
        /// <param name="updateList">The update list.</param>
        /// <param name="deleteList">The delete list.</param>
        /// <param name="courseObj">The course object.</param>
        public void SetCourseItemDetails(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj)
        {
            DBAbstractionLayer.Instance().GetDefaultDB().SetAllCourseItems(insertList, updateList, deleteList, courseObj);
        }

        /// <summary>
        /// Synchronizes the offline lesson and quiz.
        /// </summary>
        /// <returns>Status as success or failure</returns>
        public async Task<Status> SyncOfflineLessonAndQuiz()
        {
            return await Task.Run(async () =>
            {
                try
                {
                    List<CourseItem> list = this.GetAllNotSyncedCourseItems();
                    if (list != null)
                    {
                        List<CourseItem> lessonList = list.Where(l => l.ItemType == (int)CourseItemType.Lesson).ToList();
                        List<CourseItem> quizList = list.Where(l => l.ItemType == (int)CourseItemType.Quiz && l.QuizData?.QuizType != (int)QuizType.Exam).ToList();
                        Status lessonSyncState = Status.Success;
                        Status quizSyncState = Status.Success;
                        if (lessonList.Count > 0)
                        {
                            lessonSyncState = await this.PushLessonStatus(lessonList);
                        }

                        if (quizList.Count > 0)
                        {
                            quizSyncState = await this.PushQuizStatus(quizList);
                        }

                        if (lessonSyncState == Status.Success && quizSyncState == Status.Success)
                        {
                            return Status.Success;
                        }
                        else
                        {
                            return Status.Failure;
                        };
                    }
                    else
                    {
                        return Status.Failure;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error Syncing offline lessons and quiz" + ex.Message);
                    ErrorManager.ExceptionHandler.HandleException("Error Syncing offline lessons and quiz in ClientCourseContentManager.SyncOfflineLessonAndQuiz ", ex);
                    return Status.Failure;
                }
            });
        }

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// Updates the downloads view.
        /// </summary>
        /// <param name="courseItemList">The course item list.</param>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        internal void UpdateDownloadsView(List<CourseItem> courseItemList, Status status, string errorText)
        {
            ViewEventArgs<CourseItem> viewEventArgs = new ViewEventArgs<CourseItem>
            {
                Result = null
            };
            if (courseItemList != null)
            {
                viewEventArgs.Result = new ObservableCollection<CourseItem>(courseItemList);
            }

            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;
            ViewDownloadCourseItemListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// Pushes the quiz status.
        /// </summary>
        /// <param name="quizList">The quiz list.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        private Task<Status> PushQuizStatus(List<CourseItem> quizList)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.SetLoginObjectType(this.loginObject);
            return clientQuizManager.PushQuizStatus(quizList);
        }

        /// <summary>
        /// Pushes the lesson status.
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{CourseItem}"/></param>
        /// <returns>Status as success and failure</returns>
        private Task<Status> PushLessonStatus(List<CourseItem> lessonList)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.SetLoginObjectType(this.loginObject);
            return clientLessonManager.PushLessonStatus(lessonList);
        }

        /// <summary>
        /// Gets all not synced course items.
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        private List<CourseItem> GetAllNotSyncedCourseItems()
        {
            List<CourseItem> notSyncedCourseItemsList = null;
            try
            {
                notSyncedCourseItemsList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllNotSyncedCourseItems();
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Exception Inside notSyncedCourseItemsList : {0}", ex.Message);
                return Enumerable.Empty<CourseItem>().ToList();
            }

            return notSyncedCourseItemsList;
        }

        /// <summary>
        /// Gets the content of course.
        /// </summary>
        /// <param name="courseObj">The course Object<see cref="Course"/></param>
        /// <returns>The <see cref="CourseContent"/></returns>
        private async Task<CourseContent> GetAllCourseContent(Course courseObj)
        {
            bool breakFromLoop = false;
            int retryCount = 0;
            CourseContent serverCourseContent = new CourseContent();
            do
            {
                try
                {
                    serverCourseContent = await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllCourseContent(courseObj);
                    breakFromLoop = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Status statusCode = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;

                    if (statusCode == Status.Failure)
                    {
                        //// Need to throw exception if any error occurs other than RefreshTokenFailure for handling error scenarios if api fails.
                        breakFromLoop = true;
                        throw;
                    }

                    if (statusCode == Status.RefreshTokenFailure)
                    {
                        breakFromLoop = true;
                        this.UpdateCourseItemsView(null, Status.RefreshTokenFailure, null);
                    }
                }
            }
            while (!breakFromLoop);
            return serverCourseContent;
        }

        /// <summary>
        /// Update the UI through event and event listener
        /// </summary>
        /// <param name="courseContent">List of courseItems received</param>
        /// <param name="currentStatus">Whether status was success or failure</param>
        /// <param name="errorMsg">error message if any</param>
        private void UpdateCourseItemsView(CourseContent courseContent, Status currentStatus, string errorMsg)
        {
            ViewEventArgs<CourseItem> viewEventArgs = new ViewEventArgs<CourseItem>
            {
                Result = null
            };

            if (courseContent.CourseItems != null)
            {
                viewEventArgs.Result = new ObservableCollection<CourseItem>(courseContent.CourseItems);
            }

            viewEventArgs.LearningFlowType = courseContent.LearningFlowType;
            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = currentStatus;
            viewEventArgs.ErrorText = errorMsg;

            ViewCourseItemsListener?.Invoke(this, viewEventArgs);

            //// If the status is tokenfailure making ViewCourseItemsListener to null to avoid futher callback invoke
            if (currentStatus == Status.RefreshTokenFailure)
            {
                ViewCourseItemsListener = null;
            }
        }

        /// <summary>
        /// Updates the course certificate.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        private void UpdateCourseCertificate(Course courseObj)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateCourseCertificate(courseObj);
            }
            catch (ErrorManager.DBManagerError)
            {
                //// Logged exception in the db manager layer
            }
        }

        /// <summary>
        /// Compare the serverCourseList and Saved CourseList and generate 3 lists to update the database.
        /// </summary>
        /// <param name="serverCourseItemList">The CourseItem list received from server</param>
        /// <param name="savedCourseItemList">The CourseItem list received from database</param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="List{CourseItem}"</returns>
        private List<CourseItem> CompareAndSaveCourseItemList(List<CourseItem> serverCourseItemList, List<CourseItem> savedCourseItemList, Course courseObj)
        {
            List<CourseItem> updatedCourseItemsList = null;
            List<CourseItem> deleteList = new List<CourseItem>();
            List<CourseItem> updateList = new List<CourseItem>();
            List<CourseItem> insertList = new List<CourseItem>();
            try
            {
                foreach (CourseItem serverCourseItem in serverCourseItemList)
                {
                    //// Check whether each server lesson is there in DBList or not. If not, add it to insertList to add to database. 
                    if (savedCourseItemList.Any(p => p.Id == serverCourseItem.Id) == false)
                    {
                        insertList.Add(serverCourseItem);
                    }
                    else
                    {
                        //// Check whether each server lesson is there in DBList or not. If yes, compare both items add it to updateList to add to database. 
                        CourseItem dbCourseItem = savedCourseItemList.FirstOrDefault(p => p.Id == serverCourseItem.Id);

                        // for item type quiz we have to update based on type because we have to delete old questions data and insert new questions data
                        if (!dbCourseItem.Compare(serverCourseItem) || serverCourseItem.ItemType == (int)CourseItemType.Quiz)
                        {
                            serverCourseItem._courseItemid = dbCourseItem._courseItemid;
                            serverCourseItem.CourseId = dbCourseItem.CourseId;
                            IClientSyncHandler<CourseItem> syncHandler = ClientCourseItemComparator.Instance;
                            syncHandler.MergeLocalCompletionPercentage(serverCourseItem, dbCourseItem);
                            updateList.Add(serverCourseItem);
                        }
                    }
                }

                //// Check whether each DB lesson is there in Serverlist or not. If not, add it to deleteList to delete from database. 
                foreach (CourseItem savedCourseItem in savedCourseItemList)
                {
                    if (serverCourseItemList.Any(p => p.Id == savedCourseItem.Id) == false)
                    {
                        deleteList.Add(savedCourseItem);
                    }
                }

                //// Call Database Access Layer And Perform Required Insertion,Updation And Deletion.
                DBAbstractionLayer.Instance().GetDefaultDB().SetAllCourseItems(insertList, updateList, deleteList, courseObj);
                updatedCourseItemsList = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseContent(courseObj).CourseItems;
            }
            catch (Exception ex)
            {
                throw new Exception("Exception Inside ClientCourseContentManager.CompareAndSaveCourseItemList : " + ex.Message + "\n" + ex.StackTrace, ex);
            }

            return updatedCourseItemsList;
        }
    }
}
