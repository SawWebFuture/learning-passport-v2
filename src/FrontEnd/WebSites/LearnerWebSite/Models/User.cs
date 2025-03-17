// ***********************************************************************
// <copyright file="User.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents an MLX user
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>The id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>The first name.</value>
        [Required(ErrorMessage = "First Name is required.")]
        [MaxLength(100, ErrorMessage = "Please enter no more than 100 characters.")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        [Required(ErrorMessage = "Last Name is required.")]
        [MaxLength(100, ErrorMessage = "Please enter no more than 100 characters.")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        [MaxLength(100, ErrorMessage = "Please enter no more than 100 characters.")]
        public string College { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>The email address.</value>
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value><c>true</c> if this instance is active; otherwise, <c>false</c>.</value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        /// <value>The roles.</value>
        public IEnumerable<string> Roles { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enrolled.
        /// </summary>
        /// <value><c>true</c> if this instance is enrolled; otherwise, <c>false</c>.</value>
        public bool IsEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the date the user was last modified
        /// </summary>
        /// <value>The changed date time.</value>
        public DateTime ChangedDateTime { get; set; }

        /// <summary>
        /// Gets or sets the points.
        /// </summary>
        /// <value>The points.</value>
        public int Points { get; set; }

        /// <summary>
        /// Gets or sets the phone.
        /// </summary>
        /// <value>The phone.</value>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is referrer.
        /// </summary>
        /// <value><c>true</c> if this instance is referrer; otherwise, <c>false</c>.</value>
        public bool IsReferrer { get; set; }

        /// <summary>
        /// Gets or sets the name of the state.
        /// </summary>
        /// <value>The name of the state.</value>
        public string StateName { get; set; }

        /// <summary>
        /// Gets or sets the name of the city.
        /// </summary>
        /// <value>The name of the city.</value>
        public string CityName { get; set; }

        /// <summary>
        /// Gets or sets the college identifier.
        /// </summary>
        /// <value>The college identifier.</value>
        public string CollegeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is complete.
        /// </summary>
        /// <value><c>true</c> if this instance is complete; otherwise, <c>false</c>.</value>
        public bool IsComplete { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>The score.</value>
        public string Score { get; set; }

        /// <summary>
        /// Gets or sets the assessments completed.
        /// </summary>
        /// <value>The assessments completed.</value>
        public int AssessmentsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the modules completed.
        /// </summary>
        /// <value>The modules completed.</value>
        public int ModulesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the profile picture url.
        /// </summary>
        /// <value>The profile picture url.</value>
        public string ProfilePictureUrl { get; set; }

        /// <summary>
        /// Gets or sets the date the user was created
        /// </summary>
        /// <value>The created date time.</value>
        public DateTime CreatedDateTime { get; set; }

        /// <summary>
        ///  Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
    }
}