// ***********************************************************************
// <copyright file="DownloadedCourse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.ComponentModel;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.LocResources;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="DownloadedCourse" />
    /// </summary>
    public class DownloadedCourse : ObservableCollectionExtended<CourseItem>, INotifyPropertyChanged
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DownloadedCourse"/> class.
        /// </summary>
        /// <param name="expanded">The expanded<see cref="bool"/></param>
        public DownloadedCourse(bool expanded = false)
        {
            this.CourseItems = new ObservableCollectionExtended<CourseItem>();
            this._expanded = expanded;

            if (expanded)
                this.AddRange(this.CourseItems);
        }

        /// <summary>
        /// Defines the _expanded
        /// </summary>
        private bool _expanded;

        /// <summary>
        /// Gets or sets a value indicating whether Expanded
        /// </summary>
        public bool Expanded
        {
            get => this._expanded;
            set
            {
                if (this._expanded != value)
                {
                    this._expanded = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("Expanded"));
                    this.OnPropertyChanged(new PropertyChangedEventArgs("RotationDegrees"));
                    this.OnPropertyChanged(new PropertyChangedEventArgs("ExpandbuttonName"));
                    this.OnPropertyChanged(new PropertyChangedEventArgs("CourseNameFont"));
                    if (this._expanded)
                    {
                        this.AddRange(this.CourseItems);
                    }
                    else
                    {
                        this.Clear();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the name of the expandbutton.
        /// </summary>
        /// <value>
        /// The name of the expandbutton.
        /// </value>
        public string ExpandbuttonName => this.Expanded ? AccessibilityResource.AccordianCollapseName : AccessibilityResource.AccordianExpandName;

        /// <summary>
        /// Gets the RotationDegrees
        /// Gets or sets the RotationDegrees of expand/collapse icon
        /// </summary>
        public double RotationDegrees => this.Expanded ? 180 : 0;

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ThumbUrl
        /// </summary>
        public string ThumbUrl { get; set; }

        /// <summary>
        /// Defines the courseItems
        /// </summary>
        public ObservableCollectionExtended<CourseItem> courseItems;

        /// <summary>
        /// Gets or sets the CourseItems
        /// </summary>
        public ObservableCollectionExtended<CourseItem> CourseItems
        {
            get => this.courseItems;
            set
            {
                this.courseItems = value;
                this.OnPropertyChanged(new PropertyChangedEventArgs("CourseItems"));
            }
        }

        /// <summary>
        /// Gets the CourseNameFont
        /// </summary>
        public FontAttributes CourseNameFont => this.Expanded ? FontAttributes.Bold : FontAttributes.None;
    }
}
