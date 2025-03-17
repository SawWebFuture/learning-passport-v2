// ***********************************************************************
// <copyright file="ViewStatusArgs.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;

    /// <summary>
    /// Defines the <see cref="ViewStatusArgs" />
    /// </summary>
    public class ViewStatusArgs : EventArgs
    {
        /// <summary>
        /// Gets or sets a value indicating whether CurrentStatus
        /// </summary>
        public bool CurrentStatus { get; set; }
    }
}
