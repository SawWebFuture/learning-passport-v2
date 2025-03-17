// ***********************************************************************
// <copyright file="Certificate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Certificate class
    /// </summary>
    public class Certificate
    {
        /// <summary>
        /// Gets or sets the certificate availability for course
        /// </summary>
        public string Availability { get; set; }

        /// <summary>
        /// Gets or sets the certificate URL for course user
        /// </summary>
        public string URL { get; set; }
    }
}