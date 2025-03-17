// ***********************************************************************
// <copyright file="ForumCommentView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ForumCommentView" />
    /// </summary>
    public partial class ForumCommentView : ViewCell
    {
        //// For Navigation Purpose to view more replies
        public delegate void IsCommentUpdateListener(object sender, ViewEventArgs<ForumComment> eventArgs);

        /// <summary>
        /// Defines the LoadMoreReplyCommentsListener
        /// </summary>
        public static event IsCommentUpdateListener LoadMoreReplyCommentsListener;

        //// For focussing the keyboard when user clicks on reply button
        public delegate void IsReplyListener(object sender, ViewEventArgs<ForumComment> eventArgs);

        /// <summary>
        /// Defines the IsReplyUpdate
        /// </summary>
        public static event IsReplyListener IsReplyUpdate;

        /// <summary>
        /// Defines the currentComment
        /// </summary>
        private ForumComment currentComment;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumCommentView"/> class.
        /// </summary>
        public ForumCommentView()
        {
            this.InitializeComponent();
            TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
            tapGestureRecognizer.Tapped += (s, e) =>
            {
                this.UpdateReplyStatus();
            };
            this.ReplyLabel.GestureRecognizers.Add(tapGestureRecognizer);
            this.currentComment = (ForumComment)this.BindingContext;

            this.MoreCommentsButton.Clicked -= this.MoreCommentsButton_Clicked;
            this.MoreCommentsButton.Clicked += this.MoreCommentsButton_Clicked;
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            this.currentComment = (ForumComment)this.BindingContext;
            this.SelectedCommentBg.Color = (this.currentComment.IsHighlightSelectedItem) ? UtilityHelper.GetColorFromKey("SelectedForumCommentColor") : Color.Transparent;
        }

        /// <summary>
        /// The MoreCommentsButton_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void MoreCommentsButton_Clicked(object sender, EventArgs e)
        {
            this.currentComment = (ForumComment)this.BindingContext;
            this.UpdateCommentStatus();
        }

        /// <summary>
        /// The UpdateCommentStatus
        /// </summary>
        private void UpdateCommentStatus()
        {
            if (null != LoadMoreReplyCommentsListener)
            {
                ViewEventArgs<ForumComment> viewerEventArgs = new ViewEventArgs<ForumComment>
                {
                    Status = Status.Success,
                    Result = new System.Collections.ObjectModel.ObservableCollection<ForumComment>()
                };
                viewerEventArgs.Result.Add((ForumComment)this.BindingContext);
                LoadMoreReplyCommentsListener?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// The UpdateReplyStatus
        /// </summary>
        private void UpdateReplyStatus()
        {
            if (null != IsReplyUpdate)
            {
                ViewEventArgs<ForumComment> viewerEventArgs = new ViewEventArgs<ForumComment>
                {
                    Status = Status.Success,
                    Result = new System.Collections.ObjectModel.ObservableCollection<ForumComment>()
                };
                viewerEventArgs.Result.Add((ForumComment)this.BindingContext);
                IsReplyUpdate?.Invoke(this, viewerEventArgs);
            }
        }
    }
}
