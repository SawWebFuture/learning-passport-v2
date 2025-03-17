// ***********************************************************************
// <copyright file="Menu.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;

    /// <summary>
    /// Defines the <see cref="Menu" />
    /// </summary>
    internal class Menu
    {
        /// <summary>
        /// Gets or sets the Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the IconSource
        /// </summary>
        public string IconSource { get; set; }

        /// <summary>
        /// Gets or sets the TargetType
        /// </summary>
        public Type TargetType { get; set; }

        /// <summary>
        /// Gets or sets the Url
        /// </summary>
        public string Url { get; set; }
    }
}
