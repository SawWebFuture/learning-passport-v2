// ***********************************************************************
// <copyright file="ViewEventArgs.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using System.Collections.ObjectModel;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ViewEventArgs{T}" />
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ViewEventArgs<T> : EventArgs
    {
        /// <summary>
        /// Gets or sets the Result
        /// </summary>
        public ObservableCollection<T> Result { get; set; }

        /// <summary>
        /// Gets or sets the ParentId
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets the ErrorText
        /// </summary>
        public string ErrorText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether NoConent
        /// </summary>
        public bool NoConent { get; set; }

        // This is required for certain features which must only run after courses calls are complete
        /// <summary>
        /// Gets or sets a value indicating whether BroadcastCoursesPresent
        /// </summary>
        public bool BroadcastCoursesPresent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether LearningFlowType
        /// </summary>
        public bool LearningFlowType { get; set; }
    }
}
