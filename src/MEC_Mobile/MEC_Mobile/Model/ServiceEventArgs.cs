// ***********************************************************************
// <copyright file="ServiceEventArgs.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Defines the <see cref="ServiceEventArgs{T}" />
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ServiceEventArgs<T> : EventArgs
    {
        /// <summary>
        /// Gets or sets the Result
        /// </summary>
        public List<T> Result { get; set; }

        /// <summary>
        /// Gets or sets the parentId
        /// </summary>
        public int parentId { get; set; }
    }
}
