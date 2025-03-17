// ***********************************************************************
// <copyright file="RetakeKCParams.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Class Retake KC PARAMS.
    /// </summary>
    public class RetakeKCParams
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>The course identifier.</value>
        public string CourseId { get; set; }

        /// <summary>
        /// Gets or sets the module identifier.
        /// </summary>
        /// <value>The module identifier.</value>
        public string ModuleId { get; set; }

        /// <summary>
        /// Gets or sets the custom string1.
        /// </summary>
        /// <value>The custom string1.</value>
        public string CustomString1 { get; set; }

        /// <summary>
        /// Gets or sets the custom string2.
        /// </summary>
        /// <value>The custom string2.</value>
        public string CustomString2 { get; set; }
    }
}