// ***********************************************************************
// <copyright file="MasterDetailMenuItem.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.ComponentModel;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="MasterDetailMenuItem" />
    /// </summary>
    public class MasterDetailMenuItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Defines the PropertyChanged
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDetailMenuItem"/> class.
        /// </summary>
        public MasterDetailMenuItem()
        {
        }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Defines the _color
        /// </summary>
        private Color _color;

        /// <summary>
        /// Gets or sets the BgColor
        /// </summary>
        public Color BgColor
        {
            get => this._color;
            set
            {
                this._color = value;
                this.RaisePropertyChanged("BgColor");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsHighlightSelectedItem
        /// </summary>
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

        /// <summary>
        /// Gets or sets the IconSource
        /// </summary>
        public string IconSource { get; set; }

        /// <summary>
        /// Gets or sets the ItemType
        /// </summary>
        public int ItemType { get; set; }

        /// <summary>
        /// Gets or sets the CourseMenuItem
        /// </summary>
        public CourseItem CourseMenuItem { get; set; }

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
        /// Gets or sets the TargetType
        /// </summary>
        public Type TargetType { get; set; }

        /// <summary>
        /// Gets the TextColor
        /// </summary>
        public Color TextColor => UtilityHelper.GetColorFromKey("WhiteColor");

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="MasterDetailMenuItem"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(MasterDetailMenuItem obj)
        {
            if ((this.Id == obj.Id) && (this.CompletionPercentage == obj.CompletionPercentage))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// The RaisePropertyChanged
        /// </summary>
        /// <param name="propName">The propName<see cref="string"/></param>
        public void RaisePropertyChanged(string propName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }
        }
    }
}
