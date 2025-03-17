// ***********************************************************************
// <copyright file="ProfilePossibleValues.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="ProfilePossibleValues" />
    /// </summary>
    public class ProfilePossibleValues : INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        /// <returns></returns>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Defines the profileField
        /// </summary>
        private string profileField;

        /// <summary>
        /// Gets or sets the ProfileField
        /// </summary>
        public string ProfileField
        {
            get => this.profileField;
            set
            {
                profileField = value;
                this.RaisePropertyChanged("ProfileField");
            }
        }

        /// <summary>
        /// Defines the profileValue
        /// </summary>
        private string profileValue;

        /// <summary>
        /// Gets or sets the ProfileValue
        /// </summary>
        public string ProfileValue
        {
            get => this.profileValue;
            set
            {
                profileValue = value;
                this.RaisePropertyChanged("ProfileValue");
            }
        }

        private bool isSelected;

        /// <summary>
        /// Gets or sets the IsSelected
        /// </summary>
        public bool IsSelected
        {
            get => this.isSelected;
            set
            {
                isSelected = value;
                this.RaisePropertyChanged("IsSelected");
            }
        }

        private bool isMultiSelect;

        /// <summary>
        /// Gets or sets the IsMultiSelect
        /// </summary>
        public bool IsMultiSelect
        {
            get => this.isMultiSelect;
            set
            {
                isMultiSelect = value;
                this.RaisePropertyChanged("IsMultiSelect");
            }
        }

        public void RaisePropertyChanged(string propName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
