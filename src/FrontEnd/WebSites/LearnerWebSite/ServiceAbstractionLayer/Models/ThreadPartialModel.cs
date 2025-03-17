//-------------------------------------------------------------------------------------
// <copyright file="ThreadPartialModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Thread partial class
    /// </summary>
    public partial class ThreadPartialModel
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>
        /// The course identifier.
        /// </value>
        public string CourseId { get; set; }

        /// <summary>
        /// Gets or sets the threads.
        /// </summary>
        /// <value>
        /// The threads.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "justified")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "justified")]
        public List<ForumThread> Threads { get; set; }

        /// <summary>
        /// Gets or sets the current thread.
        /// </summary>
        /// <value>
        /// The current thread.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "justified")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "justified")]
        public List<ForumPost> CurrentThread { get; set; }

        /// <summary>
        /// Gets or sets the thread description.
        /// </summary>
        /// <value>
        /// The thread description.
        /// </value>
        public string ThreadDescription { get; set; }

        /// <summary>
        /// Gets or sets the thread identifier.
        /// </summary>
        /// <value>
        /// The thread identifier.
        /// </value>
        public string ThreadId { get; set; }

        /// <summary>
        /// Gets or sets the thread sort method.
        /// </summary>
        /// <value>
        /// The thread sort method.
        /// </value>
        public string ThreadSortMethod { get; set; }

        /// <summary>
        /// Gets or sets the reply sort method.
        /// </summary>
        /// <value>
        /// The reply sort method.
        /// </value>
        public string ReplySortMethod { get; set; }
    }
}