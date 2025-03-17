// ***********************************************************************
// <copyright file="ReplyViewPhone.xaml.cs" 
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
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="ReplyViewPhone" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ReplyViewPhone : BaseContentView
    {
        /// <summary>
        /// Defines the viewModel
        /// </summary>
        internal ReplyViewModel viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplyViewPhone"/> class.
        /// </summary>
        /// <param name="comment">The comment<see cref="ForumComment"/></param>
        /// <param name="ForumTopic">The ForumTopic<see cref="string"/></param>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="userProfileSource">The userProfileSource<see cref="string"/></param>
        public ReplyViewPhone(ForumComment comment, string ForumTopic, CourseItem courseItem, string userProfileSource)
        {
            this.InitializeComponent();
            this.Title = AppResource.RepliesHeaderText;
            this.viewModel = new ReplyViewModel(comment, ForumTopic, courseItem, userProfileSource);
            this.BindingContext = this.viewModel;
            TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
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

            TapGestureRecognizer postReplyCommentImgIconTapGestureRecognizer = new TapGestureRecognizer();
            postReplyCommentImgIconTapGestureRecognizer.Tapped += this.PostReplyCommentIconTapGestureRecognizer_Tapped;
            this.PostReplyCommentIcon.GestureRecognizers.Add(postReplyCommentImgIconTapGestureRecognizer);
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
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.viewModel.OnViewDisappear();
        }
    }
}
