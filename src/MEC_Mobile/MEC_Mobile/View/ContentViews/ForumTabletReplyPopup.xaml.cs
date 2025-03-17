// ***********************************************************************
// <copyright file="ForumTabletReplyPopup.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.ViewModel;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="ForumTabletReplyPopup" />
    /// </summary>
    public partial class ForumTabletReplyPopup : PopupPage
    {
        /// <summary>
        /// Defines the viewModel
        /// </summary>
        internal ReplyViewModel viewModel;

        /// <summary>
        /// Defines the parentPopup
        /// </summary>
        internal ForumTabletPopup parentPopup;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumTabletReplyPopup"/> class.
        /// </summary>
        /// <param name="comment">The comment<see cref="ForumComment"/></param>
        /// <param name="ForumTopic">The ForumTopic<see cref="string"/></param>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="userProfileSource">The userProfileSource<see cref="string"/></param>
        /// <param name="parentPopupPage">The parentPopupPage<see cref="ForumTabletPopup"/></param>
        public ForumTabletReplyPopup(ForumComment comment, string ForumTopic, CourseItem courseItem, string userProfileSource, ForumTabletPopup parentPopupPage)
        {
            this.InitializeComponent();
            this.Title = AppResource.RepliesHeaderText;
            this.viewModel = new ReplyViewModel(comment, ForumTopic, courseItem, userProfileSource);
            this.BindingContext = this.viewModel;
            TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
            this.parentPopup = parentPopupPage;
            tapGestureRecognizer.Tapped += (s, e) =>
            {
                this.UpdateReplyStatus();
            };
            this.ReplyLabel.GestureRecognizers.Add(tapGestureRecognizer);
            this.replyListView.ItemSelected += (sender, e) =>
            {
                ((ListView)sender).SelectedItem = null;
            };
            this.ScrollToLastReply();
            this.viewModel.ReplyList.CollectionChanged += (sender, e) =>
            {
                this.ScrollToLastReply();
            };

            TapGestureRecognizer closePopUpTapGestureRecognizer = new TapGestureRecognizer();
            closePopUpTapGestureRecognizer.Tapped += this.ClosePopUpTapGestureRecognizer_Tapped;
            this.ReplyCloseImage.GestureRecognizers.Add(closePopUpTapGestureRecognizer);

            TapGestureRecognizer backPopUpTapGestureRecognizer = new TapGestureRecognizer();
            backPopUpTapGestureRecognizer.Tapped += this.BackPopUpTapGestureRecognizer_Tapped;
            this.ReplyBackImage.GestureRecognizers.Add(backPopUpTapGestureRecognizer);

            TapGestureRecognizer postReplyCommentImgIconTapGestureRecognizer = new TapGestureRecognizer();
            postReplyCommentImgIconTapGestureRecognizer.Tapped += this.PostReplyCommentIconTapGestureRecognizer_Tapped;
            this.PostReplyCommentIcon.GestureRecognizers.Add(postReplyCommentImgIconTapGestureRecognizer);
        }

        /// <summary>
        /// The BackPopUpTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void BackPopUpTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await this.ClosePopup();
        }

        /// <summary>
        /// The PostReplyCommentIconTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void PostReplyCommentIconTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.CommentEntryBox.Text))
            {
                this.PostForumReplyComment();
            }
        }

        /// <summary>
        /// The PostForumReplyComment
        /// </summary>
        private void PostForumReplyComment()
        {
            this.viewModel.PostForumCommentOrReply(this.CommentEntryBox.Text, this.viewModel.CurrentComment.Id);
            this.CommentEntryBox.Text = string.Empty;
        }

        /// <summary>
        /// The ClosePopUpTapGestureRecognizer_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void ClosePopUpTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await this.Navigation.RemovePopupPageAsync(this.parentPopup, false);
            await this.ClosePopup();
        }

        /// <summary>
        /// The ScrollToLastReply
        /// </summary>
        private void ScrollToLastReply()
        {
            if (null != this.replyListView.ItemsSource)
            {
                ObservableCollection<Reply> replyList = (this.replyListView.ItemsSource as ObservableCollection<Reply>);
                if (null != replyList && replyList.Count > 0)
                {
                    Reply lastReply = replyList.Last();
                    this.replyListView.ScrollTo(lastReply, ScrollToPosition.MakeVisible, false);
                }
            }
        }

        /// <summary>
        /// The UpdateReplyStatus
        /// </summary>
        private void UpdateReplyStatus()
        {
            this.CommentEntryBox.Focus();
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task ClosePopup()
        {
            if (PopupNavigation.Instance.PopupStack.Any())
            {
                await this.Navigation.PopPopupAsync();
            }
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.viewModel.OnViewDisappear();
        }
    }
}
