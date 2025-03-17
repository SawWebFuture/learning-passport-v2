// ***********************************************************************
// <copyright file="CourseItem.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using MEC_Mobile.LocResources;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="CourseItem" />
    /// </summary>
    public class CourseItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets or sets the _courseItemid
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _courseItemid { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Indexed(Name = "CourseItemKey", Order = 1, Unique = true)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        [ForeignKey(typeof(Course))]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the ItemType
        /// </summary>
        [Indexed(Name = "CourseItemKey", Order = 1, Unique = true)]
        public int ItemType { get; set; }

        /// <summary>
        /// Gets or sets the DisplayOrder
        /// </summary>
        [Indexed(Name = "DisplayOrderKey")]
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Defines the _CompletionPercentage
        /// </summary>
        private double _CompletionPercentage;

        /// <summary>
        /// Gets or sets the CompletionPercentage
        /// </summary>
        public double CompletionPercentage
        {
            get => this._CompletionPercentage;
            set
            {
                this._CompletionPercentage = value;
                this.RaisePropertyChanged("CompletionPercentage");
            }
        }

        /// <summary>
        /// Gets or sets the SyncStateEnum
        /// </summary>
        public int SyncStateEnum { get; set; }

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the ThumbUrl
        /// </summary>
        public string ThumbUrl { get; set; }

        /// <summary>
        /// Gets or sets the ServerCourseId
        /// </summary>
        [Indexed(Name = "ServerCourseIdKey")]
        public int ServerCourseId { get; set; }

        /// <summary>
        /// Gets the ItemTypeAndOrder
        /// </summary>
        [Ignore]
        public string ItemTypeAndOrder
        {
            get
            {
                if (this.ItemType == ConvertValue<int>(CourseItemType.Quiz))
                {
                    return AppResource.QuizTitle + " " + this.DisplayOrder;
                }
                else
                {
                    return AppResource.LessonsTitle + " " + this.DisplayOrder;
                }
            }
        }

        /// <summary>
        /// Defines the _IsHighlightSelectedItem
        /// </summary>
        private bool _IsHighlightSelectedItem;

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
        /// Defines the isLockedItem
        /// </summary>
        private bool isLockedItem;

        /// <summary>
        /// Gets or sets a value indicating whether the item is locked
        /// </summary>
        [Ignore]
        public bool IsLockedItem
        {
            get => this.isLockedItem;
            set
            {
                this.isLockedItem = value;
                this.RaisePropertyChanged("IsLockedItem");
            }
        }

        /// <summary>
        /// Defines the quizSelectionColor
        /// </summary>
        private Color quizSelectionColor;

        /// <summary>
        /// Gets or sets a value indicating the color of locked quiz item
        /// </summary>
        [Ignore]
        public Color QuizSelectionColor
        {
            get => this.quizSelectionColor;
            set
            {
                this.quizSelectionColor = value;
                this.RaisePropertyChanged("QuizSelectionColor");
            }
        }

        /// <summary>
        /// Defines the PropertyChanged
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// The RaisePropertyChanged
        /// </summary>
        /// <param name="propName">The propName<see cref="string"/></param>
        public void RaisePropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        /// <summary>
        /// The lesson data
        /// </summary>
        private Lesson _lessonData;

        /// <summary>
        /// Gets or sets the LessonData
        /// </summary>
        [OneToOne(CascadeOperations = CascadeOperation.All)]
        public Lesson LessonData
        {
            get => this._lessonData; set
            {
                this._lessonData = value;
                this.RaisePropertyChanged("LessonData");
            }
        }

        /// <summary>
        /// Gets or sets the QuizData
        /// </summary>
        [OneToOne(CascadeOperations = CascadeOperation.All)]
        public Quiz QuizData { get; set; }

        /// <summary>
        /// Gets or sets the commentList
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<ForumComment> commentList { get; set; }

        /// <summary>
        /// Gets or sets the Course
        /// </summary>
        [ManyToOne]
        public Course Course { get; set; }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="CourseItem"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(CourseItem obj)
        {
            if ((this.Id == obj.Id) &&
                (this.ThumbUrl == obj.ThumbUrl) && (this.Title == obj.Title) && (this.Description == obj.Description)
                && (this.DisplayOrder == obj.DisplayOrder) && (this.ItemType == obj.ItemType) && (this.CompletionPercentage == obj.CompletionPercentage) && (this.checkInnerData(obj)))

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
            CourseItem courseItemObj = obj as CourseItem;
            if (courseItemObj == null)
                return false;
            else
                return this.Id.Equals(courseItemObj.Id);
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
        /// check whether any of the inner data is null or not. If both are not null then only compare them else return false
        /// </summary>
        /// <param name="serverObj"></param>
        /// <returns></returns>
        public bool checkInnerData(CourseItem serverObj)
        {
            if (this.ItemType == (int)CourseItemType.Lesson)
            {
                if (this.LessonData != null && serverObj.LessonData != null)
                    return this.LessonData.Compare(serverObj.LessonData);
                else
                    return false;
            }
            else
            {
                if (this.QuizData != null && serverObj.QuizData != null)
                    return this.QuizData.Compare(serverObj.QuizData);
                else
                    return false;
            }
        }
    }
}
