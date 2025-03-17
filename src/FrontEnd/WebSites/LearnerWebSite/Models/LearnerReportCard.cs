// ***********************************************************************
// <copyright file="LearnerReportCard.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Learner report card.
    /// </summary>
    public class LearnerReportCard
    {
        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        public string NameOfUser { get; set; }

        /// <summary>
        /// Gets or sets the contact of the user.
        /// </summary>
        public string ContactOfUser { get; set; }

        /// <summary>
        /// Gets or sets the email of the user.
        /// </summary>
        public string EmailOfUser { get; set; }

        /// <summary>
        /// Gets or sets the profile picture URI of the user.
        /// </summary>
        public string ProfilePicURIOfUser { get; set; }

        /// <summary>
        /// Gets or sets the number of modules completed.
        /// </summary>
        public int NumberOfModulesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the total number of modules user is enrolled in.
        /// </summary>
        public int TotalNumberOfModulesEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the average quiz score for user.
        /// </summary>
        public double AverageQuizScoreForUser { get; set; }

        /// <summary>
        /// Gets or sets the module details of learner report card.
        /// </summary>
        public LearnerReportCardModuleDetails[] ModuleDetails { get; set; }
    }
}
