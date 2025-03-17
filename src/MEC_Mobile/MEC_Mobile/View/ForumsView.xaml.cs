// ***********************************************************************
// <copyright file="ForumsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ForumsView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ForumsView : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// Defines the viewModel
        /// </summary>
        private ForumsViewModel viewModel;

        /// <summary>
        /// The current active comment
        /// </summary>
        private ForumComment currentActiveComment;

        /// <summary>
        /// The current course item
        /// </summary>
        private CourseItem currentCourseItem;

        /// <summary>
        /// The comment thread identifier
        /// </summary>
        private string commentThreadId;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumsView"/> class.
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="commentThreadId">The commentThreadId<see cref="string"/></param>
        public ForumsView(CourseItem courseItem, string commentThreadId = null)
        {
            this.InitializeComponent();
            this.Title = AppResource.ForumsNavHeaderText;
            this.currentCourseItem = courseItem;
            this.commentThreadId = commentThreadId;
            this.viewModel = new ForumsViewModel(courseItem);
            this.BindingContext = this.viewModel;
            this.viewModel.ShowLoginViewOnTokenFailure += ShowLoginView;
            this.CommentsList.ItemSelected += (sender, e) =>
            {
                ((ListView)sender).SelectedItem = null;
            };

            this.viewModel.CommentsList.CollectionChanged += (sender, e) =>
            {
                this.ScrollToRecentUpdatedComment();
            };

            ForumCommentView.LoadMoreReplyCommentsListener += this.UpdateCommentStatus;
            ForumCommentView.IsReplyUpdate += this.CommentView_IsReplyUpdate;

            TapGestureRecognizer closeImgIconTapGestureRecognizer = new TapGestureRecognizer();
            closeImgIconTapGestureRecognizer.Tapped += this.CloseImgIconTapGestureRecognizer_Tapped;

            this.CloseImgIcon.GestureRecognizers.Add(closeImgIconTapGestureRecognizer);

            TapGestureRecognizer postCommentImgIconTapGestureRecognizer = new TapGestureRecognizer();
            postCommentImgIconTapGestureRecognizer.Tapped += this.PostCommentIconTapGestureRecognizer_Tapped;
            this.PostCommentIcon.GestureRecognizers.Add(postCommentImgIconTapGestureRecognizer);
        }

        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            this.viewModel.GetForumCommentsForLessonFromService();
        }

        /// <summary>
        /// Shows the login view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public async void ShowLoginView(object sender, bool showLoginView)
        {
            base.SetViewUpdateListener(this);
            base.SubscribeForAuthToken();
            await this.Navigation.PushModalAsync(new WelcomeView(this));
        }

        /// <summary>
        /// The CloseImgIconTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void CloseImgIconTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            this.viewModel.IsReplyOnExistingComment = false;
            this.CommentEntry.CornerRadius = 30;
        }

        /// <summary>
        /// The PostCommentIconTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void PostCommentIconTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.CommentEntryBox.Text))
            {
                this.PostForumComment();
            }
        }

        /// <summary>
        /// The PostForumComment
        /// </summary>
        private void PostForumComment()
        {
            if (this.viewModel.CurrentCommentForReply != null)
            {
                // This is a reply. Needs Implementation
                this.viewModel.PostForumCommentOrReply(this.CommentEntryBox.Text, this.viewModel.CurrentCommentForReply.Id);
                this.viewModel.CurrentCommentForReply = null;
                this.viewModel.IsReplyOnExistingComment = false;
                this.CommentEntry.CornerRadius = 30;
            }
            else
            {
                // currentActiveComment will be null in case of newly added comment as while adding new comment there is no cooment info with us.
                this.currentActiveComment = null;
                this.viewModel.PostForumCommentOrReply(this.CommentEntryBox.Text, null);
                // This is a comment. Needs Implementation
            }

            this.CommentEntryBox.Text = string.Empty;
        }

        /// <summary>
        /// The ScrollToRecentUpdatedComment
        /// </summary>
        private void ScrollToRecentUpdatedComment()
        {
            if (this.CommentsList.ItemsSource != null)
            {
                ObservableCollection<ForumComment> commentList = this.CommentsList.ItemsSource as ObservableCollection<ForumComment>;
                if (commentList != null && commentList.Count > 0)
                {
                    ForumComment updateComment;
                    if (this.currentActiveComment == null)
                    {
                        updateComment = commentList.Last();
                    }
                    else
                    {
                        updateComment = commentList.FirstOrDefault(p => p.Id.Equals(this.currentActiveComment.Id));
                    }

                    if (!string.IsNullOrEmpty(this.commentThreadId))
                    {
                        foreach (ForumComment forumComment in commentList)
                        {
                            if (forumComment.RepliesList != null)
                            {
                                Reply postedReply = forumComment.RepliesList.FirstOrDefault(p => p.Id.Equals(this.commentThreadId));

                                if (postedReply != null)
                                {
                                    updateComment = forumComment;
                                    updateComment.IsHighlightSelectedItem = true;
                                }
                            }
                        }
                    }

                    if (updateComment != null)
                    {
                        this.CommentsList.ScrollTo(updateComment, ScrollToPosition.MakeVisible, false);
                    }
                }
            }
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            this.viewModel.OnViewAppear();
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.viewModel.OnViewDisappear();
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.viewModel.OnViewDisappear();
                ForumCommentView.LoadMoreReplyCommentsListener -= this.UpdateCommentStatus;
                ForumCommentView.IsReplyUpdate -= this.CommentView_IsReplyUpdate;
            }
        }

        /// <summary>
        /// The CommentView_IsReplyUpdate
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private void CommentView_IsReplyUpdate(object sender, ViewEventArgs<ForumComment> eventArgs)
        {
            if (eventArgs.Status == Status.Success)
            {
                this.CommentEntryBox.Focus();
                this.viewModel.IsReplyOnExistingComment = true;
                this.CommentEntry.CornerRadius = 15;
                // currentActiveComment will contain main comment data if there is already existing comment in UI and we are trying to reply on that main comment.
                this.currentActiveComment = (ForumComment)eventArgs.Result.FirstOrDefault();
                this.viewModel.CurrentCommentForReply = (ForumComment)eventArgs.Result.FirstOrDefault();
                // AuthorName.Text = viewModel.CurrentCommentForReply.AuthorName;
                // PostMessage.Text = viewModel.CurrentCommentForReply.PostMessage;
                // ReplyUserIcon.Source = CurrentCommentForReply.AuthourProfileSource;
            }
        }

        /// <summary>
        /// The UpdateCommentStatus
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private void UpdateCommentStatus(object sender, ViewEventArgs<ForumComment> viewEventArgs)
        {
            if (viewEventArgs.Status == Status.Success)
            {
                IReadOnlyList<Page> stack = this.Navigation.NavigationStack;
                if (stack.Count > 0)
                {
                    if (stack[stack.Count - 1].GetType() == typeof(ForumsView))
                    {
                        // currentActiveComment will contain main comment data if there is already existing comment in UI and we are trying to reply on that main comment through reply data page.
                        this.currentActiveComment = (ForumComment)viewEventArgs.Result.FirstOrDefault();
                        this.viewModel.RegisterListenerForReplyUpdate();
                        this.Navigation.PushAsync(new ReplyViewPhone((ForumComment)viewEventArgs.Result.FirstOrDefault(), this.Title, this.viewModel.CurrentCourseItem, this.viewModel.ProfilePicUrl));
                    }
                }
            }
        }

        /// <summary>
        /// The ExpandForumDetails
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void ExpandForumDetails(object sender, EventArgs e)
        {
            this.ForumTopicLabel.LineBreakMode = UtilityHelper.SwitchLineBreakMode(this.ForumTopicLabel);
        }
    }
}
