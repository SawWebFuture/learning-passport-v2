// ***********************************************************************
// <copyright file="SecondaryContent.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using SQLite;
    using SQLiteNetExtensions.Attributes;

    /// <summary>
    /// Defines the <see cref="SecondaryContent" />
    /// </summary>
    public class SecondaryContent
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the contentUrl
        /// </summary>
        [Unique]
        public string contentUrl { get; set; }

        /// <summary>
        /// Gets or sets the name
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Gets or sets the isLocal
        /// </summary>
        public int isLocal { get; set; }

        /// <summary>
        /// Gets or sets the localPath
        /// </summary>
        public string localPath { get; set; }

        /// <summary>
        /// Gets or sets the lessonId
        /// </summary>
        [ForeignKey(typeof(Lesson))]
        public int lessonId { get; set; }

        /// <summary>
        /// Gets or sets the lesson
        /// </summary>
        [ManyToOne]
        public Lesson lesson { get; set; }
    }
}
