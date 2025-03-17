// ***********************************************************************
// <copyright file="CourseModule.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.ComponentModel;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="CourseModule" />
    /// </summary>
    public class CourseModule : INotifyPropertyChanged
    {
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
        /// Gets or sets the Data
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsIndicatorVisible
        /// </summary>
        public bool IsIndicatorVisible { get; set; }

        /// <summary>
        /// Gets or sets the ModuleType
        /// </summary>
        public CourseModuleType ModuleType { get; set; }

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
    }
}
