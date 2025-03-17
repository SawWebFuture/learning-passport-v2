// ***********************************************************************
// <copyright file="Reply.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="Reply" />
    /// </summary>
    public class Reply
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the CommentId
        /// </summary>
        [Indexed(Name = "ParentKey"), ForeignKey(typeof(ForumComment))]
        public int CommentId { get; set; }

        /// <summary>
        /// Gets or sets the CommentItem
        /// </summary>
        [ManyToOne]
        public ForumComment CommentItem { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Indexed(Name = "ReplyId", Unique = true)]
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
        /// Gets or sets the ParentPost
        /// </summary>
        public string ParentPost { get; set; }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="reply">The reply<see cref="Reply"/></param>
        /// <returns>The <see cref="bool"/></returns>
        internal bool Compare(Reply reply)
        {
            if (reply.Equals(this.Id))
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
            Reply replyObj = obj as Reply;
            if (replyObj == null)
                return false;
            else
                return this.Id.Equals(replyObj.Id);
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
    }
}
