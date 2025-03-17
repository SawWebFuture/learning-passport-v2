// ***********************************************************************
// <copyright file="Product.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Product class</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Product class
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Gets or sets Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets ProductTypeID
        /// </summary>
        public short ProductTypeID { get; set; }

        /// <summary>
        /// Gets or sets IconFileURL
        /// </summary>
        public string IconFileURL { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the course is active
        /// </summary>
        /// <value>
        ///     <c>true</c> if the course is active; otherwise, <c>false</c>
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets CourseRegistrationFlow
        /// </summary>
        public byte CourseRegistrationFlow { get; set; }

        /// <summary>
        /// Gets or sets CourseCertificateStatus
        /// </summary>
        public byte CourseCertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets CourseStatusID
        /// </summary>
        public int CourseStatusID { get; set; }
    }
}
