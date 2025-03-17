// ***********************************************************************
// <copyright file="ReplyViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ReplyViewModel" />
    /// </summary>
    internal class ReplyViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The IsDataRefreshListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        public delegate void IsDataRefreshListener(object sender, ViewEventArgs<ForumComment> eventArgs);

        /// <summary>
        /// Defines the IsDataRefreshOnReplyUpdate
        /// </summary>
        public static event IsDataRefreshListener IsDataRefreshOnReplyUpdate;

        /// <summary>
        /// Defines the IClientConfigurationManager
        /// </summary>
        private readonly IClientConfigurationManager iClientConfigurationManager;

        /// <summary>
        /// Defines the currentComment
        /// </summary>
        private ForumComment currentComment;

        /// <summary>
        /// Defines the currentCourseItem
        /// </summary>
        private readonly CourseItem currentCourseItem;

        /// <summary>
        /// Defines the IsReplyCommentAdded
        /// </summary>
        private bool IsReplyCommentAdded;

        /// <summary>
        /// Defines the replyList
        /// </summary>
        private ObservableCollectionExtended<Reply> replyList;

        /// <summary>
        /// Gets or sets the ReplyList
        /// </summary>
        public ObservableCollectionExtended<Reply> ReplyList
        {
            get => this.replyList;

            set
            {
                this.replyList = value;
                this.RaisePropertyChanged("ReplyList");
            }
        }

        /// <summary>
        /// Gets or sets the CurrentComment
        /// </summary>
        public ForumComment CurrentComment
        {
            get => this.currentComment;

            set
            {
                this.currentComment = value;
                this.RaisePropertyChanged("CurrentComment");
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
        /// Initializes a new instance of the <see cref="ReplyViewModel"/> class.
        /// </summary>
        /// <param name="comment">The comment<see cref="ForumComment"/></param>
        /// <param name="ForumTopic">The ForumTopic<see cref="string"/></param>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="userProfileSource">The userProfileSource<see cref="string"/></param>
        public ReplyViewModel(ForumComment comment, string ForumTopic, CourseItem courseItem, string userProfileSource)
        {
            this.courseItem = courseItem;
            this.ReplyList = new ObservableCollectionExtended<Reply>();
            this.OnRefreshCommand = new Command(this.OnAnnouncementListPullToRefresh);
            this.ForumHead = ForumTopic;
            this.CurrentComment = new ForumComment();
            this.CurrentComment = comment;
            this.ReplyList.AddRange(this.CurrentComment.RepliesList);
            this.currentCourseItem = courseItem;
            this.profilePicUrl = userProfileSource;
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
        }

        /// <summary>
        /// The OnAnnouncementListPullToRefresh
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private async void OnAnnouncementListPullToRefresh(object obj)
        {
            try
            {
                this.IsRefreshing = true;
                this.iClientConfigurationManager.GetForumCommentsForLesson(this.courseItem.Id, this.SubmitForumDataListener);
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in ReplyViewModel.OnCommentsListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// The PostForumCommentOrReply
        /// </summary>
        /// <param name="Message">The Message<see cref="string"/></param>
        /// <param name="ParentPost">The ParentPost<see cref="string"/></param>
        public void PostForumCommentOrReply(string Message, string ParentPost)
        {
            this.iClientConfigurationManager.SubmitForumCommentForLesson(this.currentCourseItem.Id, Message, ParentPost, this.SubmitForumDataListener);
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
                this.IsRefreshing = false;
                if (eventArgs.Status == Status.Success)
                {
                    this.CurrentComment = eventArgs.Result.FirstOrDefault();
                    foreach (Reply reply in this.CurrentComment.RepliesList)
                    {
                        if ((this.ReplyList.Any(p => p.Id.Equals(reply.Id))) == false)
                        {
                            this.ReplyList.Add(reply);
                        }
                    }
                    //Delete A Reply.
                    foreach (Reply dbReply in this.ReplyList.ToList())
                    {
                        if ((this.CurrentComment.RepliesList.Any(p => p.Id.Equals(dbReply.Id))) == false)
                            this.ReplyList.Remove(dbReply);
                    }

                    this.IsReplyCommentAdded = true;
                    this.IsLoading = false;
                }
                else
                {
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
            this.UpdateForumViewOnReplyChange();  //As user navigates back from reply page to main forum comment page, we need to update reply count on Main forum comment page.
        }

        /// <summary>
        /// The UpdateForumViewOnReplyChange
        /// </summary>
        private void UpdateForumViewOnReplyChange()
        {
            if (null != IsDataRefreshOnReplyUpdate && this.IsReplyCommentAdded)
            {
                ViewEventArgs<ForumComment> viewerEventArgs = new ViewEventArgs<ForumComment>
                {
                    Status = Status.Success,
                    Result = new System.Collections.ObjectModel.ObservableCollection<ForumComment>()
                };
                viewerEventArgs.Result.Add(this.CurrentComment);    //sending result as a list (having count as 1: which contains one comment data object with updated replies) to forum main comment page.
                IsDataRefreshOnReplyUpdate?.Invoke(this, viewerEventArgs);
            }
        }
    }
}
