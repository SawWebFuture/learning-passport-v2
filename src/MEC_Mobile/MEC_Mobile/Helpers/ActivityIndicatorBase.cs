// ***********************************************************************
// <copyright file="ActivityIndicatorBase.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System.ComponentModel;

    /// <summary>
    /// The Class for ActivityIndicatorBase
    /// </summary>
    internal class ActivityIndicatorBase : INotifyPropertyChanged
    {
        /// <summary>
        /// The is loading
        /// </summary>
        private bool isLoading;

        /// <summary>
        /// The is enabled
        /// </summary>
        private bool isEnabled;

        /// <summary>
        /// The is data list empty
        /// </summary>
        private bool isDataListEmpty;

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is loading.
        /// </summary>
        public bool IsLoading
        {
            get => this.isLoading;

            set
            {
                this.isLoading = value;
                this.RaisePropertyChanged("IsLoading");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is data list empty.
        /// </summary>
        public bool IsDataListEmpty
        {
            get => this.isDataListEmpty;
            set
            {
                this.isDataListEmpty = value;
                this.RaisePropertyChanged("IsDataListEmpty");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        public bool IsEnabled
        {
            get => this.isEnabled;

            set
            {
                this.isEnabled = value;
                this.RaisePropertyChanged("IsEnabled");
            }
        }

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="propName">Name of the property.</param>
        public void RaisePropertyChanged(string propName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
