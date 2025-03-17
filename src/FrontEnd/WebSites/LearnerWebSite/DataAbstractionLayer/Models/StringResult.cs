// ***********************************************************************
// <copyright file="StringResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Class StringResult.
    /// </summary>
    public class StringResult
    {
        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        /// <value>The error.</value>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the result.
        /// </summary>
        /// <value>The result.</value>
        public string Result { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>The count.</value>
        public int? Count { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Super admin is logged in.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is super admin login; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuperAdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the questions.
        /// </summary>
        /// <value>The Questions.</value>
        public IEnumerable<spGetQuestions_Result> Questions { get; set; }
    }
}