// ***********************************************************************
// <copyright file="ClientForumManager.cs" 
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
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Class for ClientForumManager
    /// </summary>
    internal class ClientForumManager : IClientForumManager
    {
        /// <summary>
        /// Defines the loginObject
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientForumManager> CForumManager =
            new Lazy<ClientForumManager>(() => new ClientForumManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientForumManager"/> class from being created.
        /// </summary>
        private ClientForumManager()
        {
        }

        /// <summary>
        /// Occurs when [forum data listener].
        /// </summary>
        public event ClientConstants.ForumsDataListener ForumDataListener;

        /// <summary>
        /// Occurs when [submit forum data listener].
        /// </summary>
        public event ClientConstants.SubmitForumsDataListener SubmitForumDataListener;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientForumManager Instance => CForumManager.Value;

        /// <summary>
        /// Gets the forum comments for lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        public void GetForumCommentsForLesson(int lessonId)
        {
            Task.Run(async () =>
            {
                List<ForumComment> savedForumCommentList = null;
                List<ForumComment> serverForumCommentList = null;
                List<ForumComment> updatedForumCommentList = null;

                try
                {
                    savedForumCommentList = DBAbstractionLayer.Instance().GetDefaultDB().GetForumCommentsForLesson(lessonId);

                    if (savedForumCommentList != null && savedForumCommentList.Count > 0)
                    {
                        this.UpdateForumCommentView(savedForumCommentList, Status.Success, string.Empty);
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
                    serverForumCommentList = await GetOrSubmitForumCommentForLesson<List<ForumComment>>(lessonId);

                    updatedForumCommentList = this.CompareAndSaveForumCommentList(serverForumCommentList, savedForumCommentList, lessonId);
                    this.UpdateForumCommentView(updatedForumCommentList, Status.Success, string.Empty);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (savedForumCommentList.Count > 0)
                    {
                        /**
                         * Local Forum comments exist,
                         * ignoring service exception.
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * No comments from server due to exception and no forum comments in local db. 
                         * Event to UI : SERVICE_ERROR_NO_FORUM_COMMENTS
                         */
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateForumCommentView(updatedForumCommentList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    if (savedForumCommentList.Count > 0)
                    {
                        /**
                         * Local Forum comments exists,
                         * ignoring Database update exception from service
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * Save database failed due to exception and no forum comments in local db. 
                         */
                        this.UpdateForumCommentView(updatedForumCommentList, Status.Failure, ex.getErrorText());
                    }
                }
            });
        }

        /// <summary>
        /// Submits the forum comment for lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="postMessage">The post message.</param>
        /// <param name="parentPost">The parent post.</param>
        public void SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            Task.Run(async () =>
            {
                List<ForumComment> dBForumCommentDataList = new List<ForumComment>();
                try
                {
                    ForumComment mainComment;

                    ////Handled different cases for Main comment and Reply comment as data type of both comments are different.
                    if (parentPost == null)
                    {
                        mainComment = await GetOrSubmitForumCommentForLesson<ForumComment>(lessonId, postMessage, parentPost);
                    }
                    else
                    {
                        Reply replyComment = await GetOrSubmitForumCommentForLesson<Reply>(lessonId, postMessage, parentPost);
                        mainComment = DBAbstractionLayer.Instance().GetDefaultDB().GetForumCommentForLesson(replyComment.ParentPost, lessonId);
                        /**
                         * In case of multiple thread performing the request operation 
                         * Getting the comments is failing without the exception.
                         * Handling the null case.
                         */
                        if (mainComment == null)
                        {
                            throw new ErrorManager.DBManagerError(LocResources.AppResource.DatabaseOperationFailure, new Exception(LocResources.AppResource.DatabaseOperationFailure));
                        }

                        if (mainComment.RepliesList == null)
                        {
                            mainComment.RepliesList = new List<Reply>();
                        }

                        mainComment.RepliesList.Add(replyComment);
                    }

                    DBAbstractionLayer.Instance().GetDefaultDB().SetForumCommentForLesson(mainComment, lessonId);
                    dBForumCommentDataList.Add(mainComment);
                    this.UpdateSubmitForumCommentView(dBForumCommentDataList, Status.Success, string.Empty);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Debug.WriteLine(ex.InnerException);
                    Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                    this.UpdateSubmitForumCommentView(dBForumCommentDataList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    Debug.WriteLine(ex.InnerException);
                    this.UpdateSubmitForumCommentView(dBForumCommentDataList, Status.Failure, ex.getErrorText());
                }
                catch (Exception ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientForumManager.SubmitForumCommentForLesson", ex);
                }
            });
        }

        /// <summary>
        /// Gets the or submit forum comment for lesson.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="postMessage">The post message.</param>
        /// <param name="parentPost">The parent post.</param>
        /// <returns></returns>
        private async Task<T> GetOrSubmitForumCommentForLesson<T>(int lessonId, string postMessage = null, string parentPost = null)
        {
            bool breakFromLoop = false;
            int retryCount = 0;
            T commentsList = default(T);
            do
            {
                try
                {
                    if (typeof(T).Equals(typeof(List<ForumComment>)))
                    {
                        var result = await ServiceAbstractionLayer.Instance().GetDefaultService().GetForumCommentsForLesson(lessonId);
                        commentsList = (T)Convert.ChangeType(result, typeof(T));
                    }
                    else if (typeof(T).Equals(typeof(ForumComment)))
                    {
                        var result = await ServiceAbstractionLayer.Instance().GetDefaultService().SubmitForumCommentForLesson(lessonId, postMessage, parentPost);
                        commentsList = (T)Convert.ChangeType(result, typeof(T));
                    }
                    else
                    {
                        var result = await ServiceAbstractionLayer.Instance().GetDefaultService().SubmitReplyCommentForLesson(lessonId, postMessage, parentPost);
                        commentsList = (T)Convert.ChangeType(result, typeof(T));
                    }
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
                        if (typeof(T).Equals(typeof(List<ForumComment>)))
                        {
                            this.UpdateForumCommentView(null, Status.RefreshTokenFailure, string.Empty);
                        }
                        else
                        {
                            this.UpdateSubmitForumCommentView(null, Status.RefreshTokenFailure, string.Empty);
                        }
                    }
                }

            } while (!breakFromLoop);
            return commentsList;
        }       

        /// <summary>
        /// Updates the forum comment view.
        /// </summary>
        /// <param name="forumCommentList">The forum comment list.</param>
        /// <param name="currentStatus">The current status.</param>
        /// <param name="errorMsg">The error MSG.</param>
        private void UpdateForumCommentView(List<ForumComment> forumCommentList, Status currentStatus, string errorMsg)
        {
            ViewEventArgs<ForumComment> viewEventArgs = new ViewEventArgs<ForumComment>
            {
                Result = null
            };

            if (forumCommentList != null)
            {
                viewEventArgs.Result = new ObservableCollection<ForumComment>(forumCommentList);
            }

            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = currentStatus;
            viewEventArgs.ErrorText = errorMsg;

            ForumDataListener?.Invoke(this, viewEventArgs);

            //// If the status is tokenfailure making ForumDataListener to null to avoid further callback invoke
            if (currentStatus == Status.RefreshTokenFailure)
            {
                ForumDataListener = null;
            }
        }

        /// <summary>
        /// Updates the submit forum comment view.
        /// </summary>
        /// <param name="forumCommentList">The forum comment list.</param>
        /// <param name="currentStatus">The current status.</param>
        /// <param name="errorMsg">The error MSG.</param>
        private void UpdateSubmitForumCommentView(List<ForumComment> forumCommentList, Status currentStatus, string errorMsg)
        {
            ViewEventArgs<ForumComment> viewEventArgs = new ViewEventArgs<ForumComment>
            {
                Result = null
            };

            if (forumCommentList != null)
            {
                viewEventArgs.Result = new ObservableCollection<ForumComment>(forumCommentList);
            }

            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = currentStatus;
            viewEventArgs.ErrorText = errorMsg;

            SubmitForumDataListener?.Invoke(this, viewEventArgs);

            //// If the status is tokenfailure making SubmitForumDataListener to null to avoid further callback invoke
            if (currentStatus == Status.RefreshTokenFailure)
            {
                SubmitForumDataListener = null;
            }
        }

        /// <summary>
        /// Compares the and save forum comment list.
        /// </summary>
        /// <param name="serverForumCommentList">The server forum comment list.</param>
        /// <param name="savedForumCommentList">The saved forum comment list.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        private List<ForumComment> CompareAndSaveForumCommentList(List<ForumComment> serverForumCommentList, List<ForumComment> savedForumCommentList, int lessonId)
        {
            List<ForumComment> deleteList = new List<ForumComment>();

            //// update list will contain list of those main comments which are already there in DB and if these main comments have any addition or removal of reply comments.
            List<ForumComment> updateList = new List<ForumComment>();
            List<ForumComment> insertList = new List<ForumComment>();
            List<Reply> deleteRepliesList = new List<Reply>();
            List<ForumComment> updatedForumCommentList = new List<ForumComment>();

            try
            {
                foreach (ForumComment serverForumComment in serverForumCommentList)
                {
                    //// Check whether each server ForumComment is there in DBList or not. If not, add it to insertList to add to database. 
                    if (savedForumCommentList.Any(p => p.Id.Equals(serverForumComment.Id)) == false)
                    {
                        insertList.Add(serverForumComment);
                    }
                    else
                    {
                        ForumComment dbForumComment = savedForumCommentList.FirstOrDefault(p => p.Id.Equals(serverForumComment.Id));
                        if (!dbForumComment.Compare(serverForumComment))
                        {
                            serverForumComment._id = dbForumComment._id;
                            updateList.Add(serverForumComment);
                            foreach (Reply reply in dbForumComment.RepliesList)
                            {
                                if (serverForumComment.RepliesList.Any(p => p.Id == reply.Id) == false)
                                {
                                    deleteRepliesList.Add(reply);
                                }
                            }
                        }
                    }
                }

                //// Check whether each DB ForumComment is there in Serverlist or not. If not, add it to deleteList to delete from database. 
                foreach (ForumComment savedCourseIten in savedForumCommentList)
                {
                    if (serverForumCommentList.Any(p => p.Id == savedCourseIten.Id) == false)
                    {
                        deleteList.Add(savedCourseIten);
                    }
                }

                //// Call Database Access Layer And Perform Required Insertion,Updation And Deletion{Delete Of main comments only}.
                DBAbstractionLayer.Instance().GetDefaultDB().SetAllForumComments(insertList, updateList, deleteList, deleteRepliesList, lessonId);
                updatedForumCommentList = DBAbstractionLayer.Instance().GetDefaultDB().GetForumCommentsForLesson(lessonId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception Inside CompareAndSaveCourseItemList : {0}", ex.Message);
                ErrorManager.ExceptionHandler.HandleException("CompareAndSaveForumCommentList: ", ex);
            }

            return updatedForumCommentList;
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
