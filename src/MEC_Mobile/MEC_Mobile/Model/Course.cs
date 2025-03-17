// ***********************************************************************
// <copyright file="Course.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="Course" />
    /// </summary>
    public class Course : BaseModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Course"/> class.
        /// </summary>
        public Course()
        {
        }

        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Unique]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Grade
        /// </summary>
        public string Grade { get; set; }

        /// <summary>
        /// Gets or sets the Level
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the CertificateUrl
        /// </summary>
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the CertificateAvailable
        /// </summary>
        public int CertificateAvailable { get; set; }

        /// <summary>
        /// Gets or sets the EntitiesSyncCounter
        /// </summary>
        public int EntitiesSyncCounter { get; set; }

        /// <summary>
        /// Gets or sets the LastLessonId
        /// </summary>
        public int? LastLessonId { get; set; }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the contentURL
        /// </summary>
        public string contentURL { get; set; }

        /// <summary>
        /// Gets or sets the Offline
        /// </summary>
        public string Offline { get; set; }

        /// <summary>
        /// Gets or sets the CategoryCourses
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<CategoryCourse> CategoryCourses { get; set; }

        /// <summary>
        /// Gets or sets the CourseItemList
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<CourseItem> CourseItemList { get; set; }

        /// <summary>
        /// Gets or sets the CourseLessons
        /// </summary>
        [Ignore]
        public List<Lesson> CourseLessons { get; set; }

        /// <summary>
        /// Gets or sets the CourseQuizzes
        /// </summary>
        [Ignore]
        public List<Quiz> CourseQuizzes { get; set; }

        /// <summary>
        /// Gets or sets the JobCourses
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<JobCourse> JobCourses { get; set; }

        /// <summary>
        /// The ToString
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public
        override string ToString()
        {
            string result = "Course id value: " + this.Id +
                " name :" + this.Name + " grade:" + this.Grade + " level:" + this.Level + " status:" + this.Status +
                " offline:" + this.Offline + " Logo:" + this.Logo;
            return result;
        }

        /// <summary>
        /// Defines the _logo
        /// </summary>
        private string _logo;

        /// <summary>
        /// Gets or sets the Logo
        /// </summary>
        public string Logo
        {
            get
            {
                if (string.IsNullOrEmpty(this._logo))
                {
                    return Helpers.IconConstantsHelper.FallbackIcon;
                }
                return this._logo;
            }
            set
            {
                this._logo = value;
                this.RaisePropertyChanged("Logo");
            }
        }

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
                this.RaisePropertyChanged("ProgressBoxWidthRequest");
            }
        }

        /// <summary>
        /// Defines the _Videolessontoken
        /// </summary>
        private string _Videolessontoken;

        /// <summary>
        /// Gets or sets the VideoLessonToken
        /// </summary>
        public string VideoLessonToken { get => this._Videolessontoken; set => this._Videolessontoken = value; }

        /// <summary>
        /// Defines the Token valid time
        /// </summary>
        private double _Tokenvalidtime;

        /// <summary>
        /// Gets or sets the Token Valid Time
        /// </summary>
        public double TokenValidTime { get => this._Tokenvalidtime; set => this._Tokenvalidtime = value; }

        /// <summary>
        /// Defines the _CourseItemCount
        /// </summary>
        private int _CourseItemCount;

        /// <summary>
        /// Gets or sets the CourseItemCount
        /// </summary>
        public int CourseItemCount
        {
            get => this._CourseItemCount;
            set
            {
                this._CourseItemCount = value;
                this.RaisePropertyChanged("CourseItemCount");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether LearningFlowType
        /// Gets or sets the LearningFlowType
        /// </summary>
        public bool LearningFlowType { get; set; } = false;

        /// <summary>
        /// Defines the _categoryName
        /// </summary>
        private string _categoryName;

        /// <summary>
        /// Gets or sets the CategoryName
        /// </summary>
        [Ignore]
        public string CategoryName
        {
            get => this._categoryName;
            set
            {
                this._categoryName = value;
                this.RaisePropertyChanged("CategoryName");
            }
        }

        /// <summary>
        /// Defines the _isSelected
        /// </summary>
        private bool _isSelected;

        /// <summary>
        /// Gets or sets a value indicating whether IsSelected
        /// </summary>
        [Ignore]
        public bool IsSelected
        {
            get => this._isSelected;
            set
            {
                this._isSelected = value;
                this.RaisePropertyChanged("IsSelected");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registered.
        /// </summary>
        private bool _registrationStatus;

        /// <summary>
        /// Gets or sets a value indicating whether RegistrationStatus
        /// </summary>
        public bool RegistrationStatus
        {

            get => this._registrationStatus;
            set
            {
                this._registrationStatus = value;
                this.RaisePropertyChanged("RegistrationStatus");
            }
        }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="Course"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(Course obj)
        {
            if ((this.contentURL == obj.contentURL) && (this.Level == obj.Level) && (this.Logo == obj.Logo) &&
                (this.Description == obj.Description) && (this.Grade == obj.Grade) && (this.Id == obj.Id)
                && (this.Name == obj.Name) && (this.Status == obj.Status) && (this.Offline == obj.Offline)
                && (this.Url == obj.Url) && (this.CompletionPercentage == obj.CompletionPercentage) && (this.RegistrationStatus == obj.RegistrationStatus)
                && (this.LastLessonId == obj.LastLessonId))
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
            Course courseObj = obj as Course;
            if (courseObj == null)
                return false;
            else
                return this.Id.Equals(courseObj.Id);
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
        /// Defines the progressBoxWidthRequest
        /// </summary>
        private double progressBoxWidthRequest;

        /// <summary>
        /// Gets or sets the ProgressBoxWidthRequest
        /// </summary>
        [Ignore]
        public double ProgressBoxWidthRequest
        {
            get
            {

                if (Device.Idiom == TargetIdiom.Tablet)
                {
                    return (this.CompletionPercentage / 100) * StringConstants.TabletTileSize;
                }

                if (ProgressStackWidth > 0)
                {
                    return (this.CompletionPercentage / 100) * ProgressStackWidth;
                }

                return 0;
            }
            set
            {
                this.progressBoxWidthRequest = value;
                this.RaisePropertyChanged("ProgressBoxWidthRequest");
            }
        }

        /// <summary>
        /// Gets or sets the ProgressStackWidth
        /// </summary>
        [Ignore]
        public static double ProgressStackWidth { get; set; }
    }
}
