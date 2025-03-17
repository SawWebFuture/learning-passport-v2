// ***********************************************************************
// <copyright file="ForumTabletPopup.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ForumTabletPopup" />
    /// </summary>
    public partial class ForumTabletPopup : PopupPage
    {
        /// <summary>
        /// Defines the viewModel
        /// </summary>
        private ForumsViewModel viewModel;

        /// <summary>
        /// Defines the currentActiveComment
        /// </summary>
        private ForumComment currentActiveComment;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumTabletPopup"/> class.
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        public ForumTabletPopup(CourseItem courseItem)
        {
            this.InitializeComponent();
            this.Title = AppResource.ForumsNavHeaderText;
            this.viewModel = new ForumsViewModel(courseItem);
            this.BindingContext = this.viewModel;

            this.CommentsList.ItemSelected += (sender, e) =>
            {
                ((ListView)sender).SelectedItem = null;
            };

            this.viewModel.CommentsList.CollectionChanged += (sender, e) =>
            {
                this.ScrollToRecentUpdatedComment();
            };

            TapGestureRecognizer closePopUpTapGestureRecognizer = new TapGestureRecognizer();
            closePopUpTapGestureRecognizer.Tapped += this.ClosePopUpTapGestureRecognizer_Tapped;
            this.ForumCloseImage.GestureRecognizers.Add(closePopUpTapGestureRecognizer);

            TapGestureRecognizer closeImgIconTapGestureRecognizer = new TapGestureRecognizer();
            closeImgIconTapGestureRecognizer.Tapped += this.CloseImgIconTapGestureRecognizer_Tapped;


            this.CloseImgIcon.GestureRecognizers.Add(closeImgIconTapGestureRecognizer);

            TapGestureRecognizer postCommentImgIconTapGestureRecognizer = new TapGestureRecognizer();
            postCommentImgIconTapGestureRecognizer.Tapped += this.PostCommentIconTapGestureRecognizer_Tapped;
            this.PostCommentIcon.GestureRecognizers.Add(postCommentImgIconTapGestureRecognizer);
        }

        /// <summary>
        /// The ClosePopUpTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void ClosePopUpTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            this.viewModel.OnViewDisappear();
            if (PopupNavigation.Instance.PopupStack.Any())
            {
                await this.Navigation.PopPopupAsync();
            }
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
                //This is a reply. Needs Implementation
                this.viewModel.PostForumCommentOrReply(this.CommentEntryBox.Text, this.viewModel.CurrentCommentForReply.Id);
                this.viewModel.CurrentCommentForReply = null;
                this.viewModel.IsReplyOnExistingComment = false;
                this.CommentEntry.CornerRadius = 30;
            }
            else
            {
                this.currentActiveComment = null;
                this.viewModel.PostForumCommentOrReply(this.CommentEntryBox.Text, null);
                // This is a comment. Needs Implementation
            }
            this.CommentEntryBox.Text = string.Empty;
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
        /// The ScrollToRecentUpdatedComment
        /// </summary>
        private void ScrollToRecentUpdatedComment()
        {
            if (null != this.CommentsList.ItemsSource)
            {
                ObservableCollection<ForumComment> commentList = this.CommentsList.ItemsSource as ObservableCollection<ForumComment>;
                if (null != commentList && commentList.Count > 0)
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
                    if (null != updateComment)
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
            ForumCommentView.LoadMoreReplyCommentsListener += this.LoadMoreReplyComment;
            ForumCommentView.IsReplyUpdate += this.CommentView_IsReplyUpdate;
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            ForumCommentView.LoadMoreReplyCommentsListener -= this.LoadMoreReplyComment;
            ForumCommentView.IsReplyUpdate -= this.CommentView_IsReplyUpdate;
            this.viewModel.OnViewDisappear();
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
                this.currentActiveComment = (ForumComment)eventArgs.Result.FirstOrDefault();  //// currentActiveComment will contain main comment data if there is already existing comment in UI and we are trying to reply on that main comment.
                this.viewModel.CurrentCommentForReply = (ForumComment)eventArgs.Result.FirstOrDefault();
            }
        }

        /// <summary>
        /// The LoadMoreReplyComment
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{ForumComment}"/></param>
        private async void LoadMoreReplyComment(object sender, ViewEventArgs<ForumComment> viewEventArgs)
        {
            if (viewEventArgs.Status == Status.Success)
            {
                this.currentActiveComment = (ForumComment)viewEventArgs.Result.FirstOrDefault();  //// currentActiveComment will contain main comment data if there is already existing comment in UI and we are trying to reply on that main comment.
                this.viewModel.RegisterListenerForReplyUpdate();
                await this.Navigation.PushPopupAsync(new ForumTabletReplyPopup((ForumComment)viewEventArgs.Result.FirstOrDefault(), this.Title, this.viewModel.CurrentCourseItem, this.viewModel.ProfilePicUrl, this), false);
            }
        }
    }
}
