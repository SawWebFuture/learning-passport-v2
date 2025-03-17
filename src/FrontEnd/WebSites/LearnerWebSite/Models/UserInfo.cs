//-------------------------------------------------------------------------------------
// <copyright file="UserInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Information associated to User.
    /// </summary>
    public class UserInfo
    {
        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        /// <value>The User Id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the User Name.
        /// </summary>
        /// <value>The User Name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the User Name.
        /// </summary>
        /// <value>The User Name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the User Name.
        /// </summary>
        /// <value>The User Name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Profile Pic Url.
        /// </summary>
        /// <value>The Profile Pic Url.</value>
        public string ProfilePicUrl { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        /// <value>The Contact.</value>
        public string ContactInfo { get; set; }

        /// <summary>
        /// Gets or sets the State.
        /// </summary>
        /// <value>The State.</value>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the custom profile fields.
        /// </summary>
        /// <value>The custom profile fields.</value>
        public string CustomProfileFields { get; set; }

        /// <summary>
        /// Gets or sets the courses enrolled.
        /// </summary>
        /// <value>The courses enrolled.</value>
        public int CoursesEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the groups user is part of.
        /// </summary>
        /// <value>User Groups.</value>
        public string UserGroups { get; set; }

        /// <summary>
        /// Gets or sets the courses completed.
        /// </summary>
        /// <value>The courses completed.</value>
        public int CoursesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the certificates received.
        /// </summary>
        /// <value>The certificates received.</value>
        public int CertificatesReceived { get; set; }

        /// <summary>
        /// Gets or sets the Course Completion Percentage.
        /// </summary>
        /// <value>The Course Completion Percentage.</value>
        public double CourseCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Average Quiz Score.
        /// </summary>
        /// <value>The Average Quiz Score.</value>
        public double AverageQuizScore { get; set; }

        /// <summary>
        /// Gets or sets the course end date.
        /// </summary>
        /// <value>
        /// The course end date.
        /// </value>
        public DateTime? CourseEndDate { get; set; }

        /// <summary>
        /// Gets or sets the course module completed.
        /// </summary>
        /// <value>
        /// The course end date.
        /// </value>
        public int? CourseModuleCompleted { get; set; }

        /// <summary>
        /// Gets or sets the total course item.
        /// </summary>
        /// <value>
        /// The course end date.
        /// </value>
        public int? TotalCourseItem { get; set; }
    }
}