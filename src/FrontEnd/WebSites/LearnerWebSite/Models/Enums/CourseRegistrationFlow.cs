// ***********************************************************************
// <copyright file="CourseRegistrationFlow.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration Course Registration Flow
    /// </summary>
    public enum CourseRegistrationFlow : byte
    {
        /// <summary>
        /// The Open To All
        /// </summary>
        [Description("Automatically enroll all learners")]
        OpenToAll = 1,

        /// <summary>
        /// The Self Signup
        /// </summary>
        [Description("Self enroll(Allow users to enroll on their own)")]
        SelfSignup = 2,

        /// <summary>
        /// The AdminManaged
        /// </summary>
        [Description("Only admin can enroll learners")]
        AdminManaged = 3,
    }
}
