// ***********************************************************************
// <copyright file="ForumsViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ForumsViewModel" />
    /// </summary>
    internal class ForumsViewModel : ActivityIndicatorBase, IBaseViewModel
    {

        /// <summary>
        /// ShowLoginView is used to call the login functionality once the token was expired
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public delegate void ShowLoginView(object sender, bool showLoginView);

        /// <summary>
        /// Occurs when [show login view on token failure].
        /// </summary>
        public event ShowLoginView ShowLoginViewOnTokenFailure;

        /// <summary>
        /// Defines the IClientConfigurationManager
        /// </summary>
        private readonly IClientConfigurationManager iClientConfigurationManager;

        /// <summary>
        /// Defines the CurrentCourseItem
        /// </summary>
        public CourseItem CurrentCourseItem;

        /// <summary>
        /// Defines the commentsList
        /// </summary>
        private ObservableCollectionExtended<ForumComment> commentsList;

        /// <summary>
        /// Gets or sets the CommentsList
        /// </summary>
        public ObservableCollectionExtended<ForumComment> CommentsList
        {
            get => this.commentsList;

            set
            {
                this.commentsList = value;
                this.RaisePropertyChanged("CommentsList");
            }
        }

        /// <summary>
        /// Defines the currentCommentForReply
        /// </summary>
        private ForumComment currentCommentForReply;

        /// <summary>
        /// Gets or sets the CurrentCommentForReply
        /// </summary>
        public ForumComment CurrentCommentForReply
        {
            get => this.currentCommentForReply;

            set
            {
                this.currentCommentForReply = value;
                this.RaisePropertyChanged("CurrentCommentForReply");
            }
        }

        /// <summary>
        /// Defines the forumHead
        /// </summary>
        private string forumHead;

        /// <summary>
        /// Gets or sets the ForumHead
        /// </summary>
        public string ForumHead
        {
            get => this.forumHead;

            set
            {
                this.forumHead = value;
                this.RaisePropertyChanged("ForumHead");
            }
        }

        /// <summary>
        /// Defines the isReplyOnExistingComment
        /// </summary>
        private bool isReplyOnExistingComment;

        /// <summary>
        /// Gets or sets a value indicating whether IsReplyOnExistingComment
        /// </summary>
        public bool IsReplyOnExistingComment
        {
            get => this.isReplyOnExistingComment;

            set
            {
                this.isReplyOnExistingComment = value;
                this.RaisePropertyChanged("IsReplyOnExistingComment");
            }
        }

        /// <summary>
        /// Defines the errorMessageVisible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether ErrorMessageVisible
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                this.RaisePropertyChanged("ErrorMessageVisible");
            }
        }

        /// <summary>
        /// Defines the errorMessage
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// Gets or sets the ErrorMessage
        /// </summary>
        public string ErrorMessage
        {
            get => this.errorMessage;

            set
            {
                this.errorMessage = value;
                this.RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// Defines the emptyMessageVisible
        /// </summary>
        private bool emptyMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether EmptyMessageVisible
        /// </summary>
        public bool EmptyMessageVisible
        {
            get => this.emptyMessageVisible;

            set
            {
                this.emptyMessageVisible = value;
                this.RaisePropertyChanged("EmptyMessageVisible");
            }
        }

        /// <summary>
        /// Gets or sets the profilePicUrl
        /// </summary>
        private string profilePicUrl { get; set; }

        /// <summary>
        /// Gets or sets the ProfilePicUrl
        /// </summary>
        public string ProfilePicUrl
        {
            get => this.profilePicUrl;

            set
            {
                this.profilePicUrl = value;
                this.RaisePropertyChanged("ProfilePicUrl");
            }
        }

        /// <summary>
        /// Gets the on refresh command.
        /// </summary>
        public ICommand OnRefreshCommand { get; private set; }

        /// <summary>
        /// The is refreshing
        /// </summary>
        private bool isRefreshing;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is refreshing.
        /// </summary>
        public bool IsRefreshing
        {
            get => this.isRefreshing;
            set
            {
                this.isRefreshing = value;
                this.RaisePropertyChanged("IsRefreshing");
            }
        }

        /// <summary>
        /// The course item
        /// </summary>
        private readonly CourseItem courseItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumsViewModel"/> class.
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        public ForumsViewModel(CourseItem courseItem)
        {
            this.courseItem = courseItem;
            this.CommentsList = new ObservableCollectionExtended<ForumComment>();
            this.OnRefreshCommand = new Command(this.OnCommentsListPullToRefresh);
            this.ForumHead = courseItem.Title;
            this.CurrentCourseItem = courseItem;
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.IsLoading = true;
            this.GetUserDetails();
            this.iClientConfigurationManager.GetForumCommentsForLesson(courseItem.Id, this.ForumCommentsResult);

            if (string.IsNullOrEmpty(this.forumHead) && courseItem != null)
            {
                this.ForumHead = this.iClientConfigurationManager.GetLessonName(courseItem.Id);
            }
        }

        /// <summary>
        /// The OnCommentsListPullToRefresh
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private async void OnCommentsListPullToRefresh(object obj)
        {
            try
            {
                this.IsRefreshing = true;
                this.iClientConfigurationManager.GetForumCommentsForLesson(this.courseItem.Id, this.ForumCommentsResult);
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in ForumsViewModel.OnCommentsListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// The OnViewAppear
        /// </summary>
        public void OnViewAppear()
        {
            ReplyViewModel.IsDataRefreshOnReplyUpdate -= this.DataRefreshListenerOnReplyUpdate;
        }

        /// <summary>
        /// Gets the forum comments for lesson from servce.
        /// </summary>
        public void GetForumCommentsForLessonFromService()
        {
            this.IsLoading = !this.IsRefreshing;
            this.iClientConfigurationManager.GetForumCommentsForLesson(this.courseItem.Id, this.ForumCommentsResult);
        }

        /// <summary>
        /// The GetUserDetails
        /// </summary>
        public void GetUserDetails()
        {
            this.ProfilePicUrl = IconConstantsHelper.ForumsUserFallbackIcon;
            List<UserProfileItem> userProfileItems = this.iClientConfigurationManager.GetUserProfileDetailsFromDB();

            Device.BeginInvokeOnMainThread(() =>
            {
                if (userProfileItems != null && userProfileItems.Any())
                {
                    if (userProfileItems.Any(x => x.MappingId == (int)ProfileFields.ProfilePicUrl))
                    {
                        UserProfileItem profilePicField = userProfileItems.FirstOrDefault(x => x.MappingId == (int)ProfileFields.ProfilePicUrl);
                        if (profilePicField != null && !string.IsNullOrEmpty(profilePicField.Value?.ToString()))
                        {
                            this.ProfilePicUrl = profilePicField.Value?.ToString();
                        }
                    }
                }
            });
        }

        /// <summary>
        /// The ForumCommentsResult
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private void ForumCommentsResult(object sender, ViewEventArgs<ForumComment> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.IsLoading = false;
                this.IsRefreshing = false;
                if (viewEventArgs.Status == Status.Success)
                {
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        this.UpdateCommentDataForUI(viewEventArgs.Result);
                        this.ErrorMessageVisible = false;
                        this.EmptyMessageVisible = false;

                        //Delete A Comment
                        foreach (ForumComment dbComment in this.CommentsList.ToList())
                        {
                            if ((viewEventArgs.Result.Any(p => p.Id.Equals(dbComment.Id))) == false)
                                this.CommentsList.Remove(this.CommentsList.First(p => p.Id == dbComment.Id));
                        }
                    }
                    else
                    {
                        if (this.CommentsList.Count == 0)
                        {
                            this.ErrorMessageVisible = true;
                            this.EmptyMessageVisible = true;
                            this.ErrorMessage = AppResource.NoCommentsData;
                        }
                    }

                }
                else if (viewEventArgs.Status == Status.RefreshTokenFailure)
                {
                    if (ShowLoginViewOnTokenFailure != null)
                    {
                        ShowLoginViewOnTokenFailure.Invoke(this, true);
                    }
                }
                else
                {
                    this.ErrorMessageVisible = true;
                    this.ErrorMessage = viewEventArgs.ErrorText;
                }
            });
        }

        /// <summary>
        /// The UpdateCommentDataForUI
        /// </summary>
        /// <param name="result">The result<see cref="ObservableCollection{ForumComment}"/></param>
        public void UpdateCommentDataForUI(ObservableCollection<ForumComment> result)
        {
            //First Call from DB. So directly insert
            if (this.CommentsList.Count == 0)
                this.CommentsList.AddRange(result);
            else
            {
                // Need to check whether to add or updated
                foreach (ForumComment comment in result)
                {
                    //Adding Directly as comment is not there
                    if ((this.CommentsList.Any(p => p.Id.Equals(comment.Id))) == false)
                        this.CommentsList.Add(comment);
                    else
                    {
                        //Compare with dbComment and if required Add
                        ForumComment dbComment = this.CommentsList.FirstOrDefault(p => p.Id.Equals(comment.Id));
                        if (!dbComment.Compare(comment))
                        {
                            int previousCommentIndex = this.CommentsList.IndexOf(this.CommentsList.FirstOrDefault(p => p.Id.Equals(comment.Id)));
                            this.CommentsList.RemoveAt(previousCommentIndex);
                            this.CommentsList.Insert(previousCommentIndex, comment);
                        }
                    }
                }
            }                      
        }

        /// <summary>
        /// The RegisterListenerForReplyUpdate
        /// </summary>
        internal void RegisterListenerForReplyUpdate()
        {
            ReplyViewModel.IsDataRefreshOnReplyUpdate += this.DataRefreshListenerOnReplyUpdate;  //whenever user navigates from reply page to main comment page, comment reply count should be updated. For this purpose we are using DataRefreshListenerOnReplyUpdate.
        }

        /// <summary>
        /// The DataRefreshListenerOnReplyUpdate
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private void DataRefreshListenerOnReplyUpdate(object sender, ViewEventArgs<ForumComment> eventArgs)
        {
            if (eventArgs != null && eventArgs.Result.Count > 0)    //As we navigates from reply page to main page, we are updating single comment data for which replies as been added in source list.
            {
                this.UpdateCommentDataForUI(eventArgs.Result);
                ReplyViewModel.IsDataRefreshOnReplyUpdate -= this.DataRefreshListenerOnReplyUpdate;
            }
        }

        /// <summary>
        /// The PostForumCommentOrReply
        /// </summary>
        /// <param name="Message">The Message<see cref="string"/></param>
        /// <param name="ParentPost">The ParentPost<see cref="string"/></param>
        public void PostForumCommentOrReply(string Message, string ParentPost)
        {
            this.iClientConfigurationManager.SubmitForumCommentForLesson(this.CurrentCourseItem.Id, Message, ParentPost, this.SubmitForumDataListener);
        }

        /// <summary>
        /// The SubmitForumDataListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private void SubmitForumDataListener(object sender, ViewEventArgs<ForumComment> eventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                if (eventArgs.Status == Status.Success)
                {
                    if (eventArgs.Result != null && eventArgs.Result.Count > 0)
                    {
                        this.UpdateCommentDataForUI(eventArgs.Result);
                        this.ErrorMessageVisible = false;
                        this.EmptyMessageVisible = false;
                        DependencyService.Get<IToastImpl>().ShowToast(AppResource.CommentSentText);
                    }
                    else
                    {
                        //await App.Current.MainPage.DisplayAlert(AppResource.Fatal_Error_Title, AppResource.Comment_Post_Error, AppResource.OK_Title);
                        DependencyService.Get<IToastImpl>().ShowToast(AppResource.CommentPostError);
                    }
                }
                else if(eventArgs.Status == Status.RefreshTokenFailure)
                {
                    if (ShowLoginViewOnTokenFailure != null)
                    {
                        ShowLoginViewOnTokenFailure.Invoke(this, true);
                    }
                }
                else
                {
                    //await App.Current.MainPage.DisplayAlert(AppResource.Fatal_Error_Title, AppResource.Comment_Post_Error, AppResource.OK_Title);
                    DependencyService.Get<IToastImpl>().ShowToast(eventArgs.ErrorText);
                }
                this.iClientConfigurationManager.UnRegisterSubmitForumDataListener(this.SubmitForumDataListener);
            });
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            this.iClientConfigurationManager.UnRegisterForumDataListener(this.ForumCommentsResult);
        }
    }
}
