// ***********************************************************************
// <copyright file="Category.cs" 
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
    /// Defines the <see cref="Category" />
    /// </summary>
    public class Category : BaseModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Category"/> class.
        /// </summary>
        public Category()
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
        /// Gets or sets the Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is selected.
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
                this.RaisePropertyChanged("CategoryBackgroundColor");
            }
        }

        /// <summary>
        /// Defines the displayName
        /// </summary>
        private string displayName;

        /// <summary>
        /// Gets or sets the DisplayName        
        /// </summary>
        [Ignore]
        public string DisplayName
        {
            get => this.displayName;
            set
            {
                this.displayName = value;
                this.RaisePropertyChanged("DisplayName");
            }
        }

        /// <summary>
        /// Defines the categoryBackgroundColor
        /// </summary>
        private Color categoryBackgroundColor;

        /// <summary>
        /// Gets or sets the CategoryBackgroundColor
        /// </summary>
        [Ignore]
        public Color CategoryBackgroundColor
        {
            get => this.IsSelected ? ColorConstants.AppHeaderColor : UtilityHelper.GetColorFromKey("WhiteColor");
            set
            {
                this.categoryBackgroundColor = value;
                this.RaisePropertyChanged("CategoryBackgroundColor");
                this.RaisePropertyChanged("CategoryTextColor");
            }
        }

        /// <summary>
        /// Defines the categoryTextColor
        /// </summary>
        private Color categoryTextColor;

        /// <summary>
        /// Gets or sets the CategoryTextColor
        /// </summary>
        [Ignore]
        public Color CategoryTextColor
        {
            get => this.IsSelected ? UtilityHelper.GetColorFromKey("WhiteColor") : UtilityHelper.GetColorFromKey("CategoryBorderColor");
            set
            {
                this.categoryTextColor = value;
                this.RaisePropertyChanged("CategoryTextColor");
            }
        }

        /// <summary>
        /// Gets or sets the category courses.
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<CategoryCourse> categoryCourses { get; set; }

        /// <summary>
        /// The ToString
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public
        override string ToString()
        {
            string result = "Organization id value: " + this.Id +
                " Description:" + this.Description + " Logo:" + this.Logo + " Name:" + this.Name + " Url:" + this.Url;
            return result;
        }

        /// <summary>
        /// Compares the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public bool Compare(Category obj)
        {
            if (this.Id == obj.Id && this.Description == obj.Description && this.Logo == obj.Logo && this.Name == obj.Name && this.Url == obj.Url)
            {
                return true;
            }
            return false;
        }
    }
}
