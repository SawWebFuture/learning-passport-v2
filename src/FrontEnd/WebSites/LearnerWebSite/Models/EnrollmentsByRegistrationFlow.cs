//-------------------------------------------------------------------------------------
// <copyright file="EnrollmentsByRegistrationFlow.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Group.
    /// </summary>
    public class EnrollmentsByRegistrationFlow
    {
        /// <summary>
        /// The course registration flow
        /// </summary>
        public byte CourseRegistrationFlow { get; set; }

        /// <summary>
        /// The number of enrollments
        /// </summary>
        public long Enrollments { get; set; }
    }
}