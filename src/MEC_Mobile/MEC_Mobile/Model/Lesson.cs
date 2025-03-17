// ***********************************************************************
// <copyright file="Lesson.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="Lesson" />
    /// </summary>
    public class Lesson
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the CourseItemId
        /// </summary>
        [Indexed(Name = "LessonKey", Unique = true), ForeignKey(typeof(CourseItem))]
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the CourseItem
        /// </summary>
        [OneToOne(CascadeOperations = CascadeOperation.All)]
        public CourseItem CourseItem { get; set; }

        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        [Ignore]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the AuxPptUrl
        /// </summary>
        [Ignore]
        public string AuxPptUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxVideoUrl
        /// </summary>
        [Ignore]
        public string AuxVideoUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxWordUrl
        /// </summary>
        [Ignore]
        public string AuxWordUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxZipUrl
        /// </summary>
        [Ignore]
        public string AuxZipUrl { get; set; }

        /// <summary>
        /// Gets or sets the AuxPdfUrl
        /// </summary>
        [Ignore]
        public string AuxPdfUrl { get; set; }

        /// <summary>
        /// Gets or sets the TotalDuration
        /// </summary>
        [Ignore]
        public object TotalDuration { get; set; }

        /// <summary>
        /// Gets or sets the Tags
        /// </summary>
        [Ignore]
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsChild
        /// </summary>
        [Ignore]
        public bool IsChild { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Ignore]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        [Ignore]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>
        [Ignore]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the ThumbUrl
        /// </summary>
        [Ignore]
        public string ThumbUrl { get; set; }

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        [Ignore]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the LessonName
        /// </summary>
        [Ignore]
        public string LessonName { get; set; }

        /// <summary>
        /// Gets or sets the ServerCourseId
        /// </summary>
        [Ignore]
        public int ServerCourseId { get; set; }

        /// <summary>
        /// Gets or sets the FileType
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the LessonContentUrl
        /// </summary>
        public string LessonContentUrl { get; set; }

        /// <summary>
        /// Gets or sets the LessonDownloadUrl
        /// </summary>
        public string LessonDownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether isCompleted
        /// </summary>
        public bool isCompleted { get; set; }

        /// <summary>
        /// Gets or sets the isLocal
        /// </summary>
        public int isLocal { get; set; } = ConvertValue<int>(LessonStatus.Online);

        /// <summary>
        /// Gets or sets the LocalPath
        /// </summary>
        public string LocalPath { get; set; }

        /// <summary>
        /// Gets or sets the video text tracks.
        /// </summary>
        public string VideoTextTracks { get; set; }

        /// <summary>
        /// Gets the LessonUri
        /// </summary>
        [Ignore]
        public string LessonUri
        {
            get
            {
                if (this.LocalPath == null)
                    return this.LessonContentUrl;
                else
                    return this.LocalPath;
            }
        }

        /// <summary>
        /// Gets or sets the BytesReceived
        /// </summary>
        public long BytesReceived { get; set; }

        /// <summary>
        /// Gets or sets the TotalBytesToReceive
        /// </summary>
        public long TotalBytesToReceive { get; set; }

        /// <summary>
        /// Gets or sets the ProgressPercentage
        /// </summary>
        public int ProgressPercentage { get; set; }

        /// <summary>
        /// Gets or sets the LessonSizeOnDisk
        /// </summary>
        public long LessonSizeOnDisk { get; set; }

        /// <summary>
        /// Gets or sets the videoTextTracks
        /// </summary>
        public string TextTracksLocal { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether isExam
        /// </summary>
        public bool isExam { get; set; }

        /// <summary>
        /// Gets or sets the secondaryContent
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<SecondaryContent> secondaryContent { get; set; }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="Lesson"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(Lesson obj)
        {
            if ((this.BytesReceived == obj.BytesReceived) &&
                (this.LessonContentUrl == obj.LessonContentUrl) && (this.LessonDownloadUrl == obj.LessonDownloadUrl)
                && (this.LessonSizeOnDisk == obj.LessonSizeOnDisk) && (this.ProgressPercentage == obj.ProgressPercentage) &&
                (this.TotalBytesToReceive == obj.TotalBytesToReceive)
                && (this.isCompleted == obj.isCompleted) && (this.isExam == obj.isExam) && (this.FileType == obj.FileType))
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
            Lesson lessonObj = obj as Lesson;
            if (lessonObj == null)
                return false;
            else
                return this.Id.Equals(lessonObj.Id);   //Need to discuss how to ovveride equals method as right now courste item contains lesson id. lesson table does have foreign key relation to courseitem table.
        }

        /// <summary>
        /// The GetHashCode
        /// </summary>
        /// <returns>The <see cref="int"/></returns>
        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }
    }    
}
