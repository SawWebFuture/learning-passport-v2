// ***********************************************************************
// <copyright file="ForumComment.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.LocResources;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="ForumComment" />
    /// </summary>
    public class ForumComment : BaseModel
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the CourseItemId
        /// </summary>
        [Indexed(Name = "CommentParentKey"), ForeignKey(typeof(CourseItem))]
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the CourseItem
        /// </summary>
        [ManyToOne]
        public CourseItem CourseItem { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Indexed(Name = "CommentId", Unique = true)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the AuthorId
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the AuthorName
        /// </summary>
        public string AuthorName { get; set; }

        /// <summary>
        /// Gets or sets the AuthorProfileImage
        /// </summary>
        public string AuthorProfileImage { get; set; }

        /// <summary>
        /// Gets or sets the PostMessage
        /// </summary>
        public string PostMessage { get; set; }

        /// <summary>
        /// Gets or sets the ParentPost
        /// </summary>
        public string ParentPost { get; set; }

        /// <summary>
        /// Defines the datePosted
        /// </summary>
        private string datePosted = string.Empty;

        /// <summary>
        /// Defines the dateInMillis
        /// </summary>
        private long dateInMillis = 0;

        /// <summary>
        /// Gets or sets the DatePosted
        /// </summary>
        [Ignore]
        public string DatePosted
        {
            get => Helpers.StringConstants.ConvertDateInMillisToStr(this.dateInMillis);
            set
            {
                this.datePosted = value;
                bool parsed = Helpers.StringConstants.ConvertStrToDateTime(this.datePosted, out DateTime dateTime);
                if (parsed)
                {
                    this.dateInMillis = dateTime.Ticks;
                }
                else
                {
                    this.dateInMillis = 0;
                }
            }
        }

        /// <summary>
        /// Gets or sets the DateInMillis
        /// </summary>
        public long DateInMillis { get => this.dateInMillis; set => this.dateInMillis = value; }

        /// <summary>
        /// Defines the replyCount
        /// </summary>
        private int replyCount;

        /// <summary>
        /// Gets or sets the ReplyCount
        /// </summary>
        public int ReplyCount
        {
            get => this.replyCount;
            set
            {
                this.replyCount = value;
                this.RaisePropertyChanged("ReplyCount");
            }
        }

        /// <summary>
        /// Gets or sets the RepliesList
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Reply> RepliesList { get; set; }

        /// <summary>
        /// Gets the AuthourProfileSource
        /// </summary>
        [Ignore]
        public string AuthourProfileSource
        {
            get
            {
                if (string.IsNullOrEmpty(this.AuthorProfileImage))
                    return ForumsUserFallbackIcon;
                else
                    return this.AuthorProfileImage;
            }
        }

        /// <summary>
        /// Gets the LatestReply
        /// </summary>
        [Ignore]
        public Reply LatestReply
        {
            get
            {
                if (this.RepliesList != null && this.RepliesList.Count > 0)
                    return this.RepliesList[this.RepliesList.Count - 1];
                else
                    return null;
            }
        }

        /// <summary>
        /// Gets the RepliesCount
        /// </summary>
        [Ignore]
        public int RepliesCount
        {
            get
            {
                if (this.RepliesList != null && this.RepliesList.Count > 0)
                    return (this.RepliesList.Count);
                else
                    return 0;
            }
        }

        /// <summary>
        /// Gets the RepliesCountMessage
        /// </summary>
        [Ignore]
        public string RepliesCountMessage
        {
            get
            {
                if (this.RepliesList != null && this.RepliesList.Count > 1)
                    return string.Format("+ {0} {1}", (this.RepliesList.Count - 1), AppResource.RepliesTxt);
                else
                    return string.Empty;
            }
        }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="ForumComment"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(ForumComment obj)
        {
            if (this.RepliesList != null && obj.RepliesList != null &&
                (this.RepliesList.Count == obj.RepliesList.Count) && this.Id.Equals(obj.Id))   //// Main comments data will never be updated...there will be update in replies count and that will be reply comment might be added or removed.
            {
                return true;
            }
            else if (this.RepliesList == null && obj.RepliesList == null)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// The Equals
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool Equals(object obj)
        {
            ForumComment forumObj = obj as ForumComment;
            if (forumObj == null)
            {
                return false;
            }
            else
            {
                return this.Id.Equals(forumObj.Id);
            }
        }

        /// <summary>
        /// The GetHashCode
        /// </summary>
        /// <returns>The <see cref="int"/></returns>
        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsHighlightSelectedItem
        /// </summary>
        [Ignore]
        public bool IsHighlightSelectedItem
        {
            get => this._IsHighlightSelectedItem;
            set
            {
                this._IsHighlightSelectedItem = value;
                this.RaisePropertyChanged("IsHighlightSelectedItem");
            }
        }

        /// <summary>
        /// Defines the _IsHighlightSelectedItem
        /// </summary>
        private bool _IsHighlightSelectedItem;
    }
}
