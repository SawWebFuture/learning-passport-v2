//-------------------------------------------------------------------------------------
// <copyright file="CoursesModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Course model
    /// </summary>
    public class CoursesModel
    {
        /// <summary>
        /// Gets or sets the admins.
        /// </summary>
        /// <value>
        /// The admins.
        /// </value>
        public ICollection<Admin> Admins { get; set; }

        /// <summary>
        /// Gets or sets the colleges.
        /// </summary>
        /// <value>
        /// The colleges.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Name is appropriate")]
        public ICollection<CollegeModel> Colleges { get; set; }

        /// <summary>
        /// Gets or sets the courses.
        /// </summary>
        /// <value>
        /// The courses.
        /// </value>
        public ICollection<CourseModel> Courses { get; set; }

        /// <summary>
        /// Gets or sets the sub colleges.
        /// </summary>
        /// <value>
        /// The sub colleges.
        /// </value>
        public ICollection<CollegeModel> SubColleges { get; set; }

        /// <summary>
        /// Gets or sets the name of the college.
        /// </summary>
        /// <value>
        /// The name of the college.
        /// </value>
        public string CollegeName { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the college logo.
        /// </summary>
        /// <value>
        /// The college logo.
        /// </value>
        public string CollegeLogo { get; set; }

        /// <summary>
        /// Gets or sets the university identifier.
        /// </summary>
        /// <value>
        /// The university identifier.
        /// </value>
        public int UniversityId { get; set; }
    }
}