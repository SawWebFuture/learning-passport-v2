// ***********************************************************************
// <copyright file="LearnerAttemptDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Details of learner attempt.
    /// </summary>
    public class LearnerAttemptDetails
    {
        /// <summary>
        /// Gets or sets indicates whether this module is completed.
        /// </summary>
        /// <value><c>true</c> if this instance is completed; otherwise, <c>false</c>.</value>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the module's score.
        /// </summary>
        /// <value>The score.</value>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets the number of user attempts.
        /// </summary>
        /// <value>The number of user attempts.</value>
        public int UserAttempts { get; set; }
    }
}
